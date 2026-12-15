using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace WebAppAPI.Application.Behaviors
{
    public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            List<ValidationFailure>? failures = null;

            foreach (IValidator<TRequest> validator in validators)
            {
                ValidationResult result = await validator.ValidateAsync(request, cancellationToken);
                if (!result.IsValid)
                    (failures ??= []).AddRange(result.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (failures is not null)
                throw new ValidationException(failures);

            return await next(cancellationToken);
        }
    }
}
