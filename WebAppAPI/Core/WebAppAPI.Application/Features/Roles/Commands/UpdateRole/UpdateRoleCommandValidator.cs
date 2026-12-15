using FluentValidation;

namespace WebAppAPI.Application.Features.Roles.Commands.UpdateRole
{
    public sealed class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommandRequest>
    {
        public UpdateRoleCommandValidator()
        {
            RuleFor(request => request.Id).NotEmpty();
            RuleFor(request => request.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(name => name!.Trim().EnumerateRunes().Count() <= 256)
                .WithMessage("Role name must be at most 256 characters.")
                .When(request => request.Name is not null);
        }
    }
}
