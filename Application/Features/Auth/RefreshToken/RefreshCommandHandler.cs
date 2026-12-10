using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.RefreshToken
{
    public class RefreshCommandHandler : IRequestHandler<RefreshCommand,ResultOfT<LoginResponse>>
    {
        private readonly IAuthService _authService;
        public RefreshCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public Task<ResultOfT<LoginResponse>> Handle(RefreshCommand request, CancellationToken cancellationToken)
        {
            return _authService.RefreshAsync(new RefreshRequest { RefreshToken = request.refreshToken },cancellationToken);
        }
    }
}
