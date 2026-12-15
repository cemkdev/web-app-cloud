using FluentValidation;
using WebAppAPI.Application.Features.Endpoints.DTOs;

namespace WebAppAPI.Application.Features.Endpoints.Commands.AssignRoleEndpoint
{
    public sealed class AssignRoleEndpointCommandValidator : AbstractValidator<AssignRoleEndpointCommandRequest>
    {
        public AssignRoleEndpointCommandValidator()
        {
            RuleFor(request => request.RolesEndpoints)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .Must(roles => !roles.OfType<RolesEndpointsDto>()
                    .GroupBy(role => role.RoleId, StringComparer.Ordinal)
                    .Any(group => group.Count() > 1))
                .WithMessage("The request contains duplicate role entries.");

            RuleForEach(request => request.RolesEndpoints).NotNull().ChildRules(role =>
            {
                role.RuleFor(item => item.RoleId).NotEmpty();
                role.RuleFor(item => item.RoleEndpoints)
                    .Cascade(CascadeMode.Stop)
                    .NotNull()
                    .Must(endpoints => !endpoints.OfType<RoleEndpoint>()
                        .GroupBy(endpoint => (endpoint.MenuName, endpoint.EndpointCode))
                        .Any(group => group.Count() > 1))
                    .WithMessage("The role contains duplicate endpoint permissions.");

                role.RuleForEach(item => item.RoleEndpoints).NotNull().ChildRules(endpoint =>
                {
                    endpoint.RuleFor(item => item.MenuName).NotEmpty();
                    endpoint.RuleFor(item => item.EndpointCode).NotEmpty();
                });
            });
        }
    }
}
