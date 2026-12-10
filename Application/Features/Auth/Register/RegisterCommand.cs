using Application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.Register
{
    public record RegisterCommand(string FullName, string Email, string Password
        , string PreferredLanguage = "en") : IRequest<Result>;
    
}
