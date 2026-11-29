# rserve
Rserve (CRAN snapshot of the base image) on R 4.5.0. Port 6311, its own binary protocol (not HTTP). Config: `configuration/Rserv.conf`.
```sh
scripts/build.sh rserve
docker run --rm -p 127.0.0.1:6311:6311 rserve:latest
```
**No authentication**: anyone who can reach the port can run R. Publish on 127.0.0.1 only. Published as `rakeshpoduval/rserve`.
