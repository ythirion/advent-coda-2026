# Chapitre 13 - The Upside Rover
## Étape 1 - Containerization "naïve"
Création d'un premier `Dockerfile` qui :
- installe les dépendances
- **build le typescript**
- lance le serveur depuis `dist`

```dockerfile
FROM node:24

WORKDIR /app

COPY package.json package-lock.json ./
RUN npm install

COPY . .
RUN npm run build

EXPOSE 3000
CMD ["node", "dist/server.js"]
```

On build l'image :
```bash
docker build -t rover:naive .
```

Ce qui donne (`--progress=plain`, téléchargement des couches de `node:24` omis) :

```text
#2 [internal] load metadata for docker.io/library/node:24
#4 [1/6] FROM docker.io/library/node:24@sha256:2eff7bfe375e…
#5 [2/6] WORKDIR /app
#7 [3/6] COPY package.json package-lock.json ./
#8 [4/6] RUN npm install
#8 DONE 16.0s
#9 [5/6] COPY . .
#10 [6/6] RUN npm run build
#10 DONE 1.6s
#11 writing image sha256:0c9a984454d6… done
#11 naming to docker.io/library/rover:naive done
```

On peut ensuite lancer et tester notre image :
```bash
docker run --rm -p 3000:3000 rover:naive
```

On lance les requêtes de `rover.http` pour valider que le `rover` est bien pilotable :

| Requête | Statut | Réponse |
|---|---|---|
| `Move the rover` (la longue séquence) | `200 OK` | `{"location":{"x":24,"y":4},"direction":"East"}` |
| `Move again` (`LLMMMMMMLM`) | `200 OK` | `{"location":{"x":18,"y":3},"direction":"South"}` |

> Le rover garde son état entre deux requêtes : `Move again` repart de `(24, 4) East`.

On peut maintenant analyser l'image :

```bash
# Commande permettant de voir quelles sont les images disponibles localement
docker image ls | grep rover
# Voici le résultat :
rover        naive     0c9a984454d6   9 seconds ago    1.25GB
```

### Ce qu’on observe
> L'image est très lourde : `1.25GB` à embarquer dans le `rover`...

Si on regarde ce qu'elle contient via :
```bash
docker history rover:naive 
```

On obtient ce détail :

```text
IMAGE          CREATED BY                                      SIZE
0c9a984454d6   CMD ["node" "dist/server.js"]                   0B
<missing>      EXPOSE [3000/tcp]                               0B
<missing>      RUN /bin/sh -c npm run build # buildkit         1.46MB
<missing>      COPY . . # buildkit                             321kB
<missing>      RUN /bin/sh -c npm install # buildkit           115MB
<missing>      COPY package.json package-lock.json ./ # bui…   213kB
<missing>      WORKDIR /app                                    0B
<missing>      CMD ["node"]                                    0B
<missing>      ENTRYPOINT ["docker-entrypoint.sh"]             0B
<missing>      COPY docker-entrypoint.sh /usr/local/bin/ # …   388B
<missing>      RUN /bin/sh -c set -ex   && export GNUPGHOME…   5.34MB
<missing>      ENV YARN_VERSION=1.22.22                        0B
<missing>      RUN /bin/sh -c ARCH= && dpkgArch="$(dpkg --p…   202MB
<missing>      ENV NODE_VERSION=24.24.0                        0B
<missing>      RUN /bin/sh -c groupadd --gid 1000 node   &&…   8.94kB
<missing>      RUN /bin/sh -c set -ex;  apt-get update;  ap…   589MB
<missing>      RUN /bin/sh -c set -eux;  apt-get update;  a…   177MB
<missing>      RUN /bin/sh -c set -eux;  apt-get update;  a…   47.7MB
<missing>      # debian.sh --arch 'amd64' out/ 'bookworm' '…   117MB
```

Soit, en regroupant :

| Contenu | Taille |
|---|---|
| Debian complète + outils de compilation (`apt-get`) | ~930MB |
| Node 24 + Yarn | ~207MB |
| `node_modules` (dont toutes les devDependencies) | 115MB |
| Notre code (`src/` + `dist/`) | ~2MB |

Elle contient :
- Node complet
- Typescript
- tsx
- Les devDependencies
- les fichiers `src/`
- le folder `dist/`
- `node_modules`

> Le rover fonctionne.
> Mais il embarque **tout le laboratoire** avec lui...

![gorilla.webp](img/gorilla.webp)

## Étape 2 - Nettoyer mentalement le périmètre
> Avant d’écrire du Docker, on décide **ce qui a le droit d’embarquer**.

À garder :
- serveur du rover
- page 404 (HTML + CSS + JS) : `public`

À exclure :
- tests
- outils
- `node_modules` locaux
- ...

### Ajout d'un `.dockerignore`
C'est l'équivalent du `.gitignore` mais pour `docker` :

```text
node_modules
dist
.git
.gitignore
.idea
.DS_Store
**/.DS_Store
tests
jest.config.cjs
rover.http
Dockerfile
.dockerignore
*.md
```

> `dist` est exclu pour que le build reparte toujours de zéro dans l'image (sinon un `dist/` local peut s'y glisser).

### 3 concepts clés
#### Les images distroless
Les images [distroless](https://github.com/GoogleContainerTools/distroless) de Google ne contiennent **que le runtime** :
- pas de shell
- pas de package manager (ni `apt`, ni `npm`)
- pas d’outils système
- un utilisateur non root (`nonroot`)
- une version de Node figée : `nodejs24` = la version de l’atelier

> Moins il y a de choses dans l’image, moins le Mind Flayer a de prises.

#### Le bundle avec esbuild
[esbuild](https://esbuild.github.io/) assemble `server.ts`, `rover.ts` **et `express`** dans un seul fichier `dist/server.js` (environ 1 Mo) :
- plus besoin de copier `node_modules` dans l’image
- démarrage plus rapide (un seul fichier à charger)

Le script `bundle` du `package.json` vérifie d’abord les types (esbuild ne le fait pas) :

```json
"bundle": "rm -rf dist && tsc --noEmit && esbuild src/server.ts --bundle --minify --platform=node --target=node24 --outfile=dist/server.js && cp -R src/public dist/"
```

#### Le multi-stage build
Un **multi-stage build** est une technique Docker qui consiste à :
- utiliser **une première image** pour construire l’application
- utiliser **une seconde image** pour exécuter l’application 
- ne copier dans la seconde **que le résultat final**

```text
[ image de build ]
  Node, npm, TypeScript, esbuild
        |
        |  (COPY --from)
        v
[ image de runtime ]
  Node + dist/ uniquement
```

### Stage 1 : build
On utilise une image complète pour builder :

```dockerfile
FROM node:24 AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . .

# Vérification des types puis bundle esbuild :
# un seul dist/server.js qui embarque express → plus besoin de node_modules
RUN npm run bundle
```

### Stage 2 : runtime distroless
```dockerfile
FROM gcr.io/distroless/nodejs24-debian12:nonroot

WORKDIR /app

COPY --from=build /app/dist /app/dist

ENV NODE_ENV=production
EXPOSE 3000
CMD ["dist/server.js"]
```

> Le `ENTRYPOINT` de l’image distroless est déjà `node` : on ne lui passe que le script.

Ce qu’il reste :

```text
/app
 └── dist/
      ├── server.js   (rover + express)
      └── public/     (page 404, CSS, JS, polices)
```

### Arrêter le rover proprement
Dans un conteneur, `node` tourne en **PID 1**. Le noyau ne lui applique pas le comportement par défaut des signaux : sans handler, il **ignore `SIGTERM`** et `docker stop` doit attendre son timeout avant de le tuer.

On gère donc l’arrêt dans `server.ts` :

```typescript
const shutdown = () => server.close(() => process.exit(0));

process.on("SIGTERM", shutdown);
process.on("SIGINT", shutdown);
```

> `docker stop` passe de plusieurs secondes à moins d’une demi-seconde. Pour un rover qui démarre (et s’arrête) souvent, ça compte.

### Build de l’image

```bash
docker build -t rover:distroless .
```

On peut ensuite la lancer / tester :
```bash
docker run --rm -p 3000:3000 rover:distroless
```

## Comparer les couches

```bash
docker history rover:naive
docker history rover:distroless
```

Côté `distroless`, le détail tient en quelques couches :

```text
IMAGE          CREATED BY                                      SIZE
7f27a9ba5df1   CMD ["dist/server.js"]                          0B
<missing>      EXPOSE [3000/tcp]                               0B
<missing>      ENV NODE_ENV=production                         0B
<missing>      COPY /app/dist /app/dist # buildkit             905kB
<missing>      WORKDIR /app                                    0B
<missing>      bazel build @nodejs24_amd64//:data              123MB
<missing>      bazel build @bookworm//libssl3/amd64:data_st…   5.91MB
<missing>      bazel build @bookworm//libc6/amd64:data_stat…   12.8MB
<missing>      bazel build @bookworm//libstdc++6/amd64:data…   2.31MB
...            (une quinzaine de couches < 2MB : certificats, tzdata, passwd…)
```

| Couches | naive | distroless |
|---|---|---|
| Système d'exploitation + outils | ~930MB | ~23MB (libc, libssl, certificats) |
| Runtime Node | ~207MB (+ npm, Yarn) | 123MB |
| `node_modules` | 115MB | absent (bundlé) |
| Notre code | ~2MB | 905kB |
| **Total** | **1.25GB** | **147MB** |

On peut ainsi observer :
- disparition des couches npm / tsc
- disparition de `node_modules`
- seulement le runtime Node + notre bundle

On peut également comparer la taille des 2 images :

```bash
docker image ls | grep rover
rover        distroless   7f27a9ba5df1   2 minutes ago    147MB
rover        naive        0c9a984454d6   5 minutes ago    1.25GB
```

> 8,5 fois plus léger, pour exactement le même rover.

Le multi-stage build n’est pas une feature Docker.
C’est une **discipline d’ingénierie** :
> Séparer la fabrication de l’exécution.

## Bonus - Une page 404 qui tient la route
Ce qui renvoie vers `404.html` :
- toute route inconnue (`/unknown`, `/foo/bar`, `GET /`, `GET /execute`...)
- `POST /execute` dont `commands` n'est pas une chaîne (`123`, `null`, champ absent, tableau, body non JSON)
- `POST /execute` avec un JSON malformé : un middleware d'erreur renvoie la page 404 au lieu de la page d'erreur Express (qui exposait la stack trace)

Les commandes inconnues dans une chaîne valide (`"XYZ"`) sont ignorées : réponse `200`.

> Le contrat du challenge impose un `404` pour un payload invalide. En HTTP "pur", un `400 Bad Request` serait plus juste.

Deux pièges évités :
- **chemins absolus** pour les assets (`/styles.css`, `/lights-wall-404.js`, `/lights-wall-404.css`) : en relatif, la page servie sur `/foo/bar` cherchait `/foo/styles.css`... qui renvoyait elle-même la 404 en HTML
- **polices embarquées** dans `public/fonts` au lieu de Google Fonts : le rover n'a pas Internet
