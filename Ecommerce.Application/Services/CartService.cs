using Ecommerce.Application.DTOs.Cart;
using Ecommerce.Application.Interfaces;

namespace Ecommerce.Application.Services;

public class CartService : ICartService
{
    public Task<CartResponseDto> GetCartAsync(int clientId)
    {
        throw new NotImplementedException();
    }

    public Task<CartResponseDto> AddToCartAsync(int clientId, AddToCartDto request)
    {
        throw new NotImplementedException();
    }

    public Task<CartResponseDto> UpdateCartItemAsync(int clientId, int productId, UpdateCartItemDto request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RemoveFromCartAsync(int clientId, int productId)
    {
        throw new NotImplementedException();
    }
}