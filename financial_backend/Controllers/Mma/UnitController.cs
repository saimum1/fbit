using garmentsiq.Dto;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;

namespace garmentsiq.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly UnitService _service;
        private readonly ILogger<UnitController> _logger;

        public UnitController(UnitService service, ILogger<UnitController> logger)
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



         [HttpGet("allproduct")]
        public async Task<IActionResult> GEtProduct()
        {
            var data = await _service.GetProductType();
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



        [HttpGet("{UnitId}")]
        public async Task<IActionResult> GetById(int UnitId)
        {
            var unit = await _service.GetByIdAsync(UnitId);
            if (unit == null)
                return NotFound(new { success = false, message = "Record not found." });

            return Ok(unit);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UnitDto dto)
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

        [HttpPut("{UnitId}")]
        public async Task<IActionResult> Update(int UnitId, [FromBody] UnitDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(UnitId, dto);
                if (updated == null)
                    return NotFound(new { success = false, message = "Record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Unit updated successfully.",
                    result = updated
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Unit");
                return StatusCode(500, new { success = false, message = "Error updating record." });
            }
        }

        [HttpDelete("{UnitId}")]
        public async Task<IActionResult> Delete(int UnitId)
        {
            try
            {
                var deleted = await _service.DeleteAsync(UnitId);

                if (!deleted)
                    return NotFound(new { success = false, message = "Record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Unit deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Unit");
                return StatusCode(500, new { success = false, message = "Error deleting record." });
            }
        }
    }
}