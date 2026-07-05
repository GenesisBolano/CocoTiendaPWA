namespace CocoTienda.Helpers
{
    public class Pager
    {
        public int TotalPages { get; private set; }
        public int CurrentPage { get; private set; }
        public int PageSize { get; private set; }

        public Pager(int totalItems, int page, int pageSize)
        {
            TotalPages = (int)Math.Ceiling((decimal)totalItems / (decimal)pageSize);
            CurrentPage = page;
            PageSize = pageSize;
        }
    }
}
