using System.Net;
using System.Net.Mail;
using garmentsiq.Models;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace garmentsiq.Controllers
{
    [Route("api/v1/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly LoginService _loginService;
        private readonly ILogger<AuthController> _logger;

        private readonly IMailService _mailService;

        private readonly IMemoryCache _cache;
        private readonly IConfiguration _config;

        public AuthController(LoginService loginService, ILogger<AuthController> logger, IMemoryCache cache, IConfiguration config, IMailService mailService)
        {
            _loginService = loginService;
            _logger = logger;
            _cache = cache;
            _config = config;
            _mailService = mailService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Dictionary<string, string> loginData)
        {
            _logger.LogInformation("Login attempt received.", loginData);
            if (loginData == null || !loginData.ContainsKey("usercode") || !loginData.ContainsKey("password") || !loginData.ContainsKey("projectId"))
            {
                return BadRequest(new { success = false, message = "User code, password, and project ID are required." });
            }

            string userCode = loginData["usercode"];
            string password = loginData["password"];
            int projectId = int.Parse(loginData["projectId"]);

            try
            {

                var user = await _loginService.AuthenticateUserAsync(userCode, password, projectId);

                if (user == null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Login unsuccessful.",
                        result = '0'
                    });
                }

                // Login successful. The 'result' is now a strongly-typed object.
                return Ok(new
                {
                    success = true,
                    message = "Login successful.",
                    result = user
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the login process for user: {UserCode}", userCode);
                return StatusCode(500, new { success = false, message = "An internal server error occurred." });
            }
        }






      [HttpPost("refresh-login")]
        public async Task<IActionResult> RefreshLogin([FromBody] Dictionary<string, string> loginData)
        {
            _logger.LogInformation("Login attempt received.", loginData);
            if (loginData == null || !loginData.ContainsKey("usercode") || !loginData.ContainsKey("password") || !loginData.ContainsKey("projectId"))
            {
                return BadRequest(new { success = false, message = "User code, password, and project ID are required." });
            }

            string userCode = loginData["usercode"];
            string password = loginData["password"];
            int projectId = int.Parse(loginData["projectId"]);

            try
            {

                var user = await _loginService.AuthenticateMEUserAsync(userCode, password, projectId);

                if (user == null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Login unsuccessful.",
                        result = '0'
                    });
                }

                // Login successful. The 'result' is now a strongly-typed object.
                return Ok(new
                {
                    success = true,
                    message = "Login successful.",
                    result = user
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the login process for user: {UserCode}", userCode);
                return StatusCode(500, new { success = false, message = "An internal server error occurred." });
            }
        }


        //    [HttpPost("send-otp")]
        //         public async Task<IActionResult> SendOtp([FromBody] Dictionary<string, string> request)
        //         {
        //             if (!request.ContainsKey("email") || string.IsNullOrEmpty(request["email"]))
        //                 return BadRequest(new { success = false, message = "Email is required." });

        //             string email = request["email"];

        //             try
        //             {
        //                 // Check if email exists
        //                 var user = await _loginService.GetUserByEmailAsync(email);
        //                 if (user == null)
        //                     return Ok(new { success = false, message = "Email not registered." });

        //                 // Generate OTP
        //                 var random = new Random();
        //                 string otp = random.Next(1000, 9999).ToString();
        //                 _cache.Set($"OTP_{email}", otp, TimeSpan.FromHours(1));
        //                 await SendEmailAsync(email, "Your OTP Code", $"Your OTP code is: {otp}");

        //                 return Ok(new { success = true, message = "OTP sent successfully." });
        //             }
        //             catch (Exception ex)
        //             {
        //                 _logger.LogError(ex, "Error sending OTP to {Email}", email);
        //                 return StatusCode(500, new { success = false, message = "Error sending OTP." });
        //             }
        //         }




        // [HttpPost("send-otp")]
        // public async Task<IActionResult> SendOtp([FromBody] Dictionary<string, string> request)
        // {
        //     if (!request.ContainsKey("email") || string.IsNullOrEmpty(request["email"]))
        //         return BadRequest(new { success = false, message = "Email is required." });

        //     string email = request["email"];

        //     try
        //     {
        //         // Check if email exists
        //         var user = await _loginService.GetUserByEmailAsync(email);
        //         if (user == null)
        //             return Ok(new { success = false, message = "Email not registered." });

        //         // Generate 4-digit OTP
        //         var random = new Random();
        //         string otp = random.Next(1000, 9999).ToString();

        //         // Cache OTP for 1 hour
        //         _cache.Set($"OTP_{email}", otp, TimeSpan.FromHours(1));

        //         string htmlBody = $@"
        //                     Hello {user.FullName},
        //                     We received a request to reset your password. Use the OTP  to proceed : {otp}
        //                     This OTP is valid for 1 hour. Please do not share it with anyone.
        //                     If you did not request a password reset, please ignore this email.
        //                     ERP Team ";

        //         // Send OTP email
        //         await SendEmailAsync(email, "AGDLERP Account Password Reset OTP", htmlBody);

        //         return Ok(new { success = true, message = "OTP sent successfully. Please check your inbox." });
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error sending OTP to {Email}", email);
        //         return StatusCode(500, new { success = false, message = "Error sending OTP." });
        //     }
        // }







 






        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] Dictionary<string, string> request)
        {
            if (!request.TryGetValue("email", out var email) || string.IsNullOrWhiteSpace(email))
                return BadRequest(new { success = false, message = "Email is required." });

            try 
            {
                var user = await _loginService.GetUserByEmailAsync(email);
                if (user == null)
                    return Ok(new { success = false, message = "Email not registered." });

                // Generate 4-digit OTP
                string otp = Random.Shared.Next(1000, 9999).ToString();
                _cache.Set($"OTP_{email}", otp, TimeSpan.FromHours(1));

                string htmlBody = $@"
                    Hello {user.FullName},<br/><br/>
                    We received a request to reset your password.<br/>
                    <strong>Your OTP:</strong> {otp}<br/><br/>
                    This OTP is valid for 1 hour. Please do not share it with anyone.<br/>
                    If you did not request this, please ignore this email.<br/><br/>
                    ERP Team
                ";

                
                await _mailService.SendEmailAsync(
                    email,
                    "Unifill ERP Account Password Reset OTP",
                    htmlBody 
                );

                return Ok(new { success = true, message = "OTP sent successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending OTP to {Email}", email);
                return StatusCode(500, new { success = false, message = "Error sending OTP." });
            }
        }
 
 
 
 
  
 
 
        [HttpPost("validate-otp")]
        public IActionResult ValidateOtp([FromBody] Dictionary<string, string> request)
        {
            if (!request.ContainsKey("email") || !request.ContainsKey("otp"))
                return BadRequest(new { success = false, message = "Email and OTP are required." });

            string email = request["email"];
            string otp = request["otp"];

            if (_cache.TryGetValue($"OTP_{email}", out string? cachedOtp) && cachedOtp == otp)
            {
                _cache.Remove($"OTP_{email}");
                return Ok(new { success = true, message = "OTP validated successfully." });
            }

            return Ok(new { success = false, message = "Invalid OTP." });
        }




        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] Dictionary<string, string> request)
        {
            if (!request.ContainsKey("email") || !request.ContainsKey("newPassword"))
                return BadRequest(new { success = false, message = "Email and new password are required." });

            string email = request["email"];
            string newPassword = request["newPassword"];

            try
            {
                var user = await _loginService.GetUserByEmailAsync(email);
                if (user == null)
                    return Ok(new { success = false, message = "Email not registered." });

                // Update password
                await _loginService.UpdateUserPasswordAsync(email, newPassword);

                return Ok(new { success = true, message = "Password updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password for {Email}", email);
                return StatusCode(500, new { success = false, message = "Error resetting password." });
            }
        }

        // private async Task SendEmailAsync(string toEmail, string subject, string body)
        // {
        //     var smtpHost = _config["Email:SmtpHost"];
        //     var smtpPort = int.Parse(_config["Email:SmtpPort"] ?? "587");
        //     var smtpUser = _config["Email:Username"];
        //     var smtpPass = _config["Email:Password"];
        //     var fromEmail = _config["Email:From"];

        //     using var client = new SmtpClient(smtpHost, smtpPort)
        //     {
        //         Credentials = new NetworkCredential(smtpUser, smtpPass),
        //         EnableSsl = true
        //     };

        //     var mailMessage = new MailMessage(fromEmail ?? "", toEmail, subject, body);
        //     await client.SendMailAsync(mailMessage); 
        // }
    }
}