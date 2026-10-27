# ---- build -----------------------------------------------------------------------
# Node 22: Angular 22 requires ^20.19 || ^22.12 || ^24.
FROM node:22-alpine AS build
WORKDIR /app

COPY package*.json ./
RUN npm ci

COPY . .
# `npm run build --configuration production` hands --configuration to npm (which ignores
# it); after `--` it reaches the Angular CLI.
RUN npm run build -- --configuration production

# ---- runtime ---------------------------------------------------------------------
# Unprivileged nginx: listens on 8080 and never needs root.
FROM nginxinc/nginx-unprivileged:1.27-alpine AS final

COPY --from=build /app/dist/atlas-frontend/browser /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf

# nginx-unprivileged runs as uid 101 and writes its pid/temp files under /tmp/docker-entrypoint dirs.
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget -qO- http://localhost:8080/ >/dev/null 2>&1 || exit 1
