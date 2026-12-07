
namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class ProjectMemberResponse
    {
        public string EmployeeId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public int AssignedTasksCount { get; set; }
    }
}
