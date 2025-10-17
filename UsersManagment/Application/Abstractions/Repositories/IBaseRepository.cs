using Application.Dtos;
using Domain;
using Domain.Models;

namespace Application.Abstractions.Repositories;

public interface IBaseRepository<T> where T : class, IEntity
{
    T Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    T GetById(Guid id);
    List<T> GetAll(PageSettings pageSettings);
}

public interface IUsersRepository : IBaseRepository<User>
{
    bool IsUserExists(string userEmail);
    User GetUserByEmail(string email);
}

public interface IUserRolesRepository : IBaseRepository<UserRole>
{
    UserRole GetUserRole(Guid userId);
}