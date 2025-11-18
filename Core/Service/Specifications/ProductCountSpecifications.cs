using DomianLayer.Models.ProductModule;
using Shared;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public  class ProductCountSpecifications:BaseSpecifications<Product,int>
    {
        public ProductCountSpecifications(ProductQueryParams queryParams)
            :base(p => (!queryParams.BrandId.HasValue||p.BrandId==queryParams.BrandId)&&
            (!queryParams.TypeId.HasValue||p.TypeId==queryParams.TypeId)
            &&(string.IsNullOrWhiteSpace(queryParams.Searchvalue)||p.Name.Contains(queryParams.Searchvalue.ToLower())))
        {

        }
    }
}
