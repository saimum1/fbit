using garmentsiq.Dto;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;

namespace garmentsiq.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ZoneController : ControllerBase
    {
        private readonly ZoneService _service;
        private readonly ILogger<ZoneController> _logger;

        public ZoneController(ZoneService service, ILogger<ZoneController> logger)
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
        
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var data = await _service.GetActiveAsync();
            return Ok(data);
        }

        [HttpGet("by-unit/{unitId}")]
        public async Task<IActionResult> GetByUnit(int unitId)
        {
            var zones = await _service.GetByUnitIdAsync(unitId);
            return Ok(zones);
        }



        [HttpGet("{ZoneId}")]
        public async Task<IActionResult> GetById(int ZoneId)
        {
            var zone = await _service.GetByIdAsync(ZoneId);
            if (zone == null)
                return NotFound(new { success = false, message = "Record not found." });

            return Ok(zone);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ZoneDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = "Unit created successfully.",
                    result = created
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Unit");
                return StatusCode(500, new { success = false, message = "Error creating Unit" });
            }
        }

        [HttpPut("{ZoneId}")]
        public async Task<IActionResult> Update(int ZoneId, [FromBody] ZoneDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(ZoneId, dto);
                if (updated == null)
                    return NotFound(new { success = false, message = "Record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Zone updated successfully.",
                    result = updated
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Zone");
                return StatusCode(500, new { success = false, message = "Error updating record." });
            }
        }

        [HttpDelete("{ZoneId}")]
        public async Task<IActionResult> Delete(int ZoneId)
        {
            try
            {
                var deleted = await _service.DeleteAsync(ZoneId);
                if (!deleted)
                    return NotFound(new { success = false, message = "Record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Zone deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Zone");
                return StatusCode(500, new { success = false, message = "Error deleting record." });
            }
        }
    }
}