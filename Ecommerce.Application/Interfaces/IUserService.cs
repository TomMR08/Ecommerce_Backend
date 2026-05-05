using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.DTOs.User;

namespace Ecommerce.Application.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllAsync();
    Task<UserResponseDto?> GetByIdAsync(int id);
    Task<UserResponseDto> CreateAsync(CreateUserRequestDto request);
    Task<UserResponseDto?> UpdateAsync(int id, UpdateUserRequestDto request);
    Task<bool> DeleteAsync(int id);
}