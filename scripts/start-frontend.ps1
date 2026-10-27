<#
.SYNOPSIS
  Serve the Angular app on http://localhost:4200 (Windows equivalent of scripts/start-frontend.sh).

.NOTES
  The API must be running first: .\scripts\start-backend.ps1
#>
[CmdletBinding()]
param(
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$Arguments
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$frontend = Join-Path $root 'frontend'

if (-not (Test-Path (Join-Path $frontend 'node_modules'))) {
    Write-Host 'node_modules missing — running npm ci first.'
    Push-Location $frontend
    try { npm ci; if ($LASTEXITCODE) { throw "npm ci failed ($LASTEXITCODE)" } }
    finally { Pop-Location }
}

Push-Location $frontend
try {
    npx ng serve --proxy-config proxy.conf.json @Arguments
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}
