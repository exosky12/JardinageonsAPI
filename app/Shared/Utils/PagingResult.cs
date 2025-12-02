namespace Shared.Utils
{
    public class PagingResult<T>
    {

        public long TotalCount { get; set; }

        public int PageIndex { get; set; }

        public int CountPerPage { get; set; }

        public IEnumerable<T> Items { get; set; } = null!;
       
    }
}