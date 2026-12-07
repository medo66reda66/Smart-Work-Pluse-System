
using System.ComponentModel.DataAnnotations;

namespace SmartWorkSpaseADL.Entities
{
    public enum OvertimeStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class OvertimeSession
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;
        public Applicationuser Employee { get; set; } = null!;

        [Required]
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public string? ApprovedById { get; set; }
        public Applicationuser? ApprovedBy { get; set; }

        public DateTime? StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }

        public decimal RatePerMinute { get; set; }

        public decimal Amount { get; set; }

        public bool IsHoliday { get; set; }

        public OvertimeStatus Status { get; set; } = OvertimeStatus.Pending;

        // Null means this session has not been included in a payroll.
        public int? PayrollId { get; set; }
        public Payroll? Payroll { get; set; }
    }
}
