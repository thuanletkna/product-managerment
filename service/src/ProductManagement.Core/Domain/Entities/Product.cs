using Microsoft.EntityFrameworkCore;
using ProductManagement.Core.Abstractions;
using ProductManagement.Core.Abstractions.Entities;
using ProductManagement.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Core.Domain.Entities
{
    [Table("Products")]
    [Index(nameof(Slug), IsUnique = true)]

    public class Product : EntityAuditBase<Guid>
    {
        [Required]
        [MaxLength(250)]
        public required string Name { get; set; }

        [Required]
        [Column(TypeName = "varchar(250)")]
        public required string Slug { get; set; }
        [MaxLength(500)]
        public string Description { get; set; } = null!;
        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public ProductStatus Status { get; set; }

        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public ICollection<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();
    }
}
