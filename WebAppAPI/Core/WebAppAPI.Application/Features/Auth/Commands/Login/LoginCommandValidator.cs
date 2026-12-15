using FluentValidation;

namespace WebAppAPI.Application.Features.Auth.Commands.Login
{
    public sealed class LoginCommandValidator : AbstractValidator<LoginCommandRequest>
    {
        public LoginCommandValidator()
        {
            RuleFor(request => request.UsernameOrEmail).NotEmpty();
            RuleFor(request => request.Password).NotEmpty();
        }
    }
}
