namespace Hotel.Presentation.Helpers
{
    /// <summary>
    /// One page of a list. HasMore is read from the page itself instead of a total count query, so the
    /// number shown to a user is always something the API actually returned.
    /// </summary>
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = [];
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public bool HasMore => Items.Count() == PageSize;
    }
}
