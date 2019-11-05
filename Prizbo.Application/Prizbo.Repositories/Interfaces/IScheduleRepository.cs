using Prizbo.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Prizbo.Repositories
{
    public interface IScheduleRepository : IGenericRepository<Schedule>
    {
        Task<IEnumerable<Schedule>> GetSiblingSchedulesAsync();
    }
}
