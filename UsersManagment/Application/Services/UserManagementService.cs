using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.Common;
using Application.Dtos;
using Domain.Models;

namespace Application.Services;

public class UserManagementService(IUsersRepository usersRepository, IUserRolesRepository userRolesRepository) : IUserManagementService
{
    public Result<string> RegisterUser(RegisterUserRequest user)
    {
        if (user.Password != user.ConfirmPassword || user.Password.Length < 6)
        {
            return new Result<string>("Password is not valid", false, 400);
        }
        if (usersRepository.IsUserExists(user.Email))
        {
            return new Result<string>("User already exists", false, 400);
        }
        var hashedPassword = PasswordHasher.HashPassword(user.Password);
        var userEntity = new User
        {
            Email = user.Email,
            PasswordHash = hashedPassword
        };
        usersRepository.Add(userEntity);
        
        return new Result<string>(string.Empty, true, 203);
    }
    public Result<LoginUserResponse> LoginUser(LoginUserRequest userDto)
    {
        var user = usersRepository.GetUserByEmail(userDto.Email);
        if (user is null)
        {
            return new Result<LoginUserResponse>(null, false, 404, "user not found");
        }
        if (!PasswordHasher.VerifyPassword(userDto.Password, user.PasswordHash))
        {
            return new Result<LoginUserResponse>(null, false, 404, "user not found");
        }
        var userRole = userRolesRepository.GetUserRole(user.Id);
        var dict = new Dictionary<string, object>
        {
            { "Id", user.Id },
            { "Role", userRole.Name }
        };
        var token = TokenGenerator.CreateToken(dict);
        return new Result<LoginUserResponse>(new LoginUserResponse(user.Id, token), true, 200);
    }
    public Result<string> InitInitialUsers()
    {
        var adminEmail = "admin@task.com";
        var userEmail = "user@task.com";
        if (!usersRepository.IsUserExists(adminEmail))
        {
            var admin = new User { Email = adminEmail, PasswordHash = PasswordHasher.HashPassword("Admin123!") };
            usersRepository.Add(admin);
            
            var adminRole = new UserRole { UserId = admin.Id, Name = UserRolesEnum.Admin.ToString() };
            userRolesRepository.Add(adminRole);
            
        }
        if (!usersRepository.IsUserExists(userEmail))
        {
            var user = new User { Email = userEmail, PasswordHash = PasswordHasher.HashPassword("User123!") };
            usersRepository.Add(user);
            
            var role = new UserRole { UserId = user.Id, Name = UserRolesEnum.Base.ToString() };
            userRolesRepository.Add(role);
            
        }
        return new Result<string>("Initialized", true, 200);
    }
    public Result<List<User>> GetAllUsers(Guid requesterId)
    {
        var userRole = userRolesRepository.GetUserRole(requesterId);
        if (userRole?.Name != UserRolesEnum.Admin.ToString())
            return new Result<List<User>>(null, false, 403, "Forbidden");
        var users = usersRepository.GetAll(new Application.Dtos.PageSettings(1, 1000));
        return new Result<List<User>>(users, true, 200);
    }
    public Result<string> CreateUserByAdmin(RegisterUserRequest user, Guid adminId)
    {
        var adminRole = userRolesRepository.GetUserRole(adminId);
        if (adminRole?.Name != UserRolesEnum.Admin.ToString())
            return new Result<string>("Forbidden", false, 403);
        var res = RegisterUser(user);
        if (!res.IsSuccess) return res;
        var createdUser = usersRepository.GetUserByEmail(user.Email);
        var role = new UserRole { UserId = createdUser.Id, Name = UserRolesEnum.Base.ToString() };
        userRolesRepository.Add(role);
        
        return new Result<string>("User created", true, 201);
    }
    public Result<string> ChangeOwnPassword(Guid userId, string oldPassword, string newPassword)
    {
        var user = usersRepository.GetById(userId);
        if (user == null) return new Result<string>("User not found", false, 404);
        if (!PasswordHasher.VerifyPassword(oldPassword, user.PasswordHash))
            return new Result<string>("Old password incorrect", false, 400);
        user.PasswordHash = PasswordHasher.HashPassword(newPassword);
        usersRepository.Update(user);
        
        return new Result<string>("Password changed", true, 200);
    }
    public Result<string> ChangeUserPasswordByAdmin(Guid adminId, Guid targetUserId, string newPassword)
    {
        var adminRole = userRolesRepository.GetUserRole(adminId);
        if (adminRole?.Name != UserRolesEnum.Admin.ToString())
            return new Result<string>("Forbidden", false, 403);
        var user = usersRepository.GetById(targetUserId);
        if (user == null) return new Result<string>("User not found", false, 404);
        user.PasswordHash = PasswordHasher.HashPassword(newPassword);
        usersRepository.Update(user);
        
        return new Result<string>("Password changed by admin", true, 200);
    }
}