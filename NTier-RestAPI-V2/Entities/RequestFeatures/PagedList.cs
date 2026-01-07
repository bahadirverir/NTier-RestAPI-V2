using Microsoft.EntityFrameworkCore;

namespace Entities.RequestFeatures // Pagination işlemini gerçekleştiren kod yapısı.
{
    public class PagedList<T> : List<T>
    {
        public MetaData MetaData { get; private set; }

        public PagedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            MetaData = new MetaData
            {
                TotalCount = count,
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalPage = (int)Math.Ceiling(count / (double)pageSize)
            };
            AddRange(items);
        }

        // IEnumerable kaynaklarla kullanılabilir.
        public static PagedList<T> ToPagedList(IEnumerable<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count();
            var totalPages = (int)Math.Ceiling(count / (double)pageSize);
            
            if(pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;
            
            var items = source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedList<T>(items, count, pageNumber, pageSize);
        }

        public static async Task<PagedList<T>> ToPagedListAsync(IQueryable<T> source, int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var count = await EntityFrameworkQueryableExtensions.CountAsync(source, cancellationToken);
            var totalPages = (int)Math.Ceiling(count / (double)pageSize);

            if (pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;

            var items = await EntityFrameworkQueryableExtensions.ToListAsync(
                source.Skip((pageNumber - 1) * pageSize).Take(pageSize), cancellationToken);

            return new PagedList<T>(items, count, pageNumber, pageSize);
        }
    }
}