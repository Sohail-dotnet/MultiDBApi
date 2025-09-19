# MultiDbApi - ASP.NET Core Multi-Database API with Separated Providers

A robust ASP.NET Core Web API project with **separated database provider libraries** for SQL Server and MySQL, implementing clean architecture with repository pattern and unit of work.

## 🏗️ Architecture

The solution now uses **separated class libraries** for each database provider, ensuring clean separation of concerns:

```
MultiDbApi/
├── MultiDbApi.Core/                    # Domain layer (Entities, Interfaces)
├── MultiDbApi.DataAccess.Common/       # Shared data access code (Base context, Repositories, UnitOfWork)
├── MultiDbApi.DataAccess.SqlServer/    # SQL Server specific implementation
│   ├── Context/                        # SqlServerDbContext
│   ├── Extensions/                     # SQL Server service registration
│   └── Migrations/                     # SQL Server migrations
├── MultiDbApi.DataAccess.MySql/        # MySQL specific implementation
│   ├── Context/                        # MySqlDbContext
│   ├── Extensions/                     # MySQL service registration
│   └── Migrations/                     # MySQL migrations
└── MultiDbApi.WebApi/                  # Web API layer (Controllers, DTOs, Middleware)
```

## ✨ Key Features

- **Separated Database Providers**: SQL Server and MySQL implementations in separate libraries
- **Clean Architecture**: No cross-dependencies between providers
- **Repository Pattern with Unit of Work**
- **Entity Framework Core with Code First approach**
- **AutoMapper for DTO mapping**
- **Swagger/OpenAPI documentation**
- **Global exception handling**
- **Health checks endpoint**
- **CRUD operations for Products and Categories**

## 📋 Prerequisites

- .NET 8.0 SDK
- SQL Server (for SQL Server provider)
- MySQL Server (for MySQL provider)
- Visual Studio 2022 or VS Code

## ⚙️ Configuration

### Database Selection

Edit `MultiDbApi.WebApi/appsettings.json`:

```json
"DatabaseSettings": {
  "Provider": "SqlServer",  // or "MySql"
  "SqlServerConnectionString": "Server=DESKTOP-KUI58ED;Database=MultiDbApiDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true",
  "MySqlConnectionString": "Server=localhost;Port=3306;Database=MultiDbApiDB;User=root;Password=yourpassword123;"
}
```

## 🚀 Setup Instructions

### 1. Build the Solution

```bash
dotnet build
```

### 2. Install EF Core Tools (if not already installed)

```bash
dotnet tool install --global dotnet-ef
```

### 3. Apply Database Migrations

**For SQL Server:**
```bash
cd MultiDbApi.DataAccess.SqlServer
dotnet ef database update --context SqlServerDbContext
```

**For MySQL:**
```bash
cd MultiDbApi.DataAccess.MySql
dotnet ef database update --context MySqlDbContext
```

### 4. Run the Application

```bash
cd MultiDbApi.WebApi
dotnet run
```

The API will be available at:
- https://localhost:5001 (HTTPS)
- http://localhost:5000 (HTTP)
- Swagger UI: Root URL

## 🔄 Switching Database Providers

1. **Update Configuration**: Change the `Provider` value in `appsettings.json`:
   ```json
   "Provider": "MySql"  // or "SqlServer"
   ```

2. **Ensure Database Exists**: Make sure the target database server is running and accessible

3. **Apply Migrations**: Run the migration command for the selected provider

4. **Restart Application**

## 📦 Project Dependencies

### Common Library
- Contains base context, repositories, and unit of work
- Referenced by both SQL Server and MySQL libraries

### SQL Server Library
- References Common library
- Contains SQL Server specific context and migrations
- NuGet: `Microsoft.EntityFrameworkCore.SqlServer`

### MySQL Library
- References Common library
- Contains MySQL specific context and migrations
- NuGet: `Pomelo.EntityFrameworkCore.MySql`

### Web API
- References all three data access libraries
- Dynamically loads the appropriate provider based on configuration

## 🛠️ Creating New Migrations

**For SQL Server:**
```bash
cd MultiDbApi.DataAccess.SqlServer
dotnet ef migrations add MigrationName --context SqlServerDbContext
```

**For MySQL:**
```bash
cd MultiDbApi.DataAccess.MySql
dotnet ef migrations add MigrationName --context MySqlDbContext
```

## 📚 API Endpoints

### Categories
- `GET /api/categories` - Get all categories
- `GET /api/categories/{id}` - Get category by ID
- `GET /api/categories/{id}/with-products` - Get category with products
- `POST /api/categories` - Create new category
- `PUT /api/categories/{id}` - Update category
- `DELETE /api/categories/{id}` - Delete category

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/category/{categoryId}` - Get products by category
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Health Check
- `GET /health` - Application health status

## 🎯 Benefits of Separated Architecture

1. **Clean Separation**: Each database provider is completely isolated
2. **Reduced Dependencies**: Only load the provider you need
3. **Easier Maintenance**: Provider-specific code is contained in its own project
4. **Better Testing**: Can test each provider independently
5. **Flexible Deployment**: Can deploy with only the required provider

## 🔍 Sample Request Bodies

### Create Category
```json
{
  "name": "Electronics",
  "description": "Electronic devices and accessories"
}
```

### Create Product
```json
{
  "name": "Laptop",
  "description": "High-performance laptop",
  "price": 999.99,
  "stockQuantity": 50,
  "sku": "ELEC-001",
  "categoryId": 1
}
```

## 🛡️ Development Notes

- Uses soft delete (IsActive flag) for entities
- Timestamps (CreatedAt, UpdatedAt) are automatically managed
- SKU must be unique for products
- Categories cannot be deleted if they have products
- Each provider has its own migration history

## 🐛 Troubleshooting

### Build Issues
- Ensure all projects are restored: `dotnet restore`
- Clean and rebuild: `dotnet clean && dotnet build`

### Migration Issues
- Ensure you're in the correct project directory
- Check that the connection string is valid
- Verify the database server is running

### Runtime Provider Selection
- Check `appsettings.json` for correct provider name
- Ensure connection string for selected provider is valid
- Check logs for detailed error messages

## 📝 License

This project is created for demonstration purposes.