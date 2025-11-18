using AutoMapper;
using AutoMapper.Execution;
using DomianLayer.Models.ProductModule;
using Microsoft.Extensions.Configuration;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PictureUrlResolver(IConfiguration configuration) : IValueResolver<Product, ProductDto, string>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl))
            {
                return string.Empty;
            }
            else
            {
                var pictureUrl = $"{configuration.GetSection("Urls")["BaseUrl"]}{source.PictureUrl}";
                return pictureUrl;
            }
        }
    }
}
