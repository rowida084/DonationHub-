using Application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.CreateStaff
{
    public record CreateStaffCommand(
      string FullName,
      string Email,
      string Password,
      string Role,
      string PreferredLanguage = "en"
  ) : IRequest<Result>;
}
