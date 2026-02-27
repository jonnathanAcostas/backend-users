namespace backend_user.Application.DTOs;

public record UpdateUserDto(Guid Id, string FirstName, string LastName, string Email);
