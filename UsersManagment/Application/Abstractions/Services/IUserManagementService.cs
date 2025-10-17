using Application.Common;
using Application.Dtos;

namespace Application.Abstractions.Services;

public interface IUserManagementService
{
    Result<string> RegisterUser(RegisterUserRequest user);
    Result<LoginUserResponse> LoginUser(LoginUserRequest userDto);
    Result<string> InitInitialUsers();
    Result<List<Domain.Models.User>> GetAllUsers(Guid requesterId);
    Result<string> CreateUserByAdmin(RegisterUserRequest user, Guid adminId);
    Result<string> ChangeOwnPassword(Guid userId, string oldPassword, string newPassword);
    Result<string> ChangeUserPasswordByAdmin(Guid adminId, Guid targetUserId, string newPassword);
}