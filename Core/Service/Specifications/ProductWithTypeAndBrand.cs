using DomianLayer.Models.ProductModule;
using Shared;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public  class ProductWithTypeAndBrand:BaseSpecifications<Product,int>
    {
        public ProductWithTypeAndBrand(ProductQueryParams queryParams)
            :base(p=>(!queryParams.BrandId.HasValue||p.BrandId==queryParams.BrandId)&&
            (!queryParams.TypeId.HasValue||p.TypeId==queryParams.TypeId)
            &&(string.IsNullOrWhiteSpace(queryParams.Searchvalue)||p.Name.Contains(queryParams.Searchvalue.ToLower())))
        {
            AddInclude(p=>p.ProductType);
            AddInclude(p => p.ProductBrand);
            #region Sorting
            switch (queryParams.sortingOptions)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p=>p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDesc(p=>p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p=>p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDesc(p=>p.Price);
                    break;
                default:
                    break;  
            }
            #endregion
            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);
        }
        public ProductWithTypeAndBrand(int id) : base(p => p.Id==id)
        {
            AddInclude(p=>p.ProductType);
            AddInclude(p=>p.ProductBrand);
        }
    }
}
