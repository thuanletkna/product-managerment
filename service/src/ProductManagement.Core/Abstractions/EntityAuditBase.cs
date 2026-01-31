using ProductManagement.Core.Abstractions.Entities;

namespace ProductManagement.Core.Abstractions
{
    public abstract class EntityAuditBase<T> : EntityBase<T>, IEntityAuditBase<T>
    {
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}