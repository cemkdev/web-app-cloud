using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Orders.Commands.RemoveRangeOrder
{
    public sealed class RemoveRangeOrderCommandValidator : AbstractValidator<RemoveRangeOrderCommandRequest>
    {
        public RemoveRangeOrderCommandValidator()
        {
            RuleFor(request => request.OrderIds).NotEmpty();
            RuleForEach(request => request.OrderIds).DomainId();
        }
    }
}
