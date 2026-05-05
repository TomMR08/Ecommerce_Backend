using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Application.Interfaces;
using Ecommerce.Application.Interfaces.Security;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;

namespace Ecommerce.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> RegisterAsync(User user, string password, RegisterRequestDto request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "El correo ya está registrado"
            };
        }

        user.PasswordHash = _passwordHasher.Hash(password);
        user.Role = "Client";

        await _userRepository.AddAsync(user);

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Email = user.Email,
            Role = user.Role,
            Success = true,
            Message = "Registro exitoso"
        };
    }

    public async Task<AuthResponseDto> LoginAsync(string email, string password, LoginRequestDto request)
    {
        var user = await _userRepository.GetByEmailAsync(email);

        if (user is null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Usuario no encontrado"
            };
        }

        var isValid = _passwordHasher.Verify(password, user.PasswordHash);

        if (!isValid)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Contraseña incorrecta"
            };
        }

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Email = user.Email,
            Role = user.Role,
            Success = true,
            Message = "Login exitoso"
        };
    }
}