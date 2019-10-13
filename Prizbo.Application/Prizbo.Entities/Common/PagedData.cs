using System.Collections.Generic;

namespace Prizbo.Entities
{
    public class PagedData<T> where T : class
    {
        public IEnumerable<T> Items { get; set; }
        public int TotalCount { get; set; }
    }
}