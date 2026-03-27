
using garmentsiq.DTOs.UserRoles;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace garmentsiq.UserRole
{
    [Route("api/v1/roles")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly RoleService _roleService;
        private readonly ILogger<UserRoleController> _logger;

        public UserRoleController(RoleService roleService, ILogger<UserRoleController> logger)
        {
            _roleService = roleService;
            _logger = logger;
        }

        // CREATE ROLE
        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] UserRoleCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return BadRequest(new { success = false, message = "RoleName is required." });

            var result = await _roleService.CreateRoleAsync(dto);

            if (!result)
                return StatusCode(500, new { success = false, message = "Failed to create role." });

            return Ok(new { success = true, message = "Role created successfully." });
        }

        // GET ALL ROLES
        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var result = await _roleService.GetAllRolesAsync();
            return Ok(new { success = true, message = "Roles fetched successfully.", data = result });
        }

        // GET ROLE BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var result = await _roleService.GetRoleByIdAsync(id);
            if (result == null)
                return NotFound(new { success = false, message = $"Role with Id {id} not found." });

            return Ok(new { success = true, data = result });
        }

        // UPDATE ROLE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UserRoleUpdateDto dto)
        {
            var result = await _roleService.UpdateRoleAsync(id, dto);
            if (!result)
                return NotFound(new { success = false, message = $"Role with Id {id} not found or could not be updated." });

            return Ok(new { success = true, message = "Role updated successfully." });
        }

        // DELETE ROLE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var result = await _roleService.DeleteRoleAsync(id);
            if (!result)
                return NotFound(new { success = false, message = $"Role with Id {id} not found or could not be deleted." });

            return Ok(new { success = true, message = "Role deleted successfully." });
        }
    }
}
