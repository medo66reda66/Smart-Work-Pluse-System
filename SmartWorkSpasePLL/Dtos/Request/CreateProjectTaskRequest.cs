
using System;
using System.ComponentModel.DataAnnotations;

namespace SmartWorkSpasePLL.Dtos.Request
{
    public class CreateProjectTaskRequest
    {
        [Required]
        public int ProjectId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string AssignedToId { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }
    }
}
