#!/usr/bin/env bash
# Print the service catalogue from the service.yaml files.
. "$(dirname "$0")/lib.sh"
printf "%-12s %-8s %-14s %-6s %-8s %s\n" NAME KIND CATEGORY PORT PROTO BASE
for s in $(svc_names); do printf "%-12s %-8s %-14s %-6s %-8s %s\n" "$s" "$(svc_get $s kind)" "$(svc_get $s category)" "$(svc_get $s port)" "$(svc_get $s protocol)" "$(svc_get $s base none)"; done
