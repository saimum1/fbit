using GarmentsIQ.DTOs.Permissions;
using GarmentsIQ.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace GarmentsIQ.Controllers
{
    [Route("api/v1/permissions")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly PermissionsService _service;
        private readonly ILogger<PermissionsController> _logger;

        public PermissionsController(PermissionsService service, ILogger<PermissionsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ---------------- Projects ----------------

        // [HttpPost("project")]
        // public async Task<IActionResult> CreateProject([FromBody] ProjectDto dto)
        // {
        //     if (string.IsNullOrWhiteSpace(dto.Name))
        //         return BadRequest(new { success = false, message = "Project Name is required." });

        //     var result = await _service.CreateProjectAsync(dto);
        //     if (!result)
        //         return StatusCode(500, new { success = false, message = "Failed to create project." });

        //     return Ok(new { success = true, message = "Project created successfully." });
        // }



               [HttpPost("project")]
                public async Task<IActionResult> CreateProject([FromBody] ProjectDto dto)
                {
                    if (!ModelState.IsValid)
                    {
                        return BadRequest(ModelState);   // shows exact validation error
                    }

                    if (dto == null)
                        return BadRequest("DTO is null");

                    if (string.IsNullOrWhiteSpace(dto.Name))
                        return BadRequest("Project Name is required.");

                    var result = await _service.CreateProjectAsync(dto);

                    if (!result)
                        return StatusCode(500, "Failed to create project.");

                    return Ok(new { success = true });
                }


        [HttpGet("projects")]
        public async Task<IActionResult> GetProjects()
        {
            var result = await _service.GetProjectsAsync();
            return Ok(new { success = true, message = "Projects fetched successfully.", data = result });
        }



           [HttpGet("projectsbyfinbit")]
        public async Task<IActionResult> GetProjectsFinbit()
        {
            var result = await _service.CreateProjectByFinbitAsync();
            return Ok(new { success = true, message = "Projects fetched successfully.", data = result });
        }



        [HttpDelete("projects/{id:int}")]
            public async Task<IActionResult> DeleteProject(int id)
            {
                var result = await _service.DeleteProjectAsync(id);
                if (!result)
                    return NotFound(new { success = false, message = "Project not found or could not be deleted." });

                return Ok(new { success = true, message = "Project and its menus deleted successfully." });
            }



        // ---------------- Menus ----------------

        [HttpPost("menu")]
        public async Task<IActionResult> CreateMenu([FromBody] MenuDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.PermissionKey))
                return BadRequest(new { success = false, message = "Menu Name and PermissionKey are required." });

            // Wrap single menu into a list
            var result = await _service.CreateMenusAsync(new List<MenuDto> { dto });
            if (!result)
                return StatusCode(500, new { success = false, message = "Failed to create menu." });

            return Ok(new { success = true, message = "Menu created successfully." });
        }


        [HttpGet("menus")]
        public async Task<IActionResult> GetMenus()
        {
            var result = await _service.GetMenusAsync();
            return Ok(new { success = true, message = "Menus fetched successfully.", data = result });
        }

        // ---------------- Role Menu Function Permissions ----------------

        [HttpPost("role-menu-permission")]
        public async Task<IActionResult> CreateRoleMenuPermission([FromBody] RoleMenuFunctionPermissionDto dto)
        {
            if (dto.RoleId <= 0 || string.IsNullOrWhiteSpace(dto.PermissionKey))
                return BadRequest(new { success = false, message = "RoleId and PermissionKey are required." });

            var result = await _service.CreateRoleMenuPermissionAsync(dto);
            if (!result)
                return StatusCode(500, new { success = false, message = "Failed to create role menu function permission." });

            return Ok(new { success = true, message = "Role menu function permission created successfully." });
        }

        [HttpGet("role-menu-permissions/{roleId:int}")]
        public async Task<IActionResult> GetRoleMenuPermissions(int roleId)
        {
            var result = await _service.GetRoleMenuPermissionsAsync(roleId);
            return Ok(new { success = true, message = "Role menu function permissions fetched successfully.", data = result });
        }





        [HttpPost("project-with-menus")]
        public async Task<IActionResult> CreateProjectWithMenus([FromBody] ProjectWithMenusDto dto)
        {
            if (dto.Project == null || string.IsNullOrWhiteSpace(dto.Project.Name))
                return BadRequest(new { success = false, message = "Project Name is required." });

            if (dto.Menus == null || dto.Menus.Count == 0)
                return BadRequest(new { success = false, message = "At least one menu is required." });

            var result = await _service.CreateProjectWithMenusAsync(dto);
            if (!result)
                return StatusCode(500, new { success = false, message = "Failed to create project with menus." });

            return Ok(new { success = true, message = "Project and menus created successfully." });
        }







     [HttpPut("project-with-menus/{id}")]
        public async Task<IActionResult> UpdateProjectWithMenus(int id, [FromBody] ProjectWithMenusDto dto) 
        {
            var result = await _service.UpdateProjectWithMenusAsync(id, dto);
            if (!result)
                return BadRequest("Failed to update project.");

            return Ok(new { message = "Project updated successfully" });
        }


    }
}
