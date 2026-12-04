using MediatR;

namespace WebAppAPI.Application.Features.Auth.Commands.GoogleLogin
{
    public sealed class GoogleLoginCommandRequest : IRequest
    {
        public required string IdToken { get; init; }
    }
}
