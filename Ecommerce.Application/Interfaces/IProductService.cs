using Ecommerce.Application.DTOs.Product;

namespace Ecommerce.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductResponseDto>> GetAllAsync(string? search, int? categoryId, int page, int pageSize);
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductRequestDto request);
    Task<ProductResponseDto> UpdateAsync(int id, ProductRequestDto request);
    Task<bool> DeleteAsync(int id);
}