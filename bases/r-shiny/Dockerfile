# Base for renv-locked Shiny apps: r-legacy + geo system libs + pinned renv 0.14.0.
# Child images COPY their renv.lock, run renv::restore and add the app.
FROM dockerlab/r-legacy:latest

RUN apt-get update -qq && apt-get -y --no-install-recommends install \
    libudunits2-dev \
    libgdal-dev \
    && apt-get clean && rm -rf /var/lib/apt/lists/*

# renv from the CRAN archive (pinned); the restore snapshot is a dated Posit repo
RUN Rscript -e 'install.packages("https://cran.r-project.org/src/contrib/Archive/renv/renv_0.14.0.tar.gz", repos = NULL, type = "source"); stopifnot(requireNamespace("renv", quietly = TRUE))'
ENV RENV_CONFIG_REPOS_OVERRIDE=https://packagemanager.posit.co/cran/2022-03-01

LABEL org.opencontainers.image.title="dockerlab/r-shiny" \
      org.opencontainers.image.description="R 3.6.3 + renv 0.14.0 + gdal/udunits for Shiny apps"

# docker build --rm -t dockerlab/r-shiny:latest .   (needs dockerlab/r-legacy first)
