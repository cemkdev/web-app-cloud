using FluentValidation;

namespace WebAppAPI.Application.Features.Users.Commands.AssignRoleToUser
{
    public sealed class AssignRoleToUserCommandValidator : AbstractValidator<AssignRoleToUserCommandRequest>
    {
        public AssignRoleToUserCommandValidator()
        {
            RuleFor(request => request.UserId).NotEmpty();
            RuleFor(request => request.Roles).NotNull();
            RuleForEach(request => request.Roles).NotEmpty();
        }
    }
}
