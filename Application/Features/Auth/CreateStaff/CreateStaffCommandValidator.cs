using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.CreateStaff
{
    public class CreateStaffCommandValidator  : AbstractValidator<CreateStaffCommand>
    {
        public CreateStaffCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty();

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty();

            RuleFor(x => x.Role)
                .NotEmpty();

            RuleFor(x => x.PreferredLanguage)
                .Must(x => x == "en" || x == "ar");
        }
    }
}
