using Microsoft.EntityFrameworkCore;
using Prizbo.Entities;
using System.Threading.Tasks;
using System.Linq;

namespace Prizbo.Repositories
{
    public class PrizeBondRepository: GenericRepository<PrizeBond>, IPrizeBondRepository
    {
        public PrizeBondRepository(DbContext context):base(context)
        {

        }

        public async Task<PrizeBond> GetLastPrizeBondAsync()
        {
            IQueryable<PrizeBond> query = this.context.Set<PrizeBond>();
            query = query.OrderByDescending(s => s.DrawDate);
            query = query.Include(s => s.City);
            query = query.Include(s => s.Denomination);
            query = query.Take(1);

            return (await query.ToListAsync()).First();
        }
    }
}
