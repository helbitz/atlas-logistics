<#
.SYNOPSIS
  Start the Atlas API with hot reload (Windows equivalent of scripts/start-backend.sh).

.EXAMPLE
  .\scripts\start-backend.ps1
  .\scripts\start-backend.ps1 --launch-profile http
#>
[CmdletBinding()]
param(
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$Arguments
)

$ErrorActionPreference = 'Stop'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK not found on PATH. Install .NET 9: https://dotnet.microsoft.com/download'
}

$root = Split-Path -Parent $PSScriptRoot
Push-Location (Join-Path $root 'backend')
try {
    dotnet run --project src/API/Atlas.API.csproj @Arguments
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}
