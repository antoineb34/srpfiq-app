using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.DTO.Users;
using Microsoft.AspNetCore.Authorization;

namespace SRPFIQ_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;

        // GET: api/Users
        [Authorize(Roles = "1,2,5")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? active, CancellationToken ct)
        {
            var users = await _userService.GetAllAsync(active, ct);
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<UserDTO>> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user is null) return NotFound();
            return Ok(user);
        }

        [HttpGet("exist/{courriel}")]
        [Authorize]
        public async Task<IActionResult> GetByCourriel(string courriel)
        {
            var user = await _userService.GetByCourrielAsync(courriel);
            return Ok(user);
        }

        // GET: api/Users
        [Authorize(Roles = "5")]
        [HttpGet("Assigned/{requestStatus}")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetActualAssignedUsersAsync(string requestStatus)
        {
            var users = await _userService.GetAllAssignedAsync(requestStatus);
            return Ok(users);
        }

        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<UserRolesDTO>>> GetUserRoles()
        {
            var roles = await _userService.GetUserRoles();
            return Ok(roles);
        }

        // POST: api/Users
        [Authorize(Roles = "5")]
        [HttpPost]
        public async Task<ActionResult<UserDTO>> Create([FromBody] UserCreateDTO userDto, CancellationToken ct)
        {
            var createdUser = await _userService.CreateAsync(userDto, ct);

            return CreatedAtAction(nameof(GetAll), new { id = createdUser.Id }, createdUser);
        }

        [Authorize(Roles = "5")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserDTO>> Update(int id, [FromBody] UserUpdateDTO dto)
        {
            try
            {
                var updated = await _userService.UpdateAsync(id, dto);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [Authorize(Roles = "5")]
        [Authorize(Roles = "5")]
        [HttpPatch("{id:int}/activate")]
        public async Task<IActionResult> Activate(int id)
        {
            var ok = await _userService.ActivateAsync(id);
            return ok ? NoContent() : NotFound();
        }

        [Authorize(Roles = "5")]
        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var ok = await _userService.DeactivateAsync(id);
            return ok ? NoContent() : NotFound();
        }

        [Authorize(Roles = "5")]
        [HttpPatch("{id:int}/reinitialiser")]
        public async Task<IActionResult> ReinitialiserMotDePasse(int id)
        {
            var motDePasse = await _userService.ReinitialiserMotDePasseAsync(id);
            return Ok(new { motDePasse });
        }

        [HttpPatch("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDTO dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.ResetToken) || string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest();

            var ok = await _userService.ChangePasswordAsync(dto.ResetToken, dto.NewPassword);
            return ok switch
            {
                "user_not_found" => NotFound(new { code = ok, message = "Utilisateur introuvable." }),
                "password_unchanged" => BadRequest(new { code = ok, message = "Mot de passe identique." }),
                "invalid_reset_token" => Unauthorized(new { code = ok, message = "Jeton invalide ou expiré." }),
                "success" => NoContent(),
                _ => StatusCode(500, new { code = "unexpected_error", message = "Erreur inconnue." })
            };
        }
    }
}
