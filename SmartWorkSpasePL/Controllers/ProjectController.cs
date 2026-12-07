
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
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // POST: api/Project
        [HttpPost]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.MANAGER_ROLE}")]
        public async Task<IActionResult> CreateProject(
            [FromBody] CreateProjectRequest request)
        {
            try
            {
                var result = await _projectService.CreateProjectAsync(request);

                return CreatedAtAction(
                    nameof(GetProjectById),
                    new { id = result.Id },
                    result);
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

        // GET: api/Project?status=InProgress
        [HttpGet]
        public async Task<IActionResult> GetProjects(
            [FromQuery] string? status = null)
        {
            try
            {
                var result = await _projectService.GetProjectsAsync(status);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/Project/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProjectById(int id)
        {
            try
            {
                var result = await _projectService.GetProjectByIdAsync(id);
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

        // GET: api/Project/1/members
        [HttpGet("{id:int}/members")]
        [Authorize(Roles = $"{DS.MANAGER_ROLE}")]
        public async Task<IActionResult> GetProjectMembers(int id)
        {
            try
            {
                var result = await _projectService.GetProjectMembersAsync(id);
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

        // PUT: api/Project/1/status
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.MANAGER_ROLE}")]
        public async Task<IActionResult> UpdateProjectStatus(
            int id,
            [FromBody] UpdateProjectStatusRequest request)
        {
            try
            {
                var result = await _projectService.UpdateProjectStatusAsync(
                    id, request);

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

        // DELETE: api/Project/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = $"{DS.ADMIN_ROLE},{DS.MANAGER_ROLE}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            try
            {
                await _projectService.DeleteProjectAsync(id);
                return NoContent();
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
    }
}
