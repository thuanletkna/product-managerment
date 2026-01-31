using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using ProductManagement.Core.Domain.Entities;
using ProductManagement.Core.Models;
using ProductManagement.Core.Repositories;
using ProductManagement.Data.SeedWorks;
using ProductManagement.Core.Models.Categories;

namespace ProductManagement.Data.Repositories
{
    public class CategoryRepository : RepositoryBase<Category, Guid>, ICategoryRepository
    {
        private readonly IMapper _mapper;
        private readonly IDistributedCache _cache;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public CategoryRepository(ProductManagementContext context, IMapper mapper, IDistributedCache cache) : base(context)
        {
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<PagedResult<CategoryDto>> GetAllPaging(string? keyword, Guid? parentId, int pageIndex = 1, int pageSize = 10)
        {
            var query = _context.Categories.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Name.Contains(keyword));
            }

            if (parentId.HasValue)
            {
                query = query.Where(x => x.ParentId == parentId.Value);
            }

            var totalRow = await query.CountAsync();

            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            query = query.OrderByDescending(x => x.CreatedDate)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize);

            return new PagedResult<CategoryDto>
            {
                Items = await _mapper.ProjectTo<CategoryDto>(query).ToListAsync(),
                CurrentPage = pageIndex,
                RowCount = totalRow,
                PageSize = pageSize
            };
        }

        public async Task<List<CategoryDto>> GetAllCachedAsync()
        {
            var key = "categories:all";
            var cached = await _cache.GetStringAsync(key);
            if (!string.IsNullOrEmpty(cached))
            {
                return JsonSerializer.Deserialize<List<CategoryDto>>(cached, _jsonOptions)!;
            }

            var list = await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => _mapper.Map<CategoryDto>(c))
                .ToListAsync();

            var json = JsonSerializer.Serialize(list, _jsonOptions);
            await _cache.SetStringAsync(key, json, new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) });
            return list;
        }

        public async Task<Category?> GetBySlugAsync(string slug)
        {
            return await _context.Categories.FirstOrDefaultAsync(x => x.Slug == slug);
        }

        public Task<bool> IsSlugAlreadyExisted(string slug, Guid? currentId = null)
        {
            if (currentId.HasValue)
            {
                return _context.Categories.AnyAsync(x => x.Slug == slug && x.Id != currentId.Value);
            }
            return _context.Categories.AnyAsync(x => x.Slug == slug);
        }
    }
}
