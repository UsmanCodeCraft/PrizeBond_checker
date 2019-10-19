using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;

namespace Prizbo.Mappers.Profiles
{
    public class PrizeBondDrawResultProfile : Profile
    {
        public PrizeBondDrawResultProfile()
        {
            CreateMap<PrizeBondDrawResult, PrizeBondDrawResultModel>();
            CreateMap<PrizeBondDrawResultModel, PrizeBondDrawResult>();
        }
    }

}
