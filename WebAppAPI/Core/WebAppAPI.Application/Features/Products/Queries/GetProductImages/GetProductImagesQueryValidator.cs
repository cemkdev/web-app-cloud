using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Queries.GetProductImages
{
    public sealed class GetProductImagesQueryValidator : AbstractValidator<GetProductImagesQueryRequest>
    {
        public GetProductImagesQueryValidator()
        {
            RuleFor(request => request.Id).DomainId();
        }
    }
}
