
using System;
using System.Collections.Generic;

namespace SmartWorkSpaseADL.Entities
{
    public enum PayrollStatus
    {
        Draft = 1,
        PendingApproval = 2,
        Approved = 3,
        Paid = 4
    }

    public class Payroll
    {
        public int Id { get; set; }

        public string ApplicationuserId { get; set; } = string.Empty;
        public Applicationuser Applicationuser { get; set; } = null!;

        public int Year { get; set; }
        public int Month { get; set; }

        // Salary snapshot at payroll generation time.
        public decimal BaseSalary { get; set; }

        public decimal OvertimeTotal { get; set; }
        public decimal RewardsTotal { get; set; }

        public decimal GrossSalary { get; set; }

        public decimal FinesTotal { get; set; }
        public decimal AttendanceDeductions { get; set; }
        public decimal TotalDeductions { get; set; }

        public decimal NetSalary { get; set; }

        public PayrollStatus Status { get; set; } = PayrollStatus.Draft;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? ApprovedById { get; set; }
        public Applicationuser? ApprovedBy { get; set; }

        public DateTime? ApprovedAt { get; set; }
        public DateTime? PaidAt { get; set; }

        // Financial records included in this payroll.
        public ICollection<Reward> Rewards { get; set; } = new List<Reward>();
        public ICollection<Fine> Fines { get; set; } = new List<Fine>();
        public ICollection<OvertimeSession> OvertimeSessions { get; set; }
            = new List<OvertimeSession>();
    }
}
