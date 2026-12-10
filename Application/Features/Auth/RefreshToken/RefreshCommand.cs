using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.RefreshToken
{
    public record RefreshCommand(string refreshToken) : IRequest<ResultOfT<LoginResponse>>;
    
}
