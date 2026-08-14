using EnterpriseApi.DTOs;

namespace EnterpriseApi.Services
{
    public interface IProductService
    {
        Task<ProductResponseDto?> CreateProductAsync(ProductCreateDto dto);
        Task<ProductResponseDto?> GetProductByIdAsync(int id);
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();
    }
}