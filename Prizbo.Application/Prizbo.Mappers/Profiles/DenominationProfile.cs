using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;

namespace Prizbo.Mappers.Profiles
{
    public class DenominationProfile : Profile
    {
        public DenominationProfile()
        {
            CreateMap<Denomination, DenominationModel>().ReverseMap();
        }
    }

}
