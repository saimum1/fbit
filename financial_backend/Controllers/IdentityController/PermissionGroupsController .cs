using GarmentsIQ.DTOs.Permissions;
using GarmentsIQ.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace GarmentsIQ.Controllers
{
    [Route("api/v1/permission-groups")]
    [ApiController]
    public class PermissionGroupsController : ControllerBase
    {
        private readonly PermissionGroupService _service;
        private readonly ILogger<PermissionGroupsController> _logger;

        public PermissionGroupsController(PermissionGroupService service, ILogger<PermissionGroupsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // -------- LIST --------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(new { success = true, data = result });
        }

        // -------- CREATE --------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePermissionGroupDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.GroupName))
                return BadRequest(new { message = "Group name is required." });

            var id = await _service.CreateAsync(dto);

            if (id <= 0)
                return StatusCode(500, new { message = "Failed to create group." });

            return Ok(new { success = true, id });
        }

        // -------- DELETE --------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success
                ? Ok(new { success = true })
                : StatusCode(500, new { message = "Delete failed." });
        }

 
        // -------- UPDATE --------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePermissionGroupDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.GroupName))
                return BadRequest(new { message = "Group name is required." });


            _logger.LogInformation("Updating Permission Group ID {GroupId} with data: {@Dto}", id, dto);    

            var success = await _service.UpdateAsync(id, dto);

            if (!success)
                return StatusCode(500, new { message = "Failed to update group." });

            return Ok(new { success = true });
        }



             [HttpGet("{id}")]
                public async Task<IActionResult> GetById(int id)
                {
                    try
                    {
                        var group = await _service.GetByIdAsync(id);
                        if (group == null)
                            return NotFound(new { success = false, message = "Group not found" });

                        return Ok(new { success = true, data = group });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { success = false, message = ex.Message });
                    }
                }

    }

}
