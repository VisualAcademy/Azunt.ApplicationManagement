using System.Collections.Generic;
using System.Linq;

namespace Azunt.ApplicationManagement;

/// <summary>
/// Represents a paged result set.
/// </summary>
public class ArticleSet<T, TCount>
{
    public IEnumerable<T> Items { get; set; }

    public TCount? TotalCount { get; set; }

    public ArticleSet()
    {
        Items = Enumerable.Empty<T>();
        TotalCount = default;
    }

    public ArticleSet(IEnumerable<T>? items, TCount totalCount)
    {
        Items = items ?? Enumerable.Empty<T>();
        TotalCount = totalCount;
    }
}
