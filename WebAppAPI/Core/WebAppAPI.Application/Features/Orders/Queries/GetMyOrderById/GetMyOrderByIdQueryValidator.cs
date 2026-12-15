using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Orders.Queries.GetMyOrderById
{
    public sealed class GetMyOrderByIdQueryValidator : AbstractValidator<GetMyOrderByIdQueryRequest>
    {
        public GetMyOrderByIdQueryValidator()
        {
            RuleFor(request => request.Id).DomainId();
        }
    }
}
