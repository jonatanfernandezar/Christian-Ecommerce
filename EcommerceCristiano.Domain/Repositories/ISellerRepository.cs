using EcommerceCristiano.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcommerceCristiano.Domain.Repositories
{
    public interface ISellerRepository
    {
        Task<SellerProfile?> GetByIdAsync(Guid id);
        Task<IEnumerable<SellerProfile>> GetAllAsync();
        Task AddAsync(SellerProfile sellerProfile);
        Task UpdateAsync(SellerProfile sellerProfile);
        Task DeleteAsync(Guid id);
    }
}