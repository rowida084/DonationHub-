using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.Login
{
    public record LoginCommand(string Email, string Password) : IRequest<ResultOfT<LoginResponse>>;
 
}
