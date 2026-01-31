using ProductManagement.Core.Abstractions;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Core.Domain.Entities
{
    [Table("ProductVariantOptions")]
    public class ProductVariantOption : EntityBase<Guid>
    {
        public Guid VariantId { get; set; }
        public ProductVariant Variant { get; set; } = null!;
        [MaxLength(250)]
        public string OptionName { get; set; } = null!;
        [MaxLength(250)]
        public string OptionValue { get; set; } = null!;
    }
}
