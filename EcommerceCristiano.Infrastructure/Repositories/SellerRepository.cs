using EcommerceCristiano.Domain.Entities;
using EcommerceCristiano.Domain.Repositories;
using EcommerceCristiano.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Infrastructure.Repositories
{
    public class SellerRepository : ISellerRepository
    {
        private readonly EcommerceCristianoDbContext _context;

        public SellerRepository(EcommerceCristianoDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(SellerProfile sellerProfile)
        {
            await _context.SellerProfiles.AddAsync(sellerProfile);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var seller = await _context.SellerProfiles.FindAsync(id);
            if (seller != null)
            {
                _context.SellerProfiles.Remove(seller);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<SellerProfile>> GetAllAsync()
        {
            return await _context.SellerProfiles
                .Include(s => s.Products)
                .Include(s => s.User)
                .ToListAsync();
        }

        public async Task<SellerProfile?> GetByIdAsync(Guid id)
        {
            return await _context.SellerProfiles
                .Include(s => s.Products)
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task UpdateAsync(SellerProfile sellerProfile)
        {
            _context.SellerProfiles.Update(sellerProfile);
            await _context.SaveChangesAsync();
        }
    }
}
