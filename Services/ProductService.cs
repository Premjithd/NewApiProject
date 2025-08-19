using NewApiProject.DTOs;
using NewApiProject.Models;
using NewApiProject.Repositories;

namespace NewApiProject.Services
{
    /// <summary>
    /// Product service implementation containing business logic
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        public async Task<ApiResponse<IEnumerable<ProductResponseDto>>> GetAllProductsAsync()
        {
            try
            {
                var products = await _productRepository.GetAllAsync();
                var productDtos = products.Select(MapToResponseDto);
                
                return new ApiResponse<IEnumerable<ProductResponseDto>>
                {
                    Success = true,
                    Data = productDtos,
                    Message = "Products retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ProductResponseDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving products",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<ProductResponseDto>> GetProductByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResponse<ProductResponseDto>
                    {
                        Success = false,
                        Message = "Invalid product ID",
                        Errors = new[] { "Product ID must be greater than 0" }
                    };
                }

                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return new ApiResponse<ProductResponseDto>
                    {
                        Success = false,
                        Message = "Product not found"
                    };
                }

                return new ApiResponse<ProductResponseDto>
                {
                    Success = true,
                    Data = MapToResponseDto(product),
                    Message = "Product retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the product",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<ProductResponseDto>> CreateProductAsync(CreateProductDto createProductDto)
        {
            try
            {
                if (createProductDto == null)
                {
                    return new ApiResponse<ProductResponseDto>
                    {
                        Success = false,
                        Message = "Product data is required"
                    };
                }

                var product = new Product
                {
                    Name = createProductDto.Name,
                    Description = createProductDto.Description,
                    Price = createProductDto.Price,
                    Category = createProductDto.Category,
                    StockQuantity = createProductDto.StockQuantity
                };

                var createdProduct = await _productRepository.AddAsync(product);

                return new ApiResponse<ProductResponseDto>
                {
                    Success = true,
                    Data = MapToResponseDto(createdProduct),
                    Message = "Product created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the product",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<ProductResponseDto>> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResponse<ProductResponseDto>
                    {
                        Success = false,
                        Message = "Invalid product ID"
                    };
                }

                if (updateProductDto == null)
                {
                    return new ApiResponse<ProductResponseDto>
                    {
                        Success = false,
                        Message = "Product data is required"
                    };
                }

                var existingProduct = await _productRepository.GetByIdAsync(id);
                if (existingProduct == null)
                {
                    return new ApiResponse<ProductResponseDto>
                    {
                        Success = false,
                        Message = "Product not found"
                    };
                }

                // Update properties
                existingProduct.Name = updateProductDto.Name;
                existingProduct.Description = updateProductDto.Description;
                existingProduct.Price = updateProductDto.Price;
                existingProduct.Category = updateProductDto.Category;
                existingProduct.StockQuantity = updateProductDto.StockQuantity;

                var updatedProduct = await _productRepository.UpdateAsync(existingProduct);

                return new ApiResponse<ProductResponseDto>
                {
                    Success = true,
                    Data = MapToResponseDto(updatedProduct),
                    Message = "Product updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Success = false,
                    Message = "An error occurred while updating the product",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid product ID"
                    };
                }

                var exists = await _productRepository.ExistsAsync(id);
                if (!exists)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Product not found"
                    };
                }

                await _productRepository.DeleteAsync(id);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Product deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while deleting the product",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<ProductResponseDto>>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            try
            {
                if (minPrice < 0 || maxPrice < 0 || minPrice > maxPrice)
                {
                    return new ApiResponse<IEnumerable<ProductResponseDto>>
                    {
                        Success = false,
                        Message = "Invalid price range"
                    };
                }

                var products = await _productRepository.GetByPriceRangeAsync(minPrice, maxPrice);
                var productDtos = products.Select(MapToResponseDto);

                return new ApiResponse<IEnumerable<ProductResponseDto>>
                {
                    Success = true,
                    Data = productDtos,
                    Message = "Products retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ProductResponseDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving products",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<ProductResponseDto>>> GetProductsByCategoryAsync(string category)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(category))
                {
                    return new ApiResponse<IEnumerable<ProductResponseDto>>
                    {
                        Success = false,
                        Message = "Category is required"
                    };
                }

                var products = await _productRepository.GetByCategoryAsync(category);
                var productDtos = products.Select(MapToResponseDto);

                return new ApiResponse<IEnumerable<ProductResponseDto>>
                {
                    Success = true,
                    Data = productDtos,
                    Message = "Products retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ProductResponseDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving products",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<ProductResponseDto>>> SearchProductsAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return new ApiResponse<IEnumerable<ProductResponseDto>>
                    {
                        Success = false,
                        Message = "Search term is required"
                    };
                }

                var products = await _productRepository.SearchByNameAsync(searchTerm);
                var productDtos = products.Select(MapToResponseDto);

                return new ApiResponse<IEnumerable<ProductResponseDto>>
                {
                    Success = true,
                    Data = productDtos,
                    Message = "Products retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ProductResponseDto>>
                {
                    Success = false,
                    Message = "An error occurred while searching products",
                    Errors = new[] { ex.Message }
                };
            }
        }

        private static ProductResponseDto MapToResponseDto(Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Category = product.Category,
                StockQuantity = product.StockQuantity,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt ?? product.CreatedAt
            };
        }
    }
}
