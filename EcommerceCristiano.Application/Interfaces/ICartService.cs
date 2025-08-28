using EcommerceCristiano.Application.DTOS.Cart;
using EcommerceCristiano.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.Interfaces
{
    public interface ICartService
    {
        Task AddToCartAsync(Guid userId, Guid productId, int quantity);
        Task<CartDto> GetCartByUserIdAsync(Guid userId);
        Task RemoveFromCartAsync(Guid userId, Guid productId);
        Task ClearCartAsync(Guid userId);
    }
}
