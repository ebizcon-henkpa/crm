#!/bin/bash

# CRM Frontend Startup Script for macOS
# This script starts the SvelteKit development server

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

echo "===================================="
echo "CRM Frontend Startup Script (macOS)"
echo "===================================="

# Check if Node.js is installed
if ! command -v node &> /dev/null; then
    echo "Error: Node.js is not installed."
    echo "Install it with: brew install node"
    echo "Or download from: https://nodejs.org/"
    exit 1
fi

# Check if npm is installed
if ! command -v npm &> /dev/null; then
    echo "Error: npm is not installed."
    echo "It should come with Node.js installation."
    exit 1
fi

cd "$SCRIPT_DIR"

echo ""
echo "Step 1: Installing dependencies..."
echo "----------------------------------"

if [ ! -d "node_modules" ]; then
    echo "Installing npm packages..."
    npm install
else
    echo "Dependencies already installed."
fi

echo ""
echo "Step 2: Starting development server..."
echo "--------------------------------------"
echo ""
echo "Frontend will be available at: http://localhost:5173"
echo ""
echo "Make sure the backend is running first!"
echo "  Backend URL: http://localhost:5000"
echo ""
echo "Default login credentials:"
echo "  Email: admin@crm.local"
echo "  Password: admin123"
echo ""
echo "Press Ctrl+C to stop the server"
echo "===================================="
echo ""

npm run dev
