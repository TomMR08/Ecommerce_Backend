using Ecommerce.Application.DTOs.Order;

namespace Ecommerce.Application.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto request);
    Task<IEnumerable<OrderResponseDto>> GetOrdersByClientAsync(int clientId);
    Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync();
}