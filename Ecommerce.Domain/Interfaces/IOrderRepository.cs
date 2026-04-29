using Ecommerce.Domain.Entities;

namespace Ecommerce.Domain.Interfaces;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);
    Task<IEnumerable<Order>> GetByClientIdAsync(int clientId);
    Task<IEnumerable<Order>> GetAllAsync();
}