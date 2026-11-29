#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
RIMWORLD_MANAGED_DIR="${1:-${RIMWORLD_MANAGED_DIR:-}}"
CONFIGURATION="${2:-Release}"

if [[ -z "$RIMWORLD_MANAGED_DIR" ]]; then
    echo "Usage: ./build.sh /path/to/RimWorld... [Debug|Release]" >&2
    exit 2
fi

dotnet build "$SCRIPT_DIR/Source/HeadgearRules/HeadgearRules.csproj" \
    --configuration "$CONFIGURATION" \
    --no-incremental \
    "-p:RimWorldManagedDir=$RIMWORLD_MANAGED_DIR"
