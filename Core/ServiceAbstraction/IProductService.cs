using Shared;
using Shared.DTOs;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public  interface IProductService
    {
        //Get All Products
        public Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams);
        //Get Product By Id
        public Task<ProductDto?> GetProductByIdAsync(int id);
        //Get All Types
        public Task<IEnumerable<TypeDto>> GetAllTypesAsync();
        //Get All Brands
        public Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
    }
}
