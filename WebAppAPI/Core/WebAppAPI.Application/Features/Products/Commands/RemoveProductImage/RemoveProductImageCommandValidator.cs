using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Commands.RemoveProductImage
{
    public sealed class RemoveProductImageCommandValidator : AbstractValidator<RemoveProductImageCommandRequest>
    {
        public RemoveProductImageCommandValidator()
        {
            RuleFor(request => request.ProductId).DomainId();
            RuleFor(request => request.ImageId).DomainId();
        }
    }
}
