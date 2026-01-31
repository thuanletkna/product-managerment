using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Core.Domain.Entities;
using ProductManagement.Core.Models;
using ProductManagement.Core.Models.Products;
using ProductManagement.Core.Repositories;
using ProductManagement.Data.SeedWorks;

namespace ProductManagement.Data.Repositories
{
    public class ProductRepository : RepositoryBase<Product, Guid>, IProductRepository
    {
        private readonly IMapper _mapper;
        public ProductRepository(ProductManagementContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }

        public async Task<PagedResult<ProductDto>> GetAllPaging(string? keyword, Guid? categoryId, int pageIndex = 1, int pageSize = 10)
        {
            var query = _context.Products.AsQueryable();
            if(!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Name.Contains(keyword));
            }

            if(categoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == categoryId.Value);
            }

            var totalRow = await query.CountAsync();

            // Ensure pageIndex and pageSize are valid to avoid negative OFFSET
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            query = query.OrderByDescending(x => x.CreatedDate)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize);

            return new PagedResult<ProductDto>
            {
                Items = await _mapper.ProjectTo<ProductDto>(query).ToListAsync(),
                CurrentPage = pageIndex,
                RowCount = totalRow,
                PageSize = pageSize
            };
        }

        public async Task<ProductDto> GetBySlug(string slug)
        {
            var post = await _context.Products.FirstOrDefaultAsync(x => x.Slug == slug);
            if (post == null) throw new Exception($"Cannot find product with Slug: {slug}");
            return _mapper.Map<ProductDto>(post);
        }


        public Task<bool> IsSlugAlreadyExisted(string slug, Guid? currentId = null)
        {
            if (currentId.HasValue)
            {
                return _context.Products.AnyAsync(x => x.Slug == slug && x.Id != currentId.Value);
            }
            return _context.Products.AnyAsync(x => x.Slug == slug);
        }

        public async Task<ProductDto> CreateAsync(CreateUpdateProductDto request)
        {
            var entity = _mapper.Map<Product>(request);
            entity.Id = Guid.NewGuid();
            entity.CreatedDate = DateTime.Now;
            entity.ModifiedDate = DateTime.Now;

            _context.Products.Add(entity);
            return _mapper.Map<ProductDto>(entity);
        }

        public async Task<ProductDto> UpdateAsync(Guid id, CreateUpdateProductDto request)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Options)
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Inventory)
                .Include(p => p.Attributes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                throw new KeyNotFoundException("Product not found");

            product.Name = request.Name;
            product.Slug = request.Slug;
            product.Description = request.Description;
            product.ImageUrl = request.ImageUrl;
            product.CategoryId = request.CategoryId;


            // Validate duplicate attribute names
            if (request.Attributes
                .GroupBy(a => a.AttributeName.Trim().ToLower())
                .Any(g => g.Count() > 1))
            {
                throw new InvalidOperationException("Duplicate product attribute name.");
            }

            var inputAttributes = request.Attributes
                .Select(a => new
                {
                    Id = a.Id,
                    Name = a.AttributeName.Trim(),
                    Value = a.AttributeValue.Trim()
                })
                .ToList();

            // DELETE attributes not in input
            foreach (var existingAttr in product.Attributes.ToList())
            {
                var stillExists = inputAttributes.Any(a =>
                    a.Id.HasValue && a.Id.Value == existingAttr.Id);

                if (!stillExists)
                {
                    _context.Entry(existingAttr).State = EntityState.Deleted;
                }
            }

            // UPDATE existing attributes
            foreach (var attrDto in inputAttributes.Where(a => a.Id.HasValue))
            {
                var existingAttr = product.Attributes
                    .First(a => a.Id == attrDto.Id!.Value);

                existingAttr.AttributeName = attrDto.Name;
                existingAttr.AttributeValue = attrDto.Value;

                _context.Entry(existingAttr).State = EntityState.Modified;
            }

            // ADD new attributes
            foreach (var attrDto in inputAttributes.Where(a => !a.Id.HasValue))
            {
                var newAttr = new ProductAttribute
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    AttributeName = attrDto.Name,
                    AttributeValue = attrDto.Value
                };

                _context.Entry(newAttr).State = EntityState.Added;
            }


            // REMOVE VARIANTS NOT IN INPUT

            var incomingVariantIds = request.Variants
                .Where(v => v.Id.HasValue)
                .Select(v => v.Id!.Value)
                .ToHashSet();

            var variantsToRemove = product.Variants
                .Where(v => !incomingVariantIds.Contains(v.Id))
                .ToList();

            foreach (var v in variantsToRemove)
                _context.ProductVariants.Remove(v);

            foreach (var variantDto in request.Variants)
            {
                if (variantDto.Options
                    .GroupBy(o => o.OptionName.Trim().ToLower())
                    .Any(g => g.Count() > 1))
                {
                    throw new InvalidOperationException(
                        "Each variant can only have one value per option name."
                    );
                }

                ProductVariant variant;

                if (!variantDto.Id.HasValue)
                {
                    variant = new ProductVariant
                    {
                        Id = Guid.NewGuid(),
                        ProductId = product.Id,
                        SKU = variantDto.SKU,
                        Price = variantDto.Price,
                        ImageUrl = variantDto.ImageUrl,
                        IsActive = variantDto.IsActive
                    };

                    if (variantDto.Inventory != null)
                    {
                        variant.Inventory = new Inventory
                        {
                            VariantId = variant.Id,
                            Quantity = variantDto.Inventory.Quantity,
                            ReservedQuantity = variantDto.Inventory.ReservedQuantity
                        };
                    }

                    foreach (var opt in variantDto.Options)
                    {
                        variant.Options.Add(new ProductVariantOption
                        {
                            Id = Guid.NewGuid(),
                            VariantId = variant.Id,
                            OptionName = opt.OptionName.Trim(),
                            OptionValue = opt.OptionValue.Trim()
                        });
                    }

                    _context.Entry(variant).State = EntityState.Added;
                    continue;
                }

                
                variant = product.Variants.First(v => v.Id == variantDto.Id.Value);
                variant.SKU = variantDto.SKU;
                variant.Price = variantDto.Price;
                variant.ImageUrl = variantDto.ImageUrl;
                variant.IsActive = variantDto.IsActive;

                if (variantDto.Inventory != null)
                {
                    if (variant.Inventory == null)
                    {
                        variant.Inventory = new Inventory
                        {
                            VariantId = variant.Id,
                            Quantity = variantDto.Inventory.Quantity,
                            ReservedQuantity = variantDto.Inventory.ReservedQuantity
                        };
                    }
                    else
                    {
                        variant.Inventory.Quantity = variantDto.Inventory.Quantity;
                        variant.Inventory.ReservedQuantity = variantDto.Inventory.ReservedQuantity;
                    }
                }


                var inputOptions = variantDto.Options
                    .Select(o => new
                    {
                        Id = o.Id,
                        Name = o.OptionName.Trim(),
                        Value = o.OptionValue.Trim()
                    })
                    .ToList();

                foreach (var existingOpt in variant.Options.ToList())
                {
                    var stillExists = inputOptions.Any(o =>
                        o.Id.HasValue && o.Id.Value == existingOpt.Id);

                    if (!stillExists)
                    {
                        _context.Entry(existingOpt).State = EntityState.Deleted;
                    }
                }

                foreach (var optDto in inputOptions.Where(o => o.Id.HasValue))
                {
                    var existingOpt = variant.Options
                        .First(o => o.Id == optDto.Id!.Value);

                    existingOpt.OptionName = optDto.Name;
                    existingOpt.OptionValue = optDto.Value;

                    _context.Entry(existingOpt).State = EntityState.Modified;
                }

                foreach (var optDto in inputOptions.Where(o => !o.Id.HasValue))
                {
                    var newOpt = new ProductVariantOption
                    {
                        Id = Guid.NewGuid(),
                        VariantId = variant.Id,
                        OptionName = optDto.Name,
                        OptionValue = optDto.Value
                    };

                    _context.Entry(newOpt).State = EntityState.Added;
                }
            }

            await _context.SaveChangesAsync();

            return _mapper.Map<ProductDto>(product);
        }


        public async Task<Product?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _context.Products
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Options)
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Inventory)
                .Include(p => p.Attributes)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
