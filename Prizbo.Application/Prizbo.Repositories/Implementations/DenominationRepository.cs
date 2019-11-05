using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Prizbo.Entities;
using System.Threading.Tasks;

namespace Prizbo.Repositories
{
    public class DenominationRepository : GenericRepository<Denomination>, IDenominationRepository
    {
        public DenominationRepository(DbContext context):base(context)
        {

        }

        public async Task<IEnumerable<PrizeBond>> GetDominationDrawsAsync(int denominationID)
        {
            IQueryable<PrizeBond> query = this.context.Set<PrizeBond>();
            query = query.Where(s => s.DenominationID == denominationID);
            query = query.OrderByDescending(s => s.DrawDate);

            return await query.ToListAsync();
        }
    }
}
