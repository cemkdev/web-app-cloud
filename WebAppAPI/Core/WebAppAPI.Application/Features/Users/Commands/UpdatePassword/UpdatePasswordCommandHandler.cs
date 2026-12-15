using MediatR;
using WebAppAPI.Application.Abstractions.Services;

namespace WebAppAPI.Application.Features.Users.Commands.UpdatePassword
{
    public sealed class UpdatePasswordCommandHandler(IUserService userService) : IRequestHandler<UpdatePasswordCommandRequest>
    {
        public async Task Handle(UpdatePasswordCommandRequest request, CancellationToken cancellationToken)
        {
            await userService.UpdatePasswordAsync(new ResetPasswordDto
            {
                UserId = request.UserId,
                ResetToken = request.ResetToken,
                NewPassword = request.Password
            });
        }
    }
}
