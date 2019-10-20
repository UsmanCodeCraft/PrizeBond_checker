using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Models.ViewModels;
using Prizbo.Repositories;

namespace Prizbo.Services
{
    public class PrizeBondDrawResultManager : ManagerBase<PrizeBondDrawResultModel, PrizeBondDrawResult>, IPrizeBondDrawResultManager
    {
        private readonly IPrizeBondDrawResultRepository PrizeBondDrawResultRepository;
        public PrizeBondDrawResultManager(IPrizeBondDrawResultRepository repository, IMapper mapper) :base(repository, mapper)
        {
            PrizeBondDrawResultRepository = repository;
        }

        public async Task<IEnumerable<PrizeBondResult>> SearchPrizeBondAsync(int denominationID, int drawNumber, IEnumerable<string> prizeBondNumbers)
        {
            return await PrizeBondDrawResultRepository.SearchPrizeBondAsync(denominationID, drawNumber, prizeBondNumbers);
        }
    }
}