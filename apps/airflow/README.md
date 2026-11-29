# airflow
Apache Airflow 2.10.5 (official image + `dags/`), run with `airflow standalone`. Port 8080. Experiments only.
```sh
scripts/build.sh airflow
docker run --rm -p 8080:8080 airflow:latest   # admin password is in the logs
```
The Aspire `orchestration` stack runs it against Postgres.
