using Application.Abstractions;
using Application.DTO.AdminDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TournamentsApi.Controllers
{
    [ApiController]
    [Route("admin/users")]
    [Authorize(Roles = "admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IAdminService _admin;

        public AdminUsersController(IAdminService admin)
        {
            _admin = admin;
        }

        [HttpDelete("{uuid}")]
        public async Task<IActionResult> GetUsers(Guid uuid)
        {
            return Ok(await _admin.DeleteUserByUuid(uuid));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
        {
            var user = await _admin.CreateUserAsync(req);
            if(user != null)
            return Ok(true);

            return BadRequest();
        }
    }

}
