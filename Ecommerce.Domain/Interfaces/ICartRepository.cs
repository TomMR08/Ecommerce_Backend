using Ecommerce.Domain.Entities;

namespace Ecommerce.Domain.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByClientIdAsync(int clientId);
    Task<Cart> AddAsync(Cart cart);
    Task<Cart> UpdateAsync(Cart cart);
}