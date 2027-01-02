FROM node:22-slim
WORKDIR /room
COPY package.json package-lock.json ./
RUN npm ci --omit=dev --ignore-scripts --no-audit --no-fund && npm cache clean --force
COPY limits.mjs parties.mjs hears.mjs heard.mjs room-server.mjs server.mjs minds.mjs doors.mjs purse.mjs prices.json world.mjs worlds.mjs commons.mjs nears.mjs asks.mjs steering.mjs standing.mjs learnt.mjs ties.mjs errands.mjs errandkept.mjs matterskept.mjs ./
COPY minds ./minds
RUN mkdir /heard && chown node:node /heard
ARG WEB_GAME_COMMIT=""
ARG WEB_GAME_DATE=""
ENV WEB_GAME_COMMIT=$WEB_GAME_COMMIT WEB_GAME_DATE=$WEB_GAME_DATE
ENV NODE_ENV=production HOST=0.0.0.0 PORT=8090 BEHIND_PROXY=1 HEARD=/heard
USER node
EXPOSE 8090
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 CMD ["node", "-e", "fetch('http://127.0.0.1:8090/healthz').then((r) => process.exit(r.ok ? 0 : 1), () => process.exit(1))"]
CMD ["node", "--max-old-space-size=96", "server.mjs"]
