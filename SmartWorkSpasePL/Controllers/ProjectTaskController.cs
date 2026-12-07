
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
    public class ProjectTaskController : ControllerBase
    {
        private readonly IProjectTaskService _projectTaskService;

        public ProjectTaskController(IProjectTaskService projectTaskService)
        {
            _projectTaskService = projectTaskService;
        }

        // POST: api/ProjectTask
        [HttpPost]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.MANAGER_ROLE},{DS.EMPLOYEE_ROLE}")]
        public async Task<IActionResult> CreateProjectTask(
            [FromBody] CreateProjectTaskRequest request)
        {
            try
            {
                var currentUserId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                var result = await _projectTaskService.CreateProjectTaskAsync(
                    request, currentUserId!);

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
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/ProjectTask/1/progress
        [HttpPut("{id:int}/progress")]
        [Authorize(Roles = DS.EMPLOYEE_ROLE)]
        public async Task<IActionResult> UpdateTaskProgress(
            int id,
            [FromBody] UpdateTaskProgressRequest request)
        {
            try
            {
                var currentUserId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                var result = await _projectTaskService.UpdateTaskProgressAsync(
                    id, request, currentUserId!);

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
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }

        // GET: api/ProjectTask/my-tasks
        [HttpGet("my-tasks")]
        [Authorize(Roles = DS.EMPLOYEE_ROLE)]
        public async Task<IActionResult> GetMyTasks()
        {
            try
            {
                var currentUserId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                var result = await _projectTaskService.GetMyTasksAsync(
                    currentUserId!);

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }

        // GET: api/ProjectTask/project/1
        [HttpGet("project/{projectId:int}")]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.MANAGER_ROLE},{DS.EMPLOYEE_ROLE}")]
        public async Task<IActionResult> GetProjectTasks(int projectId)
        {
            try
            {
                var result = await _projectTaskService.GetProjectTasksAsync(
                    projectId);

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

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                var result = await _projectTaskService.DeleteProjectTaskAsync(
                    id, currentUserId!);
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
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }
    }
}
