namespace Atlas.Application;

/// <summary>
/// Normalises caller-supplied paging parameters. Unclamped paging was a real defect:
/// <c>pageSize = 0</c> made <c>TotalPages</c> cast <c>(int)Infinity</c> (int.MinValue),
/// <c>pageNumber = 0</c> produced <c>Skip(-20)</c> (a SQL error on Postgres), and any
/// large <c>pageSize</c> dumped whole tables.
/// </summary>
public static class Pagination
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public static (int PageNumber, int PageSize) Clamp(int? pageNumber, int? pageSize)
    {
        var page = pageNumber ?? 1;
        var size = pageSize ?? DefaultPageSize;

        if (page < 1) page = 1;
        if (size < 1) size = DefaultPageSize;
        if (size > MaxPageSize) size = MaxPageSize;

        return (page, size);
    }

    /// <summary>Apply the clamped paging window to a query.</summary>
    public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query, int? pageNumber, int? pageSize)
    {
        var (page, size) = Clamp(pageNumber, pageSize);
        return query.Skip((page - 1) * size).Take(size);
    }
}
