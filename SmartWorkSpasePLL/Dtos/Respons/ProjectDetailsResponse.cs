
using System;

namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class ProjectDetailsResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string LeaderId { get; set; } = string.Empty;

        public string LeaderName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime ExpectedEndDate { get; set; }

        public int TotalTasks { get; set; }

        public int CompletedTasks { get; set; }
    }
}
