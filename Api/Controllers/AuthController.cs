using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
//using Microsoft.Identity.Client.NativeInterop;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
       public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            Result result= await _authService.RegisterAsync(request);
            if(result.Success)
            {
                return StatusCode(StatusCodes.Status201Created);
            }
            else
            {
                if (result.ErrorCode == "Auth.EmailAlreadyExists")
                {
                    return Conflict(new { error = result.ErrorCode });
                }

                return BadRequest(new { error = result.ErrorCode });
            }
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]LoginRequest request)
        {
             ResultOfT < LoginResponse > result = await _authService.LoginAsync(request);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            else
            {
                if (result.ErrorCode == "Auth.InvalidCredentials")
                    return Unauthorized(new { error = result.ErrorCode });
                else if (result.ErrorCode == "Auth.AccountDeactivated")
                    return StatusCode(StatusCodes.Status403Forbidden);
                return BadRequest(new { error = result.ErrorCode });
            }
        }
        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshRequest request)
        {
            ResultOfT < LoginResponse > result= await _authService.RefreshAsync(request);
            if(result.Success)
            {
                return Ok(result.Data);
            }
            else
            {
                if (result.ErrorCode == "Auth.RefreshTokenInvalid")
                {
                    return Unauthorized(new { error = result.ErrorCode });
                }
                else if (result.ErrorCode == "Auth.AccountDeactivated")
                {
                    return StatusCode(StatusCodes.Status403Forbidden,
                        new { error = result.ErrorCode });
                }

                return BadRequest(new { error = result.ErrorCode });
            }
        }
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshRequest request)
        {
            string? userIdString = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if ((userIdString == null) || !(Guid.TryParse(userIdString, out Guid userId)))
            {
                return Unauthorized();
            }
            
            Result result=await _authService.LogoutAsync(request, userId);
            if (result.Success)
            {
                return Ok();
            }
            else
            {
                if(result.ErrorCode == "Auth.RefreshTokenInvalid")
                {
                    return Unauthorized(new {error=result.ErrorCode});
                }
                return BadRequest(new { error = result.ErrorCode });
            }
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            string? userIdString = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid.TryParse(userIdString, out Guid userId);
            if (userId == Guid.Empty)
            {
                return Unauthorized();
            }
          ResultOfT<CurrentUserResponse> result =await _authService.GetCurrentUserAsync(userId);
            if(result.Success)
            {
                  return Ok(result.Data);
            }
            return result.ErrorCode switch
            {
                "Auth.UserNotFound" => NotFound(new { error = result.ErrorCode }),
                "Auth.InvalidUserId" => BadRequest(new { error = result.ErrorCode }),
                _ => StatusCode(500)
            };
        }

    }
}
