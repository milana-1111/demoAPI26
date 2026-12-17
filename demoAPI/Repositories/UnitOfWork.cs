using demoAPI.Models;
using demoAPI.Services;

namespace demoAPI.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContect _context;
        public UnitOfWork(AppDbContect context) => _context = context;
        public IRepository<Product> Products { get; }

        public IRepository<Category> Categories { get; }

        public IRepository<CartItem> CartItems { get; }



        public async Task<int> SaveChangesAsync()
        {

           await _context.SaveChangesAsync();
            return 0;
        }
    }
}
