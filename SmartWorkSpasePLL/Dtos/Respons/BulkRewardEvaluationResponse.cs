
namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class BulkRewardEvaluationResponse
    {
        public int EmployeesEvaluated { get; set; }

        public int EmployeesRewarded { get; set; }

        public int TotalRewardsCreated { get; set; }

        public decimal TotalRewardAmount { get; set; }

        public List<RewardEvaluationResultResponse> Results { get; set; }
            = new List<RewardEvaluationResultResponse>();
    }
}
