using FluentValidation;

namespace WebAppAPI.Application.Validation
{
    internal static class ValidationRuleExtensions
    {
        internal static IRuleBuilderOptions<T, string> DomainId<T>(this IRuleBuilder<T, string> rule)
            => rule.Must(value => Guid.TryParse(value, out Guid id) && id != Guid.Empty)
                .WithMessage("'{PropertyName}' must be a valid non-empty GUID.");
    }
}
