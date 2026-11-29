# Rserve on R 3.6.3
# Layers: dockerlab/r-legacy -> this image (see ../../scripts/build.sh)
FROM dockerlab/r-legacy:latest

## Non-root user that runs the service (home dir for linked volumes)
RUN useradd rserve \
	&& mkdir /home/rserve \
	&& chown rserve:rserve /home/rserve

## update system libraries
RUN apt-get update && \
    apt-get autoremove -y && \
    apt-get clean && \
    rm -rf /var/lib/apt/lists/*

## install Rserve
RUN R -e "install.packages('https://cran.r-project.org/src/contrib/Archive/Rserve/Rserve_1.8-10.tar.gz', repos = NULL, type = 'source', clean = TRUE); stopifnot(requireNamespace('Rserve', quietly = TRUE))"

## Rserve configuration
ENV RSERVE_HOME /opt/rserve
RUN mkdir -p ${RSERVE_HOME}/lib ${RSERVE_HOME}/work \
    && chown -R rserve:rserve ${RSERVE_HOME}
COPY configuration/Rserv.conf /etc/Rserv.conf
# COPY configuration/PreLoad.R ${RSERVE_HOME}/lib/PreLoad.R

## Expose port
EXPOSE 6311

USER rserve
ENV DEBUG FALSE
CMD ["sh", "-c", "R --no-save -e \"Rserve::Rserve(debug = ${DEBUG}, args = '--no-save --vanilla')\""]


# CAUTION WITH THE TAG !!!

# cd to the repo root, then: scripts/build.sh rserve 26.11.0
# Rserve has no authentication: publish the port on localhost only.
# docker run --rm -p 127.0.0.1:6311:6311 rserve:latest

# docker tag rserve:26.11.0 rakeshpoduval/rserve:26.11.0
# docker push rakeshpoduval/rserve:26.11.0

# docker tag rserve:26.11.0 rakeshpoduval/rserve:latest
# docker push rakeshpoduval/rserve:latest
