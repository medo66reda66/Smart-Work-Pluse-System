
using SmartWorkSpasePLL.Dtos.Request;
using SmartWorkSpasePLL.Dtos.Respons;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IProjectTaskService
    {
        Task<ProjectTaskResponse> CreateProjectTaskAsync(
            CreateProjectTaskRequest request,
            string currentUserId);

        Task<ProjectTaskResponse> UpdateTaskProgressAsync(
            int id,
            UpdateTaskProgressRequest request,
            string currentUserId);

        Task<List<ProjectTaskResponse>> GetMyTasksAsync(
            string currentUserId);

        Task<List<ProjectTaskResponse>> GetProjectTasksAsync(
            int projectId);

        Task<bool> DeleteProjectTaskAsync(int id, string currentUserId);

    }
}
