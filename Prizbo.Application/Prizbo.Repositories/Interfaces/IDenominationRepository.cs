using Prizbo.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Prizbo.Repositories
{
    public interface IDenominationRepository : IGenericRepository<Denomination>
    {
        Task<IEnumerable<PrizeBond>> GetDominationDrawsAsync(int denominationID);
    }
}
