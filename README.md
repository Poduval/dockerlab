# dockerlab

A workbench of Dockerfiles for experimental containers: R apps, LLM gateways, BI and orchestration tools. One folder per experiment: `apps/<name>/` for things you open in a browser, `services/<name>/` for backends and APIs. Each with a `Dockerfile`, a `README.md` and a `service.yaml` (port, protocol, health path) that the scripts and tests read.

## Catalogue

| Name | Kind | Category | Port | Image | Notes |
|---|---|---|---|---|---|
| [radiant](apps/radiant) | app | r | 8080 | `rakeshpoduval/radiant` | Shiny analytics, R 3.6.3 |
| [resquisse](apps/resquisse) | app | r | 8000 | `rakeshpoduval/resquisse` | esquisse ggplot builder |
| [rplumber](services/rplumber) | service | r | 8000 | `rakeshpoduval/rplumber` | plumber REST API |
| [rserve](services/rserve) | service | r | 6311 | `rakeshpoduval/rserve` | Rserve, own protocol, no auth: localhost only |
| [litellm](services/litellm) | service | llm | 4000 | local | LiteLLM proxy |
| [superset](apps/superset) | app | bi | 8088 | local | Apache Superset |
| [airflow](apps/airflow) | app | orchestration | 8080 | local | Apache Airflow (standalone) |

`scripts/list.sh` prints this from the `service.yaml` files.

## Layout

```
bases/r-legacy   rocker/r-ver:3.6.3 + Debian archive apt fix + non-root user
bases/r-shiny    r-legacy + gdal/udunits + renv 0.14.0     (radiant, resquisse)
apps/            <name>/{Dockerfile,README.md,service.yaml,...}  UI apps
services/        <name>/{...}                                   backends / APIs
apphost/         Aspire AppHost (apphost.cs) modelling the services
scripts/         build.sh, list.sh, lib.sh
```

R images build in layers: `r-legacy` -> `r-shiny` -> app. Superset, Airflow and LiteLLM build `FROM` their official upstream images (pinned by `ARG`), with a thin layer on top, so they have no shared base.

## Build and run

```sh
scripts/build.sh rplumber          # builds needed bases, then the image (tags <name>:<version> and :latest)
scripts/build.sh bases             # only the shared R bases
docker run --rm -p 8000:8000 rplumber:latest
```

On Apple Silicon the R images build as amd64 under emulation and are slow.

## Aspire

The AppHost needs the **.NET 10 SDK** and the [Aspire CLI](https://aspire.dev). Pick the stacks to start:

```sh
scripts/build.sh bases                              # once, for the r stack
DOCKERLAB_STACKS=r,llm aspire run                   # r | llm | bi | orchestration | all (default: r)
```

The dashboard shows each container's logs, endpoints and health. Databases (Postgres) are created for the llm, bi and orchestration stacks. Set secrets with `dotnet user-secrets` (`Parameters:litellm-master-key`, `Parameters:anthropic-api-key`, `Parameters:superset-secret-key`).

## Releasing

Only the R images are published, as `rakeshpoduval/<name>:<YY.M.0>` plus `latest`. The exact `docker tag`/`docker push` commands are at the bottom of each Dockerfile. Nothing is pushed without an explicit go-ahead.
