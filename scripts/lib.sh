#!/usr/bin/env bash
# Shared helpers: locate the repo root and read {apps,services}/<name>/service.yaml.
DL_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
# svc_dir <name>  -> absolute path of the service folder (empty if unknown)
svc_dir(){ for f in "$DL_ROOT"/{apps,services}/"$1"/service.yaml; do [ -f "$f" ] && { dirname "$f"; return; }; done; }
# svc_names -> every service name, one per line
svc_names(){ for f in "$DL_ROOT"/{apps,services}/*/service.yaml; do basename "$(dirname "$f")"; done; }
# svc_get <name> <key> [default]  -> value of a flat "key: value" line
svc_get(){ local d; d="$(svc_dir "$1")"; local v; v=$(awk -F': *' -v k="$2" '$1==k{sub(/^[^:]*: */,""); print; exit}' "$d/service.yaml"); echo "${v:-${3:-}}"; }
