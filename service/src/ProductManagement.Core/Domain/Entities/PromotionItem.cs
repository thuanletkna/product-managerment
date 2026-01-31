using ProductManagement.Core.Abstractions;
using ProductManagement.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Core.Domain.Entities
{
    [Table("PromotionItems")]
    public class PromotionItem : EntityBase<Guid>
    {
        public Guid PromotionId { get; set; }
        public Promotion Promotion { get; set; } = null!;

        public PromotionTargetType TargetType { get; set; }
        public Guid TargetId { get; set; }

        public DiscountType DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
    }
}
