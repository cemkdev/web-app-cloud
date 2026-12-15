using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Orders.Queries.GetOrderById
{
    public sealed class GetOrderByIdQueryValidator : AbstractValidator<GetOrderByIdQueryRequest>
    {
        public GetOrderByIdQueryValidator()
        {
            RuleFor(request => request.Id).DomainId();
        }
    }
}
