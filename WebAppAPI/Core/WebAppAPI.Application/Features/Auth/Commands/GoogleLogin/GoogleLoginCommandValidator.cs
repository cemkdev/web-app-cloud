using FluentValidation;

namespace WebAppAPI.Application.Features.Auth.Commands.GoogleLogin
{
    public sealed class GoogleLoginCommandValidator : AbstractValidator<GoogleLoginCommandRequest>
    {
        public GoogleLoginCommandValidator()
        {
            RuleFor(request => request.IdToken).NotEmpty();
        }
    }
}
