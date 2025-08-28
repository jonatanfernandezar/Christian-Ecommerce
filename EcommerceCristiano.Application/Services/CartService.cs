using AutoMapper;
using EcommerceCristiano.Application.DTOS.Cart;
using EcommerceCristiano.Application.Exceptions;
using EcommerceCristiano.Application.Interfaces;
using EcommerceCristiano.Domain.Entities;
using EcommerceCristiano.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public CartService(ICartRepository cartRepository, IProductRepository productRepository, IMapper mapper)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task AddToCartAsync(Guid userId, Guid productId, int quantity)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId) ?? new Cart { UserId = userId };

            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) throw new NotFoundException("Producto no encontrado");

            cart.AddItem(productId, quantity, product.Price);
            await _cartRepository.UpdateAsync(cart);
        }

        public async Task<CartDto> GetCartByUserIdAsync(Guid userId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null) throw new NotFoundException("Carrito vacío");

            return _mapper.Map<CartDto>(cart);
        }

        public async Task RemoveFromCartAsync(Guid userId, Guid productId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null) throw new NotFoundException("Carrito vacío");

            cart.RemoveItem(productId);
            await _cartRepository.UpdateAsync(cart);
        }

        public async Task ClearCartAsync(Guid userId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null) throw new NotFoundException("Carrito vacío");

            cart.ClearItems();
            await _cartRepository.UpdateAsync(cart);
        }
    }
}