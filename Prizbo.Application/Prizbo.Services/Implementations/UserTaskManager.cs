using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Repositories;

namespace Prizbo.Services
{
    public class UserTaskManager : ManagerBase<UserTaskModel, UserTask>, IUserTaskManager
    {
        private readonly IUserTaskRepository UserTaskRepository;
        public UserTaskManager(IUserTaskRepository repository, IMapper mapper) :base(repository, mapper)
        {
            UserTaskRepository = repository;
        }
    }
}