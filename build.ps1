# Builds the mod and puts the release file in dist\ (LMDCustomRides.dll, the only release asset).
param([string]$Dotnet = "dotnet")
$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
& $Dotnet build (Join-Path $root "src\LMDCustomRides\LMDCustomRides.csproj") -c Release -nologo -v minimal
if ($LASTEXITCODE -ne 0) { throw "build failed" }

New-Item -ItemType Directory -Force (Join-Path $root "dist") | Out-Null
Copy-Item (Join-Path $root "src\LMDCustomRides\bin\Release\net6.0\LMDCustomRides.dll") (Join-Path $root "dist") -Force
"built $root\dist\LMDCustomRides.dll"
