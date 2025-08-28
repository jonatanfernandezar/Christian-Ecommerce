using AutoMapper;
using EcommerceCristiano.Application.DTOS.Category;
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
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task CreateCategoryAsync(string name, string slug, Guid? parentCategoryId = null)
        {
            var category = new Category
            {
                Name = name,
                Slug = slug,
                ParentCategoryId = parentCategoryId
            };

            await _categoryRepository.AddAsync(category);
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> GetByIdAsync(Guid categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null) throw new NotFoundException("Categoría no encontrada");

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task UpdateCategoryAsync(Guid categoryId, string name, string slug)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null) throw new NotFoundException("Categoría no encontrada");

            category.Name = name;
            category.Slug = slug;

            await _categoryRepository.UpdateAsync(category);
        }

        public async Task DeleteCategoryAsync(Guid categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null) throw new NotFoundException("Categoría no encontrada");

            await _categoryRepository.DeleteAsync(categoryId);
        }
    }
}