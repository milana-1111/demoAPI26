using demoAPI.Models;

namespace demoAPI.Repositories
{
    public interface IUnitOfWork
    {
        IRepository<Product> Products { get; }
        IRepository<Category> Categories { get; }
        IRepository<CartItem> CartItems { get; }
        Task<int> SaveChangesAsync();
    }
}
