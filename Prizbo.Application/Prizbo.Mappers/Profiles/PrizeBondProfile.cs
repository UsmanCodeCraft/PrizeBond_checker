using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;

namespace Prizbo.Mappers.Profiles
{
    public class PrizeBondProfile : Profile
    {
        public PrizeBondProfile()
        {
            CreateMap<PrizeBond, PrizeBondModel>().ReverseMap();
        }
    }

}
