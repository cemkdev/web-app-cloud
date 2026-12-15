using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Queries.GetProductDetail
{
    public sealed class GetProductDetailQueryValidator : AbstractValidator<GetProductDetailQueryRequest>
    {
        public GetProductDetailQueryValidator()
        {
            RuleFor(request => request.Id).DomainId();
        }
    }
}
