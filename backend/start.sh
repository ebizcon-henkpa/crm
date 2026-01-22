#!/bin/bash

# CRM Backend Startup Script for macOS
# This script starts PostgreSQL (via Docker) and the .NET backend

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
BACKEND_DIR="$SCRIPT_DIR/CrmApi"

echo "==================================="
echo "CRM Backend Startup Script (macOS)"
echo "==================================="

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    echo "Error: Docker is not running. Please start Docker Desktop first."
    exit 1
fi

# Check if .NET is installed
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET SDK is not installed."
    echo "Install it with: brew install dotnet"
    echo "Or download from: https://dotnet.microsoft.com/download"
    exit 1
fi

echo ""
echo "Step 1: Starting PostgreSQL..."
echo "------------------------------"

# Check if PostgreSQL container exists
if docker ps -a --format '{{.Names}}' | grep -q '^crm-postgres$'; then
    # Container exists, check if running
    if docker ps --format '{{.Names}}' | grep -q '^crm-postgres$'; then
        echo "PostgreSQL container is already running."
    else
        echo "Starting existing PostgreSQL container..."
        docker start crm-postgres
    fi
else
    echo "Creating new PostgreSQL container..."
    docker run -d \
        --name crm-postgres \
        -e POSTGRES_USER=postgres \
        -e POSTGRES_PASSWORD=postgres \
        -e POSTGRES_DB=crm \
        -p 5432:5432 \
        postgres:16
    
    echo "Waiting for PostgreSQL to be ready..."
    sleep 3
fi

echo "PostgreSQL is running on localhost:5432"

echo ""
echo "Step 2: Starting .NET Backend..."
echo "--------------------------------"

cd "$BACKEND_DIR"

# Restore dependencies if needed
if [ ! -d "obj" ]; then
    echo "Restoring NuGet packages..."
    dotnet restore
fi

echo ""
echo "Starting the backend server..."
echo "Backend will be available at: http://localhost:5000"
echo "Swagger UI: http://localhost:5000/swagger"
echo ""
echo "Default login credentials:"
echo "  Email: admin@crm.local"
echo "  Password: admin123"
echo ""
echo "Press Ctrl+C to stop the server"
echo "==================================="
echo ""

dotnet run
