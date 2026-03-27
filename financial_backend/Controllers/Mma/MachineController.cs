using garmentsiq.Dto;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;

namespace garmentsiq.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MachineController : ControllerBase
    {
        private readonly MachineService _service;
        private readonly ILogger<MachineController> _logger;

        public MachineController(MachineService service, ILogger<MachineController> logger)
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

        [HttpGet("{MachineId}")]
        public async Task<IActionResult> GetById(int MachineId)
        {
            var machine = await _service.GetByIdAsync(MachineId);
            if (machine == null)
                return NotFound(new { success = false, message = "Record not found." });

            return Ok(machine);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MachineDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = "Machine created successfully.",
                    result = created
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Machine");
                return StatusCode(500, new { success = false, message = "Error creating Machine" });
            }
        }

        [HttpPut("{MachineId}")]
        public async Task<IActionResult> Update(int MachineId, [FromBody] MachineDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(MachineId, dto);
                if (updated == null)
                    return NotFound(new { success = false, message = "Record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Machine updated successfully.",
                    result = updated
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Machine");
                return StatusCode(500, new { success = false, message = "Error updating record." });
            }
        }

        [HttpDelete("{MachineId}")]
        public async Task<IActionResult> Delete(int MachineId)
        {
            try
            {
                var deleted = await _service.DeleteAsync(MachineId);

                if (!deleted)
                    return NotFound(new { success = false, message = "Record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Machine deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Machine");
                return StatusCode(500, new { success = false, message = "Error deleting record." });
            }
        }
    }
}