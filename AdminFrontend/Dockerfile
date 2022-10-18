# Builder image
FROM node:14-alpine AS builder

COPY . /build
RUN cd /build && yarn install && yarn build

# Run image
FROM nginx:alpine

COPY --from=builder /build/dist/buddy-matching-frontend /usr/share/nginx/html

RUN sed -i -e 's,   location / {,   location / { try_files $uri $uri/ /index.html;,g' /etc/nginx/conf.d/default.conf
