using Application.Abstractions.Services;
using Application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.Logout
{
    public class LogoutCommandHandler :IRequestHandler<LogoutCommand,Result>
    {
        private readonly IAuthService _authService;
        public LogoutCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            return await _authService.LogoutAsync(new DTOs.RefreshRequest { RefreshToken = request.RefreshToken },request.UserID,cancellationToken);
        }
    }
}
