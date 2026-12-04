using MediatR;
using WebAppAPI.Application.Abstractions.Services;

namespace WebAppAPI.Application.Features.Endpoints.Commands.AssignRoleEndpoint
{
    public class AssignRoleEndpointCommandHandler(IEndpointService endpointService) : IRequestHandler<AssignRoleEndpointCommandRequest>
    {
        public async Task Handle(AssignRoleEndpointCommandRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request.ApplicationType);

            await endpointService.AssignRoleToEndpointsAsync(
                request.RolesEndpoints,
                request.ApplicationType,
                cancellationToken);
        }
    }
}
