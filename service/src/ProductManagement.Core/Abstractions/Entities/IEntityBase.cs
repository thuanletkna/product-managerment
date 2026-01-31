namespace ProductManagement.Core.Abstractions.Entities
{
    public interface IEntityBase<T>
    {
        T Id { get; set; }
    }
}
