using NewApiProject.Models;

namespace NewApiProject.Data;

/// <summary>
/// In-memory application context for demonstration
/// </summary>
public class ApplicationDbContext
{
    private static readonly List<Product> _products = new();
    private static readonly List<User> _users = new();
    private static readonly List<Order> _orders = new();
    private static readonly List<OrderItem> _orderItems = new();
    private static int _productIdCounter = 1;
    private static int _userIdCounter = 1;
    private static int _orderIdCounter = 1;
    private static int _orderItemIdCounter = 1;

    static ApplicationDbContext()
    {
        SeedData();
    }

    public IQueryable<Product> Products => _products.Where(p => !p.IsDeleted).AsQueryable();
    public IQueryable<User> Users => _users.Where(u => !u.IsDeleted).AsQueryable();
    public IQueryable<Order> Orders => _orders.Where(o => !o.IsDeleted).AsQueryable();
    public IQueryable<OrderItem> OrderItems => _orderItems.Where(oi => !oi.IsDeleted).AsQueryable();

    public void AddProduct(Product product)
    {
        product.Id = _productIdCounter++;
        product.CreatedAt = DateTime.UtcNow;
        _products.Add(product);
    }

    public void AddUser(User user)
    {
        user.Id = _userIdCounter++;
        user.CreatedAt = DateTime.UtcNow;
        _users.Add(user);
    }

    public void AddOrder(Order order)
    {
        order.Id = _orderIdCounter++;
        order.CreatedAt = DateTime.UtcNow;
        _orders.Add(order);
    }

    public void AddOrderItem(OrderItem orderItem)
    {
        orderItem.Id = _orderItemIdCounter++;
        orderItem.CreatedAt = DateTime.UtcNow;
        _orderItems.Add(orderItem);
    }

    public void UpdateProduct(Product product)
    {
        product.UpdatedAt = DateTime.UtcNow;
        // In a real scenario, this would trigger change tracking
    }

    public void UpdateUser(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        // In a real scenario, this would trigger change tracking
    }

    public void SaveChanges()
    {
        // In a real scenario, this would persist changes to database
        // For in-memory implementation, changes are already applied
    }

    private static void SeedData()
    {
        // Seed products
        _products.AddRange(new[]
        {
            new Product
            {
                Id = _productIdCounter++,
                Name = "Laptop",
                Description = "High-performance laptop for professionals",
                Price = 1299.99m,
                StockQuantity = 50,
                Category = "Electronics",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new Product
            {
                Id = _productIdCounter++,
                Name = "Smartphone",
                Description = "Latest model smartphone with advanced features",
                Price = 899.99m,
                StockQuantity = 100,
                Category = "Electronics",
                CreatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new Product
            {
                Id = _productIdCounter++,
                Name = "Coffee Mug",
                Description = "Ceramic coffee mug with company logo",
                Price = 15.99m,
                StockQuantity = 200,
                Category = "Office Supplies",
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            }
        });

        // Seed users
        _users.AddRange(new[]
        {
            new User
            {
                Id = _userIdCounter++,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                PhoneNumber = "+1234567890",
                DateOfBirth = new DateTime(1990, 1, 15),
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new User
            {
                Id = _userIdCounter++,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                PhoneNumber = "+1234567891",
                DateOfBirth = new DateTime(1985, 6, 20),
                CreatedAt = DateTime.UtcNow.AddDays(-12)
            }
        });
    }
}
