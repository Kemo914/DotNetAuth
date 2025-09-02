using DotNetAuth.Domain.Contracts;
using DotNetAuth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace DotNetAuth.Controllers
{
    [Route("api/")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRegistestrationRequest request)
        {
            var response = await _userService.RegisterAsync(request);
            return Ok(response);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest request)
        {
            var response = await _userService.LoginAsync(request);
            return Ok(response);
        }

        //Get user by id.
        [HttpGet("user/{id}")]
        [Authorize]
        public async Task<IActionResult> GetById( Guid id)
        {
            var response = await _userService.GetByIdAsync(id);
            return Ok(response);
        }

        //Refresh token
        [HttpPost("refresh-token")]
        [Authorize]
        public async Task<IActionResult> RefreshToken([FromBody] RefressTokenRequest request)
        {
            var response = await _userService.RefreshTokenAsync(request);
            return Ok(response);
        }

        //Revoke Refresh Token
        [HttpPost("revoke-refresh-token")]
        [Authorize]
        public async Task <IActionResult> RevokeRefreshToken([FromBody] RefressTokenRequest request)
        {
            var response = await _userService.RevokeRefreshToken(request);
            if (response != null && response.Message  == "Refresh token revoked succesfully")
            {
                return Ok(response);
            }
            return BadRequest();
        }

        //Get current user
        [HttpGet("current-user")]
        [Authorize]
        public async Task <IActionResult> GetCurrentUser()
        {
            var response = await _userService.GetCurrentUserAsync();
            return Ok(response);
        }

    }
}
