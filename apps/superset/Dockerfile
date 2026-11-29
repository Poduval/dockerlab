# Apache Superset: official image + Postgres driver + our config and bootstrap script.
ARG SUPERSET_VERSION=4.1.1
FROM apache/superset:${SUPERSET_VERSION}

USER root
# the official image ships without a Postgres driver (metadata DB)
RUN (uv pip install --python /app/.venv/bin/python psycopg2-binary 2>/dev/null) \
    || /app/.venv/bin/python -m pip install psycopg2-binary \
    && /app/.venv/bin/python -c "import psycopg2"
COPY superset_config.py /app/pythonpath/superset_config.py
COPY docker-init.sh /app/docker-init.sh
RUN chmod +x /app/docker-init.sh
USER superset

EXPOSE 8088
# SUPERSET_SECRET_KEY is required; ADMIN_PASSWORD defaults to a dev-only value
CMD ["/app/docker-init.sh"]

# docker build --rm -t superset:26.11.0 -t superset:latest .   (or scripts/build.sh superset)
# docker run --rm -p 8088:8088 -e SUPERSET_SECRET_KEY=$(openssl rand -base64 42) superset:latest
# http://localhost:8088/health   (login admin / ADMIN_PASSWORD, default "admin")
# Without DATABASE_URL it uses sqlite inside the container (throwaway).
