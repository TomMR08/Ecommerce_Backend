using Ecommerce.Application.DTOs.Cart;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int clientId);
    Task<CartResponseDto> AddToCartAsync(int clientId, AddToCartDto request);
    Task<CartResponseDto> UpdateCartItemAsync(int clientId, int productId, UpdateCartItemDto request);
    Task<bool> RemoveFromCartAsync(int clientId, int productId);
}