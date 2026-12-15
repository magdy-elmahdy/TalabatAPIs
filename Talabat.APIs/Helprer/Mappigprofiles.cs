using AutoMapper;
using Talabat.APIs.Dtos;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;

namespace Talabat.APIs.Helprer
{
    public class MappigProfiles : Profile
    {
        public MappigProfiles()
        {
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(d => d.BrandNme, O => O.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.CategoryName, O => O.MapFrom(S => S.Category.Name))
                .ForMember(d => d.PictureUrl, O => O.MapFrom<ProductPictureUrlResolver>());
          
            CreateMap<ProductCreateDto, Product>();
            //هيجيلك دي تي او حوله ل انتتي
            CreateMap<CustomerBasketDto, CustomerBasket>();
            CreateMap<BasketItemDto ,BasketItem>();
            CreateMap<Talabat.Core.Entities.Address, AddressDto>().ReverseMap();
            CreateMap<OrderAddressDto, Talabat.Core.Entities.Order_Aggregate.Address>();
        }
    }
}
