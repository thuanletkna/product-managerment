using System;

namespace ProductManagement.Core.Models.Products
{
    public class CreateUpdateProductAttributeDto
    {
        public Guid? Id { get; set; }
        public Guid? ProductId { get; set; }
        public string AttributeName { get; set; } = null!;
        public string AttributeValue { get; set; } = null!;
    }
}
