using Application.Abstractions.Repositories;
using Application.Dtos;
using Domain.Models;

namespace Infrastructure;

public class InMemoryUsersRepository(InMemoryDbContext db) : IUsersRepository
{
    public User Add(User entity)
    {
        entity.Id = Guid.NewGuid();
        db.Users[entity.Id] = entity;
        return entity;
    }
    public void Update(User entity)
    {
        db.Users[entity.Id] = entity;
    }
    public void Delete(User entity)
    {
        db.Users.Remove(entity.Id, out _);
    }
    public User GetById(Guid id)
    {
        db.Users.TryGetValue(id, out var user);
        return user;
    }
    public List<User> GetAll(PageSettings pageSettings)
    {
        return db.Users.Values.Skip((pageSettings.PageNumber-1)*pageSettings.PageSize)
                               .Take(pageSettings.PageSize)
                               .ToList();
    }
    public void SaveChanges() { }
    public bool IsUserExists(string userEmail)
    {
        return db.Users.Values.Any(u => u.Email == userEmail);
    }
    public User GetUserByEmail(string email)
    {
        return db.Users.Values.FirstOrDefault(u => u.Email == email);
    }
}
