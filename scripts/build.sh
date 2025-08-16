#!/bin/bash

# Staff Management API - Build Script
# This script builds the application for different environments

set -e

# Default values
ENVIRONMENT="Release"
OUTPUT_DIR="./publish"
BUILD_VERSION="1.0.0"
DOCKER_TAG="latest"

# Parse command line arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        -e|--environment)
            ENVIRONMENT="$2"
            shift 2
            ;;
        -o|--output)
            OUTPUT_DIR="$2"
            shift 2
            ;;
        -v|--version)
            BUILD_VERSION="$2"
            shift 2
            ;;
        -t|--tag)
            DOCKER_TAG="$2"
            shift 2
            ;;
        -h|--help)
            echo "Usage: $0 [OPTIONS]"
            echo "Options:"
            echo "  -e, --environment   Build environment (Debug|Release) [default: Release]"
            echo "  -o, --output        Output directory [default: ./publish]"
            echo "  -v, --version       Build version [default: 1.0.0]"
            echo "  -t, --tag          Docker tag [default: latest]"
            echo "  -h, --help         Show this help message"
            exit 0
            ;;
        *)
            echo "Unknown option: $1"
            exit 1
            ;;
    esac
done

echo "🚀 Building Staff Management API"
echo "================================="
echo "Environment: $ENVIRONMENT"
echo "Output Directory: $OUTPUT_DIR"
echo "Version: $BUILD_VERSION"
echo "Docker Tag: $DOCKER_TAG"
echo ""

# Clean previous builds
echo "🧹 Cleaning previous builds..."
rm -rf "$OUTPUT_DIR"
dotnet clean --configuration "$ENVIRONMENT"

# Restore dependencies
echo "📦 Restoring dependencies..."
dotnet restore

# Build solution
echo "🔨 Building solution..."
dotnet build --configuration "$ENVIRONMENT" --no-restore

# Run tests
echo "🧪 Running tests..."
dotnet test --configuration "$ENVIRONMENT" --no-build --verbosity normal

# Publish application
echo "📦 Publishing application..."
dotnet publish src/StaffManagement.Api/StaffManagement.Api.csproj \
    --configuration "$ENVIRONMENT" \
    --no-build \
    --output "$OUTPUT_DIR" \
    --runtime linux-x64 \
    --self-contained false \
    /p:Version="$BUILD_VERSION"

# Build Docker image
echo "🐳 Building Docker image..."
docker build -t "staff-management-api:$DOCKER_TAG" .

# Tag with version if not latest
if [ "$DOCKER_TAG" != "latest" ]; then
    docker tag "staff-management-api:$DOCKER_TAG" "staff-management-api:latest"
fi

echo ""
echo "✅ Build completed successfully!"
echo "📁 Published to: $OUTPUT_DIR"
echo "🐳 Docker image: staff-management-api:$DOCKER_TAG"
echo ""
echo "Next steps:"
echo "1. Test the published application: dotnet $OUTPUT_DIR/StaffManagement.Api.dll"
echo "2. Run Docker container: docker run -p 8080:8080 staff-management-api:$DOCKER_TAG"
echo "3. Push to registry: docker push your-registry/staff-management-api:$DOCKER_TAG"