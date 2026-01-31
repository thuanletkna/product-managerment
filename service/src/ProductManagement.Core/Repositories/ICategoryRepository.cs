using ProductManagement.Core.Domain.Entities;
using ProductManagement.Core.Models;
using ProductManagement.Core.Models.Categories;
using ProductManagement.Core.SeedWorks;

namespace ProductManagement.Core.Repositories
{
    public interface ICategoryRepository : IRepository<Category, Guid>
    {
        Task<Category?> GetBySlugAsync(string slug);
        Task<bool> IsSlugAlreadyExisted(string slug, Guid? currentId = null);
        Task<PagedResult<CategoryDto>> GetAllPaging(string? keyword, Guid? parentId, int pageIndex = 1, int pageSize = 10);
        Task<List<CategoryDto>> GetAllCachedAsync();
    }
}
