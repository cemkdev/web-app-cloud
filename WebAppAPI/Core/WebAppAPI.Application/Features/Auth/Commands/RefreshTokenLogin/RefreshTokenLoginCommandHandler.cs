using MediatR;
using WebAppAPI.Application.Abstractions.Services;

namespace WebAppAPI.Application.Features.Auth.Commands.RefreshTokenLogin
{
    public sealed class RefreshTokenLoginCommandHandler(IAuthService authService) : IRequestHandler<RefreshTokenLoginCommandRequest>
    {
        public async Task Handle(RefreshTokenLoginCommandRequest request, CancellationToken cancellationToken)
        {
            await authService.RefreshTokenLoginAsync();
        }
    }
}
