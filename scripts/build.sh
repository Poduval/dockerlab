#!/usr/bin/env bash
# Build a service and the base images it needs. Usage: scripts/build.sh <service> [version]
# Bases are local-only (dockerlab/*); service images are tagged <name>:<version> and <name>:latest.
set -eu
. "$(dirname "$0")/lib.sh"
if [ "${1:-}" = bases ]; then   # build only the shared base images
  docker build --rm -t dockerlab/r-legacy:latest "$DL_ROOT/bases/r-legacy"
  docker build --rm -t dockerlab/r-shiny:latest "$DL_ROOT/bases/r-shiny"; exit
fi
svc="${1:?usage: build.sh <service|bases> [version]}"; dir="$(svc_dir "$svc")"
[ -n "$dir" ] || { echo "unknown service: $svc (known: $(svc_names | tr '\n' ' '))"; exit 2; }
ver="${2:-$(svc_get "$svc" version latest)}"
case "$(svc_get "$svc" base none)" in
  r-shiny)  docker build --rm -t dockerlab/r-legacy:latest "$DL_ROOT/bases/r-legacy"
            docker build --rm -t dockerlab/r-shiny:latest "$DL_ROOT/bases/r-shiny" ;;
  r-legacy) docker build --rm -t dockerlab/r-legacy:latest "$DL_ROOT/bases/r-legacy" ;;
esac
tags=(-t "$svc:latest"); [ "$ver" != latest ] && tags+=(-t "$svc:$ver")
docker build --rm "${tags[@]}" "$dir"
