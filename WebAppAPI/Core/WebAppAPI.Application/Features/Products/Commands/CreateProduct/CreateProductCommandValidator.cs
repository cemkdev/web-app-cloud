using FluentValidation;

namespace WebAppAPI.Application.Features.Products.Commands.CreateProduct
{
    public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommandRequest>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(request => request.Name).NotEmpty();
            RuleFor(request => request.Title).NotEmpty();
            RuleFor(request => request.Description).NotEmpty();
            RuleFor(request => request.Stock).GreaterThanOrEqualTo(0);
            RuleFor(request => request.Price)
                .Must(price => float.IsFinite(price) && price >= 0)
                .WithMessage("Price must be finite and greater than or equal to zero.");
        }
    }
}
