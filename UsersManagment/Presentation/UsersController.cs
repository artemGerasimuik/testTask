using Application.Abstractions.Services;
using Application.Dtos;
using Application.Common;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Presentation;

[ApiController]
[Route("api")]
public class UsersController(IUserManagementService service) : ControllerBase
{
    [HttpPost("auth/login")]
    public IActionResult Login([FromBody] LoginUserRequest req)
    {
        var result = service.LoginUser(req);
        if (!result.IsSuccess) return Unauthorized(result.ExceptionMessage);
        return Ok(result.Value);
    }

    [HttpPost("auth/register")]
    public IActionResult Register([FromBody] RegisterUserRequest req)
    {
        var result = service.RegisterUser(req);
        if (!result.IsSuccess) return BadRequest(result.ExceptionMessage);
        return Ok();
    }

    [HttpPost("auth/init")]
    public IActionResult Init()
    {
        var result = service.InitInitialUsers();
        if (!result.IsSuccess) return BadRequest(result.ExceptionMessage);
        return Ok(result.Value);
    }

    [HttpGet("users")]
    public IActionResult GetAll()
    {
        var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
        var validation = TokenGenerator.ValidateToken(token);
        if (!validation.IsValid) return Unauthorized(validation.Error);
        var payload = validation.Payload;
        if (!payload.TryGetValue("Role", out var role) || role?.ToString() != UserRolesEnum.Admin.ToString())
            return Forbid("Only for admin");
        var id = Guid.Parse(payload["Id"].ToString());
        var result = service.GetAllUsers(id);
        return Ok(result.Value);
    }

    [HttpPost("users")]
    public IActionResult Create([FromBody] RegisterUserRequest req)
    {
        var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
        var validation = TokenGenerator.ValidateToken(token);
        if (!validation.IsValid) return Unauthorized(validation.Error);
        var payload = validation.Payload;
        if (!payload.TryGetValue("Role", out var role) || role?.ToString() != UserRolesEnum.Admin.ToString())
            return Forbid("Only for admin");
        var adminId = Guid.Parse(payload["Id"].ToString());
        var result = service.CreateUserByAdmin(req, adminId);
        return Ok(result.Value);
    }

    public record ChangePasswordRequest(string OldPassword, string NewPassword);
    [HttpPost("users/change-password")]
    public IActionResult ChangePassword([FromBody] ChangePasswordRequest req)
    {
        var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
        var validation = TokenGenerator.ValidateToken(token);
        if (!validation.IsValid) return Unauthorized(validation.Error);
        var payload = validation.Payload;
        var userId = Guid.Parse(payload["Id"].ToString());
        var result = service.ChangeOwnPassword(userId, req.OldPassword, req.NewPassword);
        if (!result.IsSuccess) return BadRequest(result.ExceptionMessage);
        return Ok(result.Value);
    }

    public record AdminResetPasswordRequest(string NewPassword);
    [HttpPost("users/{id:guid}/reset-password")]
    public IActionResult AdminResetPassword([FromRoute] Guid id, [FromBody] AdminResetPasswordRequest req)
    {
        var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
        var validation = TokenGenerator.ValidateToken(token);
        if (!validation.IsValid) return Unauthorized(validation.Error);
        var payload = validation.Payload;
        if (!payload.TryGetValue("Role", out var role) || role?.ToString() != UserRolesEnum.Admin.ToString())
            return Forbid("Only for admin");
        var adminId = Guid.Parse(payload["Id"].ToString());
        var result = service.ChangeUserPasswordByAdmin(adminId, id, req.NewPassword);
        if (!result.IsSuccess) return BadRequest(result.ExceptionMessage);
        return Ok(result.Value);
    }
}
