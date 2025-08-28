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
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<ProductDto> CreateProductAsync(Guid sellerId, CreateProductDto dto)
        {
            var product = new Product(sellerId, dto.Name, dto.Description, dto.Price, dto.Stock, dto.Category);

            await _productRepository.AddAsync(product);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task DeleteProductAsync(Guid sellerId, Guid productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) throw new Exceptions.NotFoundException("Producto no encontrado");
            if (product.SellerId != sellerId) throw new Exceptions.ForbiddenException("No puedes eliminar este producto");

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
            if (product.SellerId != sellerId) throw new Exceptions.ForbiddenException("No puedes editar este producto");

            product.Update(dto.Name, dto.Description, dto.Price, dto.Stock, dto.Category); // agregar método Update en la entidad
            await _productRepository.UpdateAsync(product);
            return _mapper.Map<ProductDto>(product);
        }
    }
}