using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using Domain.Constatnts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/admin")]
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("staff")]
        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequest request)
        {
            Result result = await _adminService.CreateStaffAsync(request);

            if (result.Success)
            {
                return StatusCode(StatusCodes.Status201Created);
            }
           
            return result.ErrorCode switch
            {   "Auth.WeakPassword" => BadRequest(new { error = result.ErrorCode }),

                "Auth.InvalidRequest" => BadRequest(new { error = result.ErrorCode }),

                "Auth.InvalidStaffRole" => BadRequest(new { error = result.ErrorCode }),

                "Auth.InvalidPreferredLanguage" => BadRequest(new { error = result.ErrorCode }),

                "Auth.EmailAlreadyExists" => Conflict(new { error = result.ErrorCode }),

                "Auth.InvalidEmail" => BadRequest(new { error = result.ErrorCode }),

                "Auth.StaffCreationFailed" => StatusCode(StatusCodes.Status500InternalServerError,
                   new { error = result.ErrorCode }),

                "Auth.RoleAssignmentFailed" => StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = result.ErrorCode }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
