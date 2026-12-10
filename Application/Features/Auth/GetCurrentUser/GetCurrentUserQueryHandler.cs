using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.GetCurrentUser
{
    public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, ResultOfT<CurrentUserResponse>>
    {
        private readonly IAuthService _authService;

        public GetCurrentUserQueryHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public Task<ResultOfT<CurrentUserResponse>> Handle(
            GetCurrentUserQuery request,
            CancellationToken cancellationToken)
        {
            return _authService.GetCurrentUserAsync(request.UserId,cancellationToken);
        }
    }
}
