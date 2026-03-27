using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;

namespace garmentsiq.Controllers
{
    [Route("api/v1/WaitingMachine")]
    [ApiController]
    public class WaitingMachineController : ControllerBase
    {
        private readonly RepairTicketInfo _service;
        private readonly ILogger<WaitingMachineController> _logger;

        public WaitingMachineController(RepairTicketInfo service, ILogger<WaitingMachineController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetWaitingList(string status , string? areaid , string? userType)
        {
            _logger.LogInformation("Waiting Machine List", status, areaid);
            var areaidInt = string.IsNullOrWhiteSpace(areaid) ? (int?)null : int.Parse(areaid);
 
            var data = await _service.GetWaitingListAsync(status,   areaidInt ,userType);
            return Ok(data);
        }


         [HttpGet("getbyid")]
        public async Task<IActionResult> GetWaitingByid([FromQuery]  int? CompId)
        {
            _logger.LogInformation("Selected Machine List");
            var data = await _service.GetWaitingDataByIdAsync(CompId);
            return Ok(data);
        }
 

        [HttpGet("{CompId}")]
        public async Task<IActionResult> GetDetails(int CompId)
        {
            var data = await _service.GetByIdAsync(CompId);
            
          
            return Ok(data);
        }

        [HttpPost("{CompId}/punch-in")]
        public async Task<IActionResult> PunchIn(int CompId, [FromBody] PunchInDto dto)
        {
            // Optimized Null Check
            if (dto == null || dto.TechId <= 0)
            {
                return BadRequest(new { success = false, message = "Invalid Technician ID" });
            }

            var success = await _service.PunchInAsync(CompId, dto.TechId);
            if (!success)
            {
                return BadRequest(new { success = false, message = "Failed to update ticket" });
            }

            return Ok(new { success = true, message = "Punched In successfully" });
        }

        [HttpPost("{CompId}/punch-out")]
        public async Task<IActionResult> PunchOut(int CompId ,[FromBody] PunchInDto dto)
        {
            var success = await _service.PunchOutAsync(CompId, dto.TechId);
            if (!success)
            {
                return BadRequest(new { success = false, message = "Failed to update ticket" });
            }

            return Ok(new { success = true, message = "Punched Out successfully" });
        }

        public class PunchInDto
        {
            public int TechId { get; set; }
        }
    }
}