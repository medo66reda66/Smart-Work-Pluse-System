
namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class RewardResponse
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsIncludedInPayroll { get; set; }

        public int? PayrollId { get; set; }
    }
}
