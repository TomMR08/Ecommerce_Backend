using Ecommerce.Application.DTOs.Order;
using Ecommerce.Application.Interfaces;

namespace Ecommerce.Application.Services;

public class OrderService : IOrderService
{
    public Task<OrderResponseDto> CreateOrderAsync(int userId, CreateOrderDto request)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<OrderResponseDto>> GetOrdersByClientAsync(int clientId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
    {
        throw new NotImplementedException();
    }

    public Task<OrderResponseDto?> GetByIdAsync(int orderId)
    {
        throw new NotImplementedException();
    } 
}