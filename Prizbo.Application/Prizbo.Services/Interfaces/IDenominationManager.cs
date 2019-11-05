using Prizbo.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Prizbo.Services
{
    public interface IDenominationManager : IManager<Prizbo.Entities.Denomination>
    {
        Task<IEnumerable<PrizeBond>> GetDominationDrawsAsync(int denominationID);
    }
}