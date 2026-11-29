# superset
Apache Superset 4.1.1 (official image + Postgres driver + bootstrap). Port 8088. `SUPERSET_SECRET_KEY` is required.
```sh
scripts/build.sh superset
docker run --rm -p 8088:8088 -e SUPERSET_SECRET_KEY=$(openssl rand -base64 42) superset:latest   # admin / admin
```
Without `DATABASE_URL` it uses a throwaway sqlite DB; the Aspire `bi` stack provides Postgres.
