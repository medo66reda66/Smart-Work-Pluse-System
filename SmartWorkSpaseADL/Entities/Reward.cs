
namespace SmartWorkSpaseADL.Entities
{
    public class Reward
    {
        public int Id { get; set; }

        public string ApplicationUserId { get; set; } = string.Empty;
        public Applicationuser ApplicationUser { get; set; } = null!;

        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }

        // Null means the reward has not been included in a payroll.
        public int? PayrollId { get; set; }
        public Payroll? Payroll { get; set; }
    }
}
