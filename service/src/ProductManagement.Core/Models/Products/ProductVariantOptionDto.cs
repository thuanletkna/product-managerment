using System;

namespace ProductManagement.Core.Models.Products
{
    public class ProductVariantOptionDto
    {
        public Guid Id { get; set; }
        public string OptionName { get; set; } = null!;
        public string OptionValue { get; set; } = null!;
    }
}
