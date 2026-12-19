param(
    [switch]$UnitOnly
)

$ErrorActionPreference = "Stop"

if ($UnitOnly) {
    dotnet test CateringSystem.sln --filter "Category!=Integration" --nologo
} else {
    dotnet test CateringSystem.sln --nologo
}
