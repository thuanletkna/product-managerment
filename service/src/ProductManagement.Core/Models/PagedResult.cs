namespace ProductManagement.Core.Models
{
    public class PagedResult<T> : PagedResultBase where T : class
    {
        public List<T> Items { get; set; }

        // Backing TotalCount to RowCount to ensure consistency
        public int TotalCount
        {
            get => RowCount;
            set => RowCount = value;
        }

        public PagedResult()
        {
            Items = new List<T>();
        }
    }
}
