#!/usr/bin/env bash
# Regenerates Tiltify.Client.Generated from Tiltify's published contracts: the public API, the private API (webhook
# subscriptions and relay keys) and the cause API. specs/ keeps each contract as Tiltify publishes it.
# scripts/patch-openapi.cs completes them first; its output is not kept.
# --offline generates from the contracts already in specs/.

set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/.."

if [[ "${1:-}" != "--offline" ]]; then
    for api in public private cause; do
        curl --fail --silent --show-error --location \
            --output "specs/tiltify-$api.json" "https://v5api.tiltify.com/api/$api/openapi"
    done
fi

dotnet tool restore
generate() {
    local output="src/Tiltify.Client.Generated/$4" patched="obj/tiltify-$1.json"
    mkdir -p obj
    dotnet run --file scripts/patch-openapi.cs -- "specs/tiltify-$1.json" "$patched"
    dotnet kiota generate \
        --language CSharp \
        --openapi "$patched" \
        --class-name "$2" \
        --namespace-name "$3" \
        --output "$output" \
        --exclude-backward-compatible \
        --additional-data false \
        --clean-output
    rm -f "$output/.kiota.log"
}
generate public TiltifyApiClient Tiltify.Client.Generated Public
generate private TiltifyPrivateApiClient Tiltify.Client.Generated.Private Private
generate cause TiltifyCauseApiClient Tiltify.Client.Generated.Cause Cause
