using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace WebAppAPI.Application.Features.Users.Commands.CreateUser
{
    public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommandRequest>
    {
        public CreateUserCommandValidator(IOptions<IdentityOptions> identityOptions)
        {
            RuleFor(request => request.FirstName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(name => name.Trim().Length is >= 2 and <= 25)
                .WithMessage("First name must be between 2 and 25 characters.");
            RuleFor(request => request.LastName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(name => name.Trim().Length is >= 2 and <= 25)
                .WithMessage("Last name must be between 2 and 25 characters.");
            RuleFor(request => request.Username)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(name => name.Trim().Length is >= 3 and <= 15)
                .WithMessage("Username must be between 3 and 15 characters.");
            RuleFor(request => request.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(256)
                .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}\z")
                .WithMessage("Enter a valid email address.");
            RuleFor(request => request.PhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Matches(@"^[0-9]{10}\z")
                .WithMessage("Phone number must contain exactly 10 digits.");
            RuleFor(request => request.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MinimumLength(identityOptions.Value.Password.RequiredLength);
            RuleFor(request => request.ConfirmPassword)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Equal(request => request.Password, StringComparer.Ordinal)
                .WithMessage("Password confirmation must match the password.");
        }
    }
}
