using SmartWorkSpaseADL.Entities;
using SmartWorkSpasePLL.Dtos.Respons;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IAdminService
    {
        Task<List<Notification>> GetAllNotification(string userId);
        Task<Notification?> GetNotificationById(int id, string userId);
        Task<bool> AddBasicSalaryToHRANDFinance(string userId, decimal basicSalary);
        Task<List<UserResponse>> ShowAllMembers(string? FullName, string? Role, bool? isActive);
        Task<bool> LockUnlock(string userId);
        Task<List<ShowAllProject>> ShowAllProject(string? ProjectName, string? ProjectManagerName, string? Status);
        Task<ShowAllProject?> ShowProjectWithDetails(int projectId);
        Task<List<ShowAttendanceRecordResponse>> ShowAllAttendanceRecord(string? username, DateTime? date, bool? isLeaveDay);
        Task<ShowAttendanceRecordResponse?> ShowAttendanceRecordById(int id);
        Task<bool> DeleteAttendanceRecord(int id);
        Task<List<ShowCardResponse>> ShowAllCard(string? username, string? color, string? status, DateTime? date);
        Task<ShowCardResponse?> ShowCardById(int id);
        Task<List<FineAllResponse>> ShowAllFines(string? username, string? type, string? status, DateTime? date);
        Task<FineAllResponse?> ShowFineById(int id);
    }
}
