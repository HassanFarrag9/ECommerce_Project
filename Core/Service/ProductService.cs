using AutoMapper;
using DomianLayer.Contracts;
using DomianLayer.Models;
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

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams)
        {
            var Specification = new ProductWithTypeAndBrand( queryParams);
            var Products = await _unitOfWork.GeteRepository<Product, int>().GetAllAsync(Specification);
            return _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(Products);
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
            return _mapper.Map<Product,ProductDto>(Product);

        }
    }
}
