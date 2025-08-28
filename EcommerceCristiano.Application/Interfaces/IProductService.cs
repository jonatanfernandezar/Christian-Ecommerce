using EcommerceCristiano.Application.DTOS.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto> CreateProductAsync(Guid sellerId, CreateProductDto dto);
        Task<ProductDto> UpdateProductAsync(Guid sellerId, Guid productId, UpdateProductDto dto);
        Task DeleteProductAsync(Guid sellerId, Guid productId);
        Task<ProductDto> GetByIdAsync(Guid productId);
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<IEnumerable<ProductDto>> GetBySellerIdAsync(Guid sellerId);
        Task<IEnumerable<ProductDto>> GetByCategoryAsync(string category);
    }
}