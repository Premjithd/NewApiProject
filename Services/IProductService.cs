using NewApiProject.DTOs;

namespace NewApiProject.Services
{
    /// <summary>
    /// Product service interface defining business operations
    /// </summary>
    public interface IProductService
    {
        Task<ApiResponse<IEnumerable<ProductResponseDto>>> GetAllProductsAsync();
        Task<ApiResponse<ProductResponseDto>> GetProductByIdAsync(int id);
        Task<ApiResponse<ProductResponseDto>> CreateProductAsync(CreateProductDto createProductDto);
        Task<ApiResponse<ProductResponseDto>> UpdateProductAsync(int id, UpdateProductDto updateProductDto);
        Task<ApiResponse<bool>> DeleteProductAsync(int id);
        Task<ApiResponse<IEnumerable<ProductResponseDto>>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        Task<ApiResponse<IEnumerable<ProductResponseDto>>> GetProductsByCategoryAsync(string category);
        Task<ApiResponse<IEnumerable<ProductResponseDto>>> SearchProductsAsync(string searchTerm);
    }
}
