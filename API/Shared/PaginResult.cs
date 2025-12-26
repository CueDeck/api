namespace Shared
{
    public class PagingResult<T>
    {
        public long TotalCount { get; set; }
        public long PageIndex { get; set; }
        public long CountPerPage { get; set; }
        public IEnumerable<T> Items { get; set; } = null!;

        public PagingResult() { }

        public PagingResult(IEnumerable<T> items, long totalCount, long pageIndex, long countPerPage)
        {
            Items = items;
            TotalCount = totalCount;
            PageIndex = pageIndex;
            CountPerPage = countPerPage;
        }
    }
}
