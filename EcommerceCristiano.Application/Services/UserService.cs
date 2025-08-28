using AutoMapper;
using EcommerceCristiano.Application.DTOS.User;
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
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserDto> GetByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) throw new NotFoundException("Usuario no encontrado");

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> GetByIdAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) throw new NotFoundException("Usuario no encontrado");

            return _mapper.Map<UserDto>(user);
        }

        public async Task UpdateUserProfileAsync(Guid userId, string name, string lastName)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) throw new NotFoundException("Usuario no encontrado");

            user.UpdateProfile(name, lastName);
            await _userRepository.UpdateAsync(user);
        }
    }
}