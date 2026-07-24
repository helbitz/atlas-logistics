#!/usr/bin/env bash
# Copies the built Angular SPA into the API's wwwroot so `dotnet run` can serve it.
# Program.cs only serves wwwroot/index.html when it exists, so this is an opt-in
# mode that never interferes with the Docker/nginx or `ng serve` setups.
#
# Usage:  ./scripts/copy-spa.sh
# Prereq: build the frontend first, e.g.  cd frontend && npm run build
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
SRC="$ROOT/frontend/dist/atlas-frontend/browser"
DST="$ROOT/backend/src/API/wwwroot"

if [ ! -d "$SRC" ]; then
  echo "ERROR: Angular build output not found at $SRC" >&2
  echo "Run 'npm run build' (or 'npm run build --configuration production') in ./frontend first." >&2
  exit 1
fi

mkdir -p "$DST"
rm -rf "$DST"/*
cp -r "$SRC"/. "$DST"/
echo "Copied SPA -> $DST"
