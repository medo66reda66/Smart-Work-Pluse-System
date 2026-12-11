
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartWorkSpaseADL.Data.Context;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;
using System.Data;

namespace SmartWorkSpasePLL.Services.Classes
{
    
    public class PayrollService : IPayrollService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IFinanceService _financeService;

        public PayrollService(
            AppDbContext context,
            UserManager<Applicationuser> userManager,
            IFinanceService financeService)
        {
            _context = context;
            _userManager = userManager;
            _financeService = financeService;
        }

        // ==========================================
        // 1. Generate Payrolls For All Employees
        // ==========================================

        public async Task<List<PayrollResponse>> GeneratePayrollsAsync(
            int year,
            int month)
        {
            ValidatePeriod(year, month);

            var employees = await _userManager.GetUsersInRoleAsync(
                DS.EMPLOYEE_ROLE);

            var generatedPayrolls = new List<PayrollResponse>();

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var periodStart = new DateTime(year, month, 1);
                var periodEnd = periodStart.AddMonths(1);

                foreach (var employee in employees)
                {
                    // Prevent duplicate payroll generation.
                    var existingPayroll = await _context.Payrolls
                        .FirstOrDefaultAsync(p =>
                            p.ApplicationuserId == employee.Id &&
                            p.Year == year &&
                            p.Month == month);

                    if (existingPayroll != null)
                        continue;

                    if (employee.BasicSalary < 0)
                    {
                        throw new InvalidOperationException(
                            $"Employee {employee.FullName} has an invalid basic salary.");
                    }

                    // Only approved and completed overtime sessions.
                    var overtimeSessions = await _context.OvertimeSessions
                        .Where(s =>
                            s.EmployeeId == employee.Id &&
                            s.Status == OvertimeStatus.Approved &&
                            s.EndedAt.HasValue &&
                            s.EndedAt.Value >= periodStart &&
                            s.EndedAt.Value < periodEnd &&
                            s.PayrollId == null)
                        .ToListAsync();

                    // Only rewards not previously included in payroll.
                    var rewards = await _context.Rewards
                        .Where(r =>
                            r.ApplicationUserId == employee.Id &&
                            r.CreatedAt >= periodStart &&
                            r.CreatedAt < periodEnd &&
                            r.PayrollId == null)
                        .ToListAsync();

                    // Only unpaid fines not previously included in payroll.
                    var fines = await _context.Fines
                        .Where(f =>
                            f.ApplicationUserId == employee.Id &&
                            f.IssuedAt >= periodStart &&
                            f.IssuedAt < periodEnd &&
                            f.Status == FineStatus.Unpaid &&
                            f.PayrollId == null)
                        .ToListAsync();

                    decimal baseSalary = employee.BasicSalary;

                    decimal overtimeTotal = overtimeSessions.Sum(
                        s => s.Amount);

                    decimal rewardsTotal = rewards.Sum(
                        r => r.Amount);

                    decimal finesTotal = fines.Sum(
                        f => f.Amount);

                    // No monetary attendance deduction rule is configured yet.
                    decimal attendanceDeductions = 0m;

                    decimal grossSalary =
                        baseSalary +
                        overtimeTotal +
                        rewardsTotal;

                    decimal totalDeductions =
                        finesTotal +
                        attendanceDeductions;

                    decimal netSalary =
                        grossSalary - totalDeductions;

                    if (netSalary < 0)
                    {
                        throw new InvalidOperationException(
                            $"Payroll net salary cannot be negative for {employee.FullName}.");
                    }

                    var payroll = new Payroll
                    {
                        ApplicationuserId = employee.Id,

                        Year = year,
                        Month = month,

                        BaseSalary = baseSalary,
                        OvertimeTotal = overtimeTotal,
                        RewardsTotal = rewardsTotal,

                        GrossSalary = grossSalary,

                        FinesTotal = finesTotal,
                        AttendanceDeductions = attendanceDeductions,
                        TotalDeductions = totalDeductions,

                        NetSalary = netSalary,

                        Status = PayrollStatus.Draft,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _context.Payrolls.AddAsync(payroll);
                    await _context.SaveChangesAsync();

                    // Link each financial record to this payroll.
                    foreach (var session in overtimeSessions)
                        session.PayrollId = payroll.Id;

                    foreach (var reward in rewards)
                        reward.PayrollId = payroll.Id;

                    foreach (var fine in fines)
                        fine.PayrollId = payroll.Id;

                    generatedPayrolls.Add(
                        MapPayroll(payroll, employee.FullName,
                            rewards.Count, fines.Count,
                            overtimeSessions.Count));
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return generatedPayrolls;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // 2. Get All Payrolls
        // ==========================================

        public async Task<List<PayrollResponse>> GetAllPayrollsAsync(
            int? year = null,
            int? month = null)
        {
            var query = _context.Payrolls
                .Include(p => p.Applicationuser)
                .Include(p => p.Rewards)
                .Include(p => p.Fines)
                .Include(p => p.OvertimeSessions)
                .AsQueryable();

            if (year.HasValue)
                query = query.Where(p => p.Year == year.Value);

            if (month.HasValue)
            {
                if (month.Value < 1 || month.Value > 12)
                    throw new ArgumentException("Month must be between 1 and 12.");

                query = query.Where(p => p.Month == month.Value);
            }

            var payrolls = await query
                .OrderByDescending(p => p.Year)
                .ThenByDescending(p => p.Month)
                .ThenBy(p => p.Applicationuser.FullName)
                .ToListAsync();

            return payrolls.Select(p => MapPayroll(
                p,
                p.Applicationuser.FullName,
                p.Rewards.Count,
                p.Fines.Count,
                p.OvertimeSessions.Count)).ToList();
        }

        // ==========================================
        // 3. Get My Payrolls
        // ==========================================

        public async Task<List<PayrollResponse>> GetMyPayrollsAsync(
            string employeeId)
        {
            ValidateEmployeeId(employeeId);

            var payrolls = await _context.Payrolls
                .Include(p => p.Applicationuser)
                .Include(p => p.Rewards)
                .Include(p => p.Fines)
                .Include(p => p.OvertimeSessions)
                .Where(p => p.ApplicationuserId == employeeId)
                .OrderByDescending(p => p.Year)
                .ThenByDescending(p => p.Month)
                .ToListAsync();

            return payrolls.Select(p => MapPayroll(
                p,
                p.Applicationuser.FullName,
                p.Rewards.Count,
                p.Fines.Count,
                p.OvertimeSessions.Count)).ToList();
        }

        // ==========================================
        // 4. Get Payroll By Id
        // ==========================================

        public async Task<PayrollResponse> GetPayrollByIdAsync(
            int id,
            string currentUserId,
            bool canViewAll)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid payroll ID.");

            ValidateEmployeeId(currentUserId);

            var payroll = await _context.Payrolls
                .Include(p => p.Applicationuser)
                .Include(p => p.Rewards)
                .Include(p => p.Fines)
                .Include(p => p.OvertimeSessions)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payroll == null)
                throw new KeyNotFoundException("Payroll not found.");

            if (!canViewAll &&
                payroll.ApplicationuserId != currentUserId)
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to view this payroll.");
            }

            return MapPayroll(
                payroll,
                payroll.Applicationuser.FullName,
                payroll.Rewards.Count,
                payroll.Fines.Count,
                payroll.OvertimeSessions.Count);
        }

        // ==========================================
        // 5. Submit Payroll For Approval
        // ==========================================

        public async Task<PayrollResponse> SubmitForApprovalAsync(int id)
        {
            var payroll = await GetPayrollEntityAsync(id);

            if (payroll.Status != PayrollStatus.Draft)
            {
                throw new InvalidOperationException(
                    "Only draft payrolls can be submitted for approval.");
            }

            payroll.Status = PayrollStatus.PendingApproval;

            await _context.SaveChangesAsync();

            return await GetPayrollByIdAsync(
                payroll.Id,
                payroll.ApplicationuserId,
                true);
        }

        // ==========================================
        // 6. Approve Payroll
        // ==========================================

        public async Task<PayrollResponse> ApprovePayrollAsync(
            int id,
            string approverId)
        {
            ValidateEmployeeId(approverId);

            var payroll = await GetPayrollEntityAsync(id);

            if (payroll.Status != PayrollStatus.PendingApproval)
            {
                throw new InvalidOperationException(
                    "Only payrolls pending approval can be approved.");
            }

            payroll.Status = PayrollStatus.Approved;
            payroll.ApprovedById = approverId;
            payroll.ApprovedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetPayrollByIdAsync(
                payroll.Id,
                payroll.ApplicationuserId,
                true);
        }

        // ==========================================
        // 7. Mark Payroll As Paid
        // ==========================================

        public async Task<PayrollResponse> MarkPayrollAsPaidAsync(int id)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var payroll = await _context.Payrolls
                    .Include(p => p.Applicationuser)
                    .Include(p => p.Rewards)
                    .Include(p => p.Fines)
                    .Include(p => p.OvertimeSessions)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (payroll == null)
                    throw new KeyNotFoundException("Payroll not found.");

                if (payroll.Status != PayrollStatus.Approved)
                {
                    throw new InvalidOperationException(
                        "Only approved payrolls can be marked as paid.");
                }

                payroll.Status = PayrollStatus.Paid;
                payroll.PaidAt = DateTime.UtcNow;

                // Settle fines only after actual payroll payment.
                foreach (var fine in payroll.Fines)
                {
                    if (fine.Status != FineStatus.Unpaid)
                        continue;

                    fine.Status = FineStatus.Paid;
                    fine.PaidAt = true;
                    fine.BlocksCheckIn = false;
                    fine.Method = "Payroll";
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return MapPayroll(
                    payroll,
                    payroll.Applicationuser.FullName,
                    payroll.Rewards.Count,
                    payroll.Fines.Count,
                    payroll.OvertimeSessions.Count);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // 8. Payroll Summary
        // ==========================================

        public async Task<PayrollSummaryResponse> GetPayrollSummaryAsync(
            int year,
            int month)
        {
            ValidatePeriod(year, month);

            var payrolls = await _context.Payrolls
                .Where(p => p.Year == year && p.Month == month)
                .ToListAsync();

            return new PayrollSummaryResponse
            {
                Year = year,
                Month = month,

                TotalEmployees = payrolls.Count,

                TotalBaseSalary = payrolls.Sum(p => p.BaseSalary),
                TotalOvertime = payrolls.Sum(p => p.OvertimeTotal),
                TotalRewards = payrolls.Sum(p => p.RewardsTotal),
                TotalGrossSalary = payrolls.Sum(p => p.GrossSalary),

                TotalFines = payrolls.Sum(p => p.FinesTotal),
                TotalAttendanceDeductions =
                    payrolls.Sum(p => p.AttendanceDeductions),

                TotalDeductions = payrolls.Sum(p => p.TotalDeductions),
                TotalNetSalary = payrolls.Sum(p => p.NetSalary),

                DraftCount = payrolls.Count(
                    p => p.Status == PayrollStatus.Draft),

                PendingApprovalCount = payrolls.Count(
                    p => p.Status == PayrollStatus.PendingApproval),

                ApprovedCount = payrolls.Count(
                    p => p.Status == PayrollStatus.Approved),

                PaidCount = payrolls.Count(
                    p => p.Status == PayrollStatus.Paid)
            };
        }

        // ==========================================
        // Helper Methods
        // ==========================================

        private async Task<Payroll> GetPayrollEntityAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid payroll ID.");

            var payroll = await _context.Payrolls
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payroll == null)
                throw new KeyNotFoundException("Payroll not found.");

            return payroll;
        }

        private static void ValidatePeriod(int year, int month)
        {
            if (year < 2000 || year > 2100)
                throw new ArgumentException("Invalid payroll year.");

            if (month < 1 || month > 12)
                throw new ArgumentException(
                    "Month must be between 1 and 12.");
        }

        private static void ValidateEmployeeId(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new ArgumentException("Employee ID is required.");
        }

        private static PayrollResponse MapPayroll(
            Payroll payroll,
            string employeeName,
            int rewardsCount,
            int finesCount,
            int overtimeSessionsCount)
        {
            return new PayrollResponse
            {
                Id = payroll.Id,

                EmployeeId = payroll.ApplicationuserId,
                EmployeeName = employeeName,

                Year = payroll.Year,
                Month = payroll.Month,

                BaseSalary = payroll.BaseSalary,
                OvertimeTotal = payroll.OvertimeTotal,
                RewardsTotal = payroll.RewardsTotal,
                GrossSalary = payroll.GrossSalary,

                FinesTotal = payroll.FinesTotal,
                AttendanceDeductions = payroll.AttendanceDeductions,
                TotalDeductions = payroll.TotalDeductions,

                NetSalary = payroll.NetSalary,

                Status = payroll.Status,

                CreatedAt = payroll.CreatedAt,

                ApprovedById = payroll.ApprovedById,
                ApprovedAt = payroll.ApprovedAt,
                PaidAt = payroll.PaidAt,

                RewardsCount = rewardsCount,
                FinesCount = finesCount,
                OvertimeSessionsCount = overtimeSessionsCount
            };
        }
    }
}
