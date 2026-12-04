using MediatR;

namespace WebAppAPI.Application.Features.Auth.Commands.PasswordReset
{
    public sealed class PasswordResetCommandRequest : IRequest
    {
        public required string Email { get; init; }
    }
}
