
using Microsoft.AspNetCore.Identity;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Repositories.Interfaces;
using SmartWorkSpasePLL.Dtos.Request;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class ProjectTaskService : IProjectTaskService
    {
        private readonly IRepository<ProjectTask> _taskRepository;
        private readonly IRepository<Project> _projectRepository;
        private readonly UserManager<Applicationuser> _userManager;

        public ProjectTaskService(
            IRepository<ProjectTask> taskRepository,
            IRepository<Project> projectRepository,
            UserManager<Applicationuser> userManager)
        {
            _taskRepository = taskRepository;
            _projectRepository = projectRepository;
            _userManager = userManager;
        }

        // 1. Create a new task
        public async Task<ProjectTaskResponse> CreateProjectTaskAsync(
            CreateProjectTaskRequest request,
            string currentUserId)
        {
            if (request == null)
                throw new ArgumentException("Invalid request.");

            if (string.IsNullOrWhiteSpace(currentUserId))
                throw new UnauthorizedAccessException("User is not authenticated.");

            if (request.ProjectId <= 0)
                throw new ArgumentException("Invalid project ID.");

            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ArgumentException("Task title is required.");

            if (string.IsNullOrWhiteSpace(request.AssignedToId))
                throw new ArgumentException("Assigned employee is required.");

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == request.ProjectId);

            if (project == null)
                throw new KeyNotFoundException("Project not found.");

            // A cancelled project must be reopened manually first.
            if (project.Status == ProjectStatus.Cancelled)
                throw new InvalidOperationException(
                    "Cannot add tasks to a cancelled project. The project manager must change its status first.");

            // Only the project leader or a manager can create tasks.
            var currentUser = await _userManager.FindByIdAsync(currentUserId);

            if (currentUser == null)
                throw new UnauthorizedAccessException("User not found.");

            var currentUserRoles = await _userManager.GetRolesAsync(currentUser);

            bool isManager = currentUserRoles.Any(role =>
                string.Equals(
                    role,
                    DS.MANAGER_ROLE,
                    StringComparison.OrdinalIgnoreCase));

            bool isProjectLeader = project.LeaderId == currentUserId;

            if (!isManager && !isProjectLeader)
                throw new UnauthorizedAccessException(
                    "Only the project manager or project leader can create tasks.");

            // Validate assigned employee.
            var assignedEmployee = await _userManager.FindByIdAsync(
                request.AssignedToId);

            if (assignedEmployee == null)
                throw new KeyNotFoundException("Assigned employee not found.");

            if (!assignedEmployee.IsActive)
                throw new InvalidOperationException(
                    "Cannot assign a task to an inactive employee.");

            var assignedEmployeeRoles =
                await _userManager.GetRolesAsync(assignedEmployee);

            bool isEmployee = assignedEmployeeRoles.Any(role =>
                string.Equals(
                    role,
                    DS.EMPLOYEE_ROLE,
                    StringComparison.OrdinalIgnoreCase));

            if (!isEmployee)
                throw new InvalidOperationException(
                    "The assigned user must have the Employee role.");

            var task = new ProjectTask
            {
                ProjectId = project.Id,
                Title = request.Title.Trim(),
                AssignedToId = assignedEmployee.Id,
                Status = SmartWorkSpaseADL.Entities.TaskStatus.ToDo.ToString(),
                PercentComplete = 0,
                DueDate = request.DueDate
            };

            // Adding a new task makes the project InProgress.
            project.Status = ProjectStatus.InProgress;

            _projectRepository.Update(project);
            _taskRepository.Add(task);

            await _taskRepository.SaveChangesAsync();

            return await MapToResponseAsync(task);
        }

        // 2. Update task progress
        public async Task<ProjectTaskResponse> UpdateTaskProgressAsync(
            int id,
            UpdateTaskProgressRequest request,
            string currentUserId)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid task ID.");

            if (request == null)
                throw new ArgumentException("Invalid request.");

            if (string.IsNullOrWhiteSpace(currentUserId))
                throw new UnauthorizedAccessException("User is not authenticated.");

            if (request.PercentComplete < 0 ||
                request.PercentComplete > 100)
                throw new ArgumentException(
                    "Progress must be between 0 and 100.");

            var task = await _taskRepository.GetByIdAsync(
                t => t.Id == id);

            if (task == null)
                throw new KeyNotFoundException("Task not found.");

            // Only the assigned employee can update progress.
            if (task.AssignedToId != currentUserId)
                throw new UnauthorizedAccessException(
                    "You can only update tasks assigned to you.");

            task.PercentComplete = request.PercentComplete;
            task.Notes = request.Notes;

            // Update task status automatically.
            if (task.PercentComplete == 0)
                task.Status = SmartWorkSpaseADL.Entities.TaskStatus.ToDo.ToString();
            else if (task.PercentComplete < 100)
                task.Status = SmartWorkSpaseADL.Entities.TaskStatus.InProgress.ToString();
            else
                task.Status = SmartWorkSpaseADL.Entities.TaskStatus.Done.ToString();

            _taskRepository.Update(task);
            await _taskRepository.SaveChangesAsync();

            // Check whether all project tasks are completed.
            var projectTasks = await _taskRepository.GetAllAsync(
                t => t.ProjectId == task.ProjectId);

            if (projectTasks.Any() &&
                projectTasks.All(t => t.PercentComplete == 100))
            {
                var project = await _projectRepository.GetByIdAsync(
                    p => p.Id == task.ProjectId);

                // Never automatically change a Cancelled project.
                if (project != null &&
                    project.Status != ProjectStatus.Cancelled &&
                    project.Status != ProjectStatus.Completed)
                {
                    project.Status = ProjectStatus.Completed;

                    _projectRepository.Update(project);
                    await _projectRepository.SaveChangesAsync();
                }
            }

            return await MapToResponseAsync(task);
        }

        // 3. Get tasks assigned to the current employee
        public async Task<List<ProjectTaskResponse>> GetMyTasksAsync(
            string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
                throw new UnauthorizedAccessException("User is not authenticated.");

            var tasks = await _taskRepository.GetAllAsync(
                t => t.AssignedToId == currentUserId);

            var result = new List<ProjectTaskResponse>();

            foreach (var task in tasks)
            {
                result.Add(await MapToResponseAsync(task));
            }

            return result;
        }

        // 4. Get all tasks belonging to a project
        public async Task<List<ProjectTaskResponse>> GetProjectTasksAsync(
            int projectId)
        {
            if (projectId <= 0)
                throw new ArgumentException("Invalid project ID.");

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == projectId);

            if (project == null)
                throw new KeyNotFoundException("Project not found.");

            var tasks = await _taskRepository.GetAllAsync(
                t => t.ProjectId == projectId);

            var result = new List<ProjectTaskResponse>();

            foreach (var task in tasks)
            {
                result.Add(await MapToResponseAsync(task));
            }

            return result;
        }

        // 5. Map entity to response DTO
        private async Task<ProjectTaskResponse> MapToResponseAsync(
            ProjectTask task)
        {
            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == task.ProjectId);

            var assignedEmployee = !string.IsNullOrWhiteSpace(task.AssignedToId)
                ? await _userManager.FindByIdAsync(task.AssignedToId)
                : null;

            return new ProjectTaskResponse
            {
                Id = task.Id,
                ProjectId = task.ProjectId,
                ProjectName = project?.Name ?? string.Empty,
                Title = task.Title,
                AssignedToId = task.AssignedToId,
                AssignedToName = assignedEmployee?.FullName ?? string.Empty,
                Status = task.Status,
                PercentComplete = task.PercentComplete,
                Notes = task.Notes,
                DueDate = task.DueDate
            };
        }
        public async Task<bool> DeleteProjectTaskAsync(int id, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
                throw new UnauthorizedAccessException("User is not authenticated.");

            var task = await _taskRepository.GetByIdAsync(t => t.Id == id);

            if (task == null)
                throw new KeyNotFoundException("Task not found.");

            if (task.AssignedToId != currentUserId)
                throw new UnauthorizedAccessException("User is not authorized to delete this task.");

            _taskRepository.Delete(task);
            await _taskRepository.SaveChangesAsync();

            return true;
        }
    }
}