using FluentValidation;

namespace WebAppAPI.Application.Features.Roles.Commands.CreateRole
{
    public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommandRequest>
    {
        public CreateRoleCommandValidator()
        {
            RuleFor(request => request.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(name => name!.Trim().EnumerateRunes().Count() <= 256)
                .WithMessage("Role name must be at most 256 characters.");
        }
    }
}
