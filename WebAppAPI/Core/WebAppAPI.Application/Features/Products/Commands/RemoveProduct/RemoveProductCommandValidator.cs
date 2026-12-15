using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Commands.RemoveProduct
{
    public sealed class RemoveProductCommandValidator : AbstractValidator<RemoveProductCommandRequest>
    {
        public RemoveProductCommandValidator()
        {
            RuleFor(request => request.Id).DomainId();
        }
    }
}
