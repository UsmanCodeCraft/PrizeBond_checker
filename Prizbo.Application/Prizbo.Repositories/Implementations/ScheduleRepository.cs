using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Prizbo.Entities;

namespace Prizbo.Repositories
{
    public class ScheduleRepository: GenericRepository<Schedule>, IScheduleRepository
    {
        public ScheduleRepository(DbContext context):base(context)
        {

        }

        public async Task<IEnumerable<Schedule>> GetSiblingSchedulesAsync()
        {
            var currentDate = DateTime.Now;
            IQueryable<Schedule> query;

            IQueryable<Schedule> prevQuery = this.context.Set<Schedule>();
            prevQuery = prevQuery.OrderByDescending(s => s.Date);
            prevQuery = prevQuery.Where(s => s.Date <= currentDate);
            prevQuery = prevQuery.Include(s => s.City);
            prevQuery = prevQuery.Include(s => s.Denomination);
            prevQuery = prevQuery.Take(3);

            IQueryable<Schedule> nextQuery = this.context.Set<Schedule>();
            nextQuery = nextQuery.OrderBy(s => s.Date);
            nextQuery = nextQuery.Where(s => s.Date >= currentDate);
            nextQuery = nextQuery.Include(s => s.City);
            nextQuery = nextQuery.Include(s => s.Denomination);
            nextQuery = nextQuery.Take(3);

            query = prevQuery.Union(nextQuery);

            var all = await query.ToListAsync();
            var next = await nextQuery.ToListAsync();
            var prev = await prevQuery.ToListAsync();

            return await query.ToListAsync();
        }
    }
}