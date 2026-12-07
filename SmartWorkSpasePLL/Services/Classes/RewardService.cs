
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartWorkSpaseADL.Data.Context;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Entities.DAL.Entities;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;
using System.Data;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class RewardService : IRewardService
    {
        private readonly AppDbContext _context;
        private readonly ICompanySettingService _companySettingService;
        private readonly UserManager<Applicationuser> _userManager;

        public RewardService(
            AppDbContext context,
            ICompanySettingService companySettingService,
            UserManager<Applicationuser> userManager)
        {
            _context = context;
            _companySettingService = companySettingService;
            _userManager = userManager;
        }

        // ==========================================
        // 1. Evaluate Rewards For One Employee
        // ==========================================

        public async Task<RewardEvaluationResultResponse>
            EvaluateRewardsFromCardsAsync(string employeeId)
        {
            var employee = await _userManager.FindByIdAsync(employeeId);

            if (employee == null)
                throw new KeyNotFoundException("Employee not found.");

            var settings =
                await _companySettingService.GetCompanySettingByIdAsync(1);

            if (settings == null)
                throw new InvalidOperationException(
                    "Company settings were not found.");

            if (settings.GreenForReward <= 0)
                throw new InvalidOperationException(
                    "GreenForReward must be greater than zero.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // Get active Green and Blue cards in FIFO order.
                var activeCards = await _context.Cards
                    .Where(c =>
                        c.ApplicationUserId == employeeId &&
                        c.Status == CardStatus.Active &&
                        (c.Color == CardColor.Green ||
                         c.Color == CardColor.Blue))
                    .OrderBy(c => c.IssuedAt)
                    .ThenBy(c => c.Id)
                    .ToListAsync();

                var greenCards = activeCards
                    .Where(c => c.Color == CardColor.Green)
                    .ToList();

                var blueCards = activeCards
                    .Where(c => c.Color == CardColor.Blue)
                    .ToList();

                int greenBeforeSettlement = greenCards.Count;
                int blueBeforeSettlement = blueCards.Count;

                // Match Green cards with Blue cards.
                int matchingCount = Math.Min(
                    greenCards.Count,
                    blueCards.Count);

                var matchedGreenCards = greenCards
                    .Take(matchingCount)
                    .ToList();

                var matchedBlueCards = blueCards
                    .Take(matchingCount)
                    .ToList();

                foreach (var card in matchedGreenCards)
                    card.Status = CardStatus.Settled;

                foreach (var card in matchedBlueCards)
                    card.Status = CardStatus.Settled;

                // Green cards remaining after matching.
                var remainingGreenCards = greenCards
                    .Skip(matchingCount)
                    .ToList();

                int netGreenCards = remainingGreenCards.Count;

                // Calculate how many rewards the employee deserves.
                int rewardsCount =
                    netGreenCards / settings.GreenForReward;

                if (rewardsCount > 0 && settings.RewardAmount <= 0)
                {
                    throw new InvalidOperationException(
                        "RewardAmount must be greater than zero.");
                }

                // Consume the Green cards used for rewards.
                int greenCardsToConsume =
                    rewardsCount * settings.GreenForReward;

                var rewardCards = remainingGreenCards
                    .Take(greenCardsToConsume)
                    .ToList();

                foreach (var card in rewardCards)
                    card.Status = CardStatus.Settled;

                // Create rewards to be paid through Payroll only.
                var newRewards = new List<Reward>();

                for (int i = 0; i < rewardsCount; i++)
                {
                    newRewards.Add(new Reward
                    {
                        ApplicationUserId = employeeId,
                        Amount = settings.RewardAmount,
                        CreatedAt = DateTime.UtcNow,
                        PayrollId = null
                    });
                }

                if (newRewards.Count > 0)
                {
                    await _context.Rewards.AddRangeAsync(newRewards);

                    // Notify the employee.
                    var notification = new Notification
                    {
                        ApplicationUserId = employeeId,
                        Type = "Reward",
                        Message =
                            $"Congratulations! You have earned " +
                            $"{rewardsCount} new reward(s), " +
                            $"with a total value of " +
                            $"{rewardsCount * settings.RewardAmount}. " +
                            "Your rewards will be included in your payroll.",
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _context.Notifications.AddAsync(notification);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                int remainingGreenCount =
                    netGreenCards - greenCardsToConsume;

                return new RewardEvaluationResultResponse
                {
                    EmployeeId = employeeId,
                    EmployeeName = employee.FullName,
                    GreenCardsBeforeSettlement = greenBeforeSettlement,
                    BlueCardsBeforeSettlement = blueBeforeSettlement,
                    SettledCardsCount =
                        (matchingCount * 2) + greenCardsToConsume,
                    NetActiveGreenCards = remainingGreenCount,
                    GreenCardsRequiredForReward =
                        settings.GreenForReward,
                    RewardsCreated = rewardsCount,
                    TotalRewardAmount =
                        rewardsCount * settings.RewardAmount,
                    RemainingGreenCards = remainingGreenCount
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // 2. Evaluate Rewards For All Employees
        // ==========================================

        public async Task<BulkRewardEvaluationResponse>
            EvaluateAllEmployeesRewardsAsync()
        {
            var employees =
                await _userManager.GetUsersInRoleAsync(
                    DS.EMPLOYEE_ROLE);

            var response = new BulkRewardEvaluationResponse();

            foreach (var employee in employees)
            {
                var result =
                    await EvaluateRewardsFromCardsAsync(employee.Id);

                response.Results.Add(result);

                response.EmployeesEvaluated++;

                if (result.RewardsCreated > 0)
                    response.EmployeesRewarded++;

                response.TotalRewardsCreated +=
                    result.RewardsCreated;

                response.TotalRewardAmount +=
                    result.TotalRewardAmount;
            }

            return response;
        }

        // ==========================================
        // 3. Get My Rewards
        // ==========================================

        public async Task<List<RewardResponse>> GetMyRewardsAsync(
            string currentUserId,
            bool? isIncludedInPayroll = null)
        {
            var query = _context.Rewards
                .Include(r => r.ApplicationUser)
                .Where(r => r.ApplicationUserId == currentUserId);

            if (isIncludedInPayroll.HasValue)
            {
                query = query.Where(r =>
                    isIncludedInPayroll.Value
                        ? r.PayrollId != null
                        : r.PayrollId == null);
            }

            var rewards = await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return rewards.Select(MapReward).ToList();
        }

        // ==========================================
        // 4. Get Reward By Id
        // ==========================================

        public async Task<RewardResponse> GetRewardByIdAsync(
            int rewardId,
            string currentUserId,
            bool canViewAll)
        {
            var reward = await _context.Rewards
                .Include(r => r.ApplicationUser)
                .FirstOrDefaultAsync(r => r.Id == rewardId);

            if (reward == null)
                throw new KeyNotFoundException("Reward not found.");

            if (!canViewAll &&
                reward.ApplicationUserId != currentUserId)
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to view this reward.");
            }

            return MapReward(reward);
        }

        // ==========================================
        // 5. Get All Rewards
        // ==========================================

        public async Task<List<RewardResponse>> GetAllRewardsAsync(
            string? employeeId = null,
            bool? isIncludedInPayroll = null)
        {
            var query = _context.Rewards
                .Include(r => r.ApplicationUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(employeeId))
            {
                query = query.Where(
                    r => r.ApplicationUserId == employeeId);
            }

            if (isIncludedInPayroll.HasValue)
            {
                query = query.Where(r =>
                    isIncludedInPayroll.Value
                        ? r.PayrollId != null
                        : r.PayrollId == null);
            }

            var rewards = await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return rewards.Select(MapReward).ToList();
        }

        // ==========================================
        // 6. Get Reward Summary
        // ==========================================

        public async Task<RewardSummaryResponse>
            GetRewardSummaryAsync(string currentUserId)
        {
            var settings =
                await _companySettingService.GetCompanySettingByIdAsync(1);

            if (settings == null)
                throw new InvalidOperationException(
                    "Company settings were not found.");

            if (settings.GreenForReward <= 0)
                throw new InvalidOperationException(
                    "GreenForReward must be greater than zero.");

            var activeCards = await _context.Cards
                .Where(c =>
                    c.ApplicationUserId == currentUserId &&
                    c.Status == CardStatus.Active &&
                    (c.Color == CardColor.Green ||
                     c.Color == CardColor.Blue))
                .ToListAsync();

            int greenCount = activeCards.Count(
                c => c.Color == CardColor.Green);

            int blueCount = activeCards.Count(
                c => c.Color == CardColor.Blue);

            // Calculate Green cards after virtual matching.
            int netGreenCards = Math.Max(
                greenCount - blueCount, 0);

            var rewards = await _context.Rewards
                .Where(r => r.ApplicationUserId == currentUserId)
                .ToListAsync();

            decimal totalEarned =
                rewards.Sum(r => r.Amount);

            decimal pendingPayrollAmount = rewards
                .Where(r => r.PayrollId == null)
                .Sum(r => r.Amount);

            decimal includedInPayrollAmount = rewards
                .Where(r => r.PayrollId != null)
                .Sum(r => r.Amount);

            int cardsProgress =
                netGreenCards % settings.GreenForReward;

            int cardsRemaining =
                settings.GreenForReward - cardsProgress;

            decimal progressPercentage =
                (decimal)cardsProgress /
                settings.GreenForReward * 100;

            return new RewardSummaryResponse
            {
                TotalEarned = totalEarned,
                PendingPayrollAmount = pendingPayrollAmount,
                IncludedInPayrollAmount = includedInPayrollAmount,
                NetActiveGreenCards = netGreenCards,
                GreenCardsRequiredForReward =
                    settings.GreenForReward,
                CardsRemainingForNextReward = cardsRemaining,
                ProgressPercentage = (double)progressPercentage
            };
        }

        // ==========================================
        // 7. Get Rewards Leaderboard
        // ==========================================

        public async Task<List<RewardLeaderboardResponse>>
            GetLeaderboardAsync(int top = 10)
        {
            if (top <= 0)
                throw new ArgumentException(
                    "Top must be greater than zero.");

            var employees =
                await _userManager.GetUsersInRoleAsync(
                    DS.EMPLOYEE_ROLE);

            var leaderboard =
                new List<RewardLeaderboardResponse>();

            foreach (var employee in employees)
            {
                var cards = await _context.Cards
                    .Where(c =>
                        c.ApplicationUserId == employee.Id &&
                        c.Status == CardStatus.Active &&
                        (c.Color == CardColor.Green ||
                         c.Color == CardColor.Blue))
                    .ToListAsync();

                int greenCount = cards.Count(
                    c => c.Color == CardColor.Green);

                int blueCount = cards.Count(
                    c => c.Color == CardColor.Blue);

                int netGreenCards = Math.Max(
                    greenCount - blueCount, 0);

                decimal totalRewards = await _context.Rewards
                    .Where(r => r.ApplicationUserId == employee.Id)
                    .SumAsync(r => (decimal?)r.Amount) ?? 0;

                leaderboard.Add(new RewardLeaderboardResponse
                {
                    EmployeeId = employee.Id,
                    EmployeeName = employee.FullName,
                    NetActiveGreenCards = netGreenCards,
                    TotalRewardsEarned = totalRewards
                });
            }

            var orderedLeaderboard = leaderboard
                .OrderByDescending(x => x.NetActiveGreenCards)
                .ThenByDescending(x => x.TotalRewardsEarned)
                .Take(top)
                .ToList();

            for (int i = 0; i < orderedLeaderboard.Count; i++)
            {
                orderedLeaderboard[i].Rank = i + 1;
            }

            return orderedLeaderboard;
        }

        // ==========================================
        // Helper Methods
        // ==========================================

        private static RewardResponse MapReward(Reward reward)
        {
            return new RewardResponse
            {
                Id = reward.Id,
                EmployeeId = reward.ApplicationUserId,
                EmployeeName = reward.ApplicationUser.FullName,
                Amount = reward.Amount,
                CreatedAt = reward.CreatedAt,
                IsIncludedInPayroll = reward.PayrollId != null,
                PayrollId = reward.PayrollId
            };
        }
    }
}
