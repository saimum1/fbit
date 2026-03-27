using garmentsiq.Dto;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace garmentsiq.Controllers
{
    [Route("api/v1/spareparts")]
    [ApiController]
    public class SparePartsController : ControllerBase
    {
        private readonly SparePartsService _service;
        private readonly MachineService _machineService;

        private readonly ILogger<SparePartsController> _logger;

        public SparePartsController(SparePartsService service, MachineService machineService, ILogger<SparePartsController> logger)
        {
            _service = service;
            _machineService = machineService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllParts()
        {
            _logger.LogInformation("Fetching all active spare parts");
            var data = await _service.GetAllPartsAsync();
            return Ok(data);
        }



   [HttpGet("{compId}/details")]
        public async Task<IActionResult> GetRepairWithSpareParts(int compId)
        {
            var repair = await _service.GetRepairsWithSparePartsAsync(compId);

            if (repair == null)
                return NotFound(new { message = $"No repair info found for CompId {compId}" });

            return Ok(repair);
        }

   [HttpGet("details")]
        public async Task<IActionResult> GetRepairWithSparePartsAll( [FromQuery] RepairApprovalFilterDto dto)
        {
            _logger.LogInformation("Fetching repair with spare parts for ApprovalType: {ApprovalType}, UserId: {UserId}, CompId: {CompId}, UnitId: {UnitId}", dto.ApprovalType, dto.UserId, dto.CompId, dto.UnitId);
            var repair = await _service.GetRepairsWithSparePartsAllAsync(dto);

            if (repair == null)
                return NotFound(new { message = "No repair info found." });

            return Ok(repair);
        }

        
 [HttpPut("store-details")]
    public async Task<IActionResult> UpdateStoreDetails([FromBody] StoreDetailsDto dto)
    {
        if (dto == null || dto.RepairId <= 0)
            return BadRequest(new { message = "Invalid request" });

        var success = await _service.UpdateStoreDetailsAsync(dto);

        if (!success)
            return BadRequest(new { message = "Failed to update store details" });

        return Ok(new { message = "Store details updated successfully" });
    }


 [HttpPut("partsupdate")]
    public async Task<IActionResult> UpdateStorePartsDetails([FromBody] StoreDetailsPartsDto dto)
    {
        _logger.LogInformation("Updating SparePartId {SparePartId}", dto.SparePartId);
 
        if (dto == null || dto.SparePartId <= 0)

            return BadRequest(new { message = "Invalid request" });

        var success = await _service.UpdateStorePartsDetailsAsync(dto);

        if (!success)
            return BadRequest(new { message = "Failed to update store details" });

        return Ok(new { message = "Store details updated successfully" });
    }




      [HttpPut("sp-receive-category")]
    public async Task<IActionResult> UpdateSpReceiveCategory(
        [FromBody] SpReceiveCategoryDto dto)
    {
        if (dto == null || dto.RepairId <= 0)
            return BadRequest("Invalid payload");
        _logger.LogInformation("Updating store details for RepairId {RepairId}", dto.RepairId); 

        var result = await _service.UpdateSpReceiveCategoryAsync(dto);

        if (!result)
            return BadRequest("Failed to update SP Receive Category");

        return Ok(new { Message = "SP Receive Category updated successfully" });
    }

  [HttpPut("set-waiting")]
    public async Task<IActionResult> SetApprovalWaiting(
        [FromBody] RepairApprovalWaitingDto dto)
    {
        _logger.LogInformation("Setting approval status to waiting for RepairId {RepairId} by EmployeeId {ApprovalEmpId}", dto.RepairId, dto.ApprovalType);
        var success = await _service.SetApprovalWaitingAsync(dto);

        if (!success)
            return BadRequest(new { message = "Failed to update approval status" });

        return Ok(new { message = "Approval marked as waiting" });
    }

[HttpPut("approval")]
public async Task<IActionResult> UpdateApproval([FromBody] RepairApprovalDto dto)
{
    _logger.LogInformation("Updating approval status for RepairId {RepairId} by EmployeeId {ApprovalEmpId}", dto.RepairId, dto.ApprovalEmpId , dto);
    var success = await _service.UpdateApprovalStatusAsync(dto);


    if (!success)
        return BadRequest(new { message = "Failed to update approval status" });

    return Ok(new { message = "Approval updated successfully" });
}


[HttpPut("approvalreject")]
public async Task<IActionResult> RejectApproval([FromBody] RepairApprovalRejectDto dto)
{
    _logger.LogInformation(
        "Rejecting RepairId {RepairId} by EmployeeId {ApprovalEmpId}",
        dto.RepairId,
        dto.ApprovalEmpId
    );

    var success = await _service.RejectApprovalAsync(dto);

    if (!success)
        return BadRequest(new { message = "Failed to reject repair" });

    return Ok(new { message = "Repair rejected successfully" });
}


[HttpPost]
public async Task<IActionResult> SaveRepairInfo([FromBody] RepairInfoDto dto)
{
    if (dto == null) return BadRequest("Invalid data");

   

    var success = await _service.SaveRepairInfoAsync(dto);

    if (success)
        return Ok(new { message = "Repair info saved successfully" });
    else
        return StatusCode(500, "Failed to save repair info");
}




[HttpPut("{repairId}")]
public async Task<IActionResult> UpdateRepairInfo(int repairId, [FromBody] RepairInfoDto dto)
{
    if (dto == null) return BadRequest("Invalid data");

    var success = await _service.UpdateRepairInfoAsync(repairId, dto);

    if (success)
        return Ok(new { message = "Repair info updated successfully" });
    else
        return StatusCode(500, "Failed to update repair info");
}




[HttpDelete("{compId}")]
public async Task<IActionResult> DeleteRepairInfo(int compId)
{
    _logger.LogInformation("Soft deleting repair info with CompId {CompId}", compId);

    var success = await _service.SoftDeleteRepairInfoAsync(compId);

    if (success)
        return Ok(new { Message = "Deleted successfully (soft delete)." });
    else
        return BadRequest(new { Message = "Failed to delete." });
}



    }
}
