using BCrypt.Net;
using EcommerceCristiano.Domain.Repositories;
using EcommerceCristiano.Application.DTOS.Auth;
using EcommerceCristiano.Application.Exceptions;
using EcommerceCristiano.Application.Interfaces;
using EcommerceCristiano.Domain.Entities;
using EcommerceCristiano.Domain.Enums; // <-- para UserRole
using EcommerceCristiano.Domain.Repositories;
using Microsoft.IdentityModel.Tokens;  // <-- para JWT
using System;
using System.IdentityModel.Tokens.Jwt; // <-- para JwtSecurityTokenHandler
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ISellerRepository _sellerRepository;
        private readonly string _jwtSecret;

        public AuthService(IUserRepository userRepository, ISellerRepository sellerRepository, string jwtSecret)
        {
            _userRepository = userRepository;
            _sellerRepository = sellerRepository;
            _jwtSecret = jwtSecret;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existing = await _userRepository.GetByEmailAsync(request.Email);
            if (existing != null)
                throw new ForbiddenException("El email ya está registrado");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var role = request.Role == "Seller" ? UserRole.Seller : UserRole.Customer;
            var user = new User(request.Name, request.LastName, request.Email, passwordHash, role);

            await _userRepository.AddAsync(user);

            if (role == UserRole.Seller)
            {
                var sellerProfile = new SellerProfile(
                    storeName: $"{request.Name}'s Store",
                    description: "",
                    contactEmail: request.Email,
                    phoneNumber: "",
                    address: "",
                    user: user
                );
                await _sellerRepository.AddAsync(sellerProfile);
            }

            var token = GenerateToken(user);

            return new AuthResponse
            {
                Token = token,
                Role = role.ToString(),
                UserId = user.Id
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
                throw new NotFoundException("Usuario no encontrado");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new ForbiddenException("Contraseña incorrecta");

            var token = GenerateToken(user);

            return new AuthResponse
            {
                Token = token,
                Role = user.Role.ToString(),
                UserId = user.Id
            };
        }

        private string GenerateToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Role, user.Role.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(12),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
