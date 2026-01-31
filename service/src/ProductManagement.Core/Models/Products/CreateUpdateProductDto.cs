using System.Collections.Generic;
using ProductManagement.Core.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Core.Models.Products
{
    public class CreateUpdateProductDto : EntityAuditBaseDto<Guid>
    {
        public required string Name { get; set; }

        public required string Slug { get; set; }
        [MaxLength(500)]
        public string Description { get; set; } = null!;
        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public Guid CategoryId { get; set; }
        public ICollection<CreateUpdateProductVariantDto> Variants { get; set; } = new List<CreateUpdateProductVariantDto>();
        public ICollection<CreateUpdateProductAttributeDto> Attributes { get; set; } = new List<CreateUpdateProductAttributeDto>();
    }
}
