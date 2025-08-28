using EcommerceCristiano.Application.DTOS.Category;
using EcommerceCristiano.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.Interfaces
{
    public interface ICategoryService
    {
        Task CreateCategoryAsync(string name, string slug, Guid? parentCategoryId = null);
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto> GetByIdAsync(Guid categoryId);
        Task UpdateCategoryAsync(Guid categoryId, string name, string slug);
        Task DeleteCategoryAsync(Guid categoryId);
    }
}