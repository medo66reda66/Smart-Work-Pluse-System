using Microsoft.AspNetCore.Identity;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Repositories.Interfaces;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class MnagerServise : IMnagerServise
    {
        private readonly IRepository<Notification> _notificationRepository;
        private readonly IRepository<Project> _projectRepository;
        private readonly UserManager<Applicationuser> _userManager;

        public MnagerServise(IRepository<Notification> notificationRepository, IRepository<Project> projectRepository, UserManager<Applicationuser> userManager)
        {
            _notificationRepository = notificationRepository;
            _projectRepository = projectRepository;
            _userManager = userManager;
        }

        public async Task<List<Notification>> GetAllNotification(string userId)
        {
            var AllNotifications = await _notificationRepository.GetAllAsync(n => n.ApplicationUserId == userId);
            return AllNotifications.ToList();
        }
        public async Task<Notification> GetNotificationById(int id, string userId)
        {
            var notification = await _notificationRepository.GetByIdAsync(n => n.Id == id && n.ApplicationUserId == userId);
            notification.IsRead = true;
            await _notificationRepository.SaveChangesAsync();
            return notification;
        }

        public async Task<List<ShowAllProject>> ShowMYAllProject(string userid , string? ProjectName, string? ProjectManagerName, string? Status)
        {
            var projects = await _projectRepository.GetAllAsync(
                e=> e.LeaderId == userid,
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

        public async Task<ShowAllProject?> ShowMYProjectWithDetails(string userid, int projectId)
        {
            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == projectId && p.LeaderId == userid,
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

    }
}
