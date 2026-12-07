
namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class RewardLeaderboardResponse
    {
        public int Rank { get; set; }

        public string EmployeeId { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public int NetActiveGreenCards { get; set; }

        public decimal TotalRewardsEarned { get; set; }
    }
}
