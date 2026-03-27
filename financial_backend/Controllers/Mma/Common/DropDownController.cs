using garmentsiq.Services;
using garmentsiq.Dto;
using Microsoft.AspNetCore.Mvc;

namespace garmentsiq.Controllers.Common
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DropdownController : ControllerBase
    {
        private readonly MachineService _machineService;
        private readonly OperatorService _operatorService;

        public DropdownController(
            MachineService machineService,
            OperatorService operatorService)
        {
            _machineService = machineService;
            _operatorService = operatorService;
        }

        // 🔹 1. Machines by Zone
        [HttpGet("machine/by-zone/{zoneId:int}")]
        public async Task<IActionResult> GetMachinesByZone(int zoneId)
        {
            var machines = await _machineService
                .GetMachinesByZoneIdAsync(zoneId);

            return Ok(machines);
        }

        // 🔹 2. Operators by Zone
        [HttpGet("operator/by-zone/{zoneId:int}")]
        public async Task<IActionResult> GetOperatorsByZone(int zoneId)
        {
            var operators = await _operatorService
                .GetOperatorsByZoneIdAsync(zoneId);

            return Ok(operators);
        }

        // 🔹 3. Machines + Operators together (optional)
        [HttpGet("machine-operator/by-zone/{zoneId:int}")]
        public async Task<IActionResult> GetMachineAndOperatorByZone(int zoneId)
        {
            var result = new
            {
                machines = await _machineService.GetMachinesByZoneIdAsync(zoneId),
                operators = await _operatorService.GetOperatorsByZoneIdAsync(zoneId)
            };

            return Ok(result);
        }
    }
}
