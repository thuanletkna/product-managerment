using System;

namespace ProductManagement.Core.Models.Products
{
    public class CreateUpdateInventoryDto
    {
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; }
    }
}
