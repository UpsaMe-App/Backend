namespace UpsaMe.UpsaMe.Application.Common.Pagination;

public class PagedRequest   // <- antes era 'sealed class'
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = DefaultPageSize;

    public (int Skip, int Take) ToSkipTake()
    {
        var safePage = Page < 1 ? 1 : Page;
        var safeSize = PageSize < 1 ? DefaultPageSize : Math.Min(PageSize, MaxPageSize);
        var skip = (safePage - 1) * safeSize;
        return (skip, safeSize);
    }
}

