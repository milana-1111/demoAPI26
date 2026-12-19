using demoAPI.Models;

namespace demoAPI.Repositories
{
    public interface IUnitOfWork
    {
        IRepository<Product> Products { get; }
        IRepository<Category> Categories { get; }
        IRepository<CartItem> CartItems { get; }
        IRepository<User> Users { get; }
        IRepository<Role> Roles { get; }
        Task SaveChangesAsync();
    }
}
