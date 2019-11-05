using Microsoft.Extensions.Caching.Memory;
using Prizbo.Entities;

namespace Prizbo.Caching
{
    public class PrizeBondCache: GenericCache<PrizeBond>, IPrizeBondCache
    {
        public PrizeBondCache(IMemoryCache memoryCache): base(memoryCache)
        {

        }
    }
}
