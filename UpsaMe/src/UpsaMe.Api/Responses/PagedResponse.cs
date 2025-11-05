namespace UpsaMe.UpsaMe.Api.Responses;

public sealed class PagedResponse<TItem>
{
    public required IEnumerable<TItem> Items { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public long Total { get; init; }

    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(Total / (double)PageSize);
    public bool HasNext => Page < TotalPages;
    public bool HasPrevious => Page > 1;

    public static PagedResponse<TItem> Create(IEnumerable<TItem> items, int page, int pageSize, long total)
        => new() { Items = items, Page = page, PageSize = pageSize, Total = total };
}