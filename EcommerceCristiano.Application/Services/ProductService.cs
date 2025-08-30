using EcommerceCristiano.Domain.Repositories;
using EcommerceCristiano.Application.DTOS.Product;
using EcommerceCristiano.Application.Interfaces;
using EcommerceCristiano.Domain.Entities;
using AutoMapper;

namespace EcommerceCristiano.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ISellerRepository _sellerProfileRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository productRepository,
            ISellerRepository sellerProfileRepository,
            ICategoryRepository categoryRepository,
            IMapper mapper)
        {
            _productRepository = productRepository;
            _sellerProfileRepository = sellerProfileRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<ProductDto> CreateProductAsync(Guid sellerId, CreateProductDto dto)
        {
            var sellerProfile = await _sellerProfileRepository.GetByIdAsync(sellerId);
            if (sellerProfile == null) throw new Exceptions.NotFoundException("Vendedor no encontrado");

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null) throw new Exceptions.NotFoundException("Categoría no encontrada");

            var product = new Product(sellerProfile, category, dto.Name, dto.Description, dto.Price, dto.Stock);

            await _productRepository.AddAsync(product);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task DeleteProductAsync(Guid sellerId, Guid productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) throw new Exceptions.NotFoundException("Producto no encontrado");
            if (product.SellerProfileId != sellerId) throw new Exceptions.ForbiddenException("No puedes eliminar este producto");

            await _productRepository.DeleteAsync(productId);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> GetByIdAsync(Guid productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) throw new Exceptions.NotFoundException("Producto no encontrado");
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<IEnumerable<ProductDto>> GetBySellerIdAsync(Guid sellerId)
        {
            var products = await _productRepository.GetBySellerIdAsync(sellerId);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(string category)
        {
            var products = await _productRepository.GetByCategoryAsync(category);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> UpdateProductAsync(Guid sellerId, Guid productId, UpdateProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) throw new Exceptions.NotFoundException("Producto no encontrado");
            if (product.SellerProfileId != sellerId) throw new Exceptions.ForbiddenException("No puedes editar este producto");

            var sellerProfile = await _sellerProfileRepository.GetByIdAsync(sellerId);
            if (sellerProfile == null) throw new Exceptions.NotFoundException("Vendedor no encontrado");

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null) throw new Exceptions.NotFoundException("Categoría no encontrada");

            product.Update(sellerProfile, category, dto.Name, dto.Description, dto.Price, dto.Stock);

            await _productRepository.UpdateAsync(product);
            return _mapper.Map<ProductDto>(product);
        }
    }
}
