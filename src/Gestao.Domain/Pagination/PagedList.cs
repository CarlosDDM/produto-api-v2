namespace Gestao.Domain.Pagination; 

public class PagedList<T> : List<T>
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages {  get; set; }

    public PagedList(IEnumerable<T> items, int currentPage, int pageSize, int totalCount)
    {
        AddRange(items);
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
    }

}
