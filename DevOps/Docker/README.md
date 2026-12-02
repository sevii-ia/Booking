# Docker

This directory contains the Dockerfile used to build the Livo application image.

## Build

Run the command from the repository root:

```sh
docker build -f DevOps/Docker/Dockerfile -t livo-booking .
```

## Run

```sh
docker run --rm -p 8080:8080 livo-booking
```

For a registry deployment, authenticate with a short-lived access token using `docker login --password-stdin`, then tag and push the image. Never put registry credentials in Dockerfiles, scripts, or command-line arguments.
