using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SignUp.Api.DTOs;
using SignUp.Application.Servicies.IService;

namespace SignUp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        public UserController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] CompanyRegistrationDto dto)
        {
            var (succeeded, message, otp) = await _companyService.RegisterCompanyAsync(dto);

            if (!succeeded)
            {
                return BadRequest(new { message });
            }

            return Ok(new { message, otp });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerificationDto dto)
        {
            var (succeeded, message) = await _companyService.VerifyOtpAsync(dto);

            if (!succeeded)
            {
                return BadRequest(new { message });
            }

            return Ok(new { message });
        }

        [HttpPost("set-password")]
        public async Task<IActionResult> SetPassword([FromBody] SetPasswordDto dto)
        {
            var (succeeded, message) = await _companyService.SetPasswordAsync(dto);

            if (!succeeded)
            {
                return BadRequest(new { message });
            }

            return Ok(new { message });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _companyService.LoginAsync(dto);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(result);
        }
    }
}
