using System.Collections.Generic;
using Prizbo.Entities;

namespace Prizbo.Caching
{
    public interface IPrizeBondEnumerableCache : IGenericCache<IEnumerable<PrizeBond>>
    {
    }
}