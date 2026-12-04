using WebAppAPI.Application.Enums;
using WebAppAPI.Application.Features.Users.Commands.AssignRoleToUser;
using WebAppAPI.Application.Features.Users.Commands.CreateUser;
using WebAppAPI.Application.Features.Users.Commands.UpdatePassword;
using WebAppAPI.Application.Features.Users.Queries.GetAllUsers;

namespace WebAppAPI.Application.Abstractions.Services
{
    public interface IUserService
    {
        Task<GetAllUsersDto> GetAllUsersAsync(int page, int size, CancellationToken cancellationToken);
        Task<CreateUserResultDto> CreateAsync(CreateUserDto model);
        Task UpdatePasswordAsync(ResetPasswordDto model);

        /// <summary>
        /// Retrieves the roles of a user by ID or username.
        /// </summary>
        /// <param name="userIdentifier">The user's ID or username.</param>
        /// <returns>List of role names assigned to the user.</returns>
        Task<List<string>> GetRolesByUserIdentifierAsync(string userIdentifier, UserIdentifierType identifierType);
        Task AssignRoleToUserAsync(AssignRolesToUserDto model);
    }
}
