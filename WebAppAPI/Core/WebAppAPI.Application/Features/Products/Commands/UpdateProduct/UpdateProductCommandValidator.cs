using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Commands.UpdateProduct
{
    public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommandRequest>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(request => request.Id).DomainId();

            RuleFor(request => request.Name).NotEmpty().When(request => request.Name is not null);
            RuleFor(request => request.Title).NotEmpty().When(request => request.Title is not null);
            RuleFor(request => request.Description).NotEmpty().When(request => request.Description is not null);
            RuleFor(request => request.Stock).GreaterThanOrEqualTo(0);
            RuleFor(request => request.Price)
                .Must(price => price is not float value || (float.IsFinite(value) && value >= 0))
                .WithMessage("Price must be finite and greater than or equal to zero.");
        }
    }
}
