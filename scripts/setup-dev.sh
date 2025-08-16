#!/bin/bash

# Staff Management API - Development Setup Script
# This script sets up the development environment

set -e

echo "🚀 Setting up Staff Management API Development Environment"
echo "========================================================="

# Check if Docker is installed
if ! command -v docker &> /dev/null; then
    echo "❌ Docker is not installed. Please install Docker and try again."
    exit 1
fi

# Check if Docker Compose is installed
if ! command -v docker-compose &> /dev/null; then
    echo "❌ Docker Compose is not installed. Please install Docker Compose and try again."
    exit 1
fi

# Check if .NET 8 SDK is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET 8 SDK is not installed. Please install .NET 8 SDK and try again."
    exit 1
fi

# Verify .NET version
DOTNET_VERSION=$(dotnet --version)
if [[ ! $DOTNET_VERSION == 8.* ]]; then
    echo "❌ .NET 8 SDK is required. Current version: $DOTNET_VERSION"
    exit 1
fi

echo "✅ Docker: $(docker --version)"
echo "✅ Docker Compose: $(docker-compose --version)"
echo "✅ .NET SDK: $DOTNET_VERSION"
echo ""

# Create necessary directories
echo "📁 Creating necessary directories..."
mkdir -p logs
mkdir -p nginx/conf.d
mkdir -p nginx/ssl
mkdir -p scripts

# Create environment file if it doesn't exist
if [ ! -f .env ]; then
    echo "📄 Creating .env file..."
    cat > .env << 'EOF'
# Development Environment Configuration
POSTGRES_DB=staff-management-dev
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_PORT=5432

REDIS_PORT=6379

API_PORT=8080
NGINX_PORT=80
PGADMIN_PORT=8081
REDIS_COMMANDER_PORT=8082

# JWT Configuration
JWT_SECRET=your-super-secret-jwt-key-change-this-in-production
JWT_ISSUER=staff-management-api
JWT_AUDIENCE=staff-management-clients

# API Configuration
ASPNETCORE_ENVIRONMENT=Development
EOF
    echo "✅ Created .env file with default configuration"
else
    echo "✅ .env file already exists"
fi

# Start development services
echo "🐳 Starting development services..."
docker-compose -f docker-compose.dev.yml up -d

# Wait for PostgreSQL to be ready
echo "⏳ Waiting for PostgreSQL to be ready..."
until docker-compose -f docker-compose.dev.yml exec -T postgres pg_isready -h localhost -p 5432 -U postgres; do
    echo "Waiting for PostgreSQL..."
    sleep 2
done

echo "✅ PostgreSQL is ready!"

# Restore NuGet packages
echo "📦 Restoring NuGet packages..."
dotnet restore

# Build the solution
echo "🔨 Building the solution..."
dotnet build --configuration Debug

echo ""
echo "🎉 Development environment setup complete!"
echo ""
echo "📋 Next steps:"
echo "1. Run the API: cd src/StaffManagement.Api && dotnet run"
echo "2. Access Swagger UI: http://localhost:5000/swagger"
echo "3. Access PgAdmin: http://localhost:8081 (admin@staffmanagement.com / admin)"
echo "4. Access Redis Commander: http://localhost:8082"
echo ""
echo "🛠️  Useful commands:"
echo "- Start services: docker-compose -f docker-compose.dev.yml up -d"
echo "- Stop services: docker-compose -f docker-compose.dev.yml down"
echo "- View logs: docker-compose -f docker-compose.dev.yml logs -f"
echo "- Run with hot reload: cd src/StaffManagement.Api && dotnet watch run"
echo ""
echo "📚 Documentation:"
echo "- README.md - Project overview and setup instructions"
echo "- ANALYZE.md - Technical analysis and architecture details"
echo "- .github/copilot-instructions.md - Development guidelines"