using ProductManagement.Core.Abstractions;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Core.Domain.Entities
{
    [Table("ProductAttributes")]
    public class ProductAttribute : EntityBase<Guid>
    {

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
        [MaxLength(250)]
        public string AttributeName { get; set; } = null!;
        [MaxLength(250)]
        public string AttributeValue { get; set; } = null!;
    }
}
