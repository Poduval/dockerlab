# Shared base for every legacy R 3.6.3 image in dockerlab.
# rocker/r-ver:3.6.3 is Debian buster (EOL), so apt must point at archive.debian.org.
FROM rocker/r-ver:3.6.3

RUN printf "deb http://archive.debian.org/debian buster main\ndeb http://archive.debian.org/debian-security buster/updates main\n" > /etc/apt/sources.list

# unprivileged user that child images can switch to with `USER app`
RUN useradd --create-home --shell /bin/bash app

LABEL org.opencontainers.image.title="dockerlab/r-legacy" \
      org.opencontainers.image.description="R 3.6.3 on Debian buster with the archive apt fix"

# docker build --rm -t dockerlab/r-legacy:latest .
# Local-only: service images build FROM dockerlab/r-legacy (see scripts/build.sh).
