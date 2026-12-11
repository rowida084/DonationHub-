using Api.Extensions;
using Application.Common;
using Application.Features.Auth.CreateStaff;
using Domain.Constatnts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/admin")]
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class AdminController : ControllerBase
    {
        // private readonly IAdminService _adminService;
        private readonly IMediator _mediator;
        public AdminController(IMediator mediator)
        {
            // _adminService = adminService;
            _mediator = mediator;
        }

        [HttpPost("staff")]
        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffCommand request, CancellationToken ct)
        {
            Result result = await _mediator.Send(request, ct);

            if (result.Success)
            {
                return StatusCode(StatusCodes.Status201Created);
            }

            return this.ToProblemDetails(result.Error!);
        }
    }
}
