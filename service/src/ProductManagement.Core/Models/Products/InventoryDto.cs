using System;

namespace ProductManagement.Core.Models.Products
{
    public class InventoryDto
    {
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
