using FluentValidation;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Orders.Commands.UpdateStatus
{
    public sealed class UpdateStatusCommandValidator : AbstractValidator<UpdateStatusCommandRequest>
    {
        public UpdateStatusCommandValidator()
        {
            RuleFor(request => request.OrderId).DomainId();
            RuleFor(request => request.NewStatus).IsInEnum();
        }
    }
}
