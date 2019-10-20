using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Prizbo.Entities;
using Prizbo.Repositories;

namespace Prizbo.Services
{
    public class  DenominationManager: ManagerBase<Prizbo.Entities.Denomination, Prizbo.Entities.Denomination>, IDenominationManager
    {
        private readonly IDenominationRepository DenominationRepository;

        public DenominationManager(IDenominationRepository repository, IMapper mapper) : base(repository, mapper)
        {
            DenominationRepository = repository;
        }

        public async Task<IEnumerable<PrizeBond>> GetDominationDraws(int denominationID)
        {
            return await DenominationRepository.GetDominationDraws(denominationID);
        }
    }
}