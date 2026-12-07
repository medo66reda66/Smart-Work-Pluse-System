
using SmartWorkSpaseADL.Entities;

namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class PayrollResponse
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        public int Year { get; set; }
        public int Month { get; set; }

        public decimal BaseSalary { get; set; }
        public decimal OvertimeTotal { get; set; }
        public decimal RewardsTotal { get; set; }
        public decimal GrossSalary { get; set; }

        public decimal FinesTotal { get; set; }
        public decimal AttendanceDeductions { get; set; }
        public decimal TotalDeductions { get; set; }

        public decimal NetSalary { get; set; }

        public PayrollStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? ApprovedById { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? PaidAt { get; set; }

        public int RewardsCount { get; set; }
        public int FinesCount { get; set; }
        public int OvertimeSessionsCount { get; set; }
    }
}
