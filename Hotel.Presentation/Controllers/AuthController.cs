using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using AutoMapper;
using Hotel.Presentation.Helpers;
using Hotel.Presentation.ViewModels.Account;
using Hotel.Services.Dtos.Account;
using Hotel.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController(IAccountServices accountServices, IMapper mapper) : ControllerBase
    {
        /// <summary>Signs a user in and returns the access token plus the role the token carries.</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestViewModel request)
        {
            var result = await accountServices.LoginAsync(mapper.Map<LoginRequestDto>(request));
            if (!result.IsSuccess)
                return Problem(statusCode: StatusCodes.Status401Unauthorized,
                    title: "Sign in failed",
                    detail: "The email or the password is not correct.");

            return Ok(mapper.Map<UserResponseViewModel>(result.Data));
        }

        /// <summary>Creates a guest account. Staff and admin accounts are made by an admin, never by the public.</summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequestViewModel request)
        {
            var result = await accountServices.RegisterAsync(mapper.Map<RegisterRequestDto>(request));
            if (!result.IsSuccess) return ApiResults.From(this, result);
            return StatusCode(StatusCodes.Status201Created, mapper.Map<UserResponseViewModel>(result.Data));
        }

        /// <summary>The signed in user, read from the token, so a page can greet them and pick its menu.</summary>
        [HttpGet("me")]
        [Authorize]
        public IActionResult Me() => Ok(new
        {
            id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            name = User.FindFirstValue(ClaimTypes.GivenName),
            email = User.FindFirstValue(ClaimTypes.Email),
            roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray()
        });
    }
}
