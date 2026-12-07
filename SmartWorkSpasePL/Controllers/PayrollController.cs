
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartWorkSpasePLL.Dtos.Request;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;
using System.Security.Claims;

namespace SmartWorkSpasePL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _payrollService;

        public PayrollController(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found.");

        private bool CanViewAll =>
            User.IsInRole(DS.ADMIN_ROLE) ||
            User.IsInRole(DS.FINANCE_ROLE);

        // ==========================================
        // 1. Generate Payrolls
        // Admin / Finance
        // ==========================================

        [HttpPost("generate")]
        [Authorize(Roles = DS.ADMIN_ROLE + "," + DS.FINANCE_ROLE)]
        public async Task<IActionResult> GeneratePayrolls(
            [FromBody] GeneratePayrollRequest request)
        {
            var result = await _payrollService.GeneratePayrollsAsync(
                request.Year,
                request.Month);

            return Ok(result);
        }

        // ==========================================
        // 2. Get All Payrolls
        // Admin / Finance
        // ==========================================

        [HttpGet]
        [Authorize(Roles = DS.ADMIN_ROLE + "," + DS.FINANCE_ROLE)]
        public async Task<IActionResult> GetAllPayrolls(
            [FromQuery] int? year,
            [FromQuery] int? month)
        {
            var result = await _payrollService.GetAllPayrollsAsync(
                year,
                month);

            return Ok(result);
        }

        // ==========================================
        // 3. Get My Payrolls
        // Authenticated Employee
        // ==========================================

        [HttpGet("my-payrolls")]
        public async Task<IActionResult> GetMyPayrolls()
        {
            var result = await _payrollService.GetMyPayrollsAsync(
                CurrentUserId);

            return Ok(result);
        }

        // ==========================================
        // 4. Get Payroll By Id
        // Owner / Admin / Finance
        // ==========================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPayrollById(int id)
        {
            var result = await _payrollService.GetPayrollByIdAsync(
                id,
                CurrentUserId,
                CanViewAll);

            return Ok(result);
        }

        // ==========================================
        // 5. Submit For Approval
        // Admin / Finance
        // ==========================================

        [HttpPost("{id:int}/submit")]
        [Authorize(Roles = DS.ADMIN_ROLE + "," + DS.FINANCE_ROLE)]
        public async Task<IActionResult> SubmitForApproval(int id)
        {
            var result = await _payrollService.SubmitForApprovalAsync(id);

            return Ok(result);
        }

        // ==========================================
        // 6. Approve Payroll
        // Admin / Finance
        // ==========================================

        [HttpPost("{id:int}/approve")]
        [Authorize(Roles = DS.ADMIN_ROLE + "," + DS.FINANCE_ROLE)]
        public async Task<IActionResult> ApprovePayroll(int id)
        {
            var result = await _payrollService.ApprovePayrollAsync(
                id,
                CurrentUserId);

            return Ok(result);
        }

        // ==========================================
        // 7. Mark Payroll As Paid
        // Admin / Finance
        // ==========================================

        [HttpPost("{id:int}/mark-paid")]
        [Authorize(Roles = DS.ADMIN_ROLE + "," + DS.FINANCE_ROLE)]
        public async Task<IActionResult> MarkPayrollAsPaid(int id)
        {
            var result = await _payrollService.MarkPayrollAsPaidAsync(id);

            return Ok(result);
        }

        // ==========================================
        // 8. Get Payroll Summary
        // Admin / Finance
        // ==========================================

        [HttpGet("summary")]
        [Authorize(Roles = DS.ADMIN_ROLE + "," + DS.FINANCE_ROLE)]
        public async Task<IActionResult> GetPayrollSummary(
            [FromQuery] int year,
            [FromQuery] int month)
        {
            var result = await _payrollService.GetPayrollSummaryAsync(
                year,
                month);

            return Ok(result);
        }
    }
}
