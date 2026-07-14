#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"

REQUIRED_MAJOR=8

if command -v dotnet >/dev/null 2>&1 && dotnet --list-sdks 2>/dev/null | grep -q "^${REQUIRED_MAJOR}\."; then
    echo "Found .NET ${REQUIRED_MAJOR} SDK, starting the app..."
    exec dotnet run
fi

echo ".NET ${REQUIRED_MAJOR} SDK not found. Installing a local copy into ./.dotnet (no admin rights needed)..."

INSTALL_DIR="$PWD/.dotnet"
INSTALL_SCRIPT="$(mktemp)"

curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$INSTALL_SCRIPT"
bash "$INSTALL_SCRIPT" --channel ${REQUIRED_MAJOR}.0 --install-dir "$INSTALL_DIR"
rm -f "$INSTALL_SCRIPT"

export DOTNET_ROOT="$INSTALL_DIR"
export PATH="$INSTALL_DIR:$PATH"

echo "Starting the app..."
exec dotnet run
