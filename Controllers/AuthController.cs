using Microsoft.AspNetCore.Mvc;
using SmartCRM.Api.DtoModels;
using SmartCRM.Api.Services;

namespace SmartCRM.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthController(UserService userService)
        {
            _userService = userService;
        }

        // ✅ Step 1: Send OTP
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] EmailDto dto)
        {
            var response = await _userService.SendOtp(dto.Email);
            return Ok(response);
        }

        // ✅ Step 1: Verify OTP
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var response = await _userService.VerifyOtp(dto.Email, dto.Otp);
            return Ok(response);
        }

        // ✅ Step 2: Register User
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var response = await _userService.RegisterUser(dto);
            return Ok(response);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var response = await _userService.Login(dto);

            if (!response.Success)
                return Unauthorized(response);

            return Ok(response);
        }
    }
}