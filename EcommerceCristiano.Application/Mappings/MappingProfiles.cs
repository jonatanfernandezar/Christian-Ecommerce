using AutoMapper;
using EcommerceCristiano.Application.DTOs;
using EcommerceCristiano.Application.DTOS.Cart;
using EcommerceCristiano.Application.DTOS.Category;
using EcommerceCristiano.Application.DTOS.Order;
using EcommerceCristiano.Application.DTOS.Product;
using EcommerceCristiano.Application.DTOS.Product;
using EcommerceCristiano.Application.DTOS.User;
using EcommerceCristiano.Domain.Entities;
using EcommerceCristiano.Domain.Entities;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Linq;
using System.Text;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EcommerceCristiano.Application.Mappings
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // Product
            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>();

            // User
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => $"{src.Name} {src.LastName}"))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

            // Cart
            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.GetTotal()));
            CreateMap<CartItem, CartItemDto>();

            // Category
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Id));

            // Order
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.Items.Sum(i => i.UnitPrice * i.Quantity)));
            CreateMap<OrderItem, OrderItemDto>();

            // Payment
            CreateMap<Payment, PaymentDto>();

            // Role
            CreateMap<Role, RoleDto>();

            // SellerProfile
            CreateMap<SellerProfile, SellerProfileDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User.Id));
        }
    }
}