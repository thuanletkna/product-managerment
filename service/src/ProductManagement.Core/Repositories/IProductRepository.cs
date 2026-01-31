using ProductManagement.Core.Domain.Entities;
using ProductManagement.Core.Models;
using ProductManagement.Core.Models.Products;
using ProductManagement.Core.SeedWorks;

namespace ProductManagement.Core.Repositories
{
    public interface IProductRepository : IRepository<Product, Guid>
    {
        Task<PagedResult<ProductDto>> GetAllPaging(string? keyword, Guid? categoryId, int pageIndex = 1, int pageSize = 10);
        Task<ProductDto> CreateAsync(CreateUpdateProductDto request);
        Task<bool> IsSlugAlreadyExisted(string slug, Guid? currentId = null);
        Task<ProductDto> GetBySlug(string slug);
        Task<Product?> GetByIdWithDetailsAsync(Guid id);
        Task<ProductDto> UpdateAsync(Guid id, CreateUpdateProductDto request);
    }
}
