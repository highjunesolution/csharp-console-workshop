using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop20_jwt_authentication.Dtos.Auth;
using workshop20_jwt_authentication.Services;
using workshop20_jwt_authentication.Services.Results;

namespace workshop20_jwt_authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [Route("[action]")]
        [HttpPost()]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterAuthRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            if(result is null)
            {
                ModelState.AddModelError(nameof(request.Username), "Username already exits");
                return ValidationProblem(ModelState);
            }

            return Created(string.Empty, result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if(result.Status != LoginAuthStatus.Success)
            {
                return Unauthorized();
            }

            return Ok(result.User);
        }
    }
}
