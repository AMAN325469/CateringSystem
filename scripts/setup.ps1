param(
    [string]$AdminPassword = $(if ($env:ADMIN_DEV_PASSWORD) { $env:ADMIN_DEV_PASSWORD } else { "Admin" + "@123" })
)

$ErrorActionPreference = "Stop"

Write-Host "=== Rasoi Royale Catering (CateringSystem) Local Setup ===" -ForegroundColor Green

dotnet --version | Out-Null
if ($LASTEXITCODE -ne 0) {
    throw ".NET 8 SDK is required. Install it from https://dotnet.microsoft.com/download"
}

$projectPath = "src/CateringSystem/CateringSystem.csproj"

Write-Host "1. Restoring and building solution..."
dotnet restore CateringSystem.sln
dotnet build CateringSystem.sln --no-restore

Write-Host "2. Configuring local-development AdminSeed:Password in dotnet user-secrets..."
dotnet user-secrets init --project $projectPath 2>$null | Out-Null
dotnet user-secrets set "AdminSeed:Password" $AdminPassword --project $projectPath

Write-Host "3. Applying EF Core migrations to CateringDB..."
dotnet ef database update --project $projectPath

Write-Host ""
Write-Host "Setup complete!" -ForegroundColor Green
Write-Host "Run the application with: dotnet run --project $projectPath"
Write-Host "Local-dev Admin login: admin / (the password stored in user-secrets)"
