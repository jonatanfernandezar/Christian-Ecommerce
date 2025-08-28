using AutoMapper;
using EcommerceCristiano.Application.DTOS.Order;
using EcommerceCristiano.Application.Exceptions;
using EcommerceCristiano.Application.Interfaces;
using EcommerceCristiano.Domain.Entities;
using EcommerceCristiano.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository orderRepository, ICartRepository cartRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _mapper = mapper;
        }

        public async Task<OrderDto> CheckoutAsync(Guid userId, Guid sellerId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null || cart.Items.Count == 0)
                throw new NotFoundException("Carrito vacío");

            // Crear la orden con sellerId obligatorio
            var order = new Order(userId, sellerId);
            foreach (var item in cart.Items)
            {
                order.AddItem(item.ProductId, item.Quantity, item.UnitPrice);
            }

            await _orderRepository.AddAsync(order);
            await _cartRepository.DeleteAsync(userId);

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(Guid userId)
        {
            var orders = await _orderRepository.GetAllByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersBySellerAsync(Guid sellerId)
        {
            var orders = await _orderRepository.GetAllBySellerIdAsync(sellerId);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto> GetByIdAsync(Guid orderId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null) throw new NotFoundException("Orden no encontrada");

            return _mapper.Map<OrderDto>(order);
        }
    }
}