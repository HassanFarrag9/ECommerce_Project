using AutoMapper;
using DomianLayer.Models.OrderModule;
using Microsoft.Extensions.Configuration;
using Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class OrderItemPictureUrlResolver(IConfiguration _Configuration) : IValueResolver<OrderItem, OrderItemDto, string>
    {
        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.Product.PictureUrl))
            {
                return string.Empty;
            }
            var Url = $"{_Configuration.GetSection("Urls")["BaseUrl"]}{source.Product.PictureUrl}";
            return Url;
        }
    }
}
