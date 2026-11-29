#!/bin/sh
# First-run bootstrap, then serve. Safe to re-run: each step is idempotent.
set -e
: "${SUPERSET_SECRET_KEY:?set SUPERSET_SECRET_KEY}"
superset db upgrade
superset fab create-admin --username admin --firstname Admin --lastname User \
  --email admin@localhost --password "${ADMIN_PASSWORD:-admin}" || true
superset init
exec gunicorn --bind 0.0.0.0:8088 --workers 2 --timeout 120 "superset.app:create_app()"
