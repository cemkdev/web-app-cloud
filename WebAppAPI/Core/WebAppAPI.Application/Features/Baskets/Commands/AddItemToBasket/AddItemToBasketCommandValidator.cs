using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Baskets.Commands.AddItemToBasket
{
    public sealed class AddItemToBasketCommandValidator : AbstractValidator<AddItemToBasketCommandRequest>
    {
        public AddItemToBasketCommandValidator()
        {
            RuleFor(request => request.ProductId).DomainId();
            RuleFor(request => request.Quantity).GreaterThan(0);
        }
    }
}
