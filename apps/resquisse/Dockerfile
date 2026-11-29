# esquisse (ggplot builder) on R 3.6.3
# Layers: dockerlab/r-legacy -> dockerlab/r-shiny -> this image (see ../../scripts/build.sh)
FROM dockerlab/r-shiny:latest

# 1 R packages from the lockfile (dated Posit snapshot set by the base image)
COPY renv.lock ./renv.lock
RUN Rscript -e 'renv::restore(lockfile = "renv.lock", clean = TRUE)'

# 2 app files last, for layer caching
RUN mkdir /R
COPY app.R ./R/app.R

# 3 Expose port
USER app
EXPOSE 8000

# 4 Run on container start
CMD ["R", "-e", "shiny::runApp('/R', host = '0.0.0.0', port = 8000)"]

# CAUTION WITH THE TAG !!!

# cd to the repo root, then: scripts/build.sh resquisse 26.11.0
# docker run --rm -p 8000:8000 resquisse:latest
# http://localhost:8000/

# docker tag resquisse:26.11.0 rakeshpoduval/resquisse:26.11.0
# docker push rakeshpoduval/resquisse:26.11.0

# docker tag resquisse:26.11.0 rakeshpoduval/resquisse:latest
# docker push rakeshpoduval/resquisse:latest
