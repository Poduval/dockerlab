# radiant
Radiant (Shiny analytics) on R 3.6.3, packages from `renv.lock`. Port 8080.
```sh
scripts/build.sh radiant        # from the repo root, builds the bases too
docker run --rm -p 8080:8080 radiant:latest   # http://localhost:8080/
```
Published as `rakeshpoduval/radiant`.
