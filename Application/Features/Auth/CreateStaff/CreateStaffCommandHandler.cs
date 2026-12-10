using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;

namespace Application.Features.Auth.CreateStaff
{
    public class CreateStaffCommandHandler : IRequestHandler<CreateStaffCommand, Result>
    {
        private readonly IAdminService _adminService;

        public CreateStaffCommandHandler(IAdminService adminService)
        {
            _adminService = adminService;
        }

        public Task<Result> Handle(CreateStaffCommand request,CancellationToken cancellationToken)
        {
            return _adminService.CreateStaffAsync(new CreateStaffRequest
            {
                FullName = request.FullName,
                Email = request.Email,
                Password = request.Password,
                Role = request.Role,
                PreferredLanguage = request.PreferredLanguage
            },cancellationToken);
        }
    }
}
