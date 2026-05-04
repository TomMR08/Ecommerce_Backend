namespace Ecommerce.Application.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
}