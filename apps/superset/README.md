# 📈 superset

[← back to dockerlab](../../README.md)

Apache Superset 4.1.1 (official image + Postgres driver + bootstrap).

| | |
|---|---|
| **Port** | 8088 (HTTP) |
| **Base** | official upstream image |
| **Image** | local only |
| **Required env** | `SUPERSET_SECRET_KEY` |

```sh
scripts/build.sh superset
docker run --rm -p 8088:8088 -e SUPERSET_SECRET_KEY=$(openssl rand -base64 42) superset:latest   # admin / admin
```

Without `DATABASE_URL` it uses a throwaway sqlite DB. The Aspire `bi` stack provides Postgres.
