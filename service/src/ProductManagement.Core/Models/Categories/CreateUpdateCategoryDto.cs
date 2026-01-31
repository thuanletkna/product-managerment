using System;

namespace ProductManagement.Core.Models.Categories
{
    public class CreateUpdateCategoryDto
    {
        public required string Name { get; set; }
        public required string Slug { get; set; }
        public Guid? ParentId { get; set; }
    }
}
