# Chapitre 13 — The Upside Rover
Le rover fonctionne. Une `page 404` ludique peut détourner son attention.
Mais tout cela n’existe pour l'instant que **dans l’atelier**.

> "It works on my machine."

Le système doit être **redéployé dans le rover**.

Les lutins doivent **embarquer le système complet** :
- le cœur du système embarqué
- la page 404

Le tout dans une image `Docker` légère, prévisible, rapide à démarrer...

> Plus l’image est lourde,
> plus le Mind Flayer a de choses à observer.

## Les contraintes du rover
Le rover :
- a **peu de mémoire**
- démarre souvent
- doit rester silencieux

> Chaque mégaoctet compte !!!

## Ta mission
Tu dois :
- concevoir un **packaging Docker propre**
- choisir **les images de base les plus adaptées**
- produire une image **la plus légère possible**
- embarquer le système du rover + la page 404

Voici la structure de fichier :

```text
src/
 ├── server.ts
 ├── rover.ts
 └── public/
      ├── 404.html
      ├── lights-wall-404.js
      ├── lights-wall-404.css
      ├── styles.css
      └── fonts/
           ├── fonts.css
           ├── anton.woff2
           ├── montserrat.woff2
           └── permanent-marker.woff2
```

> Les polices sont embarquées dans `public/fonts` : le rover n'a pas accès à Internet.

Et le `package.json` associé :

```json
{
  "name": "wall-u",
  "version": "1.0.0",
  "description": "Chapitre 13 - The Upside Rover",
  "private": true,
  "main": "dist/server.js",
  "dependencies": {
    "express": "^5.2.1"
  },
  "devDependencies": {
    "@types/express": "^4.17.21",
    "@types/jest": "^29.5.14",
    "@types/node": "^20.11.30",
    "@types/supertest": "^6.0.3",
    "jest": "^29.7.0",
    "supertest": "^7.2.2",
    "ts-jest": "^29.4.6",
    "tsx": "^4.7.1",
    "typescript": "^5.4.5"
  },
  "scripts": {
    "dev": "tsx watch src/server.ts",
    "build": "rm -rf dist && tsc && cp -R src/public dist/",
    "start": "node dist/server.js",
    "test": "jest"
  }
}
```

Une `Rest API` basée sur `express` est exposée afin d'envoyer des commandes au `rover` :

```text
### Move the rover
POST http://localhost:3000/execute
Content-Type: application/json

{
  "commands": "MMRSMBLMMRMMSSBMMRMMXMMRSMBLMMRMMSSBMMRMMXMMRSMBLMMRMMSSBMMRMMXMMRSMBLMMRMMSSBMMRMMXSSMMRMMBLMMXSMSSMMRMMBLMMXSMSSMMRMMBLMMXSMSSMMRMMBLMMXSMSSMMRMMBLMMXSMMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMXMMRMMSSMMBLMMXMMRMMSSMMBLMMXMMRMMSSMMBLMMXMMRMMSSMMBLMMRMSMMBLSSMMRMMXMMRMSMMBLSSMMRMMXMMRMSMMBLSSMMRMMXSMMRMMBLMMXSMMSMMRMMBLMMXSMMSMMRMMBLMMXSMMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMRSMBLMMRMMSSBMMRMMXMMRSMBLMMRMMSSBMMRMMXMMRSMBLMMRMMSSBMMRMMXSSMMRMMBLMMXSMSSMMRMMBLMMXSMSSMMRMMBLMMXSMMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMXMMRMMSSMMBLMMXMMRMMSSMMBLMMXMMRMMSSMMBLMMRMSMMBLSSMMRMMXMMRMSMMBLSSMMRMMXMMRMSMMBLSSMMRMMXSMMRMMBLMMXSMMSMMRMMBLMMXSMMSMMRMMBLMMXSMMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMRSMBLMMRMMSSBMMRMMXMMRSMBLMMRMMSSBMMRMMXMMRSMBLMMRMMSSBMMRMMXSSMMRMMBLMMXSMSSMMRMMBLMMXSMSSMMRMMBLMMXSMMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMXMMRMMSSMMBLMMXMMRMMSSMMBLMMXMMRMMSSMMBLMMRMSMMBLSSMMRMMXMMRMSMMBLSSMMRMMXMMRMSMMBLSSMMRMMXSMMRMMBLMMXSMMSMMRMMBLMMXSMMSMMRMMBLMMXSMMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMRMMRMMSSBMMMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRMMMLSMBRMMSSMMRM"
}
```

> C'est bien plus qu’un simple déploiement...

## Ressources
- [expressjs guide](https://expressjs.com/en/guide/routing.html)
- [How to Containerize and Deploy Your Node.js Applications](https://www.freecodecamp.org/news/how-to-containerize-and-deploy-your-nodejs-applications/)