using FluentValidation;

namespace WebAppAPI.Application.Features.Users.Queries.GetRolesByUserId
{
    public sealed class GetRolesByUserIdQueryValidator : AbstractValidator<GetRolesByUserIdQueryRequest>
    {
        public GetRolesByUserIdQueryValidator()
        {
            RuleFor(request => request.UserId).NotEmpty();
        }
    }
}
