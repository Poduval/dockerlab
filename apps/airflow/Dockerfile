# Apache Airflow: official image + our DAGs. `airflow standalone` runs scheduler,
# webserver and triggerer in one container (experiments only, not production).
ARG AIRFLOW_VERSION=2.10.5
FROM apache/airflow:${AIRFLOW_VERSION}

COPY dags/ /opt/airflow/dags/

ENV AIRFLOW__CORE__LOAD_EXAMPLES=False
EXPOSE 8080
CMD ["standalone"]

# docker build --rm -t airflow:26.11.0 -t airflow:latest .   (or scripts/build.sh airflow)
# docker run --rm -p 8080:8080 airflow:latest
# http://localhost:8080/health   (admin password is printed in the container logs)
# Postgres instead of sqlite: set AIRFLOW__DATABASE__SQL_ALCHEMY_CONN (the Aspire AppHost does).
