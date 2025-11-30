using Application.Abstractions;
using Application.DTO.ProfileDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TournamentsApi.Controllers
{
    [ApiController]
    [Route("profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IUserService _users;
        private readonly IWebHostEnvironment _env;

        public ProfileController(IUserService users, IWebHostEnvironment env)
        {
            _users = users;
            _env = env;
        }

        [HttpGet("")]
        public async Task<IActionResult> Get()
        {
            var userId = Guid.Parse(User.FindFirst("userId").Value);
            return Ok(await _users.GetProfileAsync(userId));
        }

        [HttpPatch("name")]
        public async Task<IActionResult> UpdateName([FromBody] UpdateNameRequest req)
        {
            var userId = Guid.Parse(User.FindFirst("userId").Value);
            await _users.UpdateNameAsync(userId, req.Name);
            return Ok();
        }

        [HttpPatch("avatar")]
        public async Task<IActionResult> UpdateAvatar(IFormFile file)
        {
            var userId = Guid.Parse(User.FindFirst("userId").Value);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var path = Path.Combine(_env.WebRootPath, "avatars", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
                await file.CopyToAsync(stream);

            await _users.UpdateAvatarAsync(userId, "/avatars/" + fileName);

            return Ok();
        }
    }

}
