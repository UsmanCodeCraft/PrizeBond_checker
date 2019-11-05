using System.Collections.Generic;
using Prizbo.Entities;

namespace Prizbo.Caching
{
    public interface IScheduleEnumerableCache : IGenericCache<IEnumerable<Schedule>>
    {
    }
}