
namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class PayrollSummaryResponse
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public int TotalEmployees { get; set; }

        public decimal TotalBaseSalary { get; set; }
        public decimal TotalOvertime { get; set; }
        public decimal TotalRewards { get; set; }
        public decimal TotalGrossSalary { get; set; }

        public decimal TotalFines { get; set; }
        public decimal TotalAttendanceDeductions { get; set; }
        public decimal TotalDeductions { get; set; }

        public decimal TotalNetSalary { get; set; }

        public int DraftCount { get; set; }
        public int PendingApprovalCount { get; set; }
        public int ApprovedCount { get; set; }
        public int PaidCount { get; set; }
    }
}
