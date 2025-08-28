using EcommerceCristiano.Application.DTOS.User;
using EcommerceCristiano.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetByIdAsync(Guid userId);
        Task<UserDto> GetByEmailAsync(string email);
        Task UpdateUserProfileAsync(Guid userId, string name, string lastName);
    }
}