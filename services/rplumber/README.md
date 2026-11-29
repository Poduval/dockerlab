# 🔌 rplumber

[← back to dockerlab](../../README.md)

plumber REST API on R 4.5.0. It serves `/app/plumber.R`, which bundles a `/health` example.

| | |
|---|---|
| **Port** | 8000 (HTTP) |
| **Base** | `dockerlab/r-base` |
| **Image** | `rakeshpoduval/rplumber` |

```sh
scripts/build.sh rplumber
docker run --rm -p 8000:8000 rplumber:latest   # http://localhost:8000/health
```

To run your own API, mount it over the example:

```sh
docker run --rm -p 8000:8000 -v $(pwd)/plumber.R:/app/plumber.R rplumber:latest
```
