using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Commands.ChangeCoverImage
{
    public sealed class ChangeCoverImageCommandValidator : AbstractValidator<ChangeCoverImageCommandRequest>
    {
        public ChangeCoverImageCommandValidator()
        {
            RuleFor(request => request.ProductId).DomainId();
            RuleFor(request => request.ImageId).DomainId();
        }
    }
}
