using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;

namespace Prizbo.Mappers.Profiles
{
    public class UserTaskProfile : Profile
    {
        public UserTaskProfile()
        {
            CreateMap<UserTask, UserTaskModel>().ReverseMap();
            //CreateMap<UserTaskModel, UserTask>();
        }
    }
}
