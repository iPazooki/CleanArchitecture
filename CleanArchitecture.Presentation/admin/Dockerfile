# syntax=docker/dockerfile:1.7

FROM node:26-alpine AS deps
WORKDIR /app
ENV CI=true
COPY package.json pnpm-lock.yaml* pnpm-workspace.yaml* ./
# Node 25+ images no longer ship corepack, so install the pnpm version package.json pins.
RUN npm install -g "$(node -p "require('./package.json').packageManager")"
RUN --mount=type=cache,target=/root/.pnpm-store \
    pnpm install --frozen-lockfile

FROM node:26-alpine AS build
WORKDIR /app
ENV CI=true
COPY --from=deps /app/node_modules ./node_modules
COPY . .
RUN npm install -g "$(node -p "require('./package.json').packageManager")"
ENV NEXT_TELEMETRY_DISABLED=1
RUN pnpm run build

FROM node:26-alpine AS runtime
WORKDIR /app
ENV NODE_ENV=production
ENV NEXT_TELEMETRY_DISABLED=1
ENV PORT=3000
ENV HOSTNAME=0.0.0.0
COPY --from=build --chown=node:node /app/public ./public
RUN mkdir .next && chown node:node .next
COPY --from=build --chown=node:node /app/.next/standalone ./
COPY --from=build --chown=node:node /app/.next/static ./.next/static
USER node
EXPOSE 3000
ENTRYPOINT ["node", "server.js"]
