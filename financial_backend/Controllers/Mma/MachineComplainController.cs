using garmentsiq.Dto;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;

// | Method     | Endpoint                       | Description    |
// | ---------- | ------------------------       | -------------- |
// | **GET**    | `/api/v1/MachineComplain`      | Get all logs   |
// | **GET**    | `/api/v1/MachineComplain/{id}` | Get one log    |
// | **POST**   | `/api/v1/MachineComplain`      | Create new log |
// | **PUT**    | `/api/v1/MachineComplain/{id}` | Update log     |
// | **DELETE** | `/api/v1/MachineComplain/{id}` | Delete log     |

namespace garmentsiq.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MachineComplainController : ControllerBase
    {
        private readonly MachineComplainService _service;
        private readonly ILogger<MachineComplainController> _logger;

        public MachineComplainController(MachineComplainService service, ILogger<MachineComplainController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }



        // [HttpGet("unitzoneuser")]
        // public async Task<IActionResult> GetAllbyUnitandZone()
        // {
        //     var result = await _service.GetAllbyUnitandZoneAsync();
        //       if (result == null)
        //         return StatusCode(500, new { success = false, message = "Failed to fetch users." });

        //     return Ok(new
        //     {
        //         success = true,
        //         message = "Users fetched successfully.",
        //         data = result
        //     });
        // }



      [HttpGet("unitzoneuser")]
public async Task<IActionResult> GetAllByUnitAndZone([FromQuery] int? unitId, [FromQuery] int? zoneId)
{
    var result = await _service.GetAllByUnitAndZoneAsync(unitId, zoneId);
    if (result == null)
        return StatusCode(500, new { success = false, message = "Failed to fetch users." });

    return Ok(new
    {
        success = true,
        message = "Users fetched successfully.",
        data = result
    });
}

        

        
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var data = await _service.GetActiveAsync();
            return Ok(data);
        }

        [HttpGet("with-details")]
        public async Task<IActionResult> GetWithDetails()
        {
            var result = await _service.GetActiveWithDetailsAsync();
            return Ok(result);
        }

        [HttpGet("{CompId}")]
        public async Task<IActionResult> GetById(int CompId)
        {
            var compalin = await _service.GetByIdAsync(CompId);
            if (compalin == null)
                return NotFound(new { success = false, message = "Record not found." });

            return Ok(compalin);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MachineComplainDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = "Machine complain created successfully.",
                    result = created
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Machine complain");
                return StatusCode(500, new { success = false, message = "Error creating Machine complain" });
            }
        }

        [HttpPut("{CompId}")]
        public async Task<IActionResult> Update(int CompId, [FromBody] MachineComplainDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(CompId, dto);

                if (updated == null)
                    return NotFound(new { success = false, message = "Record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Machine Complain updated successfully.",
                    result = updated
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Machine Complain");
                return StatusCode(500, new { success = false, message = "Error updating record." });
            }
        }

        [HttpDelete("{CompId}")]
        public async Task<IActionResult> Delete(int CompId)
        {
            try
            {
                var deleted = await _service.DeleteAsync(CompId);

                if (!deleted)
                    return NotFound(new { success = false, message = "Record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Machine Complain deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Machine Complain");
                return StatusCode(500, new { success = false, message = "Error deleting record." });
            }
        }















        // Add to MachineComplainController.cs

[HttpPost("{CompId}/punch-in")]
public async Task<IActionResult> PunchIn(int CompId, [FromBody] PunchInDto dto)
{
    try
    {
        // For now, we pass TechId from body. In a real app, get it from User.Identity.
        var success = await _service.PunchInAsync(CompId, dto.TechId);

        if (!success)
            return NotFound(new { success = false, message = "Record not found." });

        return Ok(new { success = true, message = "Punched In successfully." });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error punching in");
        return StatusCode(500, new { success = false, message = "Error punching in." });
    }
}

[HttpPost("{CompId}/punch-out")]
public async Task<IActionResult> PunchOut(int CompId)
{
    try
    {
        var success = await _service.PunchOutAsync(CompId);

        if (!success)
            return NotFound(new { success = false, message = "Record not found." });

        return Ok(new { success = true, message = "Punched Out successfully." });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error punching out");
        return StatusCode(500, new { success = false, message = "Error punching out." });
    }
}

// Helper DTO for Punch In
public class PunchInDto
{
    public int TechId { get; set; }
}
    }
}
