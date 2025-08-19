using NewApiProject.Models;

namespace NewApiProject.Repositories
{
    /// <summary>
    /// Product repository implementation with specific business logic
    /// </summary>
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository()
        {
            // Seed with sample data
            SeedData();
        }

        public async Task<IEnumerable<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await FindAsync(p => p.Price >= minPrice && p.Price <= maxPrice);
        }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(string category)
        {
            return await FindAsync(p => p.Category.ToLower() == category.ToLower());
        }

        public async Task<IEnumerable<Product>> SearchByNameAsync(string searchTerm)
        {
            return await FindAsync(p => 
                p.Name.ToLower().Contains(searchTerm.ToLower()) ||
                p.Description.ToLower().Contains(searchTerm.ToLower()));
        }

        private void SeedData()
        {
            var products = new[]
            {
                new Product { Name = "Laptop", Description = "High-performance laptop", Price = 999.99m, Category = "Electronics", StockQuantity = 10 },
                new Product { Name = "Smartphone", Description = "Latest smartphone", Price = 699.99m, Category = "Electronics", StockQuantity = 25 },
                new Product { Name = "Coffee Maker", Description = "Automatic coffee maker", Price = 149.99m, Category = "Home & Kitchen", StockQuantity = 15 },
                new Product { Name = "Running Shoes", Description = "Comfortable running shoes", Price = 89.99m, Category = "Sports", StockQuantity = 30 }
            };

            foreach (var product in products)
            {
                AddAsync(product);
            }

            SetNextId(5);
        }
    }
}
