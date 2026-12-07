
using SmartWorkSpasePLL.Dtos.Request;
using SmartWorkSpasePLL.Dtos.Respons;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IProjectService
    {
        Task<ProjectResponse> CreateProjectAsync(
            CreateProjectRequest request);

        Task<List<ProjectResponse>> GetProjectsAsync(
            string? status = null);

        Task<ProjectDetailsResponse> GetProjectByIdAsync(
            int id);

        Task<List<ProjectMemberResponse>> GetProjectMembersAsync(
            int projectId);

        Task<ProjectResponse> UpdateProjectStatusAsync(
            int id,
            UpdateProjectStatusRequest request);

        Task DeleteProjectAsync(int id);
    }
}
