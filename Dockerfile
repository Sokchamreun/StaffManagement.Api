# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY Directory.Packages.props ./
COPY src/StaffManagement.Api/StaffManagement.Api.csproj src/StaffManagement.Api/
COPY src/StaffManagement.Core/StaffManagement.Core.csproj src/StaffManagement.Core/
COPY src/StaffManagement.Domain/StaffManagement.Domain.csproj src/StaffManagement.Domain/
COPY src/StaffManagement.Infrastructure/StaffManagement.Infrastructure.csproj src/StaffManagement.Infrastructure/
COPY src/StaffManagement.Module/StaffManagement.Module.csproj src/StaffManagement.Module/
COPY src/StaffManagement.Security/StaffManagement.Security.csproj src/StaffManagement.Security/

# Restore dependencies
RUN dotnet restore src/StaffManagement.Api/StaffManagement.Api.csproj

# Copy source code
COPY src/ src/

# Build the application
RUN dotnet build src/StaffManagement.Api/StaffManagement.Api.csproj -c Release --no-restore

# Publish the application
RUN dotnet publish src/StaffManagement.Api/StaffManagement.Api.csproj -c Release --no-build -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create non-root user
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=build /app/publish .

# Create logs directory and set permissions
RUN mkdir -p /app/logs && chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Configure environment
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV DOTNET_USE_POLLING_FILE_WATCHER=true

# Expose port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
    CMD curl -f http://localhost:8080/api/healthcheck || exit 1

# Entry point
ENTRYPOINT ["dotnet", "StaffManagement.Api.dll"]