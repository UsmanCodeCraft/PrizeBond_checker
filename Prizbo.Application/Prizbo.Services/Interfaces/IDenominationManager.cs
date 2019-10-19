using System.Collections.Generic;
using System.Threading.Tasks;

namespace Prizbo.Services
{
    public interface IDenominationManager : IManager<Prizbo.Entities.Denomination>
    {
        Task<IEnumerable<int>> GetDominationDraws(int denominationID);
    }
}