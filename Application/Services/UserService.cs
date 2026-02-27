using backend_user.Application.DTOs;
using backend_user.Application.Exceptions;
using backend_user.Domain.Entities;
using backend_user.Domain.Repositories;

namespace backend_user.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<UserResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users.Select(MapToResponse).ToList();
    }

    public async Task<UserResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
            throw new NotFoundException("User", id);
        return MapToResponse(user);
    }

    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (existing is not null)
            throw new ConflictException($"A user with email '{dto.Email}' already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email
        };
        var created = await _userRepository.AddAsync(user, cancellationToken);
        return MapToResponse(created);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var exists = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (exists is null)
            throw new NotFoundException("User", id);
        await _userRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task<UserResponseDto> UpdateAsync(UpdateUserDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByIdAsync(dto.Id, cancellationToken);
        if (existing is null)
            throw new NotFoundException("User", dto.Id);

        // Verifica que el nuevo email no esté tomado por OTRO usuario
        var emailOwner = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (emailOwner is not null && emailOwner.Id != dto.Id)
            throw new ConflictException($"A user with email '{dto.Email}' already exists.");

        existing.FirstName = dto.FirstName;
        existing.LastName  = dto.LastName;
        existing.Email     = dto.Email;

        var updated = await _userRepository.UpdateAsync(existing, cancellationToken);
        return MapToResponse(updated!);
    }

    private static UserResponseDto MapToResponse(User user) =>
        new(user.Id, user.FirstName, user.LastName, user.Email);
}
