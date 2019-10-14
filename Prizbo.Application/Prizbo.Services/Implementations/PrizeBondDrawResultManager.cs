using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;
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
    }
}