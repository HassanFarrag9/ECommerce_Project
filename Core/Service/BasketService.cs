using AutoMapper;
using DomianLayer.Contracts;
using DomianLayer.Exceptions;
using DomianLayer.Models.BasketModule;
using ServiceAbstraction;
using Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class BasketService(IBasketRepository _basketRepository, IMapper _mapper) : IBasketService
    {
        public async Task<BasketDto?> CreateOrUpdateAsunc(BasketDto basket)
        {
            var CustomerBasket=_mapper.Map<BasketDto,CustomerBasket>(basket);
            var CreateOrUpdateBasket=await _basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
            if (CreateOrUpdateBasket is not null)
            {
                return await GetBasketAsync(basket.Id);
            }
            else
            {
                throw new Exception("can't update or create basket now , try again later");
            }
        }

        public async Task<bool> DeleteBasketAsync(string Key)
        {
            return await _basketRepository.DeleteBasketAsunc(Key);
        }

        public async Task<BasketDto?> GetBasketAsync(string Key)
        {
            var Basket=await _basketRepository.GetBasketAsync(Key);
            if(Basket is not null)
            {
                return _mapper.Map<CustomerBasket,BasketDto>(Basket);
            }
            else
            {
                throw new BasketNotFoundException(Key);
            }
            
        }
    }
}
