using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.ViewModels
{
    public class PagedResult<T> where T: class
    {
        public PagedResult() 
        { 
        
        }
        public List<T> Data { get; set; } = new();
        public int TotalItems { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public static PagedResult<T> FromQuery<TSource>(
            IQueryable<TSource> query,
            Func<TSource, T> selector,
            int pageNumber,
            int pageSize)
        {
            pageSize = Math.Clamp(pageSize, 1, 100);
            var totalItems = query.Count();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            pageNumber = Math.Clamp(pageNumber, 1, totalPages);

            var data = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList()
                .Select(selector)
                .ToList();

            return new PagedResult<T>
            {
                Data = data,
                TotalItems = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
