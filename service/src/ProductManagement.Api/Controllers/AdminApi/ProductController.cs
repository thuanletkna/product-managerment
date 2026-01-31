using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Core.Models;
using ProductManagement.Core.Models.Products;
using ProductManagement.Core.SeedWorks;

namespace ProductManagement.Api.Controllers.AdminApi
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll()
        {
            var items = await _unitOfWork.Products.GetAllAsync();
            return Ok(_mapper.Map<List<ProductDto>>(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(Guid id)
        {
            var entity = await _unitOfWork.Products.GetByIdWithDetailsAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<ProductDto>(entity));
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateUpdateProductDto request)
        {
            if (await _unitOfWork.Products.IsSlugAlreadyExisted(request.Slug))
                return BadRequest("Slug already exists.");

            var dto = await _unitOfWork.Products.CreateAsync(request);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id,[FromBody] CreateUpdateProductDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Slug uniqueness (exclude current product)
                if (await _unitOfWork.Products.IsSlugAlreadyExisted(request.Slug, id))
                    return BadRequest(new { message = "Slug already exists." });

                var updated = await _unitOfWork.Products.UpdateAsync(id, request);

                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var entity = await _unitOfWork.Products.GetByIdAsync(id);
            if (entity == null) return NotFound();

            _unitOfWork.Products.Remove(entity);
            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? NoContent() : BadRequest();
        }

        [HttpGet]
        [Route("paging")]
        public async Task<ActionResult<PagedResult<ProductDto>>> GetAllPaging(string? filter, Guid? categoryId,
            int pageIndex, int pageSize = 10, int? totalCount = null)
        {
            var result = await _unitOfWork.Products.GetAllPaging(filter, categoryId, pageIndex, pageSize);
            if (totalCount.HasValue)
            {
                result.TotalCount = totalCount.Value;
            }
            return Ok(result);
        }
    }
}
