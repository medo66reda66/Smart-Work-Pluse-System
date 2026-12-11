using SmartWorkSpaseADL.Entities;
using SmartWorkSpasePLL.Dtos.Respons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IFinanceService
    {
        Task<List<Notification>> GetAllNotification(string userId);
        Task<Notification> GetNotificationById(int id, string userId);
        Task<bool> AddBasicSalaryToUser(string userId, string financeUserId, decimal basicSalary);

        //Task<bool> PaidFine(List<Fine> fines);
        Task<List<FineAllResponse>> ShowAllFines(string? username, string? type, string? status, DateTime? date);
        Task<FineAllResponse?> ShowFineById(int id);
    }
}
