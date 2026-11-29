# 🌀 airflow

[← back to dockerlab](../../README.md)

Apache Airflow 2.10.5 (official image + `dags/`), run with `airflow standalone`. Experiments only.

| | |
|---|---|
| **Port** | 8080 (HTTP) |
| **Base** | official upstream image |
| **Image** | local only |

```sh
scripts/build.sh airflow
docker run --rm -p 8080:8080 airflow:latest   # the admin password is in the logs
```

The Aspire `orchestration` stack runs it against Postgres.
