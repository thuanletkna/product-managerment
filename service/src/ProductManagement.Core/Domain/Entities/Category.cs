using Microsoft.EntityFrameworkCore;
using ProductManagement.Core.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Core.Domain.Entities
{
    [Table("Categories")]
    [Index(nameof(Slug), IsUnique = true)]
    public class Category :  EntityAuditBase<Guid>
    {
        [Required]
        [MaxLength(250)]
        public required string Name { get; set; }

        [Required]
        [Column(TypeName = "varchar(250)")]
        public required string Slug { get; set; }
        public Guid? ParentId { get; set; }
        public Category? Parent { get; set; }

        public ICollection<Category> Children { get; set; } = new List<Category>();

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
