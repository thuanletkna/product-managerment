using ProductManagement.Core.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Core.Domain.Entities
{
    [Table("ProductVariants")]
    public class ProductVariant : EntityBase<Guid>
    {
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
        [MaxLength(250)]
        public string SKU { get; set; } = null!;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [MaxLength(500)]
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }

        public Inventory Inventory { get; set; } = null!;
        public ICollection<ProductVariantOption> Options { get; set; } = new List<ProductVariantOption>();
    }
}
