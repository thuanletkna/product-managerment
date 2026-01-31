using System.ComponentModel.DataAnnotations;
using ProductManagement.Core.Models.Categories;

namespace ProductManagement.Core.Models.Products
{
    public class ProductDto : EntityAuditBaseDto<Guid>
    {
        public required string Name { get; set; }

        public required string Slug { get; set; }
        [MaxLength(500)]
        public string Description { get; set; } = null!;
        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public Guid CategoryId { get; set; }
        public CategoryDto Category { get; set; } = null!;

        public ICollection<ProductVariantDto> Variants { get; set; } = new List<ProductVariantDto>();
        public ICollection<ProductAttributeDto> Attributes { get; set; } = new List<ProductAttributeDto>();
    }
}
