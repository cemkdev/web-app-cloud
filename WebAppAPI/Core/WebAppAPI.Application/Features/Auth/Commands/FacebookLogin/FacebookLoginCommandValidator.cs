using FluentValidation;

namespace WebAppAPI.Application.Features.Auth.Commands.FacebookLogin
{
    public sealed class FacebookLoginCommandValidator : AbstractValidator<FacebookLoginCommandRequest>
    {
        public FacebookLoginCommandValidator()
        {
            RuleFor(request => request.AuthToken).NotEmpty();
        }
    }
}
