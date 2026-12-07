
namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class RewardEvaluationResultResponse
    {
        public string EmployeeId { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public int GreenCardsBeforeSettlement { get; set; }

        public int BlueCardsBeforeSettlement { get; set; }

        public int SettledCardsCount { get; set; }

        public int NetActiveGreenCards { get; set; }

        public int GreenCardsRequiredForReward { get; set; }

        public int RewardsCreated { get; set; }

        public decimal TotalRewardAmount { get; set; }

        public int RemainingGreenCards { get; set; }
    }
}
