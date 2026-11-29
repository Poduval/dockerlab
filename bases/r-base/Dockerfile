# Shared base for every R image in dockerlab: R 4.5.0 (same as the maintainer's local R).
# rocker/r-ver is Ubuntu 24.04 with CRAN pinned to a dated Posit Package Manager snapshot (binaries, reproducible).
FROM rocker/r-ver:4.5.0

# unprivileged user that child images can switch to with `USER app`
RUN useradd --create-home --shell /bin/bash app

LABEL org.opencontainers.image.title="dockerlab/r-base" \
      org.opencontainers.image.description="R 4.5.0 on Ubuntu 24.04 (rocker/r-ver)"

# docker build --rm -t dockerlab/r-base:latest .
# Local-only: service images build FROM dockerlab/r-base (see scripts/build.sh).
