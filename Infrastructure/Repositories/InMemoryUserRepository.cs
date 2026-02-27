using System.Collections.Concurrent;
using backend_user.Domain.Entities;
using backend_user.Domain.Repositories;

namespace backend_user.Infrastructure.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<Guid, User> _store = new();

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = _store.Values.ToList();
        return Task.FromResult<IReadOnlyList<User>>(users);
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id, out var user);
        return Task.FromResult(user);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = _store.Values.FirstOrDefault(u =>
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(user);
    }

    public Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        _store[user.Id] = user;
        return Task.FromResult(user);
    }

    public Task<User?> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        if (!_store.ContainsKey(user.Id))
            return Task.FromResult<User?>(null);

        _store[user.Id] = user;
        return Task.FromResult<User?>(user);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_store.TryRemove(id, out _));
    }
}
