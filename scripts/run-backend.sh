#!/usr/bin/env bash
# Alias kept for muscle memory / existing docs — start-backend.sh is the real script.
set -euo pipefail
exec "$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)/start-backend.sh" "$@"
