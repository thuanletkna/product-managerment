using ProductManagement.Core.Repositories;

namespace ProductManagement.Core.SeedWorks
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }

        Task<int> CompleteAsync();
    }
}
