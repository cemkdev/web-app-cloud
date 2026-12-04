using MediatR;
using WebAppAPI.Application.Abstractions.Services.Authentications;

namespace WebAppAPI.Application.Features.Auth.Commands.Login
{
    public sealed class LoginCommandHandler(IInternalAuthentication authService) : IRequestHandler<LoginCommandRequest>
    {
        public async Task Handle(LoginCommandRequest request, CancellationToken cancellationToken)
        {
            await authService.LoginAsync(request.UsernameOrEmail, request.Password);
        }
    }
}
