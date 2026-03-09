using AutoMapper;
using RentACar.Core.DTOs;
using RentACar.Core.Entities;

namespace RentACar.Business.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity -> DTO eşleşmelerini tanımlıyoruz
            CreateMap<Car, CarDetailDto>().ReverseMap();
            CreateMap<Rental, RentalDetailDto>().ReverseMap();
        }
    }
}