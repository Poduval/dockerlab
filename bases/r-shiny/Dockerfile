# Base for renv-locked Shiny apps: r-base + geo system libs + renv.
# Child images COPY their renv.lock, run renv::restore and add the app.
FROM dockerlab/r-base:latest

# cmake + graphics/X11/glpk libs: the arm64 image has no Posit binaries, so packages like nloptr/textshaping compile from source
# pandoc is needed at runtime by rmarkdown/knitr (R Markdown reports)
RUN apt-get update -qq && apt-get -y --no-install-recommends install \
    libudunits2-dev \
    libgdal-dev \
    cmake \
    libxml2-dev \
    libfontconfig1-dev \
    libfreetype6-dev \
    libharfbuzz-dev \
    libfribidi-dev \
    libpng-dev \
    libjpeg-dev \
    libtiff-dev \
    libx11-dev \
    libglpk-dev \
    pandoc \
    && apt-get clean && rm -rf /var/lib/apt/lists/*

# renv from the image's dated CRAN snapshot (so renv's version is fixed by the base R tag)
RUN Rscript -e 'install.packages("renv"); stopifnot(requireNamespace("renv", quietly = TRUE))'

LABEL org.opencontainers.image.title="dockerlab/r-shiny" \
      org.opencontainers.image.description="R 4.5.0 + renv + gdal/udunits for Shiny apps"

# docker build --rm -t dockerlab/r-shiny:latest .   (needs dockerlab/r-base first)
