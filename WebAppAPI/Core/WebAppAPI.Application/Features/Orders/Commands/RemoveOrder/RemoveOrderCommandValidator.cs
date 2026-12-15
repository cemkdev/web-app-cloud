using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Orders.Commands.RemoveOrder
{
    public sealed class RemoveOrderCommandValidator : AbstractValidator<RemoveOrderCommandRequest>
    {
        public RemoveOrderCommandValidator()
        {
            RuleFor(request => request.Id).DomainId();
        }
    }
}
