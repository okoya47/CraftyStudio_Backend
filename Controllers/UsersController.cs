using API_CRAFTISTIC.Helpers;
using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;
using API_CRAFTISTIC.Repositories;
using API_CRAFTISTIC.UtilityService;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace API_CRAFTISTIC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public UsersController(IUserRepository userRepository, IEmailService emailService)
        {
            this._userRepository = userRepository;
            this._emailService = emailService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Users userObj)
        {
            if (userObj == null)
            {
                return BadRequest(new { message = "Invalid user data." });
            }

            try
            {
                var pass = CheckPasswordStrength(userObj.password);

                if (!string.IsNullOrEmpty(pass))
                {
                    return Unauthorized(new { message = pass });
                }

                var userMessage = await _userRepository.RegisterAsync(userObj);
                
                if (userMessage == "Email Already exists!" || userMessage == "Username Already exist!")
                {
                    return Unauthorized(new { message = userMessage });
                }

                return Ok(new { message = userMessage });
            }
            catch (Exception ex)
            {
                // Log exception (ex) here if logging is set up
                return StatusCode(500, new { message = "An error occurred during registration.", details = ex.Message });
            }
        }

        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] Users authRequest)
        {
            if (authRequest == null || string.IsNullOrEmpty(authRequest.email) || string.IsNullOrEmpty(authRequest.password))
            {
                return BadRequest(new { message = "Username and password are required." });
            }

            try
            {
                var userCheck = await _userRepository.AuthenticateAsync(authRequest.email, authRequest.password);

                 if (userCheck.Message == "User not found." || userCheck.Message == "Invalid credentials.")
                {
                    return Unauthorized(new { message = userCheck.Message });
                }


                return Ok( userCheck); 
            }
            catch (Exception ex)
            {
                // Log exception (ex) here if logging is set up
                return StatusCode(500, new { message = "An error occurred during authentication.", details = ex.Message });
            }
        }
        
        [HttpGet("Users")]
        public async Task<ActionResult<List<object>>> GetAllUsers()
        {
            var users = await _userRepository.GetUsersAsync();
            return Ok(users);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(TokenAPIDto tokenAPIDto)
        {
            if (tokenAPIDto == null)
            {
                return BadRequest("Invalid Client Request");
            }

            var result = await _userRepository.GetRefreshToken(tokenAPIDto);

            if (result is string)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("send-reset-email/{email}")]
        public async Task<IActionResult> SendMail(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);

            if (user == null)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = "Email does not exist!"
                });
            }
            var tokenBytes = RandomNumberGenerator.GetBytes(64);
            var emailToken = Convert.ToBase64String(tokenBytes);

            user.resetPasswordToken = emailToken;
            user.resetPasswordTime = DateTime.Now.AddMinutes(15);

            var emailModel = new EmailModel(email, "Reset Email!!", EmailBody.EmailStringBody(email, emailToken));

            await _emailService.SendEmailAsync(emailModel);

            await _userRepository.UpdateUserAsync(user);

            return Ok(new
            {
                StatusCode = 200,
                Message = "Message Sent!"
            });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            var newToken = resetPasswordDto.EmailToken.Replace(" ", "+");
            var user = await _userRepository.GetUserByEmailAsync(resetPasswordDto.Email);
           
            if (user == null)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = "User does not exist!"
                });
            }

            var tokenCode = resetPasswordDto.EmailToken;
            DateTime emailTokenExpiry = user.resetPasswordTime;

            if (emailTokenExpiry < DateTime.Now || tokenCode != resetPasswordDto.EmailToken)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Invalid Reset link"
                });
            }

            user.password = passwordHasher.HashPassword(resetPasswordDto.Password);

            await _userRepository.UpdateUserAsync(user);

            return Ok(new
            {
                StatusCode = 200,
                Message = "Password reset is successful"
            });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Code))
                return BadRequest(new { message = "Email and code are required" });

            var result = await _userRepository.VerifyEmailOtpAsync(dto.Email, dto.Code);

            if (result.AccessToken != null)
                return Ok(result);

            return BadRequest(new { message = result.Message });
        }

        // UsersController.cs
        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp([FromBody] ResendOtpDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest(new { message = "Email is required" });

            var result = await _userRepository.ResendVerificationCodeAsync(dto.Email);

            if (result.Contains("not found") || result.Contains("already verified") || result.Contains("wait"))
                return BadRequest(new { message = result });

            return Ok(new { message = result });
        }

        [HttpPost("updateRole")]
        public async Task<IActionResult> UpdateRole([FromQuery] int userId, [FromQuery] string role)
        {
            if (string.IsNullOrWhiteSpace(role) || userId <= 0)
            {
                return BadRequest(new { message = "Invalid entries provided." });
            }

            var result = await _userRepository.UpdateRole(userId, role);

            if (result)
            {
                return Ok(new { message = "User role updated." });
            }
            return BadRequest(new { message = "Failed to update user role." });
        }

        [HttpPost("review")] 
        public async Task<IActionResult> SendMessage([FromBody] ContactMessageDto dto) 
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _userRepository.ContactUseAsync(dto);

            return Ok(new { success = true }); 
        }

        private string CheckPasswordStrength(string password)
        {
            StringBuilder sb = new StringBuilder();
            if (password.Length < 8)
                sb.Append("Maximum password length should be 8 characters." + Environment.NewLine);
            if (!(Regex.IsMatch(password, "[a-z]") && Regex.IsMatch(password, "[A-Z]") && Regex.IsMatch(password, "[0-9]")))
                sb.Append("Password should Alphanumeric." + Environment.NewLine);
            if (!Regex.IsMatch(password, "[!,\\],\\[, <, >, @, \\,', ?]"))
                sb.Append("The password should contain special characters.");
            return sb.ToString();
        }
    }
}
