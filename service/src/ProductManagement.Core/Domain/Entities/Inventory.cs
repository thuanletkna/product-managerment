using ProductManagement.Core.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Core.Domain.Entities
{

    [Table("Inventories")]
    public class Inventory : EntityBase<Guid>
    {
        public Guid VariantId { get; set; }
        public ProductVariant Variant { get; set; } = null!;
        [MaxLength(50)]
        public int Quantity { get; set; }
        [MaxLength(50)]
        public int ReservedQuantity { get; set; }
    }
}
