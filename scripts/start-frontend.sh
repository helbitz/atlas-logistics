#!/usr/bin/env bash
# Serve the Angular app on http://localhost:4200 with /api and /tracking-hub proxied to
# the API (proxy.conf.json). The API must be running: ./scripts/start-backend.sh
#
#   ./scripts/start-frontend.sh
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT/frontend"

if [ ! -d node_modules ]; then
  echo "node_modules missing — running npm ci first."
  npm ci
fi

exec npx ng serve --proxy-config proxy.conf.json "$@"
