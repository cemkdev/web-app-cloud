using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using WebAppAPI.Application.Helpers;

namespace WebAppAPI.Application.Features.Users.Commands.UpdatePassword
{
    public sealed class UpdatePasswordCommandValidator : AbstractValidator<UpdatePasswordCommandRequest>
    {
        public UpdatePasswordCommandValidator(IOptions<IdentityOptions> identityOptions)
        {
            RuleFor(request => request.UserId).NotEmpty();
            RuleFor(request => request.ResetToken)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(token =>
                {
                    try
                    {
                        token.UrlDecode();
                        return true;
                    }
                    catch (FormatException)
                    {
                        return false;
                    }
                })
                .WithMessage("Reset token has an invalid format.");
            RuleFor(request => request.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MinimumLength(identityOptions.Value.Password.RequiredLength);
            RuleFor(request => request.PasswordConfirm)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Equal(request => request.Password, StringComparer.Ordinal)
                .WithMessage("Password confirmation must match the password.");
        }
    }
}
