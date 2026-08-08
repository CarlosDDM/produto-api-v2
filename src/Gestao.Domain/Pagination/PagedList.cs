namespace Gestao.Domain.Pagination;

public class PagedList<T>
{
    public IReadOnlyList<T> Items { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages {  get; set; }

    public PagedList(IEnumerable<T> items, int currentPage, int pageSize, int totalCount)
    {
        Items = items.ToList();
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
    }

}
