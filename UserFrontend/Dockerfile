# Builder image
FROM node:18-alpine AS builder

COPY . /build
RUN cd /build && npm install && npm run export:prod

# Run image
FROM nginx:alpine

COPY --from=builder /build/out /usr/share/nginx/html

RUN sed -i -e 's,   location / {,   location / { try_files $uri $uri/ /index.html;,g' /etc/nginx/conf.d/default.conf
