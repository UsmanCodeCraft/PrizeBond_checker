using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly IPrizeBondRepository PrizeBondRepository;

        public PrizeBondDrawResultManager(IPrizeBondDrawResultRepository repository,
            IPrizeBondRepository prizeBondRepository, IMapper mapper) : base(repository, mapper)
        {
            PrizeBondDrawResultRepository = repository;
            PrizeBondRepository = prizeBondRepository;
        }

        public async Task<PrizeBondMultiple> SearchPrizeBondAsync(int denominationID, int drawNumber, IEnumerable<string> prizeBondNumbers) =>
            await PrizeBondDrawResultRepository.SearchPrizeBondAsync(denominationID, drawNumber, prizeBondNumbers);        
    }
}