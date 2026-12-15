using FluentValidation;

namespace WebAppAPI.Application.Features.Endpoints.Queries.HasAccessToMenu
{
    public sealed class HasAccessToMenuQueryValidator : AbstractValidator<HasAccessToMenuQueryRequest>
    {
        public HasAccessToMenuQueryValidator()
        {
            RuleFor(request => request.MenuName).NotEmpty();
        }
    }
}
