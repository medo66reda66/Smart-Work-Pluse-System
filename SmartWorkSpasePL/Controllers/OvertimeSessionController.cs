
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartWorkSpasePLL.Dtos.Request;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;

namespace SmartWorkSpasePL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OvertimeSessionController : ControllerBase
    {
        private readonly IOvertimeSessionService _overtimeSessionService;

        public OvertimeSessionController(
            IOvertimeSessionService overtimeSessionService)
        {
            _overtimeSessionService = overtimeSessionService;
        }

        private string? CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // POST: api/OvertimeSession
        [HttpPost]
        [Authorize(Roles = DS.EMPLOYEE_ROLE)]
        public async Task<IActionResult> CreateOvertimeSession(
            [FromBody] CreateOvertimeSessionRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentUserId))
                    return Unauthorized();

                var result = await _overtimeSessionService
                    .CreateOvertimeSessionAsync(CurrentUserId, request);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/OvertimeSession/my-sessions
        [HttpGet("my-sessions")]
        [Authorize(Roles = DS.EMPLOYEE_ROLE)]
        public async Task<IActionResult> GetMyOvertimeSessions()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentUserId))
                    return Unauthorized();

                var result = await _overtimeSessionService
                    .GetMyOvertimeSessionsAsync(CurrentUserId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/OvertimeSession/my-sessions/summary
        [HttpGet("my-sessions/summary")]
        [Authorize(Roles = DS.EMPLOYEE_ROLE)]
        public async Task<IActionResult> GetMyOvertimeSessionsSummary()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentUserId))
                    return Unauthorized();

                var result = await _overtimeSessionService
                    .GetMyOvertimeSessionsSummaryAsync(CurrentUserId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/OvertimeSession/5
        [HttpGet("{id:int}")]
        [Authorize(Roles = DS.EMPLOYEE_ROLE)]
        public async Task<IActionResult> GetOvertimeSessionById(int id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentUserId))
                    return Unauthorized();

                var result = await _overtimeSessionService
                    .GetOvertimeSessionByIdAsync(id, CurrentUserId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // PUT: api/OvertimeSession/5/approve
        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = DS.MANAGER_ROLE)]
        public async Task<IActionResult> ApproveOvertimeSession(int id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentUserId))
                    return Unauthorized();

                var result = await _overtimeSessionService
                    .ApproveOvertimeSessionAsync(id, CurrentUserId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/OvertimeSession/5/reject
        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = DS.MANAGER_ROLE)]
        public async Task<IActionResult> RejectOvertimeSession(int id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentUserId))
                    return Unauthorized();

                var result = await _overtimeSessionService
                    .RejectOvertimeSessionAsync(id, CurrentUserId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/OvertimeSession/5/stop
        [HttpPut("{id:int}/stop")]
        [Authorize(Roles = DS.EMPLOYEE_ROLE)]
        public async Task<IActionResult> StopOvertimeSession(int id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentUserId))
                    return Unauthorized();

                var result = await _overtimeSessionService
                    .StopOvertimeSessionAsync(id, CurrentUserId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/OvertimeSession
        [HttpGet]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.HR_ROLE}")]
        public async Task<IActionResult> GetAllOvertimeSessions()
        {
            var result = await _overtimeSessionService
                .GetAllOvertimeSessionsAsync();

            return Ok(result);
        }

        // GET: api/OvertimeSession/member/{employeeId}
        [HttpGet("member/{employeeId}")]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.HR_ROLE}")]
        public async Task<IActionResult> GetOvertimeSessionsByEmployeeId(
            string employeeId)
        {
            try
            {
                var result = await _overtimeSessionService
                    .GetOvertimeSessionsByEmployeeIdAsync(employeeId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
