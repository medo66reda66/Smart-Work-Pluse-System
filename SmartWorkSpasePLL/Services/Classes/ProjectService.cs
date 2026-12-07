
using Microsoft.AspNetCore.Identity;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Repositories.Interfaces;
using SmartWorkSpasePLL.Dtos.Request;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class ProjectService : IProjectService
    {
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<ProjectTask> _projectTaskRepository;
        private readonly IRepository<OvertimeSession> _overtimeRepository;
        private readonly UserManager<Applicationuser> _userManager;

        public ProjectService(
            IRepository<Project> projectRepository,
            IRepository<ProjectTask> projectTaskRepository,
            IRepository<OvertimeSession> overtimeRepository,
            UserManager<Applicationuser> userManager)
        {
            _projectRepository = projectRepository;
            _projectTaskRepository = projectTaskRepository;
            _overtimeRepository = overtimeRepository;
            _userManager = userManager;
        }

        // 1. Create Project
        public async Task<ProjectResponse> CreateProjectAsync(
            CreateProjectRequest request)
        {
            if (request == null)
                throw new ArgumentException("Project data is required.");

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Project name is required.");

            if (request.Name.Trim().Length < 3 ||
                request.Name.Trim().Length > 150)
                throw new ArgumentException(
                    "Project name must be between 3 and 150 characters.");

            if (string.IsNullOrWhiteSpace(request.LeaderId))
                throw new ArgumentException("Project manager is required.");

            if (request.StartDate == default ||
                request.ExpectedEndDate == default)
                throw new ArgumentException("Project dates are required.");

            if (request.ExpectedEndDate.Date < request.StartDate.Date)
                throw new ArgumentException(
                    "Expected end date cannot be before start date.");

            var leader = await _userManager.FindByIdAsync(request.LeaderId);

            if (leader == null || !leader.IsActive)
                throw new KeyNotFoundException(
                    "The selected project manager does not exist or is inactive.");

            // Project Leader must have the Manager role.
            bool isManager = await _userManager.IsInRoleAsync(
                leader, DS.MANAGER_ROLE);

            if (!isManager)
                throw new InvalidOperationException(
                    "The project leader must have the Manager role.");

            var project = new Project
            {
                Name = request.Name.Trim(),
                LeaderId = leader.Id,
                Status = ProjectStatus.NotStarted,
                StartDate = request.StartDate,
                ExpectedEndDate = request.ExpectedEndDate
            };

            _projectRepository.Add(project);
            await _projectRepository.SaveChangesAsync();

            return MapToResponse(project, leader.FullName);
        }

        // 2. Get Projects with optional status filter
        public async Task<List<ProjectResponse>> GetProjectsAsync(
            string? status = null)
        {
            List<Project> projects;

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<ProjectStatus>(
                    status, true, out var parsedStatus) ||
                    !Enum.IsDefined(typeof(ProjectStatus), parsedStatus))
                {
                    throw new ArgumentException("Invalid project status.");
                }

                projects = await _projectRepository.GetAllAsync(
                    p => p.Status == parsedStatus,
                    query => query.OrderByDescending(p => p.Id));
            }
            else
            {
                projects = await _projectRepository.GetAllAsync(
                    null,
                    query => query.OrderByDescending(p => p.Id));
            }

            var result = new List<ProjectResponse>();

            foreach (var project in projects)
            {
                var leader = await _userManager.FindByIdAsync(
                    project.LeaderId);

                result.Add(MapToResponse(
                    project,
                    leader?.FullName ?? "Unknown User"));
            }

            return result;
        }

        // 3. Get Project Details
        public async Task<ProjectDetailsResponse> GetProjectByIdAsync(
            int id)
        {
            ValidateProjectId(id);

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == id);

            if (project == null)
                throw new KeyNotFoundException("Project not found.");

            var leader = await _userManager.FindByIdAsync(
                project.LeaderId);

            var tasks = await _projectTaskRepository.GetAllAsync(
                t => t.ProjectId == id);

            return new ProjectDetailsResponse
            {
                Id = project.Id,
                Name = project.Name,
                LeaderId = project.LeaderId,
                LeaderName = leader?.FullName ?? "Unknown User",
                Status = project.Status.ToString(),
                StartDate = project.StartDate,
                ExpectedEndDate = project.ExpectedEndDate,
                TotalTasks = tasks.Count,
                CompletedTasks = tasks.Count(
                    t => t.PercentComplete == 100)
            };
        }

        // 4. Get Project Members
        public async Task<List<ProjectMemberResponse>> GetProjectMembersAsync(
            int projectId)
        {
            ValidateProjectId(projectId);

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == projectId);

            if (project == null)
                throw new KeyNotFoundException("Project not found.");

            var tasks = await _projectTaskRepository.GetAllAsync(
                t => t.ProjectId == projectId);

            // Group tasks by employee ID to avoid duplicate members.
            var membersGroups = tasks
                .Where(t => !string.IsNullOrWhiteSpace(t.AssignedToId))
                .GroupBy(t => t.AssignedToId!)
                .ToList();

            var members = new List<ProjectMemberResponse>();

            foreach (var group in membersGroups)
            {
                var employee = await _userManager.FindByIdAsync(group.Key);

                if (employee == null)
                    continue;

                members.Add(new ProjectMemberResponse
                {
                    EmployeeId = employee.Id,
                    FullName = employee.FullName,
                    Email = employee.Email,
                    AssignedTasksCount = group.Count()
                });
            }

            return members
                .OrderBy(m => m.FullName)
                .ToList();
        }

        // 5. Update Project Status
        public async Task<ProjectResponse> UpdateProjectStatusAsync(
            int id,
            UpdateProjectStatusRequest request)
        {
            ValidateProjectId(id);

            if (request == null ||
                string.IsNullOrWhiteSpace(request.Status))
                throw new ArgumentException("Project status is required.");

            if (!Enum.TryParse<ProjectStatus>(
                request.Status, true, out var newStatus) ||
                !Enum.IsDefined(typeof(ProjectStatus), newStatus))
            {
                throw new ArgumentException("Invalid project status.");
            }

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == id);

            if (project == null)
                throw new KeyNotFoundException("Project not found.");

            project.Status = newStatus;

            _projectRepository.Update(project);
            await _projectRepository.SaveChangesAsync();

            var leader = await _userManager.FindByIdAsync(
                project.LeaderId);

            return MapToResponse(
                project,
                leader?.FullName ?? "Unknown User");
        }

        // 6. Delete Project
        public async Task DeleteProjectAsync(int id)
        {
            ValidateProjectId(id);

            var project = await _projectRepository.GetByIdAsync(
                p => p.Id == id);

            if (project == null)
                throw new KeyNotFoundException("Project not found.");

            // OvertimeSession has Restrict delete behavior with Project.
            var overtimeSessions = await _overtimeRepository.GetAllAsync(
                s => s.ProjectId == id);

            if (overtimeSessions.Any())
            {
                throw new InvalidOperationException(
                    "This project cannot be deleted because it has overtime sessions.");
            }

            // ProjectTask has Cascade delete behavior with Project.
            _projectRepository.Delete(project);
            await _projectRepository.SaveChangesAsync();
        }

        private static void ValidateProjectId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid project ID.");
        }

        private static ProjectResponse MapToResponse(
            Project project,
            string leaderName)
        {
            return new ProjectResponse
            {
                Id = project.Id,
                Name = project.Name,
                LeaderId = project.LeaderId,
                LeaderName = leaderName,
                Status = project.Status.ToString(),
                StartDate = project.StartDate,
                ExpectedEndDate = project.ExpectedEndDate
            };
        }
    }
}
