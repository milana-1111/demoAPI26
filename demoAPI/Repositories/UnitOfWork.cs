using demoAPI.Models;
using demoAPI.Services;

namespace demoAPI.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContect _context;
        public UnitOfWork(AppDbContect context)
        {
            _context = context;
            Products = new Repository<Product>(_context);
            Categories = new Repository<Category>(_context);
            CartItems = new Repository<CartItem>(_context);
            Users = new Repository<User>(_context);
            Roles = new Repository<Role>(_context);
        }
        public IRepository<Product> Products { get; } 

        public IRepository<Category> Categories { get; }

        public IRepository<CartItem> CartItems { get; }
        public IRepository<User> Users { get; }
        public IRepository<Role> Roles { get; }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
