using System.Threading.Tasks;
using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Repositories;

namespace Prizbo.Services
{
    public class PrizeBondManager : ManagerBase<PrizeBondModel, PrizeBond>, IPrizeBondManager
    {
        private readonly IPrizeBondRepository PrizeBondRepository;
        public PrizeBondManager(IPrizeBondRepository repository, IMapper mapper) :base(repository, mapper)
        {
            PrizeBondRepository = repository;
        }

        public async Task<PrizeBond> GetLastPrizeBondAsync()
        {
            return await PrizeBondRepository.GetLastPrizeBondAsync();
        }
    }
}