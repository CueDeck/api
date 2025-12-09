namespace Shared
{
    public class PagingResult<T>
    {
        public long TotalCount { get; set; }
        public long PageIndex { get; set; }
        public long CountPerPage { get; set; }
        public IEnumerable<T> Items { get; set; } = null!;

    }
}
