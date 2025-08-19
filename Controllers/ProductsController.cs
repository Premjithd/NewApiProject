using Microsoft.AspNetCore.Mvc;
using NewApiProject.DTOs;
using NewApiProject.Services;
using System.ComponentModel.DataAnnotations;

namespace NewApiProject.Controllers
{
    /// <summary>
    /// Product management API endpoints
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
        }

        /// <summary>
        /// Get all products
        /// </summary>
        /// <returns>List of products</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> GetAllProducts()
        {
            var result = await _productService.GetAllProductsAsync();
            return result.Success ? Ok(result) : StatusCode(500, result);
        }

        /// <summary>
        /// Get a specific product by ID
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <returns>Product details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<ProductResponseDto>>> GetProduct(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            
            if (!result.Success)
            {
                if (result.Message == "Product not found")
                    return NotFound(result);
                if (result.Message == "Invalid product ID")
                    return BadRequest(result);
                return StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Create a new product
        /// </summary>
        /// <param name="createProductDto">Product creation data</param>
        /// <returns>Created product</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<ProductResponseDto>>> CreateProduct([FromBody] CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid input data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            var result = await _productService.CreateProductAsync(createProductDto);
            
            if (!result.Success)
            {
                return result.Message == "Product data is required" ? BadRequest(result) : StatusCode(500, result);
            }

            return CreatedAtAction(nameof(GetProduct), new { id = result.Data!.Id }, result);
        }

        /// <summary>
        /// Update an existing product
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <param name="updateProductDto">Product update data</param>
        /// <returns>Updated product</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<ProductResponseDto>>> UpdateProduct(int id, [FromBody] UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid input data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            var result = await _productService.UpdateProductAsync(id, updateProductDto);
            
            if (!result.Success)
            {
                if (result.Message == "Product not found")
                    return NotFound(result);
                if (result.Message == "Invalid product ID" || result.Message == "Product data is required")
                    return BadRequest(result);
                return StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete a product
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <returns>Deletion result</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            
            if (!result.Success)
            {
                if (result.Message == "Product not found")
                    return NotFound(result);
                if (result.Message == "Invalid product ID")
                    return BadRequest(result);
                return StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get products by price range
        /// </summary>
        /// <param name="minPrice">Minimum price</param>
        /// <param name="maxPrice">Maximum price</param>
        /// <returns>Products within price range</returns>
        [HttpGet("price-range")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> GetProductsByPriceRange(
            [FromQuery] [Required] decimal minPrice, 
            [FromQuery] [Required] decimal maxPrice)
        {
            var result = await _productService.GetProductsByPriceRangeAsync(minPrice, maxPrice);
            
            if (!result.Success)
            {
                return result.Message == "Invalid price range" ? BadRequest(result) : StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get products by category
        /// </summary>
        /// <param name="category">Product category</param>
        /// <returns>Products in the specified category</returns>
        [HttpGet("category/{category}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> GetProductsByCategory(string category)
        {
            var result = await _productService.GetProductsByCategoryAsync(category);
            
            if (!result.Success)
            {
                return result.Message == "Category is required" ? BadRequest(result) : StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Search products by name or description
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>Products matching the search term</returns>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> SearchProducts(
            [FromQuery] [Required] string searchTerm)
        {
            var result = await _productService.SearchProductsAsync(searchTerm);
            
            if (!result.Success)
            {
                return result.Message == "Search term is required" ? BadRequest(result) : StatusCode(500, result);
            }

            return Ok(result);
        }
    }
}
