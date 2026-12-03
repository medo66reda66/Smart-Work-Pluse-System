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
    [Authorize(Roles = DS.ADMIN_ROLE)]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }
        [HttpGet("GetAllNotification")]
        public async Task<IActionResult> GetAllNotification()
        {
            var AdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(AdminId))
            {
                return Unauthorized("Admin user ID not found.");
            }
            var notifications = await _adminService.GetAllNotification(AdminId);
            return Ok(notifications);
        }
        [HttpGet("GetNotificationById/{id}")]
        public async Task<IActionResult> GetNotificationById(int id)
        {
            var AdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(AdminId))
            {
                return Unauthorized("Admin user ID not found.");
            }
            var notification = await _adminService.GetNotificationById(id, AdminId);
            if (notification == null)
            {
                return NotFound();
            }
            return Ok(notification);
        }

        [HttpPut("AddBasicSalaryToHRANDFinance")]
        public async Task<IActionResult> AddBasicSalaryToHRANDFinance(string userId, decimal basicSalary)
        {
            var result = await _adminService.AddBasicSalaryToHRANDFinance(userId, basicSalary);
            if (!result)
            {
                return BadRequest("Failed to add basic salary.");
            }
            return Ok("Basic salary added successfully.");
        }

        [HttpGet("ShowAllMembers")]
        public async Task<IActionResult> ShowAllMembers(string? FullName, string? Role, bool? isActive)
        {
            var users = await _adminService.ShowAllMembers(FullName, Role, isActive);
            if (users == null || !users.Any())
            {
                return NotFound("No users found.");
            }
            return Ok(users);
        }

        [HttpPut("LockUnlock/{userId}")]
        public async Task<IActionResult> LockUnlock(string userId)
        {
            var result = await _adminService.LockUnlock(userId);
            if (!result)
            {
                return BadRequest("Failed to lock/unlock the user.");
            }
            return Ok("User lock/unlock status changed successfully.");
        }

        [HttpGet("ShowAllProjects")]
        public async Task<IActionResult> ShowAllProjects(
            string? ProjectName,
            string? ProjectManagerName,
            string? Status)
        {
            var projects = await _adminService.ShowAllProject(
                ProjectName, ProjectManagerName, Status);

            if (projects == null || !projects.Any())
            {
                return NotFound(new
                {
                    Message = "No projects found."
                });
            }

            return Ok(new
            {
                Message = "Projects retrieved successfully.",
                Data = projects
            });
        }

        [HttpGet("ShowProjectWithDetails/{projectId}")]
        public async Task<IActionResult> ShowProjectWithDetails(int projectId)
        {
            var project = await _adminService.ShowProjectWithDetails(projectId);

            if (project == null)
            {
                return NotFound(new
                {
                    Message = "Project not found."
                });
            }

            return Ok(new
            {
                Message = "Project details retrieved successfully.",
                Data = project
            });
        }
        [HttpGet("ShowAllAttendanceRecords")]
        public async Task<IActionResult> ShowAllAttendanceRecord(
            string? username,
            DateTime? date,
            bool? isLeaveDay)
        {
            var records = await _adminService.ShowAllAttendanceRecord(
                username, date, isLeaveDay);

            if (records == null || !records.Any())
            {
                return NotFound(new
                {
                    Message = "No attendance records found."
                });
            }

            return Ok(new
            {
                Message = "Attendance records retrieved successfully.",
                Data = records
            });
        }

        [HttpGet("ShowAttendanceRecordById/{id}")]
        public async Task<IActionResult> ShowAttendanceRecordById(int id)
        {
            var record = await _adminService.ShowAttendanceRecordById(id);

            if (record == null)
            {
                return NotFound(new
                {
                    Message = "Attendance record not found."
                });
            }

            return Ok(new
            {
                Message = "Attendance record retrieved successfully.",
                Data = record
            });
        }

        [HttpDelete("DeleteAttendanceRecord/{id}")]
        public async Task<IActionResult> DeleteAttendanceRecord(int id)
        {
            var result = await _adminService.DeleteAttendanceRecord(id);

            if (!result)
            {
                return NotFound(new
                {
                    Message = "Attendance record not found."
                });
            }

            return Ok(new
            {
                Message = "Attendance record deleted successfully."
            });
        }
        [HttpGet("ShowAllCards")]
        public async Task<IActionResult> ShowAllCard(
            string? username,
            string? color,
            string? status,
            DateTime? date)
        {
            var cards = await _adminService.ShowAllCard(
                username, color, status, date);

            if (cards == null || !cards.Any())
            {
                return NotFound(new
                {
                    Message = "No cards found."
                });
            }

            return Ok(new
            {
                Message = "Cards retrieved successfully.",
                Data = cards
            });
        }

        [HttpGet("ShowCardById/{id}")]
        public async Task<IActionResult> ShowCardById(int id)
        {
            var card = await _adminService.ShowCardById(id);

            if (card == null)
            {
                return NotFound(new
                {
                    Message = "Card not found."
                });
            }

            return Ok(new
            {
                Message = "Card retrieved successfully.",
                Data = card
            });
        }
        [HttpGet("ShowAllFines")]
        public async Task<IActionResult> ShowAllFines(
            string? username,
            string? type,
            string? status,
            DateTime? date)
        {
            var fines = await _adminService.ShowAllFines(
                username, type, status, date);

            if (fines == null || !fines.Any())
            {
                return NotFound(new
                {
                    Message = "No fines found."
                });
            }

            return Ok(new
            {
                Message = "Fines retrieved successfully.",
                Data = fines
            });
        }

        [HttpGet("ShowFineById/{id}")]
        public async Task<IActionResult> ShowFineById(int id)
        {
            var fine = await _adminService.ShowFineById(id);

            if (fine == null)
            {
                return NotFound(new
                {
                    Message = "Fine not found."
                });
            }

            return Ok(new
            {
                Message = "Fine retrieved successfully.",
                Data = fine
            });
        }
    }
}