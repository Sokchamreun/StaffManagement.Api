# Staff Management API - AI Coding Agent Instructions

## Architecture Overview

This is a .NET 8 Web API following **Clean Architecture** with **DevExpress XPO** as the ORM, organized into 6 layered projects:

- **StaffManagement.Api** - Web API layer with controllers, middleware, localization
- **StaffManagement.Domain** - Domain models, interfaces, constants, utilities  
- **StaffManagement.Core** - XPO entities (`CoreBase`, `ComboCoreBase`) and business objects
- **StaffManagement.Infrastructure** - Data access, repositories, external services
- **StaffManagement.Security** - Authentication/authorization services
- **StaffManagement.Module** - Business logic modules with Action/Repository/Service pattern

## Key Patterns & Conventions

### Entity Architecture
- All entities inherit from `CoreBase` (XPO-based with audit fields: `Id`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `DeletedAt`, `DeletedBy`, `RecordStatus`, `Version`)
- Use `[Persistent("table_name")]` attributes and `PropertyNameConstant`/`TableNameConstant` for database mapping
- Auto-generation: `Id` via `XpoDefault.NewGuid()`, sequence IDs via `SequenceGenerator.Generate<T>(entity, "PREFIX")`

### Business Logic Pattern (Repository-Action-Service)
```
Controller → Service → ActionContainer → Individual Actions → Repository → XPO Entity
```

**Example structure for any domain (replace "Employee" with your domain):**
```
BusinessObjects/DataManagements/YourDomain/
├── Actions/                          # CRUD business logic
│   ├── YourDomainCreateAction.cs     # implements ISXActionAsync<Entity, Model>
│   ├── YourDomainUpdateAction.cs     
│   ├── YourDomainDeleteAction.cs     
│   ├── YourDomainGetAction.cs        # implements ISXGetObjectAction<Entity, GetPayload>
│   └── YourDomainActionContainer.cs  # Aggregates all actions
├── Controllers/YourDomainController.cs # API endpoints with [Route("api/yourdomain")]
├── Models/                           # DTOs and payloads
├── Repositories/YourDomainRepository.cs # extends SXRepository<Entity>
├── Services/YourDomainService.cs     # implements ISXDataService interfaces
└── YourDomainModule.cs              # DI registration
```

### DI Registration Pattern
Each module follows this registration pattern in `{Domain}Module.cs`:
```csharp
services.AddScoped<I{Domain}Repository, {Domain}Repository>();
services.AddScoped<I{Domain}CreateAction, {Domain}CreateAction>();
// ... other actions
services.AddScoped<I{Domain}ActionContainer, {Domain}ActionContainer>();
services.AddScoped<I{Domain}Service, {Domain}Service>();
```

### API Controller Patterns
- Use `[Route("api/{domain}")]` and inherit from `ControllerBase`
- Standard CRUD endpoints: `GET`, `POST`, `PUT`, `DELETE /{id}`  
- Always call `dbService.CommitChange()` after write operations
- Return `.View()` on result objects for consistent API responses

### Exception Handling
- Use `SXException` for business logic errors (gets proper HTTP status codes)
- Global exception handling via `SXExceptionFilter` with localized messages
- All exceptions logged with request context via `SXLogger`

### Validation & Localization
- Custom validation attributes: `SXRequiredAttribute`, `SXPageSizeAttribute`, `SXPageIndexValidationAttribute`
- All payloads inherit from `SXPayload` or `SXGetPayload` (with pagination)
- Use `ISXLocalization` for localized messages with `LocalizationConstant` keys
- Resources in `LocalizationResources/Localization.{culture}.resx`

### Data Querying
- Use `SXExpressionBuilder<T>` for complex queries with filtering/pagination
- Always use `SXExpressionModel<T>` when calling repository `GetObjects()`
- Default pagination: 15, 25, 50, 100 items via `SXPaginationUtil`

### Security & Authentication
- `ISXSecuritySystem` provides current user context (`Username`, `UserId`)
- Audit fields auto-populated via repositories: `CreatedBy`, `UpdatedBy`, `DeletedBy`
- Use `SXAuthorizationService` for role-based access control
- JWT bearer tokens configured in `appsettings.json` Security section

### Advanced XPO Patterns
- **Soft Delete**: Set `RecordStatus = RecordStatus.Delete` instead of hard delete
- **Optimistic Locking**: `Version` field auto-incremented on save
- **Sequence Generation**: Use `SequenceGenerator.Generate<T>(entity, "PREFIX")` for human-readable IDs
- **Entity Discovery**: All `[Persistent]` entities auto-registered via `EntityContainer.Get`
- **Custom Value Converters**: Use `EnumValueConverter<T>` for enum persistence

## Key Configuration

### Database Setup  
- PostgreSQL with XPO provider: `"XpoProvider=Postgres;Server=localhost;Port=5432;..."`
- Auto-creation enabled: `UseAutoCreationOption(AutoCreateOption.DatabaseAndSchema)`
- Entities auto-discovered via `EntityContainer.Get` reflection

### API Features
- API versioning via headers: `x-api-version: 1.0`
- Swagger UI in development mode
- CORS enabled for all origins
- Health checks at `/api/healthcheck`

## Development Workflow

### Adding New Domain
1. Create Core entity inheriting `CoreBase` in `StaffManagement.Core/BusinessObjects/DataManagements/`
2. Follow the Module pattern structure above
3. Register in main `StaffManagementModuler.cs`
4. Add constants to `TableNameConstant`/`PropertyNameConstant`

### Testing Patterns
- Unit tests should mock `IEmployeeActionContainer` and `IEmployeeRepository`
- Integration tests use `SXUnitOfWork` with test database
- Validation tests focus on `SXRequiredAttribute`, `SXPageSizeAttribute` custom validators
- Business logic tests validate duplicate detection in `{Domain}Util` classes

### API Response Standards
- All results wrapped in `SXResultModel<T>` with `Code`, `Message`, `Data`
- Use `.View()` extension method to transform entities to view models
- Pagination results implement `ISXGetObjectResult<T>` with `TotalItem`, `PageIndex`, `PageSize`
- Error responses automatically localized via `SXExceptionFilter`

### Logging & Debugging
- `SXLogger.Instance` singleton for consistent logging across layers
- Request context automatically captured: endpoint, username, controller
- Exception serialization includes full stack trace and inner exceptions
- Log files: `logs/slashxs/{yyyy_MM_dd}_slashx.log` with 10MB rotation

### Running/Building
- Use `dotnet run` from `src/StaffManagement.Api/` 
- Solution builds from root: `dotnet build StaffManagement.Api.sln`
- Logs output to `logs/slashxs/{date}_slashx.log` via log4net

### Common Anti-Patterns to Avoid
- Don't bypass the Action layer - Controllers should only call Services
- Don't call repositories directly from Services - use ActionContainer
- Always validate payloads in Actions, not Controllers
- Don't forget `CommitChange()` after write operations
- Use company-specific prefixes "SX" for custom classes/interfaces

### Quick Reference Commands
```bash
# Build entire solution
dotnet build StaffManagement.Api.sln

# Run API with hot reload
dotnet watch run --project src/StaffManagement.Api

# Create new migration (if EF Core used alongside XPO)
dotnet ef migrations add MigrationName --project src/StaffManagement.Infrastructure

# Test specific domain
dotnet test --filter "Category=Employee"
```

### Code Generation Templates
When adding a new domain, copy the Employee pattern:
1. Entity: `StaffManagement.Core/BusinessObjects/DataManagements/{Domain}.cs`
2. Repository: `StaffManagement.Module/.../Repositories/{Domain}Repository.cs`
3. Actions: `StaffManagement.Module/.../Actions/{Domain}{Create|Update|Delete|Get}Action.cs`
4. Service: `StaffManagement.Module/.../Services/{Domain}Service.cs`
5. Controller: `StaffManagement.Module/.../Controllers/{Domain}Controller.cs`
6. Module registration: `StaffManagement.Module/.../YourDomainModule.cs`

The codebase emphasizes separation of concerns, testability, and consistent patterns across all domains.
