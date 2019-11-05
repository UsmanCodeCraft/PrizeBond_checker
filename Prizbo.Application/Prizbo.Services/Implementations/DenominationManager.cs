using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Prizbo.Caching;
using Prizbo.Common.Cache;
using Prizbo.Entities;
using Prizbo.Repositories;

namespace Prizbo.Services
{
    public class  DenominationManager: ManagerBase<Prizbo.Entities.Denomination, Prizbo.Entities.Denomination>, IDenominationManager
    {
        private readonly IDenominationRepository DenominationRepository;
        private readonly IPrizeBondEnumerableCache PrizeBondEnumerableCache;
        public DenominationManager(IDenominationRepository repository, IPrizeBondEnumerableCache prizeBondEnumerableCache, IMapper mapper) : base(repository, mapper)
        {
            DenominationRepository = repository;
            PrizeBondEnumerableCache = prizeBondEnumerableCache;
        }

        public async Task<IEnumerable<PrizeBond>> GetDominationDrawsAsync(int denominationID)
        {
            var dominationDrawKey = string.Format(CacheKeys.GetDominationDrawKey, denominationID);
            var result = await PrizeBondEnumerableCache.GetOrCreate(dominationDrawKey, async () => await DenominationRepository.GetDominationDrawsAsync(denominationID));
            return result;
        }
    }
}