using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(User user, string password, RegisterRequestDto request);
    Task<AuthResponseDto> LoginAsync(string email, string password, LoginRequestDto request);
}