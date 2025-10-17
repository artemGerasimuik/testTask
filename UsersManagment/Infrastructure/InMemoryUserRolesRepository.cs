using Application.Abstractions.Repositories;
using Application.Dtos;
using Domain.Models;

namespace Infrastructure;

public class InMemoryUserRolesRepository(InMemoryDbContext db) : IUserRolesRepository
{
    public UserRole Add(UserRole entity)
    {
        entity.Id = Guid.NewGuid();
        db.UserRoles[entity.Id] = entity;
        return entity;
    }
    public void Update(UserRole entity)
    {
        db.UserRoles[entity.Id] = entity;
    }
    public void Delete(UserRole entity)
    {
        db.UserRoles.Remove(entity.Id, out _);
    }
    public UserRole GetById(Guid id)
    {
        db.UserRoles.TryGetValue(id, out var role);
        return role;
    }
    public List<UserRole> GetAll(PageSettings pageSettings)
    {
        return db.UserRoles.Values.Skip((pageSettings.PageNumber-1)*pageSettings.PageSize)
                             .Take(pageSettings.PageSize)
                             .ToList();
    }
    public UserRole GetUserRole(Guid userId)
    {
        return db.UserRoles.Values.FirstOrDefault(r => r.UserId == userId);
    }
}
