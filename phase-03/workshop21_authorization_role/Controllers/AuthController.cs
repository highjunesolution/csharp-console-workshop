using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop21_authorization_role.Dtos.Auth;
using workshop21_authorization_role.Services.Auth;
using workshop21_authorization_role.Services.Results;

namespace workshop21_authorization_role.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterAuthRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            if (result is null)
            {
                ModelState.AddModelError(nameof(request.Username), "Username already exists");
                return ValidationProblem(ModelState);
            }

            return Created(string.Empty, result);
        }

        [HttpPost]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginAuthRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (result.Status != LoginAuthStatus.Success)
            {
                return Unauthorized();
            }

            return Ok(result.User);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Me()
        {
            var userId = User.FindFirst("sub")?.Value;
            var username = User.Identity?.Name;

            var role = User.FindFirst("role")?.Value;
            var permissions = User.FindAll("permission").Select(c=>c.Value).ToArray();

            return Ok(new { userId, username, role, permissions });
        }
    }
}
