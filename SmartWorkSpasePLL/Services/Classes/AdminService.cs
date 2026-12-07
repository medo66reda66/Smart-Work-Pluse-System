using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Repositories.Interfaces;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FineType = SmartWorkSpaseADL.Entities.Type;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class AdminService : IAdminService
    {
        private readonly IRepository<Notification> _notificationRepository;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<AttendanceRecord> _attendanceRecordRepository;
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<Fine> _fineRepository;

        public AdminService(
            IRepository<Notification> notificationRepository,
            UserManager<Applicationuser> userManager,
            IRepository<Project> projectRepository,
            IRepository<AttendanceRecord> attendanceRecordRepository,
            IRepository<Card> cardRepository,
            IRepository<Fine> fineRepository)
        {
            _notificationRepository = notificationRepository;
            _userManager = userManager;
            _projectRepository = projectRepository;
            _attendanceRecordRepository = attendanceRecordRepository;
            _cardRepository = cardRepository;
            _fineRepository = fineRepository;
        }

        public async Task<List<Notification>> GetAllNotification(string userId)
        {
            var allNotifications = await _notificationRepository.GetAllAsync(
                n => n.ApplicationUserId == userId,
                orderBy: q => q.OrderByDescending(n => n.CreatedAt));

            return allNotifications.ToList();
        }

        public async Task<Notification?> GetNotificationById(int id, string userId)
        {
            var notification = await _notificationRepository.GetByIdAsync(
                n => n.Id == id && n.ApplicationUserId == userId);

            if (notification == null)
            {
                return null;
            }

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                _notificationRepository.Update(notification);
                await _notificationRepository.SaveChangesAsync();
            }

            return notification;
        }

        public async Task<bool> AddBasicSalaryToHRANDFinance(string userId, decimal basicSalary)
        {
            if (string.IsNullOrWhiteSpace(userId) || basicSalary <= 0)
            {
                return false;
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            var roles = await _userManager.GetRolesAsync(user);
            bool isHrOrFinance = roles.Any(r =>
                string.Equals(r, DS.HR_ROLE, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(r, DS.FINANCE_ROLE, StringComparison.OrdinalIgnoreCase));

            if (!isHrOrFinance)
            {
                return false;
            }

            user.BasicSalary = basicSalary;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return false;
            }

            _notificationRepository.Add(new Notification
            {
                ApplicationUserId = user.Id,
                Type = "Admin",
                Message = $"Your basic salary has been updated to {basicSalary}.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                RelatedUserId = null
            });
            await _notificationRepository.SaveChangesAsync();

            return true;
        }

        public async Task<List<UserResponse>> ShowAllMembers(string? FullName, string? Role, bool? isActive)
        {
            var users = await _userManager.Users
                .Include(u => u.Manager)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(FullName))
            {
                users = users
                    .Where(u => u.FullName.Contains(FullName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(Role))
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(Role);
                var roleUserIds = usersInRole.Select(r => r.Id).ToHashSet();
                users = users.Where(u => roleUserIds.Contains(u.Id)).ToList();
            }

            if (isActive.HasValue)
            {
                users = users.Where(u => u.IsActive == isActive.Value).ToList();
            }

            var userResponses = new List<UserResponse>(users.Count);
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userResponses.Add(new UserResponse
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email ?? string.Empty,
                    Phone = u.Phone,
                    Department = u.Department,
                    Gavernate = u.Gavernate,
                    City = u.City,
                    gender = u.gender.ToString(),
                    IsActive = u.IsActive,
                    BasicSalary = u.BasicSalary,
                    ImageUrl = u.ImageUrl,
                    managerName = u.Manager?.FullName ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? string.Empty
                });
            }

            return userResponses;
        }

        public async Task<bool> LockUnlock(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            if (await _userManager.IsInRoleAsync(user, DS.ADMIN_ROLE))
            {
                return false;
            }

            bool isLockedOrInactive = !user.IsActive ||
                (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow);

            if (isLockedOrInactive)
            {
                user.LockoutEnd = null;
                user.IsActive = true;
            }
            else
            {
                user.LockoutEnd = DateTimeOffset.UtcNow.AddDays(30);
                user.IsActive = false;
            }

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<List<ShowAllProject>> ShowAllProject(string? ProjectName, string? ProjectManagerName, string? Status)
        {
            var projects = await _projectRepository.GetAllAsync(
                orderBy: q => q.OrderByDescending(p => p.Id),
                includes: [p => p.Leader]);

            if (projects == null || !projects.Any())
            {
                return new List<ShowAllProject>();
            }

            if (!string.IsNullOrWhiteSpace(ProjectName))
            {
                projects = projects
                    .Where(p => p.Name.Contains(ProjectName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(ProjectManagerName))
            {
                projects = projects
                    .Where(p => p.Leader != null &&
                                p.Leader.FullName.Contains(ProjectManagerName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(Status))
            {
                if (!Enum.TryParse<ProjectStatus>(Status, true, out var parsedStatus) ||
                    !Enum.IsDefined(parsedStatus))
                {
                    return new List<ShowAllProject>();
                }

                projects = projects.Where(p => p.Status == parsedStatus).ToList();
            }

            return projects.Select(p => new ShowAllProject
            {
                Id = p.Id,
                Name = p.Name,
                LeaderName = p.Leader?.FullName ?? string.Empty,
                Status = p.Status.ToString(),
                StartDate = p.StartDate,
                ExpectedEndDate = p.ExpectedEndDate
            }).ToList();
        }

        public async Task<ShowAllProject?> ShowProjectWithDetails(int projectId)
        {
            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == projectId,
                includes: [p => p.ProjectTasks, p => p.Leader]);

            if (project == null)
            {
                return null;
            }

            var assigneeNames = new Dictionary<string, string>();
            var taskResponses = new List<ShowAllProjectTask>(project.ProjectTasks.Count);

            foreach (var task in project.ProjectTasks)
            {
                string? assignedName = task.AssignedTo?.FullName;

                if (assignedName == null && !string.IsNullOrWhiteSpace(task.AssignedToId))
                {
                    if (!assigneeNames.TryGetValue(task.AssignedToId, out assignedName))
                    {
                        var assignee = await _userManager.FindByIdAsync(task.AssignedToId);
                        assignedName = assignee?.FullName ?? string.Empty;
                        assigneeNames[task.AssignedToId] = assignedName;
                    }
                }

                taskResponses.Add(new ShowAllProjectTask
                {
                    Id = task.Id,
                    AssignedName = assignedName ?? string.Empty,
                    Title = task.Title,
                    Status = task.Status.ToString(),
                    PercentComplete = task.PercentComplete,
                    DueDate = task.DueDate,
                    Notes = task.Notes
                });
            }

            return new ShowAllProject
            {
                Id = project.Id,
                Name = project.Name,
                LeaderName = project.Leader?.FullName ?? string.Empty,
                Status = project.Status.ToString(),
                StartDate = project.StartDate,
                ExpectedEndDate = project.ExpectedEndDate,
                ProjectTasks = taskResponses
            };
        }

        public async Task<List<ShowAttendanceRecordResponse>> ShowAllAttendanceRecord(string? username, DateTime? date, bool? isLeaveDay)
        {
            var attendanceRecords = await _attendanceRecordRepository.GetAllAsync(
                filter: a => a.IsDeleted != true,
                orderBy: q => q.OrderByDescending(a => a.Date),
                includes: [a => a.Applicationuser]);

            if (attendanceRecords == null || !attendanceRecords.Any())
            {
                return new List<ShowAttendanceRecordResponse>();
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                attendanceRecords = attendanceRecords
                    .Where(a => a.Applicationuser != null &&
                                a.Applicationuser.FullName.Contains(username, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (date.HasValue)
            {
                attendanceRecords = attendanceRecords
                    .Where(a => a.Date.Date == date.Value.Date)
                    .ToList();
            }

            if (isLeaveDay.HasValue)
            {
                attendanceRecords = attendanceRecords
                    .Where(a => a.IsLeaveDay == isLeaveDay.Value)
                    .ToList();
            }

            return attendanceRecords.Select(a => new ShowAttendanceRecordResponse
            {
                Id = a.Id,
                Username = a.Applicationuser?.FullName ?? string.Empty,
                Date = a.Date,
                CheckInTime = a.CheckInTime,
                CheckOutTime = a.CheckOutTime,
                Status = a.Status.ToString(),
                IsLeaveDay = a.IsLeaveDay,
                IsDeleted = a.IsDeleted
            }).ToList();
        }

        public async Task<ShowAttendanceRecordResponse?> ShowAttendanceRecordById(int id)
        {
            var attendanceRecord = await _attendanceRecordRepository.GetByIdAsync(
                a => a.Id == id && a.IsDeleted != true,
                includes: [a => a.Applicationuser, a => a.Cards]);

            if (attendanceRecord == null)
            {
                return null;
            }

            var ownerName = attendanceRecord.Applicationuser?.FullName ?? string.Empty;

            return new ShowAttendanceRecordResponse
            {
                Id = attendanceRecord.Id,
                Username = ownerName,
                Date = attendanceRecord.Date,
                CheckInTime = attendanceRecord.CheckInTime,
                CheckOutTime = attendanceRecord.CheckOutTime,
                Status = attendanceRecord.Status.ToString(),
                IsLeaveDay = attendanceRecord.IsLeaveDay,
                IsDeleted = attendanceRecord.IsDeleted,
                Cards = attendanceRecord.Cards
                    .Select(c => MapCardResponse(c, c.ApplicationUser?.FullName ?? ownerName))
                    .ToList()
            };
        }

        public async Task<bool> DeleteAttendanceRecord(int id)
        {
            var attendanceRecord = await _attendanceRecordRepository.GetByIdAsync(
                a => a.Id == id && a.IsDeleted != true);

            if (attendanceRecord == null)
            {
                return false;
            }

            attendanceRecord.IsDeleted = true;
            _attendanceRecordRepository.Update(attendanceRecord);
            await _attendanceRecordRepository.SaveChangesAsync();
            return true;
        }

        public async Task<List<ShowCardResponse>> ShowAllCard(string? username, string? color, string? status, DateTime? date)
        {
            var cards = await _cardRepository.GetAllAsync(
                orderBy: q => q.OrderByDescending(c => c.IssuedAt),
                includes: [c => c.ApplicationUser]);

            if (cards == null || !cards.Any())
            {
                return new List<ShowCardResponse>();
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                cards = cards
                    .Where(c => c.ApplicationUser != null &&
                                c.ApplicationUser.FullName.Contains(username, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(color))
            {
                if (!Enum.TryParse<CardColor>(color, true, out var parsedColor) ||
                    !Enum.IsDefined(parsedColor))
                {
                    return new List<ShowCardResponse>();
                }

                cards = cards.Where(c => c.Color == parsedColor).ToList();
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<CardStatus>(status, true, out var parsedStatus) ||
                    !Enum.IsDefined(parsedStatus))
                {
                    return new List<ShowCardResponse>();
                }

                cards = cards.Where(c => c.Status == parsedStatus).ToList();
            }

            if (date.HasValue)
            {
                cards = cards
                    .Where(c => c.IssuedAt.Date == date.Value.Date)
                    .ToList();
            }

            return cards
                .Select(c => MapCardResponse(c, c.ApplicationUser?.FullName ?? string.Empty))
                .ToList();
        }

        public async Task<ShowCardResponse?> ShowCardById(int id)
        {
            var card = await _cardRepository.GetByIdAsync(
                c => c.Id == id,
                includes: [c => c.ApplicationUser]);

            if (card == null)
            {
                return null;
            }

            return MapCardResponse(card, card.ApplicationUser?.FullName ?? string.Empty);
        }

        public async Task<List<FineAllResponse>> ShowAllFines(string? username, string? type, string? status, DateTime? date)
        {
            var fines = await _fineRepository.GetAllAsync(
                orderBy: q => q.OrderByDescending(f => f.IssuedAt),
                includes: [f => f.ApplicationUser]);

            if (fines == null || !fines.Any())
            {
                return new List<FineAllResponse>();
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                fines = fines
                    .Where(f => f.ApplicationUser != null &&
                                f.ApplicationUser.FullName.Contains(username, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                if (!Enum.TryParse<FineType>(type, true, out var parsedType) ||
                    !Enum.IsDefined(parsedType))
                {
                    return new List<FineAllResponse>();
                }

                fines = fines.Where(f => f.Type == parsedType).ToList();
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<FineStatus>(status, true, out var parsedStatus) ||
                    !Enum.IsDefined(parsedStatus))
                {
                    return new List<FineAllResponse>();
                }

                fines = fines.Where(f => f.Status == parsedStatus).ToList();
            }

            if (date.HasValue)
            {
                fines = fines
                    .Where(f => f.IssuedAt.Date == date.Value.Date)
                    .ToList();
            }

            return fines.Select(MapFineResponse).ToList();
        }

        public async Task<FineAllResponse?> ShowFineById(int id)
        {
            var fine = await _fineRepository.GetByIdAsync(
                f => f.Id == id,
                includes: [f => f.ApplicationUser]);

            if (fine == null)
            {
                return null;
            }

            return MapFineResponse(fine);
        }

        private static ShowCardResponse MapCardResponse(Card card, string userName)
        {
            return new ShowCardResponse
            {
                Id = card.Id,
                UserId = card.ApplicationUserId,
                userName = userName,
                Color = card.Color.ToString(),
                Source = card.Source,
                Status = card.Status.ToString(),
                IssuedAt = card.IssuedAt
            };
        }

        private static FineAllResponse MapFineResponse(Fine fine)
        {
            return new FineAllResponse
            {
                Id = fine.Id,
                userFullName = fine.ApplicationUser?.FullName ?? string.Empty,
                Type = fine.Type.ToString(),
                Amount = fine.Amount,
                BlocksCheckIn = fine.BlocksCheckIn,
                Status = fine.Status.ToString(),
                Method = fine.Method,
                IssuedAt = fine.IssuedAt,
                DueDate = fine.DueDate,
                PaidAt = fine.PaidAt
            };
        }
    }
}
