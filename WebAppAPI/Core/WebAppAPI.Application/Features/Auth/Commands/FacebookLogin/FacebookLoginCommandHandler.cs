using MediatR;
using WebAppAPI.Application.Abstractions.Services.Authentications;

namespace WebAppAPI.Application.Features.Auth.Commands.FacebookLogin
{
    public sealed class FacebookLoginCommandHandler(IExternalAuthentication authService) : IRequestHandler<FacebookLoginCommandRequest>
    {
        public async Task Handle(FacebookLoginCommandRequest request, CancellationToken cancellationToken)
        {
            await authService.FacebookLoginAsync(request.AuthToken, cancellationToken);
        }
    }
}
