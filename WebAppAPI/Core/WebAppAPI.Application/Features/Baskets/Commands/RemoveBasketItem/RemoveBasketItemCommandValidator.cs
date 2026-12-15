using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Baskets.Commands.RemoveBasketItem
{
    public sealed class RemoveBasketItemCommandValidator : AbstractValidator<RemoveBasketItemCommandRequest>
    {
        public RemoveBasketItemCommandValidator()
        {
            RuleFor(request => request.BasketItemId).DomainId();
        }
    }
}
