using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Baskets.Commands.UpdateQuantity
{
    public sealed class UpdateQuantityCommandValidator : AbstractValidator<UpdateQuantityCommandRequest>
    {
        public UpdateQuantityCommandValidator()
        {
            RuleFor(request => request.BasketItemId).DomainId();
            RuleFor(request => request.Quantity).GreaterThan(0);
        }
    }
}
