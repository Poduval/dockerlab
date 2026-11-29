# rplumber
plumber REST API on R 4.5.0. Port 8000. Serves `/app/plumber.R`, which bundles a `/health` example.
```sh
scripts/build.sh rplumber
docker run --rm -p 8000:8000 rplumber:latest   # http://localhost:8000/health
# your own API: -v $(pwd)/plumber.R:/app/plumber.R
```
Published as `rakeshpoduval/rplumber`.
