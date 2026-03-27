using garmentsiq.Dto;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;
namespace garmentsiq.Controllers
{
    [Route("api/v1/dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _service;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(DashboardService service, ILogger<DashboardController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDownMAchines([FromQuery] int? unitId)
        {
            var data = await _service.GetDownMachineAllRawAsync(unitId);
            return Ok(data);
        }


        [HttpGet("report")]
        public async Task<IActionResult> GetreportData([FromQuery] int? compId)
        {
            var data = await _service.GetReportInfoAsync(compId);
            return Ok(data);
        }


        [HttpGet("lasttwelvemonthdata")]
        public async Task<IActionResult> GetLastThwelvemonthData()
        {
            var data = await _service.GetMonthWiseDowntimeData();
            return Ok(data);
        }


    
    }
}
