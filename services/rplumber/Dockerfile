# plumber REST API on R 4.5.0
# Layers: dockerlab/r-base -> this image (see ../../scripts/build.sh)
FROM dockerlab/r-base:latest

LABEL org.opencontainers.image.title="rakeshpoduval/rplumber" \
      org.opencontainers.image.description="plumber REST API on R 4.5.0" \
      org.opencontainers.image.source="https://github.com/Poduval/dockerlab/tree/main/services/rplumber" \
      org.opencontainers.image.url="https://hub.docker.com/r/rakeshpoduval/rplumber"

# install the linux libraries needed for plumber
RUN apt-get update -qq && apt-get install -y --no-install-recommends \
    git \
    libssl-dev \
    libcurl4-openssl-dev \
    curl \
    libsodium-dev \
    libxml2-dev \
    zlib1g-dev \
    && apt-get clean && rm -rf /var/lib/apt/lists/*

# plumber comes from the base image's dated CRAN snapshot (Posit binaries, reproducible)
RUN Rscript -e "install.packages('plumber'); stopifnot(requireNamespace('plumber', quietly = TRUE))"

# mount or copy your API as /app/plumber.R (a /health example is bundled)
WORKDIR /app
COPY plumber.R /app/plumber.R

USER app
EXPOSE 8000
CMD ["R", "-e", "plumber::plumb('/app/plumber.R')$run(host = '0.0.0.0', port = 8000)"]

# CAUTION WITH THE TAG !!!

# cd to the repo root, then: scripts/build.sh rplumber 26.11.0
# docker run --rm -p 8000:8000 rplumber:latest
# http://localhost:8000/health
# your own API: -v $(pwd)/plumber.R:/app/plumber.R

# docker tag rplumber:26.11.0 rakeshpoduval/rplumber:26.11.0
# docker push rakeshpoduval/rplumber:26.11.0

# docker tag rplumber:26.11.0 rakeshpoduval/rplumber:latest
# docker push rakeshpoduval/rplumber:latest
