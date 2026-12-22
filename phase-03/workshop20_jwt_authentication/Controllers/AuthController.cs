using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop20_jwt_authentication.Dtos.Auth;
using workshop20_jwt_authentication.Services;
using workshop20_jwt_authentication.Services.Results;

namespace workshop20_jwt_authentication.Controllers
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

        [HttpPost()]
        public async Task<ActionResult<AuthResponse>> Register(
            [FromBody] RegisterAuthRequest request
        )
        {
            var result = await _authService.RegisterAsync(request);
            if (result is null)
            {
                ModelState.AddModelError(nameof(request.Username), "Username already exits");
                return ValidationProblem(ModelState);
            }

            return Created(string.Empty, result);
        }

        [HttpPost]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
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
            // TODO: อ่าน UserId จาก Claims
            var userId = User.FindFirst("sub")?.Value;

            // TODO: อ่าน Username จาก Identity
            var username = User.Identity?.Name;

            // TODO: ส่งข้อมูลกลับ
            return Ok(new
            {
                userId,
                username
            });
        }
    }
}
