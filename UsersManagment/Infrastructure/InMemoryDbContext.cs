using Domain.Models;
using System.Collections.Concurrent;

namespace Infrastructure;

public class InMemoryDbContext
{
    public ConcurrentDictionary<Guid, User> Users { get; } = new();
    public ConcurrentDictionary<Guid, UserRole> UserRoles { get; } = new();
}
