
using System.ComponentModel.DataAnnotations;

namespace SmartWorkSpasePLL.Dtos.Request
{
    public class UpdateTaskProgressRequest
    {
        [Range(0, 100)]
        public int PercentComplete { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
