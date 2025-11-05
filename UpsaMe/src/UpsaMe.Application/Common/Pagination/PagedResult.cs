namespace UpsaMe.UpsaMe.Application.Common.Pagination;

/// <summary>
/// Resultado genérico de una consulta paginada.
/// Devuelve los elementos y metadatos (total, páginas, etc.)
/// </summary>
public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;

    public PagedResult(IEnumerable<T> items, int totalCount, int page, int pageSize)
    {
        Items = items.ToList();
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }

    /// <summary>Convierte directamente desde IQueryable (usando LINQ to Entities).</summary>
    public static async Task<PagedResult<T>> CreateAsync(IQueryable<T> source, int page, int pageSize, CancellationToken ct = default)
    {
        var count = await Task.Run(() => source.Count(), ct);
        var skip = (page - 1) * pageSize;
        var items = await Task.Run(() => source.Skip(skip).Take(pageSize).ToList(), ct);
        return new PagedResult<T>(items, count, page, pageSize);
    }
}