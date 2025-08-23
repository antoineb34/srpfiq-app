using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.DTO.Users;

namespace SRPFIQ_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<UserRolesDTO>>> GetUserRoles()
        {
            var roles = await _userService.GetUserRoles();
            return Ok(roles);
        }

        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult<UserDTO>> Create([FromBody] UserCreateDTO userDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdUser = await _userService.CreateAsync(userDto);

            return CreatedAtAction(nameof(GetAll), new { id = createdUser.Id }, createdUser);
        }


    }
}
