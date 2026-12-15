using FluentValidation;

namespace WebAppAPI.Application.Features.Orders.Commands.CreateOrder
{
    public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommandRequest>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(request => request.Address).NotEmpty();
            RuleFor(request => request.Description).NotEmpty();
        }
    }
}
