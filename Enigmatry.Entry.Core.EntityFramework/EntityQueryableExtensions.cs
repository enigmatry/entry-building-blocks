using System.Linq.Dynamic.Core;
using Enigmatry.Entry.Core.Entities;
using Enigmatry.Entry.Core.Paging;
using Microsoft.EntityFrameworkCore;

namespace Enigmatry.Entry.Core.EntityFramework;

public static class EntityQueryableExtensions
{
    extension<T>(IQueryable<T> query)
    {
        public async Task<T> SingleOrNotFoundAsync(CancellationToken cancellationToken = default)
        {
            var result = await query.SingleOrDefaultAsync(cancellationToken);
            return result ?? throw new EntityNotFoundException(typeof(T).Name);
        }

        public PagedResponse<T> ToPagedResponse(IPagedRequest request) =>
            query.ToPagedResponse(request, PagingDefaults.MaxPageSize);

        /// <summary>
        /// Returns one page of the query. The page size is clamped to between 1 and <paramref name="maxPageSize"/>,
        /// the page number to at least 1, and the response reports the values that were applied.
        /// </summary>
        public PagedResponse<T> ToPagedResponse(IPagedRequest request, int maxPageSize)
        {
            var page = Page.From(request, maxPageSize);
            var items = query.PageOf(request, page).ToList();
            return page.ToResponse(items, query.Count());
        }

        public Task<PagedResponse<T>> ToPagedResponseAsync(IPagedRequest request,
            CancellationToken cancellationToken = default) =>
            query.ToPagedResponseAsync(request, PagingDefaults.MaxPageSize, cancellationToken);

        /// <summary>
        /// Returns one page of the query. The page size is clamped to between 1 and <paramref name="maxPageSize"/>,
        /// the page number to at least 1, and the response reports the values that were applied.
        /// </summary>
        public async Task<PagedResponse<T>> ToPagedResponseAsync(IPagedRequest request, int maxPageSize,
            CancellationToken cancellationToken = default)
        {
            var page = Page.From(request, maxPageSize);
            var items = await query.PageOf(request, page).ToListAsync(cancellationToken);
            return page.ToResponse(items, await query.CountAsync(cancellationToken));
        }

        /// <summary>
        /// Returns every item of the query as a single page. Call it only where the query itself bounds the result,
        /// never on behalf of request data.
        /// </summary>
        public PagedResponse<T> ToUnpagedResponse() => UnpagedResponse(query.ToList());

        /// <summary>
        /// Returns every item of the query as a single page. Call it only where the query itself bounds the result,
        /// never on behalf of request data.
        /// </summary>
        public async Task<PagedResponse<T>> ToUnpagedResponseAsync(CancellationToken cancellationToken = default) =>
            UnpagedResponse(await query.ToListAsync(cancellationToken));

        private IQueryable<T> PageOf(IPagedRequest request, Page page)
        {
            var sorted = string.IsNullOrWhiteSpace(request.SortBy) ? query : query.OrderBy($"{request.SortBy} {request.SortDirection}");
            return sorted.Skip(page.Skip).Take(page.Size);
        }
    }

    private static PagedResponse<T> UnpagedResponse<T>(List<T> items) =>
        new() { Items = items, TotalCount = items.Count, PageNumber = 1, PageSize = items.Count };

    private readonly record struct Page(int Number, int Size)
    {
        public int Skip => (Number - 1) * Size;

        public static Page From(IPagedRequest request, int maxPageSize)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentOutOfRangeException.ThrowIfLessThan(maxPageSize, 1);

            var size = Math.Clamp(request.PageSize, 1, maxPageSize);
            // Caps the page number so that Skip, (number - 1) * size, cannot overflow.
            var lastPageWithinRange = (int)Math.Min((long)int.MaxValue / size + 1, int.MaxValue);
            var number = Math.Clamp(request.PageNumber, 1, lastPageWithinRange);
            return new Page(number, size);
        }

        public PagedResponse<T> ToResponse<T>(List<T> items, int totalCount) =>
            new() { Items = items, TotalCount = totalCount, PageNumber = Number, PageSize = Size };
    }
}
