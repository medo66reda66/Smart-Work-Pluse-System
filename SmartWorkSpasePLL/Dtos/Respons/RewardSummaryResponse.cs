
namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class RewardSummaryResponse
    {
        public decimal TotalEarned { get; set; }

        public decimal PendingPayrollAmount { get; set; }

        public decimal IncludedInPayrollAmount { get; set; }

        public int NetActiveGreenCards { get; set; }

        public int GreenCardsRequiredForReward { get; set; }

        public int CardsRemainingForNextReward { get; set; }

        public double ProgressPercentage { get; set; }
    }
}
