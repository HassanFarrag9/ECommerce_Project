using AutoMapper;
using DomianLayer.Contracts;
using DomianLayer.Exceptions;
using DomianLayer.Models.ProductModule;
using Service.Specifications;
using ServiceAbstraction;
using Shared;
using Shared.DTOs;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProductService(IUnitOfWork _unitOfWork,IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var Brands= await  _unitOfWork.GeteRepository<ProductBrand,int>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductBrand>, IEnumerable<BrandDto>>(Brands);
        }

        public async Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams)
        {
            var Repo =  _unitOfWork.GeteRepository<Product, int>();
            var Specification = new ProductWithTypeAndBrand(queryParams);
            var AllProducts = await Repo.GetAllAsync(Specification);
            var Data = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(AllProducts);
            var ProductCount = Data.Count();
            var CountSpec= new ProductCountSpecifications(queryParams);
            var TotalCount= await Repo.CountAsync(CountSpec);
            return new PaginatedResult<ProductDto>(queryParams.PageIndex, ProductCount,TotalCount, Data);
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {
            var Types = await _unitOfWork.GeteRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDto>>(Types);

        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var Specification = new ProductWithTypeAndBrand(id);
            var Product = await _unitOfWork.GeteRepository<Product, int>().GetByIdAsync(Specification);
            if(Product is null)
            {
                throw new ProductNotFoundException(id);
            }
            return _mapper.Map<Product,ProductDto>(Product);

        }
    }
}
