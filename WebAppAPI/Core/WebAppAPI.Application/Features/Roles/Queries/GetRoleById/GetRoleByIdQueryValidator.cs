using FluentValidation;

namespace WebAppAPI.Application.Features.Roles.Queries.GetRoleById
{
    public sealed class GetRoleByIdQueryValidator : AbstractValidator<GetRoleByIdQueryRequest>
    {
        public GetRoleByIdQueryValidator()
        {
            RuleFor(request => request.Id).NotEmpty();
        }
    }
}
