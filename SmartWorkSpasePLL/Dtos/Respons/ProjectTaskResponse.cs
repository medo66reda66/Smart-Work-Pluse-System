
using System;

namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class ProjectTaskResponse
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }

        public string ProjectName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? AssignedToId { get; set; }

        public string AssignedToName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public int PercentComplete { get; set; }

        public string? Notes { get; set; }

        public DateTime? DueDate { get; set; }
    }
}
