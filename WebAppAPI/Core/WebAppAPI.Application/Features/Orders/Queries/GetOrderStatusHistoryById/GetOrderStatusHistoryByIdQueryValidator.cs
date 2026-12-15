using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Orders.Queries.GetOrderStatusHistoryById
{
    public sealed class GetOrderStatusHistoryByIdQueryValidator : AbstractValidator<GetOrderStatusHistoryByIdQueryRequest>
    {
        public GetOrderStatusHistoryByIdQueryValidator()
        {
            RuleFor(request => request.OrderId).DomainId();
        }
    }
}
