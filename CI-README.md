# Staff Management API - CI/CD Configuration

## Overview

This directory contains comprehensive CI/CD configuration for the Staff Management API project, including GitHub Actions workflows, Docker configuration, and development scripts.

## 🚀 GitHub Actions Workflows

### 1. Main CI/CD Pipeline (`.github/workflows/ci-cd.yml`)

**Triggers:**
- Push to `main` or `develop` branches
- Pull requests to `main` or `develop`
- Manual dispatch

**Jobs:**
- **Build and Test** - Compiles, tests, and generates coverage reports
- **Code Quality** - SonarCloud analysis and code formatting checks
- **Security Scan** - Vulnerability scanning with Trivy and NuGet audit
- **Build Docker** - Multi-platform Docker image build and push
- **Deploy Dev/Prod** - Environment-specific deployments

**Features:**
- ✅ PostgreSQL service container for integration tests
- ✅ NuGet package caching
- ✅ Code coverage reporting with Codecov
- ✅ Multi-platform Docker builds (AMD64/ARM64)
- ✅ Environment-specific deployments

### 2. Pull Request Validation (`.github/workflows/pr-validation.yml`)

**Purpose:** Validates pull requests before merging

**Checks:**
- Code formatting with `dotnet format`
- Build verification
- Unit and integration tests
- Vulnerable package detection
- Test result reporting

### 3. Security Scanning (`.github/workflows/security-scan.yml`)

**Schedule:** Daily at 2 AM UTC + on-demand

**Scans:**
- **SAST** - CodeQL static analysis
- **Dependencies** - NuGet package vulnerabilities
- **Docker Images** - Container security scanning
- **Secrets** - TruffleHog secret detection

### 4. Release Pipeline (`.github/workflows/release.yml`)

**Triggers:** Git tags matching `v*.*.*`

**Process:**
- Automatic release notes generation
- Multi-platform Docker builds
- Production deployment
- Release documentation updates

## 🐳 Docker Configuration

### Dockerfile

**Features:**
- Multi-stage build for optimized image size
- Non-root user for security
- Health checks
- .NET 8 runtime
- Proper layer caching

**Usage:**
```bash
# Build image
docker build -t staff-management-api .

# Run container
docker run -p 8080:8080 staff-management-api
```

### Docker Compose

#### Production (`docker-compose.yml`)
- PostgreSQL database
- Redis cache
- API application
- Nginx reverse proxy
- Health checks and dependencies

#### Development (`docker-compose.dev.yml`)
- Development database
- Redis for caching
- PgAdmin for database management
- Redis Commander for cache management

## 🛠️ Development Scripts

### Setup Scripts

**Linux/macOS:**
```bash
# Make script executable
chmod +x scripts/setup-dev.sh
chmod +x scripts/build.sh

# Run setup
./scripts/setup-dev.sh
```

**Windows:**
```cmd
scripts\setup-dev.bat
```

**Features:**
- Dependency verification (Docker, .NET 8)
- Environment file creation
- Service startup
- Database initialization
- Build verification

### Build Script (`scripts/build.sh`)

**Usage:**
```bash
# Make executable (Linux/macOS only)
chmod +x scripts/build.sh

# Basic build
./scripts/build.sh

# Custom configuration
./scripts/build.sh --environment Release --version 1.2.3 --tag v1.2.3
```

**Options:**
- `-e, --environment` - Build configuration (Debug/Release)
- `-o, --output` - Output directory
- `-v, --version` - Build version
- `-t, --tag` - Docker tag

## 📊 Code Quality & Coverage

### SonarCloud Integration

Configuration in `sonar-project.properties`:
- Source code analysis
- Test coverage tracking
- Security vulnerability detection
- Code duplication analysis
- Quality gate enforcement

**Setup:**
1. Configure SonarCloud project
2. Add `SONAR_TOKEN` to GitHub secrets
3. Update organization settings in configuration

### Test Coverage

**Configuration:** `coverlet.runsettings`
- Cobertura format reports
- Exclusion patterns for generated code
- Source directory inclusion

**Reporting:**
- Codecov integration
- HTML reports via ReportGenerator
- GitHub Actions artifacts

## 🔒 Security Configuration

### Secrets Management

**Required GitHub Secrets:**
- `CODECOV_TOKEN` - Code coverage reporting
- `SONAR_TOKEN` - SonarCloud analysis
- `DOCKER_REGISTRY_TOKEN` - Container registry access

### Security Scanning

**Tools Integrated:**
- **CodeQL** - Static application security testing
- **Trivy** - Vulnerability scanning (filesystem & containers)
- **NuGet Audit** - Package vulnerability detection
- **TruffleHog** - Secret detection

## 🚀 Deployment Configuration

### Environment Setup

**Development:**
- Automatic deployment on `develop` branch
- Integration with development database
- Debug logging enabled

**Production:**
- Manual approval required
- Automatic deployment on `main` branch
- Health check verification
- Rollback capabilities

### Container Registry

**GitHub Container Registry (GHCR):**
- Automatic image building
- Multi-platform support
- Tag management
- Vulnerability scanning

## 📋 Quick Start

### 1. Initial Setup
```bash
# Clone repository
git clone <repository-url>
cd StaffManagement.Api

# Make scripts executable (Linux/macOS)
chmod +x scripts/*.sh

# Setup development environment
./scripts/setup-dev.sh
```

**Windows Users:**
```cmd
# Setup development environment
scripts\setup-dev.bat
```

### 2. Manual Development Setup (Alternative)
```bash
# Start development services
docker-compose -f docker-compose.dev.yml up -d

# Restore and build
dotnet restore
dotnet build

# Start API with hot reload
cd src/StaffManagement.Api
dotnet watch run
```

### 3. Access Services
- **API Swagger:** http://localhost:5000/swagger
- **Health Check:** http://localhost:5000/api/healthcheck
- **PgAdmin:** http://localhost:8081 (admin@staffmanagement.com / admin)
- **Redis Commander:** http://localhost:8082

### 4. Development Workflow
```bash
# Create feature branch
git checkout -b feature/new-feature

# Make changes and test locally
dotnet watch run --project src/StaffManagement.Api

# Run tests
dotnet test

# Check code formatting
dotnet format --verify-no-changes

# Build and test with script
./scripts/build.sh --environment Debug

# Commit and push
git add .
git commit -m "Add new feature"
git push origin feature/new-feature

# Create pull request
```

### 5. Production Build
```bash
# Build for production
./scripts/build.sh --environment Release --version 1.0.0

# Test Docker image
docker run -p 8080:8080 staff-management-api:latest

# Push to registry (after testing)
docker tag staff-management-api:latest your-registry/staff-management-api:1.0.0
docker push your-registry/staff-management-api:1.0.0
```

## 🔧 Customization

### Adding New Environments

1. Create environment-specific workflow jobs
2. Add environment secrets in GitHub
3. Configure deployment scripts
4. Update Docker Compose overrides

### Modifying Build Process

1. Update workflow YAML files
2. Modify Dockerfile for custom requirements
3. Adjust build scripts for new steps
4. Update documentation

### Security Enhancements

1. Add additional security scanners
2. Configure custom security policies
3. Implement artifact signing
4. Add compliance checks

## 🐛 Troubleshooting

### Common Issues

1. **Permission Denied on Scripts (Linux/macOS)**
   ```bash
   chmod +x scripts/*.sh
   ```

2. **Docker Services Not Starting**
   ```bash
   docker-compose -f docker-compose.dev.yml down
   docker-compose -f docker-compose.dev.yml up -d --force-recreate
   ```

3. **PostgreSQL Connection Issues**
   ```bash
   # Check if PostgreSQL is ready
   docker-compose -f docker-compose.dev.yml exec postgres pg_isready -U postgres
   
   # View logs
   docker-compose -f docker-compose.dev.yml logs postgres
   ```

4. **Build Failures**
   ```bash
   # Clean and rebuild
   dotnet clean
   dotnet restore --force
   dotnet build
   ```

5. **Port Conflicts**
   ```bash
   # Check port usage
   netstat -tulpn | grep :5432
   
   # Modify ports in docker-compose.dev.yml if needed
   ```

## 📚 Additional Resources

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [Docker Best Practices](https://docs.docker.com/develop/dev-best-practices/)
- [SonarCloud Documentation](https://docs.sonarcloud.io/)
- [.NET CI/CD Guide](https://docs.microsoft.com/en-us/dotnet/devops/)
- [PostgreSQL Docker Documentation](https://hub.docker.com/_/postgres)
- [Redis Docker Documentation](https://hub.docker.com/_/redis)

---

**Last Updated:** $(date)  
**Maintained By:** Development Team
