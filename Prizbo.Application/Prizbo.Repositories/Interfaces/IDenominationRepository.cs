using Prizbo.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Prizbo.Repositories
{
    public interface IDenominationRepository : IGenericRepository<Denomination>
    {
        Task<IEnumerable<int>> GetDominationDraws(int denominationID);
    }
}
