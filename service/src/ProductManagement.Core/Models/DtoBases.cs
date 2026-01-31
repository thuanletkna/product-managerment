namespace ProductManagement.Core.Models
{
    public class EntityBaseDto<T>
    {
        public T Id { get; set; } = default!;
    }

    public class EntityBaseDto : EntityBaseDto<Guid>
    {
    }

    public class EntityAuditBaseDto<T> : EntityBaseDto<T>
    {
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }

    public class EntityAuditBaseDto : EntityAuditBaseDto<Guid>
    {
    }
}
