using FluentValidation;

namespace WebAppAPI.Application.Features.Roles.Commands.DeleteRole
{
    public sealed class DeleteRoleCommandValidator : AbstractValidator<DeleteRoleCommandRequest>
    {
        public DeleteRoleCommandValidator()
        {
            RuleFor(request => request.Id).NotEmpty();
        }
    }
}
