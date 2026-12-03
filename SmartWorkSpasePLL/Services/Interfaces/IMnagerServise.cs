using SmartWorkSpaseADL.Entities;
using SmartWorkSpasePLL.Dtos.Respons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IMnagerServise
    {
        Task<List<Notification>> GetAllNotification(string userId);
        Task<Notification> GetNotificationById(int id, string userId);
        Task<List<ShowAllProject>> ShowMYAllProject(string userid , string? ProjectName, string? ProjectManagerName, string? Status);
        Task<ShowAllProject?> ShowMYProjectWithDetails(string userid, int projectId);
    }
}
