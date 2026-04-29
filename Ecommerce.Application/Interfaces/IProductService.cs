using Ecommerce.Application.DTOs.Product;

namespace Ecommerce.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductResponseDto>> GetAllAsync(ProductFilterDto filter);
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductRequestDto request);
    Task<ProductResponseDto> UpdateAsync(int id, ProductRequestDto request);
    Task<bool> DeleteAsync(int id);
}