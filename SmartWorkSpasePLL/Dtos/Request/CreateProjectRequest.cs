
using System;
using System.ComponentModel.DataAnnotations;

namespace SmartWorkSpasePLL.Dtos.Request
{
    public class CreateProjectRequest
    {
        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string LeaderId { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime ExpectedEndDate { get; set; }
    }
}
