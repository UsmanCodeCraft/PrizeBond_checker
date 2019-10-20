using Prizbo.Entities;
using System.Threading.Tasks;

namespace Prizbo.Repositories
{
    public interface IPrizeBondRepository : IGenericRepository<PrizeBond>
    {
        Task<PrizeBond> GetLastPrizeBondAsync();
    }
}
