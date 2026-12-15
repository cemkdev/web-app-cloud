using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Commands.RemoveRangeProduct
{
    public sealed class RemoveRangeProductCommandValidator : AbstractValidator<RemoveRangeProductCommandRequest>
    {
        public RemoveRangeProductCommandValidator()
        {
            RuleFor(request => request.ProductIds).NotEmpty();
            RuleForEach(request => request.ProductIds).DomainId();
        }
    }
}
