using Application.Abstractions;
using Application.DTO.AuthDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using LoginRequest = Application.DTO.AuthDto.LoginRequest;

namespace TournamentsApi.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _users;

        public AuthController(IUserService users)
        {
            _users = users;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var res = await _users.LoginAsync(req.Login, req.Password);
            return Ok(res);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest req)
        {
            var res = await _users.RefreshTokenAsync(req.RefreshToken);
            return Ok(res);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest req)
        {
            var userId = Guid.Parse(User.FindFirst("userId").Value);
            await _users.LogoutAsync(userId, req.RefreshToken);
            return Ok();
        }
    }

}
