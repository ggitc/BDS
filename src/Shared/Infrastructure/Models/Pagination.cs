using System;

namespace ECommerceApp.Shared.Infrastructure.Models
{
    public class PaginationFilter
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public PaginationFilter(int pageNumber = 1, int pageSize = 10)
        {
            PageNumber = pageNumber > 0 ? pageNumber : 1;
            PageSize = pageSize > 0 ? Math.Min(pageSize, 100) : 10;
        }

        public int GetSkip() => (PageNumber - 1) * PageSize;
    }

    public class PaginatedResponse<T>
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public T[] Items { get; set; }

        public static PaginatedResponse<T> Create(T[] items, int totalCount, int pageNumber, int pageSize)
        {
            return new PaginatedResponse<T>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
