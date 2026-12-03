using SmartWorkSpaseADL.Entities;
using SmartWorkSpasePLL.Dtos.Respons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IHrService
    {
        Task<List<Notification>> GetAllNotification(string userId);
        Task<Notification> GetNotificationById(int id, string userId);

        Task<List<ShowAttendanceRecordResponse>> ShowAllAttendanceRecord(string? username, DateTime? date, bool? isLeaveDay);
          Task<ShowAttendanceRecordResponse?> ShowAttendanceRecordById(int id);
          Task<List<ShowCardResponse>> ShowAllCard(string? username, string? color, string? status, DateTime? date);
          Task<ShowCardResponse?> ShowCardById(int id);
       
    }
}
