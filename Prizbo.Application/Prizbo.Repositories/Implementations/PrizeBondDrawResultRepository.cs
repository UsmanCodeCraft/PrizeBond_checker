using Microsoft.EntityFrameworkCore;
using Prizbo.Entities;

namespace Prizbo.Repositories
{
    public class PrizeBondDrawResultRepository : GenericRepository<PrizeBondDrawResult>, IPrizeBondDrawResultRepository
    {
        public PrizeBondDrawResultRepository(DbContext context) : base(context)
        {

        }
    }
}
