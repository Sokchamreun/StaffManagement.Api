@echo off
REM Staff Management API - Development Setup Script for Windows
REM This script sets up the development environment on Windows

echo 🚀 Setting up Staff Management API Development Environment
echo =========================================================

REM Check if Docker is installed
docker --version >nul 2>&1
if errorlevel 1 (
    echo ❌ Docker is not installed. Please install Docker and try again.
    exit /b 1
)

REM Check if Docker Compose is installed
docker-compose --version >nul 2>&1
if errorlevel 1 (
    echo ❌ Docker Compose is not installed. Please install Docker Compose and try again.
    exit /b 1
)

REM Check if .NET 8 SDK is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ❌ .NET 8 SDK is not installed. Please install .NET 8 SDK and try again.
    exit /b 1
)

for /f "tokens=*" %%i in ('docker --version') do echo ✅ Docker: %%i
for /f "tokens=*" %%i in ('docker-compose --version') do echo ✅ Docker Compose: %%i
for /f "tokens=*" %%i in ('dotnet --version') do echo ✅ .NET SDK: %%i
echo.

REM Create necessary directories
echo 📁 Creating necessary directories...
if not exist logs mkdir logs
if not exist nginx\conf.d mkdir nginx\conf.d
if not exist nginx\ssl mkdir nginx\ssl
if not exist scripts mkdir scripts

REM Create environment file if it doesn't exist
if not exist .env (
    echo 📄 Creating .env file...
    (
        echo # Development Environment Configuration
        echo POSTGRES_DB=staff-management-dev
        echo POSTGRES_USER=postgres
        echo POSTGRES_PASSWORD=postgres
        echo POSTGRES_PORT=5432
        echo.
        echo REDIS_PORT=6379
        echo.
        echo API_PORT=8080
        echo NGINX_PORT=80
        echo PGADMIN_PORT=8081
        echo REDIS_COMMANDER_PORT=8082
        echo.
        echo # JWT Configuration
        echo JWT_SECRET=your-super-secret-jwt-key-change-this-in-production
        echo JWT_ISSUER=staff-management-api
        echo JWT_AUDIENCE=staff-management-clients
        echo.
        echo # API Configuration
        echo ASPNETCORE_ENVIRONMENT=Development
    ) > .env
    echo ✅ Created .env file with default configuration
) else (
    echo ✅ .env file already exists
)

REM Start development services
echo 🐳 Starting development services...
docker-compose -f docker-compose.dev.yml up -d

REM Wait for PostgreSQL to be ready
echo ⏳ Waiting for PostgreSQL to be ready...
:wait_postgres
docker-compose -f docker-compose.dev.yml exec -T postgres pg_isready -h localhost -p 5432 -U postgres >nul 2>&1
if errorlevel 1 (
    echo Waiting for PostgreSQL...
    timeout /t 2 >nul
    goto wait_postgres
)

echo ✅ PostgreSQL is ready!

REM Restore NuGet packages
echo 📦 Restoring NuGet packages...
dotnet restore

REM Build the solution
echo 🔨 Building the solution...
dotnet build --configuration Debug

echo.
echo 🎉 Development environment setup complete!
echo.
echo 📋 Next steps:
echo 1. Run the API: cd src\StaffManagement.Api && dotnet run
echo 2. Access Swagger UI: http://localhost:5000/swagger
echo 3. Access PgAdmin: http://localhost:8081 (admin@staffmanagement.com / admin)
echo 4. Access Redis Commander: http://localhost:8082
echo.
echo 🛠️  Useful commands:
echo - Start services: docker-compose -f docker-compose.dev.yml up -d
echo - Stop services: docker-compose -f docker-compose.dev.yml down
echo - View logs: docker-compose -f docker-compose.dev.yml logs -f
echo - Run with hot reload: cd src\StaffManagement.Api && dotnet watch run
echo.
echo 📚 Documentation:
echo - README.md - Project overview and setup instructions
echo - ANALYZE.md - Technical analysis and architecture details
echo - .github\copilot-instructions.md - Development guidelines

pause