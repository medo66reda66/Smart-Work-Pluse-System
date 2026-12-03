using SmartWorkSpasePLL.Utilise;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartWorkSpasePLL.Services.Interfaces;
using System.Security.Claims;

namespace SmartWorkSpasePL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = ($" {DS.HR_ROLE} , {DS.ADMIN_ROLE}"))]
    public class HRController : ControllerBase
    {
        private readonly IHrService _hrService;

        public HRController(IHrService hrService)
        {
            _hrService = hrService;
        }
        [HttpGet("GetAllNotification")]
        public async Task<IActionResult> GetAllNotification()
        {
            var Hrid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(Hrid))
            {
                return Unauthorized("HR user ID not found.");
            }
            var notifications = await _hrService.GetAllNotification(Hrid);
            return Ok(notifications);
        }
        [HttpGet("GetNotificationById/{id}")]
        public async Task<IActionResult> GetNotificationById(int id)
        {
            var Hrid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(Hrid))
            {
                return Unauthorized("HR user ID not found.");
            }
            var notification = await _hrService.GetNotificationById(id, Hrid);
            if (notification == null)
            {
                return NotFound();
            }
            return Ok(notification);
        }

        [HttpGet("ShowAllAttendanceRecords")]
        public async Task<IActionResult> ShowAllAttendanceRecord(
            string? username,
            DateTime? date,
            bool? isLeaveDay)
        {
            var records = await _hrService.ShowAllAttendanceRecord(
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
            var record = await _hrService.ShowAttendanceRecordById(id);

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

        [HttpGet("ShowAllCards")]
        public async Task<IActionResult> ShowAllCard(
            string? username,
            string? color,
            string? status,
            DateTime? date)
        {
            var cards = await _hrService.ShowAllCard(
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
            var card = await _hrService.ShowCardById(id);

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

    }
}
