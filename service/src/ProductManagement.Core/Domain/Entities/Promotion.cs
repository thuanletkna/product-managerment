using ProductManagement.Core.Abstractions;
using ProductManagement.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Core.Domain.Entities
{
    [Table("Promotions")]
    public class Promotion : EntityAuditBase<Guid>
    {
        public string Name { get; set; } = null!;
        public PromotionType Type { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        [MaxLength(50)]
        public int Priority { get; set; }
        public bool IsActive { get; set; }

        public ICollection<PromotionItem> Items { get; set; } = new List<PromotionItem>();
    }
}
