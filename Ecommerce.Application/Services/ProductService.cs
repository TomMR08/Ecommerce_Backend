using Ecommerce.Application.DTOs.Product;
using Ecommerce.Application.Interfaces;

namespace Ecommerce.Application.Services;

public class ProductService : IProductService
{
    public Task<IEnumerable<ProductResponseDto>> GetAllAsync(string? search, int? categoryId, int page, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<ProductResponseDto> CreateAsync(ProductRequestDto request)
    {
        throw new NotImplementedException();
    }

    public Task<ProductResponseDto> UpdateAsync(int id, ProductRequestDto request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}