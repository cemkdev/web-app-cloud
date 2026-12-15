using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Orders.Queries.GetOrderCustomerById
{
    public sealed class GetOrderCustomerByIdQueryValidator : AbstractValidator<GetOrderCustomerByIdQueryRequest>
    {
        public GetOrderCustomerByIdQueryValidator()
        {
            RuleFor(request => request.Id).DomainId();
        }
    }
}
