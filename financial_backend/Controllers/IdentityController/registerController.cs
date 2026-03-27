using garmentsiq.IdentityModels;
using garmentsiq.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace garmentsiq.IdentityControllers
{
    [Route("api/v1/identity")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly UserRegistrationService _registrationService;
        private readonly ILogger<RegistrationController> _logger;

        public RegistrationController(UserRegistrationService registrationService, ILogger<RegistrationController> logger)
        {
            _registrationService = registrationService;
            _logger = logger;
        }

        // [HttpPost("register")]
        // public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        // {
        //     if (string.IsNullOrWhiteSpace(dto.UserCode) || string.IsNullOrWhiteSpace(dto.Password))
        //         return BadRequest(new { success = false, message = "UserCode and Password are required." });

        //     var result = await _registrationService.RegisterUserAsync(dto);

        //     if (!result)
        //         return StatusCode(500, new { success = false, message = "User registration failed." });

        //     return Ok(new { success = true, message = "User registered successfully." });
        // }



        [HttpPost("register")]
public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
{
    if (string.IsNullOrWhiteSpace(dto.UserCode) || string.IsNullOrWhiteSpace(dto.Password))
        return BadRequest(new { success = false, message = "UserCode and Password are required." });

    var (Success, Message) = await _registrationService.RegisterUserAsync(dto);

    if (!Success)
        return BadRequest(new { success = false, message = Message });

    return Ok(new { success = true, message = Message });
}


    
        [HttpGet("user")]
        public async Task<IActionResult> GetUserList(    [FromQuery] string? userType, [FromQuery] int role)
        {
            var result = await _registrationService.GetListOfUser(userType == null ? "" : userType , role);

            if (result == null)
                return StatusCode(500, new { success = false, message = "Failed to fetch users." });

            return Ok(new
            {
                success = true,
                message = "Users fetched successfully.",
                data = result
            });
        }

 

  [HttpGet("user/byproduct")]
        public async Task<IActionResult> GetUserListbyproduct(    [FromQuery] string? productCode)
        {

            var result = await _registrationService.GetListOfUserByProduct(productCode);

            if (result == null)
                return StatusCode(500, new { success = false, message = "Failed to fetch users." });

            return Ok(new
            {
                success = true,
                message = "Users fetched successfully.",
                data = result
            });
        }

 


                [HttpGet("users-by-project")]
                public async Task<IActionResult> GetUsersByProject(
                    [FromQuery] int projectId
                )
                {
                    if (projectId <= 0)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Invalid project id."
                        });
                    }

                    var result = await _registrationService
                        .GetUsersByProjectId(projectId);

                    return Ok(new
                    {
                        success = true,
                        message = "Users fetched successfully.",
                        data = result
                    });
                }



        [HttpDelete("user/{userCode}")]
        public async Task<IActionResult> DeleteUser(string userCode)
        {
            var result = await _registrationService.DeleteUserByCodeAsync(userCode);

            if (result)
            {
                return Ok(new { message = $"User '{userCode}' deleted successfully." });
            }
            else
            {
                return NotFound(new { message = $"User with code '{userCode}' not found or could not be deleted." });
            }
        }


        // [HttpPut("user")]
        // public async Task<IActionResult> EditUser([FromBody] UserEditDto dto)
        // {
        //     var result = await _registrationService.UpdateUserAsync(dto);

        //     if (result)
        //         return Ok(new { success = true, message = $"User '{dto.UserCode}' updated successfully." });
        //     else
        //         return NotFound(new { success = false, message = $"User '{dto.UserCode}' not found or could not be updated." });
        // }

[HttpPut("user")]
public async Task<IActionResult> EditUser([FromBody] UserEditDto dto)
{
    var (success, message) = await _registrationService.UpdateUserAsync(dto);

    return Ok(new { success, message });
}

  
    }
}
 