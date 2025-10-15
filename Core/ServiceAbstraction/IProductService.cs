using Shared;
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
        public Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        //Get Product By Id
        public Task<ProductDto?> GetProductByIdAsync(int id);
        //Get All Types
        public Task<IEnumerable<TypeDto>> GetAllTypesAsync();
        //Get All Brands
        public Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
    }
}
