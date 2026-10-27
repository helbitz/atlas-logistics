#!/usr/bin/env bash
# Start the Atlas API with hot reload, from any directory.
#
#   ./scripts/start-backend.sh [--launch-profile http]
#
# Uses `dotnet run --project`, so it never depends on the caller's CWD or on a
# developer-specific SDK path (this script used to hardcode a /mnt/c/... checkout and
# /home/eranh/.dotnet/dotnet, so it only ever worked on one machine).
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

command -v dotnet >/dev/null 2>&1 || {
  echo "ERROR: dotnet SDK not found on PATH. Install .NET 9: https://dotnet.microsoft.com/download" >&2
  exit 1
}

cd "$ROOT/backend"
exec dotnet run --project src/API/Atlas.API.csproj "$@"
