
using Microsoft.AspNetCore.Identity;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Repositories.Interfaces;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Umbraco.Core.Models;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class FinanceService : IFinanceService
    {
        private readonly IRepository<SmartWorkSpaseADL.Entities.Notification> _notificationRepository;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IRepository<Fine> _repository;

        public FinanceService(
            IRepository<SmartWorkSpaseADL.Entities.Notification> notificationRepository,
            UserManager<Applicationuser> userManager,
            IRepository<Fine> repository)
        {
            _notificationRepository = notificationRepository;
            _userManager = userManager;
            _repository = repository;
        }

        public async Task<List<SmartWorkSpaseADL.Entities.Notification>> GetAllNotification(string userId)
        {
            var AllNotifications = await _notificationRepository.GetAllAsync(
                n => n.ApplicationUserId == userId);

            return AllNotifications.ToList();
        }

        public async Task<SmartWorkSpaseADL.Entities.Notification> GetNotificationById(int id, string userId)
        {
            var notification = await _notificationRepository.GetByIdAsync(
                n => n.Id == id && n.ApplicationUserId == userId);

            notification.IsRead = true;
            await _notificationRepository.SaveChangesAsync();

            return notification;
        }

        public async Task<bool> AddBasicSalaryToUser(string userId, string financeUserId, decimal basicSalary)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            user.BasicSalary = basicSalary;

            var result = await _userManager.UpdateAsync(user);

            var HRUser = await _userManager.GetUsersInRoleAsync(DS.HR_ROLE);

            if (HRUser == null)
            {
                return false;
            }

            foreach (var hruser in HRUser)
            {
                var notification = new SmartWorkSpaseADL.Entities.Notification
                {
                    ApplicationUserId = hruser.Id,
                    Type = "Finance",
                    Message = $"Your basic salary has been updated to {basicSalary:C}.",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow,
                    RelatedUserId = financeUserId
                };

                _notificationRepository.Add(notification);
            }

            await _notificationRepository.SaveChangesAsync();

            return result.Succeeded;
        }

        //public async Task<bool> Paid(List<Fine> fines)
        //{
        //    foreach (var fine in fines)
        //    {
        //        var unpaidfine = await _repository.GetByIdAsync(e =>
        //            e.ApplicationUserId == fine.ApplicationUserId &&
        //            e.Status == FineStatus.Unpaid);
        //    if (unpaidfine == null)
        //        return false;

        //    var user = await _userManager.FindByIdAsync(fine.ApplicationUserId);
        //    if (user == null)
        //        throw new ArgumentException("user is null");

        //    unpaidfine.Status = FineStatus.Paid;
        //    unpaidfine.PaidAt = true;
        //    unpaidfine.BlocksCheckIn = false;

        //        await _repository.SaveChangesAsync();

        //        var hrUsers = await _userManager.GetUsersInRoleAsync(DS.HR_ROLE);

        //        foreach (var item in hrUsers)
        //        {
        //            var notif = new SmartWorkSpaseADL.Entities.Notification
        //            {
        //                ApplicationUserId = item.Id,
        //                RelatedUserId = userid,
        //                Type = "FinePaid",

        //                Message = $"Fine Paid Successfully! " +
        //                          $"Employee: {user.FullName}. " +
        //                          $"Fine Type: {unpaidfine.Type}. " +
        //                          $"Fine Amount: {unpaidfine.Amount}. " +
        //                          $"Status: Paid.",

        //                IsRead = false,
        //                CreatedAt = DateTime.UtcNow
        //            };

        //            _notificationRepository.Add(notif);
        //        }
            
        //    await _notificationRepository.SaveChangesAsync();

        //    return true;
        //}

        public async Task<List<FineAllResponse>> ShowAllFines(
            string? username,
            string? type,
            string? status,
            DateTime? date)
        {
            var fines = await _repository.GetAllAsync(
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
                                f.ApplicationUser.FullName.Contains(
                                    username,
                                    StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                if (!Enum.TryParse<SmartWorkSpaseADL.Entities.Type>(
                        type, true, out var parsedType) ||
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
            var fine = await _repository.GetByIdAsync(
                f => f.Id == id,
                includes: [f => f.ApplicationUser]);

            if (fine == null)
            {
                return null;
            }

            return MapFineResponse(fine);
        }

        private static FineAllResponse MapFineResponse(Fine fine)
        {
            return new FineAllResponse
            {
                Id = fine.Id,
                UserId = fine.ApplicationUserId,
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
