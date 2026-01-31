using ProductManagement.Core.Domain.Entities;

namespace ProductManagement.Core.Models.Categories
{
    public class CategoryDto : EntityAuditBaseDto<Guid>
    {
        public required string Name { get; set; }
        public required string Slug { get; set; }
        public Guid? ParentId { get; set; }
    }
}
