# resquisse
esquisse (ggplot builder) as a Shiny app on R 4.5.0, packages from `renv.lock`. Port 8000.
```sh
scripts/build.sh resquisse
docker run --rm -p 8000:8000 resquisse:latest   # http://localhost:8000/
```
`rsconnect/` is shinyapps.io deployment metadata (https://poduval.shinyapps.io/resquisse/). Don't edit it by hand. Published as `rakeshpoduval/resquisse`.
