using Microsoft.EntityFrameworkCore;
using Prizbo.Entities;

namespace Prizbo.Repositories
{
    public class UserTaskRepository : GenericRepository<UserTask>, IUserTaskRepository
    {
        public UserTaskRepository(DbContext context) : base(context)
        {

        }
    }
}
