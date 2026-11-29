# 🔗 rserve

[← back to dockerlab](../../README.md)

Rserve (CRAN snapshot of the base image) on R 4.5.0. Config: `configuration/Rserv.conf`.

| | |
|---|---|
| **Port** | 6311 (Rserve binary protocol, not HTTP) |
| **Base** | `dockerlab/r-base` |
| **Image** | `rakeshpoduval/rserve` |

```sh
scripts/build.sh rserve
docker run --rm -p 127.0.0.1:6311:6311 rserve:latest
```

> ⚠️ **No authentication.** Anyone who can reach the port can run R, so publish it on `127.0.0.1` only.
