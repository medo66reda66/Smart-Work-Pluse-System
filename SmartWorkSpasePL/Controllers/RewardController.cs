
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;
using System.Security.Claims;

namespace SmartWorkSpasePL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RewardController : ControllerBase
    {
        private readonly IRewardService _rewardService;

        public RewardController(IRewardService rewardService)
        {
            _rewardService = rewardService;
        }

        // ==========================================
        // 1. Evaluate Rewards For A Specific Employee
        // Admin, HR, Finance
        // ==========================================

        [HttpPost("evaluate/{employeeId}")]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.HR_ROLE},{DS.FINANCE_ROLE}")]
        public async Task<IActionResult> EvaluateRewards(string employeeId)
        {
            try
            {
                var result =
                    await _rewardService.EvaluateRewardsFromCardsAsync(
                        employeeId);

                return Ok(new
                {
                    Message = "Employee rewards evaluated successfully.",
                    Data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // ==========================================
        // 2. Evaluate Rewards For All Employees
        // Admin, HR, Finance
        // ==========================================

        [HttpPost("evaluate-all")]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.HR_ROLE},{DS.FINANCE_ROLE}")]
        public async Task<IActionResult> EvaluateAllRewards()
        {
            try
            {
                var result =
                    await _rewardService.EvaluateAllEmployeesRewardsAsync();

                return Ok(new
                {
                    Message = "Rewards evaluation completed successfully.",
                    Data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // ==========================================
        // 3. Get My Rewards
        // All authenticated users
        // ==========================================

        [HttpGet("my-rewards")]
        public async Task<IActionResult> GetMyRewards(
            [FromQuery] bool? isIncludedInPayroll = null)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new
                {
                    Message = "User ID not found."
                });
            }

            var result = await _rewardService.GetMyRewardsAsync(
                userId,
                isIncludedInPayroll);

            return Ok(new
            {
                Message = "Your rewards retrieved successfully.",
                Data = result
            });
        }

        // ==========================================
        // 4. Get My Rewards Summary
        // All authenticated users
        // ==========================================

        [HttpGet("summary")]
        public async Task<IActionResult> GetMyRewardsSummary()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new
                {
                    Message = "User ID not found."
                });
            }

            var result =
                await _rewardService.GetRewardSummaryAsync(userId);

            return Ok(new
            {
                Message = "Rewards summary retrieved successfully.",
                Data = result
            });
        }

        // ==========================================
        // 5. Get Rewards Leaderboard
        // All authenticated users
        // ==========================================

        [HttpGet("leaderboard")]
        public async Task<IActionResult> GetLeaderboard(
            [FromQuery] int top = 10)
        {
            try
            {
                var result =
                    await _rewardService.GetLeaderboardAsync(top);

                return Ok(new
                {
                    Message = "Rewards leaderboard retrieved successfully.",
                    Data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // ==========================================
        // 6. Get All Rewards
        // Admin, Finance only
        // ==========================================

        [HttpGet("all")]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.FINANCE_ROLE}")]
        public async Task<IActionResult> GetAllRewards(
            [FromQuery] string? employeeId = null,
            [FromQuery] bool? isIncludedInPayroll = null)
        {
            var result = await _rewardService.GetAllRewardsAsync(
                employeeId,
                isIncludedInPayroll);

            return Ok(new
            {
                Message = "Rewards retrieved successfully.",
                Data = result
            });
        }

        // ==========================================
        // 7. Get Reward By ID
        // Owner, Admin, Finance
        // ==========================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRewardById(int id)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new
                {
                    Message = "User ID not found."
                });
            }

            bool canViewAll =
                User.IsInRole(DS.ADMIN_ROLE) ||
                User.IsInRole(DS.FINANCE_ROLE);

            try
            {
                var result = await _rewardService.GetRewardByIdAsync(
                    id,
                    userId,
                    canViewAll);

                return Ok(new
                {
                    Message = "Reward retrieved successfully.",
                    Data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // ==========================================
        // Get Current Logged-in User ID From JWT
        // ==========================================

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
