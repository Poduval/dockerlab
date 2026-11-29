<p align="center">
  <img src="docs/banner.svg" alt="dockerlab: a workbench of Dockerfiles for experimental containers" width="100%">
</p>

<p align="center">
  <img alt="R" src="https://img.shields.io/badge/R-4.5.0-276DC3?logo=r&logoColor=white">
  <img alt="Docker" src="https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white">
  <img alt="Aspire" src="https://img.shields.io/badge/.NET%20Aspire-AppHost-512BD4?logo=dotnet&logoColor=white">
  <img alt="Services" src="https://img.shields.io/badge/images-7-brightgreen">
  <a href="https://hub.docker.com/u/rakeshpoduval"><img alt="Docker Hub" src="https://img.shields.io/badge/Docker%20Hub-rakeshpoduval-1D63ED?logo=docker&logoColor=white"></a>
</p>

One folder per experiment, one image per folder. 🧪

- 🖥️ `apps/<name>/` holds things you open in a browser.
- ⚙️ `services/<name>/` holds backends, APIs and daemons.
- 📄 Each folder has a `Dockerfile`, a `README.md` and a `service.yaml` (port, protocol, health path) that the scripts and tests read.

## 📚 Contents

[Catalogue](#-catalogue) · [Quick start](#-quick-start) · [How it fits together](#-how-it-fits-together) · [Layout](#-layout) · [Aspire](#-aspire) · [Releasing](#-releasing) · [Security notes](#-security-notes)

## 🗂️ Catalogue

| | Name | Kind | Category | Port | Image | Notes |
|---|---|---|---|---|---|---|
| 🔌 | [rplumber](services/rplumber) | service | r | 8000 | `rakeshpoduval/rplumber` | plumber REST API |
| 🔗 | [rserve](services/rserve) | service | r | 6311 | `rakeshpoduval/rserve` | Rserve, own protocol, no auth: localhost only |
| 🤖 | [litellm](services/litellm) | service | llm | 4000 | local | LiteLLM proxy |
| 📈 | [superset](apps/superset) | app | bi | 8088 | local | Apache Superset |
| 🌀 | [airflow](apps/airflow) | app | orchestration | 8080 | local | Apache Airflow (standalone) |

`scripts/list.sh` prints this table from the `service.yaml` files.

🐳 Published images are on Docker Hub: **[hub.docker.com/u/rakeshpoduval](https://hub.docker.com/u/rakeshpoduval)**. Pull one directly, for example `docker pull rakeshpoduval/rplumber:latest`. Images marked `local` are not published; build them with `scripts/build.sh`.

## 🚀 Quick start

```sh
scripts/build.sh rplumber          # builds the needed bases, then the image (tags <name>:<version> and :latest)
docker run --rm -p 8000:8000 rplumber:latest
curl http://localhost:8000/health
```

| Command | What it does |
|---|---|
| `scripts/list.sh` | 📋 Print the catalogue |
| `scripts/build.sh <service> [ver]` | 🔨 Build one image (and its bases) |
| `scripts/build.sh bases` | 🧱 Build only the shared R bases |

> 💡 On Apple Silicon the R images build natively for arm64. There is no `docker buildx` here, so `scripts/build.sh` builds the bases instead of bake.

## 🧩 How it fits together

R images build in layers. Superset, Airflow and LiteLLM extend their official upstream images (pinned by `ARG`) with a thin layer on top, so they have no shared base.

```mermaid
flowchart LR
    subgraph R["🟦 R images"]
        direction LR
        A["rocker/r-ver:4.5.0<br/>Ubuntu 24.04"] --> B["dockerlab/r-base<br/>+ non-root app user"]
        B --> C["dockerlab/r-shiny<br/>+ gdal, udunits, renv"]
        B --> RP["rplumber :8000"]
        B --> RS["rserve :6311"]
    end
    subgraph U["🟩 Upstream images"]
        direction LR
        L0["litellm official"] --> L["litellm :4000"]
        S0["superset official"] --> S["superset :8088"]
        F0["airflow official"] --> F["airflow :8080"]
    end
```

## 📁 Layout

```text
dockerlab/
├── bases/
│   ├── r-base/       rocker/r-ver:4.5.0 (Ubuntu 24.04) + non-root user
│   └── r-shiny/      r-base + gdal/udunits + renv (no image uses it now)
├── apps/             UI apps:   <name>/{Dockerfile,README.md,service.yaml,...}
├── services/         backends:  <name>/{Dockerfile,README.md,service.yaml,...}
├── apphost/          Aspire AppHost (apphost.cs) modelling the services
├── scripts/          build.sh, list.sh, lib.sh
└── docs/             images used by the docs
```

## 🛰️ Aspire

The AppHost needs the **.NET 10 SDK** and the [Aspire CLI](https://aspire.dev). Pick the stacks to start with `DOCKERLAB_STACKS`:

```sh
scripts/build.sh bases                        # once, for the r stack
DOCKERLAB_STACKS=r,llm aspire run             # r | llm | bi | orchestration | all (default: r)
```

| Stack | Starts | Backing services |
|---|---|---|
| `r` | rplumber, rserve | none |
| `llm` | litellm | Postgres |
| `bi` | superset | Postgres |
| `orchestration` | airflow | Postgres |

The dashboard shows each container's logs, endpoints and health. Set secrets with `dotnet user-secrets` (`Parameters:litellm-master-key`, `Parameters:anthropic-api-key`, `Parameters:superset-secret-key`).

## 📦 Releasing

Only the R images are published, as `rakeshpoduval/<name>:<YY.M.0>` plus `latest` (for example `26.11.0`). The exact `docker tag` and `docker push` commands are at the bottom of each Dockerfile.

> ✋ Nothing is pushed to Docker Hub without an explicit go-ahead.

## 🔒 Security notes

- 🔑 Secrets never go in a Dockerfile or the repo. Pass them as environment variables, or as Aspire parameters.
- ⚠️ **Rserve has no authentication.** Anyone who can reach port 6311 can run R, so publish it on `127.0.0.1` only (Aspire's proxy already does).
- 🧪 The dev defaults in `apphost.cs` are for local use only.
