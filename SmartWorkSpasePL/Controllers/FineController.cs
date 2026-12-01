using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartWorkSpasePLL.Services.Interfaces;
using System.Security.Claims;

namespace SmartWorkSpasePL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FineController : ControllerBase
    {
        private readonly IfineService _fineService;

        public FineController(IfineService fineService)
        {
            _fineService = fineService;
        }

        [HttpGet("GetAllFine")]
        public async Task<IActionResult> GetAllFine()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
            {
                return NotFound();
            }
            var fines = await _fineService.GetAllFine(userid);

            return Ok(fines);
        }

        // 2. Get Fine By ID
        [HttpGet("GetFineById/{id}")]
        public async Task<IActionResult> GetAllFineByid( int id)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
            {
                return NotFound();
            }

            var fine = await _fineService.GetAllFineByid(userid, id);

            if (fine == null)
                return NotFound("Fine not found");

            return Ok(fine);
        }

        // 4. Pay Fine
        [HttpPost("PaidFine")]
        public async Task<IActionResult> PaidFine()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
            {
                return NotFound();
            }

            var result = await _fineService.PaidFine(userid);

            if (!result)
                return BadRequest("No unpaid fine found");

            return Ok("Fine paid successfully");
        }

    }
}
