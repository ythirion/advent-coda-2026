# Stage 1 : Build
FROM node:24 AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . .

# Vérification des types puis bundle esbuild :
# un seul dist/server.js qui embarque express → plus besoin de node_modules
RUN npm run bundle

# Stage 2 : Runtime distroless (Node 24, sans shell, sans npm, utilisateur non root)
FROM gcr.io/distroless/nodejs24-debian12:nonroot

WORKDIR /app

COPY --from=build /app/dist /app/dist

ENV NODE_ENV=production
EXPOSE 3000
CMD ["dist/server.js"]
