# Radiant (Shiny analytics) on R 4.5.0
# Layers: dockerlab/r-base -> dockerlab/r-shiny -> this image (see ../../scripts/build.sh)
FROM dockerlab/r-shiny:latest

# 1 R packages from the lockfile (restored into the system library)
COPY renv.lock ./renv.lock
RUN Rscript -e 'renv::restore(lockfile = "renv.lock", library = .libPaths()[1], prompt = FALSE); stopifnot(requireNamespace("shiny", quietly = TRUE))'

# 2 app files last, for layer caching
RUN mkdir /R
COPY initialize.R ./R/initialize.R

# 3 Expose port
USER app
EXPOSE 8080

# 4 Run on container start
CMD ["R", "-e", "source('/R/initialize.R'); radiant(host = '0.0.0.0', port = 8080)"]

# CAUTION WITH THE TAG !!!

# cd to the repo root, then: scripts/build.sh radiant 26.11.0
# docker run --rm -p 8080:8080 radiant:latest
# http://localhost:8080/

# docker tag radiant:26.11.0 rakeshpoduval/radiant:26.11.0
# docker push rakeshpoduval/radiant:26.11.0

# docker tag radiant:26.11.0 rakeshpoduval/radiant:latest
# docker push rakeshpoduval/radiant:latest
