using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using ProductManagement.Core.Repositories;
using ProductManagement.Core.SeedWorks;
using ProductManagement.Data.Repositories;

namespace ProductManagement.Data.SeedWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ProductManagementContext _context;
        public UnitOfWork(ProductManagementContext context, IMapper mapper, IDistributedCache cache)
        {
            _context = context;
            Products = new ProductRepository(context, mapper);
            Categories = new CategoryRepository(context, mapper, cache);
        }
        public IProductRepository Products { get; private set; }
        public ICategoryRepository Categories { get; private set; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
