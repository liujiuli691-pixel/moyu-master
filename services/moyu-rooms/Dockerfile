FROM node:24-alpine
WORKDIR /srv/rooms
COPY package.json package-lock.json ./
RUN npm ci --omit=dev --ignore-scripts --no-audit --no-fund
COPY server.cjs ./
ENV NODE_ENV=production MOYU_CONTAINER=yes PORT=8080
USER node
EXPOSE 8080
CMD ["node","server.cjs"]
