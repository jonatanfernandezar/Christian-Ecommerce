using EcommerceCristiano.Application.DTOS.Order;
using EcommerceCristiano.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CheckoutAsync(Guid userId, Guid sellerId);
        Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(Guid userId);
        Task<IEnumerable<OrderDto>> GetOrdersBySellerAsync(Guid sellerId);
        Task<OrderDto> GetByIdAsync(Guid orderId);
    }
}