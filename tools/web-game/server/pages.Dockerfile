FROM nginxinc/nginx-unprivileged:1.29-alpine
COPY server/nginx-pages.conf /etc/nginx/conf.d/default.conf
COPY site/out /site
