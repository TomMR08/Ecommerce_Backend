using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Application.Interfaces;

namespace Ecommerce.Application.Services;

public class AuthService : IAuthService
{
    public Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        throw new NotImplementedException();
    }

    public Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        throw new NotImplementedException();
    }
}