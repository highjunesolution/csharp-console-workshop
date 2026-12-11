using workshop19_authentication_fundamentals.Dtos.Auth;
using Microsoft.AspNetCore.Mvc;
using workshop19_authentication_fundamentals.Services;
using workshop19_authentication_fundamentals.Services.Results;

namespace workshop19_authentication_fundamentals.Controllers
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
            if(result is null)
            {
                return Conflict();
            }


            return Created(string.Empty, result);

        }

        [HttpPost]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if(result.Status != LoginAuthStatus.Success)
            {
                return Unauthorized();
            }

            return Ok(result.AuthResponse);

        }
    }
}
