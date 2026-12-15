using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Queries.GetProductById
{
    public sealed class GetProductByIdQueryValidator : AbstractValidator<GetProductByIdQueryRequest>
    {
        public GetProductByIdQueryValidator()
        {
            RuleFor(request => request.Id).DomainId();
        }
    }
}
