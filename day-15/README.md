# Chapitre 15 - Un service trop généreux…

Ce que j'ai fait en quelques mots :
- Mettre des publicités pour les utilisateurs `free`

```javascript
const ads = [
    "🎁 OFFRE LIMITÉE : Jouets sponsorisés prioritaires",
    "🛷 ElfExpress™ - Passez Premium maintenant",
    "✨ Boost magique x3 - Cliquez pour améliorer vos routes"
];
```

- Popups bloquantes avec fermeture difficile (Premium comme seule échappatoire)

![popup.webp](img/popup.webp)

- Frustration utilisateur en amenant du ralentissement dans le traitement de leurs requêtes

```javascript
const premium = isPremium(req);
if (!premium) await sleep(3000);
```