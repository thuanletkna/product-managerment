namespace ProductManagement.Core.Abstractions.Entities
{
    public interface IEntityAuditBase<T> : IEntityBase<T>, IAuditAble
    {
    }
}
