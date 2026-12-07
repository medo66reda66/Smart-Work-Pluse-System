using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;
using System.Security.Claims;

namespace SmartWorkSpasePL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{DS.MANAGER_ROLE}, {DS.ADMIN_ROLE}")]
    public class ManagerController : ControllerBase
    {
        private readonly IMnagerServise _managerService;

        public ManagerController(IMnagerServise mnagerServise)
        {
            _managerService = mnagerServise;
        }

        // 1. Get All Notifications
        [HttpGet("GetAllNotification")]
        public async Task<IActionResult> GetAllNotification()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userid))
            {
                return Unauthorized("User ID not found.");
            }

            var result = await _managerService.GetAllNotification(userid);

            return Ok(result);
        }

        // 2. Get Notification By ID
        [HttpGet("GetNotificationById/{id}")]
        public async Task<IActionResult> GetNotificationById(int id)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userid)) {
                return Unauthorized("User ID not found.");
            }

            var result = await _managerService.GetNotificationById(id, userid);

            if (result == null)
                return NotFound(new { message = "Notification not found." });

            return Ok(result);
        }

        // 3. Show My All Projects
        [HttpGet("ShowMYAllProject")]
        public async Task<IActionResult> ShowMYAllProject(
            [FromQuery] string? ProjectName,
            [FromQuery] string? ProjectManagerName,
            [FromQuery] string? Status)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userid))
            {
                return Unauthorized("User ID not found.");
            }

            var result = await _managerService.ShowMYAllProject(
                userid,
                ProjectName,
                ProjectManagerName,
                Status);

            return Ok(result);
        }

        // 4. Show My Project With Details
        [HttpGet("ShowMYProjectWithDetails/{projectId}")]
        public async Task<IActionResult> ShowMYProjectWithDetails(int projectId)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userid))
            {
                return Unauthorized("User ID not found.");
            }

            var result = await _managerService.ShowMYProjectWithDetails(
                userid,
                projectId);

            if (result == null)
                return NotFound(new { message = "Project not found." });

            return Ok(result);
        }
    }
}

