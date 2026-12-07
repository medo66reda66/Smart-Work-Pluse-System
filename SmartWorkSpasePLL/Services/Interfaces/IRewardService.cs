
using SmartWorkSpasePLL.Dtos.Respons;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IRewardService
    {
        // Automatic reward evaluation
        Task<RewardEvaluationResultResponse> EvaluateRewardsFromCardsAsync(
            string employeeId);

        Task<BulkRewardEvaluationResponse> EvaluateAllEmployeesRewardsAsync();

        // Queries
        Task<List<RewardResponse>> GetMyRewardsAsync(
            string currentUserId,
            bool? isIncludedInPayroll = null);

        Task<RewardResponse> GetRewardByIdAsync(
            int rewardId,
            string currentUserId,
            bool canViewAll);

        Task<List<RewardResponse>> GetAllRewardsAsync(
            string? employeeId = null,
            bool? isIncludedInPayroll = null);

        Task<RewardSummaryResponse> GetRewardSummaryAsync(
            string currentUserId);

        Task<List<RewardLeaderboardResponse>> GetLeaderboardAsync(
            int top = 10);
    }
}
