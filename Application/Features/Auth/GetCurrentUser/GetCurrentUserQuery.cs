using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.GetCurrentUser
{
    public record GetCurrentUserQuery(Guid UserId)
        : IRequest<ResultOfT<CurrentUserResponse>>;
}
