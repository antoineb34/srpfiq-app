using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost("login")]
        public async Task<ActionResult<UserLoginResponseDTO>> Login([FromBody] UserLoginRequestDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var loginResponse = await _authService.LoginAsync(loginDto);

            if (loginResponse == null)
                return Unauthorized("Invalid username or password.");

            return Ok(loginResponse);
        }
    }
}
