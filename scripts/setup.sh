#!/usr/bin/env bash
set -euo pipefail

ADMIN_PASSWORD="${ADMIN_DEV_PASSWORD:-Admin@123}"
PROJECT_PATH="src/CateringSystem/CateringSystem.csproj"

echo "=== Rasoi Royale Catering (CateringSystem) Local Setup ==="
dotnet restore CateringSystem.sln
dotnet build CateringSystem.sln --no-restore

dotnet user-secrets init --project "$PROJECT_PATH" >/dev/null 2>&1 || true
dotnet user-secrets set "AdminSeed:Password" "$ADMIN_PASSWORD" --project "$PROJECT_PATH"

dotnet ef database update --project "$PROJECT_PATH"

echo "Setup complete! Run: dotnet run --project $PROJECT_PATH"
