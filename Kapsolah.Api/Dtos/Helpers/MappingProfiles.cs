using AutoMapper;
using Kapsolah.Core.Model.Basket;
using Kapsolah.Core.Model.Medication;
using Kapsolah.Core.Model.Order_Aggregate;

namespace Kapsolah.Api.Dtos.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Medication, MedicationToReturnDto>()
                .ForMember(d => d.Brand, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.Category, o => o.MapFrom(s => s.Category.Name))
                .ForMember(d=>d.PictureUrl,o=>o.MapFrom<MedicationPictureUrlResolver>());

            CreateMap<CustomerBasketDto, CustomerBasket>();
            CreateMap<BasketItem, BasketItemDto>();

            CreateMap<AddressDto, Address>();
           
        }
    }
}
