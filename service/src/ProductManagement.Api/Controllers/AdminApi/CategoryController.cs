using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Core.Domain.Entities;
using ProductManagement.Core.Models;
using ProductManagement.Core.Models.Categories;
using ProductManagement.Core.Models.Products;
using ProductManagement.Core.SeedWorks;

namespace ProductManagement.Api.Controllers.AdminApi
{
    [Route("api/categories")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateUpdateCategoryDto request)
        {
            var entity = _mapper.Map<CreateUpdateCategoryDto, Category>(request);
            entity.Id = Guid.NewGuid();
            entity.CreatedDate = DateTime.Now;
            _unitOfWork.Categories.Add(entity);
            var result = await _unitOfWork.CompleteAsync();
            if (result > 0)
            {
                var dto = _mapper.Map<CategoryDto>(entity);
                // invalidate caches
                var cache = HttpContext.RequestServices.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>();
                await cache.RemoveAsync("categories:all");
                return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
            }
            return BadRequest();
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CategoryDto>> GetById(Guid id)
        {
            var dto = await _unitOfWork.Categories.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] CreateUpdateCategoryDto request)
        {
            var entity = await _unitOfWork.Categories.GetByIdAsync(id);
            if (entity == null) return NotFound();

            // check slug uniqueness
            if (await _unitOfWork.Categories.IsSlugAlreadyExisted(request.Slug, id))
            {
                return BadRequest("Slug already exists.");
            }

            _mapper.Map(request, entity);
            entity.ModifiedDate = DateTime.Now;

            var result = await _unitOfWork.CompleteAsync();
            if (result > 0)
            {
                var dto = _mapper.Map<CategoryDto>(entity);
                var cache = HttpContext.RequestServices.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>();
                await cache.RemoveAsync("categories:all");
                return Ok(dto);
            }

            return BadRequest();
        }

        [HttpGet]
        [Route("paging")]
        public async Task<ActionResult<PagedResult<CategoryDto>>> GetAllPaging(string? filter, Guid? categoryId,
            int pageIndex, int pageSize = 10, int? totalCount = null)
        {
            var result = await _unitOfWork.Categories.GetAllPaging(filter, categoryId, pageIndex, pageSize);
            if (totalCount.HasValue)
            {
                result.TotalCount = totalCount.Value;
            }
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll()
        {
            var list = await _unitOfWork.Categories.GetAllAsync();
            return Ok(list);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var entity = await _unitOfWork.Categories.GetByIdAsync(id);
            if (entity == null) return NotFound();

            _unitOfWork.Categories.Remove(entity);
            var result = await _unitOfWork.CompleteAsync();
            if (result > 0)
            {
                var cache = HttpContext.RequestServices.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>();
                await cache.RemoveAsync("categories:all");
                return NoContent();
            }
            return BadRequest();
        }
    }
}
