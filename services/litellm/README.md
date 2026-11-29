# litellm
LiteLLM proxy (official image + `config.yaml`). Port 4000. Set `LITELLM_MASTER_KEY` and provider keys via environment, never in the repo.
```sh
scripts/build.sh litellm
docker run --rm -p 4000:4000 -e LITELLM_MASTER_KEY=sk-local-dev litellm:latest   # /health/liveliness
```
Keys and spend tracking need Postgres (`DATABASE_URL`); the Aspire `llm` stack provides it. Pin the upstream with `--build-arg LITELLM_VERSION=...`.
