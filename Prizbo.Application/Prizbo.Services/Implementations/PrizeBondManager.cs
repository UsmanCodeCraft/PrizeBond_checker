using System.Threading.Tasks;
using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Repositories;
using Prizbo.WebApp.Models;

namespace Prizbo.Services
{
    public class PrizeBondManager : ManagerBase<PrizeBondModel, PrizeBond>, IPrizeBondManager
    {
        private readonly IPrizeBondRepository PrizeBondRepository;
        private readonly IDenominationRepository DenominationRepository;

        public PrizeBondManager(IPrizeBondRepository repository, IDenominationRepository denominationRepository, IMapper mapper) :base(repository, mapper)
        {
            PrizeBondRepository = repository;
            DenominationRepository = denominationRepository;
        }

        public async Task<PrizeBond> GetLastPrizeBondAsync()
        {
            return await PrizeBondRepository.GetLastPrizeBondAsync();
        }

        public async Task<IndexPageVM> GetPageLoadDataAsync()
        {
            var lastPrizeBond = await this.GetLastPrizeBondAsync();
            var lastPrizeBondDenominations = await DenominationRepository.GetDominationDraws(lastPrizeBond.DenominationID);

            return new IndexPageVM
            { 
                LastPrizeBond = lastPrizeBond,
                LastPrizeBondDenominationDraws = lastPrizeBondDenominations
            };
        }
    }
}