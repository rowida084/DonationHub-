using Api.Extensions;
using Application.Common;
using Application.Features.Auth.DTOs;
using Application.Features.Auth.GetCurrentUser;
using Application.Features.Auth.Login;
using Application.Features.Auth.Logout;
using Application.Features.Auth.RefreshToken;
using Application.Features.Auth.Register;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
//using Microsoft.Identity.Client.NativeInterop;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        //private readonly IAuthService _authService;
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            // _authService = authService;
            _mediator = mediator;
        }
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand request, CancellationToken ct)
        {
            Result result = await _mediator.Send(request,ct);
            if (result.Success)
            {
                return StatusCode(StatusCodes.Status201Created);
            }
            else
            {
                if (result.Success)
                {
                    return Ok();
                }

                return StatusCode(
                    result.Error!.Type.ToStatusCode(),
                    new
                    {
                        error = result.Error.Code,
                        message = result.Error.Message,
                        errors = result.Error.Errors
                    }
                );
            }
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand request, CancellationToken ct)
        {
            ResultOfT<LoginResponse> result = await _mediator.Send(request,ct);
            if (result.Success)
            {
                return Ok(result.Data);
            }

            return StatusCode(
                result.Error!.Type.ToStatusCode(),
                new
                {
                    error = result.Error.Code,
                    message = result.Error.Message,
                    errors= result.Error.Errors
                }
            );
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshCommand request, CancellationToken ct)
        {
            ResultOfT<LoginResponse> result = await _mediator.Send(request, ct);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            else
            {
                return StatusCode(
                    result.Error!.Type.ToStatusCode(),
                    new
                    {
                        error = result.Error.Code,
                        message = result.Error.Message,
                        errors=result.Error.Errors
                    }
                );
            }
        }
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutCommand request, CancellationToken ct)
        {
            string? userIdString = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if ((userIdString == null) || !(Guid.TryParse(userIdString, out Guid userId)))
            {
                return Unauthorized();
            }

            Result result = await _mediator.Send(request with { UserID = userId }, ct);
            if (result.Success)
            {
                return Ok();
            }

            return StatusCode(
                result.Error!.Type.ToStatusCode(),
                new
                {
                    error = result.Error.Code,
                    message = result.Error.Message,
                    errors=result.Error.Errors
                }
            );
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
        {
            string? userIdString = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid.TryParse(userIdString, out Guid userId);
            if (userId == Guid.Empty)
            {
                return Unauthorized();
            }
            ResultOfT<CurrentUserResponse> result = await _mediator.Send(new GetCurrentUserQuery(userId), ct);
            if (result.Success)
            {
                return Ok(result.Data);
            }

            return StatusCode(
                result.Error!.Type.ToStatusCode(),
                new
                {
                    error = result.Error.Code,
                    message = result.Error.Message,
                    errors=result.Error.Errors
                }
            );
        }

        }
}
