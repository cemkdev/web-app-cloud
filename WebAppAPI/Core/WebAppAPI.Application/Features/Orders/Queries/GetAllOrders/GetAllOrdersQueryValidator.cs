using FluentValidation;

namespace WebAppAPI.Application.Features.Orders.Queries.GetAllOrders
{
    public sealed class GetAllOrdersQueryValidator : AbstractValidator<GetAllOrdersQueryRequest>
    {
        public GetAllOrdersQueryValidator()
        {
            RuleFor(request => request.Page).GreaterThanOrEqualTo(0);
            RuleFor(request => request.Size)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .Must((request, size) => (long)request.Page * size <= int.MaxValue)
                .WithMessage("Page and size produce an offset greater than the supported maximum.");
        }
    }
}
