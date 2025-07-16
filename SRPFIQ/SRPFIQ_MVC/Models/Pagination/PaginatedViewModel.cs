namespace SRPFIQ_MVC.Models.Pagination
{
    public class PaginatedViewModel<T>
    {
        public IEnumerable<T> Items { get; set; } = [];

        public int TotalCount { get; set; }
        public int Start { get; set; }
        public int Limit { get; set; }

        public int CurrentPage => (Limit == 0) ? 0 : (Start / Limit) + 1;
        public int TotalPages => (Limit == 0) ? 0 : (int)Math.Ceiling((double)TotalCount / Limit);

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
