namespace WebAppAPI.Application.Features.Roles.Commands.UpdateRole
{
    public sealed class UpdateRoleDto
    {
        public required string Id { get; init; }
        public string? Name { get; init; }
        public bool? IsAdmin { get; init; }
    }
}
