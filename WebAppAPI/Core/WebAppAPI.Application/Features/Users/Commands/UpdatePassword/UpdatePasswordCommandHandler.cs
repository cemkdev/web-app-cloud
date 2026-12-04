using MediatR;
using WebAppAPI.Application.Abstractions.Services;
using WebAppAPI.Application.Exceptions;

namespace WebAppAPI.Application.Features.Users.Commands.UpdatePassword
{
    public sealed class UpdatePasswordCommandHandler(IUserService userService) : IRequestHandler<UpdatePasswordCommandRequest>
    {
        public async Task Handle(UpdatePasswordCommandRequest request, CancellationToken cancellationToken)
        {
            if (!string.Equals(
                request.Password,
                request.PasswordConfirm,
                StringComparison.Ordinal))
                throw new PasswordChangeFailedException("The confirm password does not match the password.");

            await userService.UpdatePasswordAsync(new ResetPasswordDto
            {
                UserId = request.UserId,
                ResetToken = request.ResetToken,
                NewPassword = request.Password
            });
        }
    }
}
