using Microsoft.Extensions.Caching.Memory;
using Prizbo.Entities;
using System.Collections.Generic;

namespace Prizbo.Caching
{
    public class ScheduleEnumerableCache : GenericCache<IEnumerable<Schedule>>, IScheduleEnumerableCache
    {
        public ScheduleEnumerableCache(IMemoryCache memoryCache): base(memoryCache)
        {

        }
    }
}
