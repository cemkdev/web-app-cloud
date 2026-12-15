using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Queries.GetQrCodeFromProduct
{
    public sealed class GetQrCodeFromProductQueryValidator : AbstractValidator<GetQrCodeFromProductQueryRequest>
    {
        public GetQrCodeFromProductQueryValidator()
        {
            RuleFor(request => request.ProductId).DomainId();
        }
    }
}
