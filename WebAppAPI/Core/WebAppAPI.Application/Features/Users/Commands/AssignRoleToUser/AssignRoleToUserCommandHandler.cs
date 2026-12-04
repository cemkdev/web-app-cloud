using MediatR;
using WebAppAPI.Application.Abstractions.Services;

namespace WebAppAPI.Application.Features.Users.Commands.AssignRoleToUser
{
    public sealed class AssignRoleToUserCommandHandler(IUserService userService) : IRequestHandler<AssignRoleToUserCommandRequest>
    {
        public async Task Handle(AssignRoleToUserCommandRequest request, CancellationToken cancellationToken)
        {
            await userService.AssignRoleToUserAsync(new AssignRolesToUserDto
            {
                UserId = request.UserId,
                Roles = request.Roles
            });
        }
    }
}
