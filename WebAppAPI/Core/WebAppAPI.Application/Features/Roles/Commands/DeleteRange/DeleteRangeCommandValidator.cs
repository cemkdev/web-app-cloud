using FluentValidation;

namespace WebAppAPI.Application.Features.Roles.Commands.DeleteRange
{
    public sealed class DeleteRangeCommandValidator : AbstractValidator<DeleteRangeCommandRequest>
    {
        public DeleteRangeCommandValidator()
        {
            RuleFor(request => request.RoleIds).NotEmpty();
            RuleForEach(request => request.RoleIds).NotEmpty();
        }
    }
}
