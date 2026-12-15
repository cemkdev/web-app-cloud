using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Orders.Queries.GetMyOrderStatusHistoryById
{
    public sealed class GetMyOrderStatusHistoryByIdQueryValidator : AbstractValidator<GetMyOrderStatusHistoryByIdQueryRequest>
    {
        public GetMyOrderStatusHistoryByIdQueryValidator()
        {
            RuleFor(request => request.OrderId).DomainId();
        }
    }
}
