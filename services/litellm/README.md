# 🤖 litellm

[← back to dockerlab](../../README.md)

LiteLLM proxy (official image + `config.yaml`).

| | |
|---|---|
| **Port** | 4000 (HTTP) |
| **Base** | official upstream image |
| **Image** | local only |
| **Required env** | `LITELLM_MASTER_KEY`, plus provider keys |

```sh
scripts/build.sh litellm
docker run --rm -p 4000:4000 -e LITELLM_MASTER_KEY=sk-local-dev litellm:latest   # health: /health/liveliness
```

> 🔑 Pass keys through the environment, never in the repo.

Keys and spend tracking need Postgres (`DATABASE_URL`); the Aspire `llm` stack provides it. Pin the upstream with `--build-arg LITELLM_VERSION=...`.
