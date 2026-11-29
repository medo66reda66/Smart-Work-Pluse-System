
using System.ComponentModel.DataAnnotations;

namespace SmartWorkSpasePLL.Dtos.Request
{
    public class UpdateProjectStatusRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
