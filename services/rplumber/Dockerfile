# plumber REST API on R 3.6.3
# Layers: dockerlab/r-legacy -> this image (see ../../scripts/build.sh)
FROM dockerlab/r-legacy:latest

# install the linux libraries needed for plumber
RUN apt-get update -qq && apt-get install -y --no-install-recommends \
    git-core \
    libssl-dev \
    libcurl4-openssl-dev \
    curl \
    libsodium-dev \
    libxml2-dev \
    zlib1g-dev \
    && apt-get clean && rm -rf /var/lib/apt/lists/*

# install plumber from a dated CRAN snapshot (reproducible)
# retried because gcc occasionally segfaults when this amd64 image is built under emulation (arm64 host);
# already-installed dependencies are kept between attempts, and the build still fails if plumber is missing
RUN for i in 1 2 3; do \
      Rscript -e "install.packages('plumber', repos = 'https://packagemanager.posit.co/cran/2022-02-15', clean = TRUE)"; \
      Rscript -e "quit(status = !requireNamespace('plumber', quietly = TRUE))" && exit 0; \
    done; exit 1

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
