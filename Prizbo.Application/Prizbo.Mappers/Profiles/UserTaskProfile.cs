using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;

namespace Prizbo.Mappers.Profiles
{
    public class CityProfile : Profile
    {
        public CityProfile()
        {
            CreateMap<City, CityModel>().ReverseMap();
        }
    }
}
