namespace Domain.Models;

public class UserRole : IEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<User> Users { get; set; } = [];
}