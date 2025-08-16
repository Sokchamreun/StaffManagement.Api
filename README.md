# Staff Management API

A comprehensive .NET 8 Web API for staff management built with Clean Architecture principles, utilizing DevExpress XPO as the ORM and PostgreSQL as the database.

## 🏗️ Architecture Overview

This project follows **Clean Architecture** with a layered approach organized into 6 distinct projects:

```
StaffManagement.Api/
├── src/
│   ├── StaffManagement.Api/          # 🌐 Web API Layer
│   ├── StaffManagement.Domain/       # 🏛️ Domain Models & Interfaces
│   ├── StaffManagement.Core/         # 📊 XPO Entities & Business Objects  
│   ├── StaffManagement.Infrastructure/ # 🔧 Data Access & External Services
│   ├── StaffManagement.Security/     # 🔐 Authentication & Authorization
│   └── StaffManagement.Module/       # 🎯 Business Logic Modules
└── Directory.Packages.props          # 📦 Centralized Package Management
```

## 🚀 Key Features

- **Clean Architecture** with clear separation of concerns
- **DevExpress XPO** ORM with PostgreSQL database
- **JWT Authentication** with role-based authorization
- **API Versioning** via headers (`x-api-version`)
- **Internationalization** (i18n) with localized error messages
- **Swagger/OpenAPI** documentation
- **Health Checks** endpoint
- **Audit Trail** with soft delete functionality
- **Optimistic Locking** for data consistency
- **Custom Validation** attributes
- **Centralized Exception Handling** with logging

## 🛠️ Technology Stack

- **.NET 8** - Runtime and framework
- **ASP.NET Core** - Web API framework
- **DevExpress XPO** - Object-Relational Mapping
- **PostgreSQL** - Database
- **JWT Bearer** - Authentication
- **log4net** - Logging
- **Swagger/OpenAPI** - API documentation
- **Redis** - Caching (optional)

## 📦 Package Dependencies

Key packages managed via `Directory.Packages.props`:

- `DevExpress.Xpo` (24.2.6) - ORM
- `Microsoft.AspNetCore.Authentication.JwtBearer` (8.0.14)
- `Npgsql` (8.0.6) - PostgreSQL provider
- `Swashbuckle.AspNetCore` (7.3.1) - Swagger
- `log4net` (3.0.4) - Logging

## 🏃‍♂️ Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL 12+
- Visual Studio 2022 or VS Code
- Git

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd StaffManagement.Api
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Configure database**
   
   Update `src/StaffManagement.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "Application": "XpoProvider=Postgres;Server=localhost;Port=5432;User ID=postgres;Password=your_password;Database=staff-management;Encoding=UTF8",
       "Security": "Host=localhost; Port=5432; Database=staff-management; Username=postgres; Password=your_password"
     }
   }
   ```

4. **Run the application**
   ```bash
   cd src/StaffManagement.Api
   dotnet run
   ```

5. **Access the API**
   - Swagger UI: `https://localhost:5001/swagger`
   - Health Check: `https://localhost:5001/api/healthcheck`
   - Application Info: `https://localhost:5001/api/application`

## 🔧 Development

### Project Structure

Each domain follows the **Repository-Action-Service** pattern:

```
BusinessObjects/DataManagements/{Domain}/
├── Actions/                           # Business logic
│   ├── {Domain}CreateAction.cs
│   ├── {Domain}UpdateAction.cs
│   ├── {Domain}DeleteAction.cs
│   ├── {Domain}GetAction.cs
│   └── {Domain}ActionContainer.cs     # Aggregates actions
├── Controllers/{Domain}Controller.cs   # API endpoints
├── Models/                            # DTOs and payloads
├── Repositories/{Domain}Repository.cs  # Data access
├── Services/{Domain}Service.cs        # Service layer
└── {Domain}Module.cs                  # DI registration
```

### Entity Base Classes

All entities inherit from `CoreBase` providing:
- `Id` (Guid) - Primary key
- `CreatedAt`, `CreatedBy` - Creation audit
- `UpdatedAt`, `UpdatedBy` - Modification audit  
- `DeletedAt`, `DeletedBy` - Soft delete audit
- `RecordStatus` - Active/Deleted status
- `Version` - Optimistic locking

### API Patterns

**Standard CRUD Endpoints:**
```csharp
[Route("api/{domain}")]
public class DomainController : ControllerBase
{
    [HttpGet]                    // GET /api/domain
    [HttpGet("{id}")]           // GET /api/domain/{id}
    [HttpPost]                  // POST /api/domain
    [HttpPut("{id}")]          // PUT /api/domain/{id}
    [HttpDelete("{id}")]       // DELETE /api/domain/{id}
}
```

**Response Format:**
```json
{
  "code": 200,
  "message": "Success",
  "data": { ... }
}
```

### Running in Development

```bash
# Run with hot reload
dotnet watch run --project src/StaffManagement.Api

# Build entire solution
dotnet build

# Run tests
dotnet test
```

## 🔐 Authentication & Security

The API uses JWT Bearer authentication:

1. **Request Token** (not implemented yet)
   ```http
   POST /api/token
   Content-Type: application/json
   ```

2. **Use Token**
   ```http
   GET /api/application
   Authorization: Bearer {token}
   ```

3. **API Versioning**
   ```http
   GET /api/application
   x-api-version: 1.0
   ```

4. **Localization**
   ```http
   GET /api/application
   Accept-Language: km-KH
   ```

## 🌍 Internationalization

Supported cultures:
- `km-KH` - Khmer (Cambodia) - Default
- `en-US` - English (United States)

Localization files located in `LocalizationResources/`:
- `Localization.km-KH.resx`
- `Localization.en-US.resx`

## 📊 Database

**PostgreSQL Configuration:**
- Auto-creation enabled via XPO
- Entities auto-discovered via reflection
- Soft delete implementation
- Audit trail for all operations

**Key Features:**
- Sequence generation for human-readable IDs
- Optimistic locking via version fields
- Custom value converters for enums
- Relationship mapping via XPO attributes

## 🧪 Testing

**Testing Strategy:**
- Unit tests mock `ActionContainer` and `Repository` layers
- Integration tests use `SXUnitOfWork` with test database
- Validation tests focus on custom attributes

```bash
# Run all tests
dotnet test

# Run specific domain tests  
dotnet test --filter "Category=Employee"
```

## 📝 Logging

Configured with **log4net**:
- Log files: `logs/slashxs/{yyyy_MM_dd}_slashx.log`
- 10MB rotation
- Request context captured automatically
- Exception serialization with stack traces

## 🔧 Configuration

Key configuration sections in `appsettings.json`:

```json
{
  "ConnectionStrings": { ... },
  "Security": {
    "AccessTokenLifetime": 60,
    "RefreshTokenLifetime": 604800
  },
  "CacheSettings": {
    "UseCache": true,
    "Expirations": { "Default": 5 }
  }
}
```

## 🚀 Deployment

**Development:**
```bash
dotnet run --environment Development
```

**Production:**
```bash
dotnet publish -c Release
dotnet StaffManagement.Api.dll
```

**Docker** (if needed):
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
COPY . /app
WORKDIR /app
EXPOSE 80
ENTRYPOINT ["dotnet", "StaffManagement.Api.dll"]
```

## 🤝 Contributing

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Follow the established patterns (Repository-Action-Service)
4. Add appropriate tests
5. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
6. Push to the branch (`git push origin feature/AmazingFeature`)
7. Open a Pull Request

### Adding New Domain

1. Create entity in `StaffManagement.Core/BusinessObjects/DataManagements/`
2. Follow the module pattern structure
3. Register in main `StaffManagementModuler.cs`
4. Add constants to `TableNameConstant`/`PropertyNameConstant`

## 📋 API Documentation

When running locally, visit:
- **Swagger UI**: `https://localhost:5001/swagger`
- **Health Check**: `https://localhost:5001/api/healthcheck`

## 🐛 Troubleshooting

**Common Issues:**

1. **Database Connection**
   - Verify PostgreSQL is running
   - Check connection string in `appsettings.json`
   - Ensure database exists or enable auto-creation

2. **Build Errors**
   ```bash
   dotnet clean
   dotnet restore
   dotnet build
   ```

3. **Port Conflicts**
   - Check `launchSettings.json` for port configuration
   - Use `--urls` parameter to specify custom ports

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📞 Support

For support and questions:
- Create an issue in the repository
- Review the architecture documentation in `.github/copilot-instructions.md`
- Check the Swagger documentation when running locally

---

**Made with ❤️ using .NET 8 and Clean Architecture principles**
