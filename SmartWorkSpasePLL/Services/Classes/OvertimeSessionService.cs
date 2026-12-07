
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Entities.DAL.Entities;
using SmartWorkSpaseADL.Repositories.Interfaces;
using SmartWorkSpasePLL.Dtos.Request;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class OvertimeSessionService : IOvertimeSessionService
    {
        private readonly IRepository<OvertimeSession> _overtimeRepository;
        private readonly IRepository<Project> _projectRepository;
        private readonly ICompanySettingService _companySettingService;

        public OvertimeSessionService(
            IRepository<OvertimeSession> overtimeRepository,
            IRepository<Project> projectRepository,
            ICompanySettingService companySettingService)
        {
            _overtimeRepository = overtimeRepository;
            _projectRepository = projectRepository;
            _companySettingService = companySettingService;
        }

        // 1. Employee creates a pending overtime request.
        public async Task<OvertimeSessionResponse> CreateOvertimeSessionAsync(
            string employeeId,
            CreateOvertimeSessionRequest request)
        {
            ValidateEmployeeId(employeeId);

            if (request == null)
                throw new ArgumentException("Request data is required.");

            if (request.ProjectId <= 0)
                throw new ArgumentException("Invalid project ID.");

            if (string.IsNullOrWhiteSpace(request.Reason) ||
                request.Reason.Trim().Length < 5 ||
                request.Reason.Trim().Length > 500)
            {
                throw new ArgumentException(
                    "Reason must be between 5 and 500 characters.");
            }

            var settings = await GetSettingsAsync();

            if (!settings.EnableOvertime)
                throw new InvalidOperationException(
                    "Overtime is currently disabled.");

            ValidateOvertimeSettings(settings);

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == request.ProjectId);

            if (project == null)
                throw new KeyNotFoundException(
                    "The selected project does not exist.");

            var session = new OvertimeSession
            {
                EmployeeId = employeeId,
                ProjectId = request.ProjectId,
                Reason = request.Reason.Trim(),

                StartedAt = null,
                EndedAt = null,

                DurationMinutes = 0,
                RatePerMinute = 0,
                Amount = 0,
                IsHoliday = false,

                Status = OvertimeStatus.Pending
            };

            _overtimeRepository.Add(session);
            await _overtimeRepository.SaveChangesAsync();

            return MapToResponse(session, project.Name);
        }

        // 2. Employee gets their own overtime sessions.
        public async Task<List<OvertimeSessionResponse>>
            GetMyOvertimeSessionsAsync(string employeeId)
        {
            ValidateEmployeeId(employeeId);

            var sessions = await _overtimeRepository.GetAllAsync(
                s => s.EmployeeId == employeeId,
                query => query.OrderByDescending(s => s.StartedAt));

            return await MapSessionsAsync(sessions);
        }

        // 3. Employee gets one of their own sessions.
        public async Task<OvertimeSessionResponse> GetOvertimeSessionByIdAsync(
            int id,
            string employeeId)
        {
            ValidateEmployeeId(employeeId);
            ValidateSessionId(id);

            var session = await _overtimeRepository.GetByIdAsync(
                s => s.Id == id && s.EmployeeId == employeeId);

            if (session == null)
                throw new KeyNotFoundException(
                    "Overtime session not found.");

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == session.ProjectId);

            return MapToResponse(
                session,
                project?.Name ?? "Unknown Project");
        }

        // 4. Employee gets their overtime summary.
        public async Task<OvertimeSessionSummaryResponse>
            GetMyOvertimeSessionsSummaryAsync(string employeeId)
        {
            ValidateEmployeeId(employeeId);

            var sessions = await _overtimeRepository.GetAllAsync(
                s => s.EmployeeId == employeeId);

            var settings = await GetSettingsAsync();

            ValidateDailyLimit(settings);

            var now = DateTime.Now;
            var today = now.Date;

            var todaySessions = sessions
                .Where(s =>
                    s.StartedAt.HasValue &&
                    s.StartedAt.Value.Date == today &&
                    s.Status == OvertimeStatus.Approved)
                .ToList();

            int todayDurationMinutes = 0;

            foreach (var session in todaySessions)
            {
                if (session.EndedAt.HasValue)
                {
                    todayDurationMinutes += session.DurationMinutes;
                }
                else
                {
                    var midnight = session.StartedAt!.Value
                        .Date.AddDays(1);

                    var effectiveEndTime = now < midnight
                        ? now
                        : midnight;

                    todayDurationMinutes += GetElapsedMinutes(
                        session.StartedAt.Value,
                        effectiveEndTime);
                }
            }

            todayDurationMinutes = Math.Min(
                todayDurationMinutes,
                settings.MaxOvertimeMinutes);

            return new OvertimeSessionSummaryResponse
            {
                TotalSessions = sessions.Count,

                PendingSessions = sessions.Count(
                    s => s.Status == OvertimeStatus.Pending),

                ApprovedSessions = sessions.Count(
                    s => s.Status == OvertimeStatus.Approved),

                RejectedSessions = sessions.Count(
                    s => s.Status == OvertimeStatus.Rejected),

                TotalDurationMinutes = sessions
                    .Where(s => s.Status == OvertimeStatus.Approved)
                    .Sum(s => s.DurationMinutes),

                TodayDurationMinutes = todayDurationMinutes,

                DailyLimitMinutes = settings.MaxOvertimeMinutes,

                RemainingTodayMinutes = Math.Max(
                    0,
                    settings.MaxOvertimeMinutes - todayDurationMinutes),

                ApprovedAmount = sessions
                    .Where(s =>
                        s.Status == OvertimeStatus.Approved &&
                        s.EndedAt.HasValue)
                    .Sum(s => s.Amount)
            };
        }

        // 5. Manager approves the request and starts the session.
        public async Task<OvertimeSessionResponse> ApproveOvertimeSessionAsync(
            int id,
            string approverId)
        {
            ValidateSessionId(id);
            ValidateApproverId(approverId);

            var session = await _overtimeRepository.GetByIdAsync(
                s => s.Id == id);

            if (session == null)
                throw new KeyNotFoundException(
                    "Overtime session not found.");

            if (session.Status != OvertimeStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending overtime sessions can be approved.");

            var settings = await GetSettingsAsync();

            if (!settings.EnableOvertime)
                throw new InvalidOperationException(
                    "Overtime is currently disabled.");

            ValidateOvertimeSettings(settings);

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == session.ProjectId);

            if (project == null)
                throw new KeyNotFoundException(
                    "The selected project does not exist.");

            var now = DateTime.Now;
            var today = now.Date;

            // Friday and Saturday are weekly holidays.
            bool isHoliday =
                now.DayOfWeek == DayOfWeek.Friday ||
                now.DayOfWeek == DayOfWeek.Saturday;

            // Normal overtime must start after working hours.
            if (!isHoliday &&
                now.TimeOfDay < settings.WorkEndTime)
            {
                throw new InvalidOperationException(
                    $"Overtime must start after official working hours ({settings.WorkEndTime}).");
            }

            // An employee cannot have another active session.
            var activeSessions = await _overtimeRepository.GetAllAsync(
                s => s.EmployeeId == session.EmployeeId &&
                     s.Status == OvertimeStatus.Approved &&
                     s.StartedAt.HasValue &&
                     s.EndedAt == null);

            if (activeSessions.Any())
            {
                throw new InvalidOperationException(
                    "The employee already has an active overtime session.");
            }

            // Calculate previously used minutes today.
            int usedMinutes = await GetDailyUsedMinutesAsync(
                session.EmployeeId,
                today,
                now);

            int remainingMinutes =
                settings.MaxOvertimeMinutes - usedMinutes;

            if (remainingMinutes <= 0)
            {
                throw new InvalidOperationException(
                    $"Daily overtime limit is {settings.MaxOvertimeMinutes} minutes. " +
                    "The employee has already used the available daily overtime.");
            }

            decimal multiplier = isHoliday
                ? settings.HolidayOvertimeMultiplier
                : settings.OvertimeMultiplier;

            if (multiplier <= 0)
            {
                throw new InvalidOperationException(
                    "The overtime multiplier must be greater than zero.");
            }

            // Calculate and save the rate at approval time.
            // Future changes to company settings will not affect this session.
            decimal ratePerMinute = Math.Round(
                (settings.OvertimeBaseRatePerHour / 60m) * multiplier,
                4,
                MidpointRounding.AwayFromZero);

            // Approval starts the session using server time.
            session.StartedAt = now;
            session.EndedAt = null;

            session.DurationMinutes = 0;
            session.RatePerMinute = ratePerMinute;
            session.Amount = 0;

            session.IsHoliday = isHoliday;
            session.Status = OvertimeStatus.Approved;
            session.ApprovedById = approverId;

            _overtimeRepository.Update(session);
            await _overtimeRepository.SaveChangesAsync();

            return MapToResponse(session, project.Name);
        }

        // 6. Manager rejects the request.
        public async Task<OvertimeSessionResponse> RejectOvertimeSessionAsync(
            int id,
            string approverId)
        {
            ValidateSessionId(id);
            ValidateApproverId(approverId);

            var session = await _overtimeRepository.GetByIdAsync(
                s => s.Id == id);

            if (session == null)
                throw new KeyNotFoundException(
                    "Overtime session not found.");

            if (session.Status != OvertimeStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending overtime sessions can be rejected.");

            session.Status = OvertimeStatus.Rejected;
            session.ApprovedById = approverId;

            _overtimeRepository.Update(session);
            await _overtimeRepository.SaveChangesAsync();

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == session.ProjectId);

            return MapToResponse(
                session,
                project?.Name ?? "Unknown Project");
        }

        // 7. Employee manually stops their active session.
        public async Task<OvertimeSessionResponse> StopOvertimeSessionAsync(
            int id,
            string employeeId)
        {
            ValidateSessionId(id);
            ValidateEmployeeId(employeeId);

            var session = await _overtimeRepository.GetByIdAsync(
                s => s.Id == id && s.EmployeeId == employeeId);

            if (session == null)
                throw new KeyNotFoundException(
                    "Overtime session not found.");

            if (session.Status != OvertimeStatus.Approved ||
                !session.StartedAt.HasValue ||
                session.EndedAt.HasValue)
            {
                throw new InvalidOperationException(
                    "Only an active overtime session can be stopped.");
            }

            var settings = await GetSettingsAsync();

            ValidateDailyLimit(settings);

            await CompleteSessionAsync(
                session,
                DateTime.Now,
                settings);

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == session.ProjectId);

            return MapToResponse(
                session,
                project?.Name ?? "Unknown Project");
        }

        // 8. Admin and HR get all overtime sessions.
        public async Task<List<OvertimeSessionResponse>>
            GetAllOvertimeSessionsAsync()
        {
            var sessions = await _overtimeRepository.GetAllAsync(
                s => true,
                query => query.OrderByDescending(s => s.StartedAt));

            return await MapSessionsAsync(sessions);
        }

        // 9. Admin and HR get overtime sessions for a specific employee.
        public async Task<List<OvertimeSessionResponse>>
            GetOvertimeSessionsByEmployeeIdAsync(string employeeId)
        {
            ValidateEmployeeId(employeeId);

            var sessions = await _overtimeRepository.GetAllAsync(
                s => s.EmployeeId == employeeId,
                query => query.OrderByDescending(s => s.StartedAt));

            return await MapSessionsAsync(sessions);
        }

        // 10. BackgroundService calls this method every 15 seconds.
        public async Task StopExpiredOvertimeSessionsAsync()
        {
            var settings = await GetSettingsAsync();

            // The BackgroundService must still stop sessions
            // even if the company changes the base rate later.
            ValidateDailyLimit(settings);

            var now = DateTime.Now;

            var activeSessions = await _overtimeRepository.GetAllAsync(
                s => s.Status == OvertimeStatus.Approved &&
                     s.StartedAt.HasValue &&
                     s.EndedAt == null);

            foreach (var session in activeSessions)
            {
                var startedAt = session.StartedAt!.Value;
                var sessionDate = startedAt.Date;

                // Calculate minutes used by previous sessions
                // on the same day, excluding the current session.
                int usedMinutes = await GetDailyUsedMinutesAsync(
                    session.EmployeeId,
                    sessionDate,
                    now,
                    session.Id);

                int remainingMinutes = Math.Max(
                    0,
                    settings.MaxOvertimeMinutes - usedMinutes);

                // A session cannot continue beyond midnight.
                DateTime midnight = sessionDate.AddDays(1);

                // Calculate the exact daily-limit stop time.
                DateTime dailyLimitTime =
                    startedAt.AddMinutes(remainingMinutes);

                // Stop at whichever comes first:
                // daily limit or midnight.
                DateTime automaticStopTime =
                    dailyLimitTime < midnight
                        ? dailyLimitTime
                        : midnight;

                if (now >= automaticStopTime)
                {
                    await CompleteSessionAsync(
                        session,
                        automaticStopTime,
                        settings);
                }
            }
        }

        // =========================
        // Helper Methods
        // =========================

        private async Task<CompanySetting> GetSettingsAsync()
        {
            var companySettings =
                await _companySettingService.GetCompanySettingAsync();

            if (companySettings == null || companySettings.Count == 0)
            {
                throw new InvalidOperationException(
                    "Company settings have not been configured.");
            }

            return companySettings[0];
        }

        private static void ValidateDailyLimit(CompanySetting settings)
        {
            if (settings.MaxOvertimeMinutes <= 0)
            {
                throw new InvalidOperationException(
                    "The daily overtime limit is not configured correctly.");
            }
        }

        private static void ValidateOvertimeSettings(
            CompanySetting settings)
        {
            ValidateDailyLimit(settings);

            if (settings.OvertimeBaseRatePerHour < 0)
            {
                throw new InvalidOperationException(
                    "The overtime base rate cannot be negative.");
            }
        }

        // Returns total overtime minutes already used on a specific day.
        // Active sessions are calculated up to the requested time or midnight.
        private async Task<int> GetDailyUsedMinutesAsync(
            string employeeId,
            DateTime date,
            DateTime now,
            int? excludedSessionId = null)
        {
            var sessions = await _overtimeRepository.GetAllAsync(
                s => s.EmployeeId == employeeId &&
                     s.Status == OvertimeStatus.Approved &&
                     s.StartedAt.HasValue &&
                     s.StartedAt.Value.Date == date.Date &&
                     (!excludedSessionId.HasValue ||
                      s.Id != excludedSessionId.Value));

            int totalMinutes = 0;

            DateTime midnight = date.Date.AddDays(1);

            foreach (var session in sessions)
            {
                if (session.EndedAt.HasValue)
                {
                    totalMinutes += session.DurationMinutes;
                }
                else
                {
                    var startedAt = session.StartedAt!.Value;

                    var effectiveEndTime = now < midnight
                        ? now
                        : midnight;

                    totalMinutes += GetElapsedMinutes(
                        startedAt,
                        effectiveEndTime);
                }
            }

            return totalMinutes;
        }

        // Completes a session manually or automatically.
        private async Task CompleteSessionAsync(
            OvertimeSession session,
            DateTime requestedEndTime,
            CompanySetting settings)
        {
            if (!session.StartedAt.HasValue)
            {
                throw new InvalidOperationException(
                    "The overtime session has not started.");
            }

            if (session.EndedAt.HasValue)
            {
                throw new InvalidOperationException(
                    "The overtime session has already ended.");
            }

            var startedAt = session.StartedAt.Value;
            var sessionDate = startedAt.Date;

            if (requestedEndTime < startedAt)
            {
                throw new InvalidOperationException(
                    "The end time cannot be earlier than the start time.");
            }

            ValidateDailyLimit(settings);

            // The session must stop no later than midnight.
            DateTime midnight = sessionDate.AddDays(1);

            DateTime endTime = requestedEndTime < midnight
                ? requestedEndTime
                : midnight;

            // Exclude the current session when calculating
            // the employee's previously consumed daily minutes.
            int usedMinutes = await GetDailyUsedMinutesAsync(
                session.EmployeeId,
                sessionDate,
                endTime,
                session.Id);

            int remainingMinutes = Math.Max(
                0,
                settings.MaxOvertimeMinutes - usedMinutes);

            int elapsedMinutes = GetElapsedMinutes(
                startedAt,
                endTime);

            // The current session can only use the remaining daily allowance.
            int durationMinutes = Math.Min(
                elapsedMinutes,
                remainingMinutes);

            // Adjust the end time if the daily limit was reached first.
            if (durationMinutes < elapsedMinutes)
            {
                endTime = startedAt.AddMinutes(durationMinutes);
            }

            // Use the rate saved at approval time.
            // Do not recalculate it from current company settings.
            if (session.RatePerMinute < 0)
            {
                throw new InvalidOperationException(
                    "The saved overtime rate cannot be negative.");
            }

            decimal amount = Math.Round(
                durationMinutes * session.RatePerMinute,
                2,
                MidpointRounding.AwayFromZero);

            session.EndedAt = endTime;
            session.DurationMinutes = durationMinutes;
            session.Amount = amount;

            _overtimeRepository.Update(session);
            await _overtimeRepository.SaveChangesAsync();
        }

        private static int GetElapsedMinutes(
            DateTime startedAt,
            DateTime endedAt)
        {
            if (endedAt <= startedAt)
                return 0;

            return (int)Math.Floor(
                (endedAt - startedAt).TotalMinutes);
        }

        private async Task<List<OvertimeSessionResponse>> MapSessionsAsync(
            IEnumerable<OvertimeSession> sessions)
        {
            var response = new List<OvertimeSessionResponse>();

            foreach (var session in sessions)
            {
                var project = await _projectRepository.GetByIdAsync(
                    p => p.Id == session.ProjectId);

                response.Add(MapToResponse(
                    session,
                    project?.Name ?? "Unknown Project"));
            }

            return response;
        }

        private static void ValidateEmployeeId(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new ArgumentException(
                    "Employee ID is required.");
            }
        }

        private static void ValidateApproverId(string approverId)
        {
            if (string.IsNullOrWhiteSpace(approverId))
            {
                throw new ArgumentException(
                    "Approver ID is required.");
            }
        }

        private static void ValidateSessionId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "Invalid overtime session ID.");
            }
        }

        private static OvertimeSessionResponse MapToResponse(
            OvertimeSession session,
            string projectName)
        {
            return new OvertimeSessionResponse
            {
                Id = session.Id,
                EmployeeId = session.EmployeeId,
                ProjectId = session.ProjectId,
                ProjectName = projectName,
                StartedAt = session.StartedAt,
                EndedAt = session.EndedAt,
                DurationMinutes = session.DurationMinutes,
                RatePerMinute = session.RatePerMinute,
                Amount = session.Amount,
                IsHoliday = session.IsHoliday,
                Status = session.Status,
                Reason = session.Reason
            };
        }
    }
}
