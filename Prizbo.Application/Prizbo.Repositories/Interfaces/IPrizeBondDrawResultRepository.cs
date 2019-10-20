using Prizbo.Entities;
using Prizbo.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Prizbo.Repositories
{
    public interface IPrizeBondDrawResultRepository : IGenericRepository<PrizeBondDrawResult>
    {
        Task<IEnumerable<PrizeBondResult>> SearchPrizeBondAsync(int denominationID, int drawNumber, IEnumerable<string> prizeBondNumbers);
    }
}
