using AutoMapper;
using DomianLayer.Models.BasketModule;
using DomianLayer.Models.IdentityModule;
using DomianLayer.Models.OrderModule;
using DomianLayer.Models.ProductModule;
using Microsoft.Extensions.Options;
using Shared.DTOs;
using Shared.DTOs.BasketDTOs;
using Shared.DTOs.IdentityDTOs;
using Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles() 
        {
            #region Product
            CreateMap<Product, ProductDto>()
                .ForMember(dest=>dest.BrandName,options=>options.MapFrom(src=>src.ProductBrand.Name))
                .ForMember(dest=>dest.TypeName,options=>options.MapFrom(src=>src.ProductType.Name))
                .ForMember(dest=>dest.PictureUrl,options=>options.MapFrom<PictureUrlResolver>());
            CreateMap<ProductType,TypeDto>();
            CreateMap<ProductBrand, BrandDto>();
            #endregion
            #region Basket
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();

            #endregion
            #region Identity
            CreateMap<Address,AddressDTO>().ReverseMap();
            #endregion
            #region Order
            CreateMap<ShippingAddressDto, ShippingAddress>().ReverseMap();
            CreateMap<Order, OrderToReturnDto>()
                .ForMember(D => D.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName))
                .ForMember(d=>d.Total,o=>o.MapFrom(s=>s.GetTotal()));
            CreateMap<OrderItem, OrderItemDto>()
               .ForMember(d=>d.ProductId,o=>o.MapFrom(s=>s.Product.ProductId))
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.ProductName))
                .ForMember(d => d.PictureUrl, o => o.MapFrom<OrderItemPictureUrlResolver>())
                .ForMember(d=>d.Price,o=>o.MapFrom(s=>s.Price))
                .ForMember(d=>d.Quantity,o=>o.MapFrom(s=>s.Quantity));

            CreateMap<DeliveryMethod, DeliveryMethodDto>();
            #endregion
        }

    }
}
