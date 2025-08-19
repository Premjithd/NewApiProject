# NewApiProject

A modern .NET 8 Web API built with clean architecture principles, showcasing best practices for enterprise-level applications.

## 🚀 Features

- **Clean Architecture** - Separation of concerns with distinct layers
- **Entity Framework Core** - In-memory database for demonstration
- **Repository Pattern** - Generic repository with specialized implementations
- **Service Layer** - Business logic separation
- **DTOs & AutoMapping** - Clean API contracts
- **Swagger/OpenAPI** - Interactive API documentation
- **Global Error Handling** - Consistent error responses
- **Data Validation** - Comprehensive input validation
- **Health Checks** - System monitoring endpoints
- **CORS Support** - Cross-origin resource sharing

## 🏗️ Architecture

```
├── Controllers/         # API endpoints and request/response handling
├── Services/           # Business logic implementation
├── Repositories/       # Data access layer
├── Models/            # Entity definitions
├── DTOs/              # Data Transfer Objects
├── Data/              # Database context and configuration
├── Middleware/        # Custom middleware components
└── Program.cs         # Application entry point and configuration
```

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

## 🛠️ Getting Started

### 1. Clone the repository

```bash
git clone <repository-url>
cd NewApiProject
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Build the project

```bash
dotnet build
```

### 4. Run the application

```bash
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5139` (or the port shown in terminal)
- **Swagger UI**: `http://localhost:5139` (root URL in development)

## 📚 API Endpoints

### Products API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/products` | Get all products |
| GET | `/api/v1/products/{id}` | Get product by ID |
| POST | `/api/v1/products` | Create new product |
| PUT | `/api/v1/products/{id}` | Update product |
| DELETE | `/api/v1/products/{id}` | Delete product |
| GET | `/api/v1/products/price-range?minPrice={min}&maxPrice={max}` | Get products by price range |
| GET | `/api/v1/products/category/{category}` | Get products by category |
| GET | `/api/v1/products/search?searchTerm={term}` | Search products |

### Users API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/users` | Get all users |
| GET | `/api/v1/users/{id}` | Get user by ID |
| GET | `/api/v1/users/by-email/{email}` | Get user by email |
| POST | `/api/v1/users` | Create new user |
| PUT | `/api/v1/users/{id}` | Update user |
| DELETE | `/api/v1/users/{id}` | Delete user |
| GET | `/api/v1/users/active` | Get active users |

### Health API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/health` | Basic health check |
| GET | `/api/v1/health/detailed` | Detailed system information |

## 🧪 Sample Data

The application includes pre-seeded sample data:

### Products
- Laptop - Electronics
- Smartphone - Electronics  
- Coffee Maker - Home & Kitchen
- Running Shoes - Sports

### Users
- John Doe (john.doe@example.com)
- Jane Smith (jane.smith@example.com)
- Bob Johnson (bob.johnson@example.com)

## 📖 API Documentation

Interactive API documentation is available via Swagger UI when running in development mode. Navigate to the root URL (`https://localhost:7046`) to access the Swagger interface.

## 🔧 Configuration

### Environment Variables

- `ASPNETCORE_ENVIRONMENT` - Set to `Development`, `Staging`, or `Production`
- `ASPNETCORE_URLS` - Override default URLs

### Application Settings

Configuration can be modified in `appsettings.json` and environment-specific files.

## 🧪 Testing

### Example API Calls

**Create a Product:**
```bash
curl -X POST "http://localhost:5139/api/v1/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Wireless Headphones",
    "description": "High-quality wireless headphones",
    "price": 99.99,
    "category": "Electronics",
    "stockQuantity": 50
  }'
```

**Get All Products:**
```bash
curl -X GET "http://localhost:5139/api/v1/products"
```

## 🚀 Deployment

### Build for Production

```bash
dotnet publish -c Release -o ./publish
```

### Docker Support

To add Docker support, create a `Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["NewApiProject.csproj", "."]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NewApiProject.dll"]
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🎯 Next Steps

Potential enhancements to consider:

- [ ] Add authentication and authorization (JWT)
- [ ] Implement real database (SQL Server, PostgreSQL)
- [ ] Add caching (Redis)
- [ ] Implement logging (Serilog)
- [ ] Add unit and integration tests
- [ ] Set up CI/CD pipeline
- [ ] Add rate limiting
- [ ] Implement API versioning
- [ ] Add monitoring and metrics
- [ ] Docker containerization

## 📞 Support

For questions and support, please open an issue in the repository or contact the development team.
