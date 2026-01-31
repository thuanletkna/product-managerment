using System;
using System.Collections.Generic;

namespace ProductManagement.Core.Models.Products
{
    public class CreateUpdateProductVariantDto
    {
        public Guid? Id { get; set; }
        public string SKU { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public CreateUpdateInventoryDto? Inventory { get; set; }
        public ICollection<CreateUpdateProductVariantOptionDto> Options { get; set; } = new List<CreateUpdateProductVariantOptionDto>();
    }
}
