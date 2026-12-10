using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand,Result>
    {
        private readonly IAuthService _authService;
        public RegisterCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            Result result = await _authService.RegisterAsync(
                new RegisterRequest
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    Password = request.Password,
                    PreferredLanguage = request.PreferredLanguage
                },cancellationToken);

           return result;

        }

       
    }
}
