namespace Application.Dtos;

public record LoginUserRequest(string Email, string Password);

public record LoginUserResponse(Guid Id, string Token);