using AutoMapper;
using DomianLayer.Contracts;
using DomianLayer.Exceptions;
using DomianLayer.Models.OrderModule;
using DomianLayer.Models.ProductModule;
using ServiceAbstraction;
using Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class OrderService(IBasketRepository _basketRepository,IUnitOfWork _unitOfWork,IMapper _mapper) : IOrderService
    {
        public async Task<OrderToReturnDto> CreateOrder(OrderDto orderDto, string Email)
        {
            //Map Address To OrderAddress
            var OrderAddress =  _mapper.Map<ShippingAddressDto,ShippingAddress>(orderDto.Address);
            //Get Basket
            var Basket = await _basketRepository.GetBasketAsync(orderDto.BasketId)
                ?? throw new BasketNotFoundException(orderDto.BasketId);
            //Create OrderItem List
            List<OrderItem> OrderItems = [];
            var ProductRepo = _unitOfWork.GeteRepository<Product, int>();
            foreach (var item in Basket.Items)
            {
                var Product = await ProductRepo.GetByIdAsync(item.Id)
                    ??throw new ProductNotFoundException(item.Id);
                var OrderItem = new OrderItem()
                {
                    product=new ProductItemOrderd()
                    {
                        ProductId=Product.Id,
                        ProductName=Product.Name,
                        ProdcutUrl=Product.PictureUrl
                    },
                    price=Product.Price,
                    Quantity=item.Quantity       
                };
                OrderItems.Add(OrderItem);
            }
            //Get DeliveryMethod
            var DeliveryMethod = await _unitOfWork.GeteRepository<DeliveryMethod, int>().GetByIdAsync(orderDto.DeliveryMethodId)
                ??throw new DeliveryMethodNotFoundException(orderDto.DeliveryMethodId);
            //Calculate SubTotal
            var SubTotal = OrderItems.Sum(I => I.Quantity*I.price);
            //Create Order
            var Order = new Order(Email, OrderAddress, DeliveryMethod, OrderItems, SubTotal);
            //Add Order
            await _unitOfWork.GeteRepository<Order, Guid>().AddAsync(Order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<Order, OrderToReturnDto>(Order);


        }
    }
}
