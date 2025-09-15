using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace _1509.Models
{
    public class PagedList<T> : List<T>
    {
        public PagedList(IQueryable<T> query, QueryOptions? options = null)
        {
            CurrentPage = options?.CurrentPage ?? 1;
            PageSize = options?.PageSize ?? 10;

            int queryCount = query.Count();
            TotalPages = (int)Math.Ceiling(queryCount / (double)PageSize);

            AddRange(query.Skip((CurrentPage - 1) * PageSize).Take(PageSize));
        }

        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
