using FluentValidation;

namespace Application.Features.Auth.Logout
{
    public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            RuleFor(x=>x.UserID).NotEmpty();
            RuleFor(x => x.RefreshToken).NotEmpty();
        }
    }
}
