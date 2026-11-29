# LiteLLM proxy: official image + our config. Pin LITELLM_VERSION for reproducibility.
ARG LITELLM_VERSION=main-stable
FROM ghcr.io/berriai/litellm:${LITELLM_VERSION}

COPY config.yaml /app/config.yaml

EXPOSE 4000
# secrets (LITELLM_MASTER_KEY, provider API keys, DATABASE_URL) come from the environment
CMD ["--config", "/app/config.yaml", "--port", "4000", "--host", "0.0.0.0"]

# docker build --rm -t litellm:26.11.0 -t litellm:latest .   (or scripts/build.sh litellm)
# docker run --rm -p 4000:4000 -e LITELLM_MASTER_KEY=sk-local-dev litellm:latest
# http://localhost:4000/health/liveliness
# stateful (keys, spend) needs Postgres: set DATABASE_URL, or run the Aspire AppHost.
