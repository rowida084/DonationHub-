using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.Login
{
    public class LoginCommandHandler :IRequestHandler<LoginCommand,ResultOfT<LoginResponse>>
    {
        private readonly IAuthService _authService;
        public LoginCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ResultOfT<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            return await _authService.LoginAsync(new LoginRequest
            {
                Password = request.Password,
                Email = request.Email
            },cancellationToken);
        }
    }
}
