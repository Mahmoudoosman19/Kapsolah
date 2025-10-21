using AutoMapper;
using order = Kapsolah.Core.Model.Order_Aggregate.Order;
using Kapsolah.Api.Dtos.Order;
using Kapsolah.Core.Model.Basket;
using Kapsolah.Core.Model.Product;
using Kapsolah.Core.Model.Order_Aggregate;
using UserAddress = Kapsolah.Core.Model.Identity.Address;

namespace Kapsolah.Api.Dtos.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(d => d.Brand, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.Category, o => o.MapFrom(s => s.Category.Name))
                .ForMember(d=>d.PictureUrl,o=>o.MapFrom<ProductPictureUrlResolver>());

            CreateMap<CustomerBasketDto, CustomerBasket>();
            CreateMap<BasketItem, BasketItemDto>();

            CreateMap<AddressDto, Address>();
            CreateMap<UserAddress, AddressDto>();
            CreateMap<AddressDto,UserAddress>();

            CreateMap<order, OrderToReturnDto>()
                .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName))
                .ForMember(d => d.DeliveryMethodCost, o => o.MapFrom(s => s.DeliveryMethod.Cost));
            //.ForMember(d=>d.Total,o=>o.MapFrom(s=>s.g))

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductId, o => o.MapFrom(s => s.Product.ProductId))
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.ProductName))
                .ForMember(d => d.PictureUrl, o => o.MapFrom(s => s.Product.PictureUrl))
                .ForMember(d => d.PictureUrl, o => o.MapFrom<OrderItemPictureUrlResolver>());



        }
    }
}
