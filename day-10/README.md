# Chapitre 10 - La traque
## Identifier les ouvertures de portail (`DANGER`)

```shell
# Affiche les lignes où un portail s’est ouvert (DANGER)
grep "DANGER" surveillance.log
```

![1.ouvertures-portail.webp](img/1.ouvertures-portail.webp)

## Localiser les zones impactées
Même une zone touchée une seule fois est une menace potentielle...

```shell
# Sélectionne les lignes où un portail est détecté
# Extrait le 2ᵉ champ de chaque ligne : la zone surveillée
# Trie les zones par ordre alphabétique pour regrouper les identiques
# Supprime les doublons pour ne garder qu’une occurrence par zone
grep "DANGER" surveillance.log \
  | cut -d' ' -f2 \
  | sort \
  | uniq       
```

![2.localiser-zones.webp](img/2.localiser-zones.webp)

## Mesurer l’ampleur
Quantifier précisément le phénomène en comptant le nombre total d’ouvertures et leur répartition par zone.

```shell
# On ajoute uniq -c pour compter le nombre d’ouvertures par zone (une ligne = une zone + son total)
# sort -nr : 
grep "DANGER" surveillance.log \
  | cut -d ' ' -f2 \
  | sort \
  | uniq -c \
  | sort -nr
```

![3.ouvertures-par-zones.webp](img/3.ouvertures-par-zones.webp)

Les zones plus dangereuses :

```text
47 UPSIDE-GATE
36 RIFT-02
34 RIFT-01
```

### Comprendre la chronologie
Identifier la première et la dernière apparition d’un portail ainsi que les zones les plus instables dans le temps.

```shell
# Observe la répartition temporelle des portails par zone
# en gardant l’ordre chronologique
grep "DANGER" surveillance.log \
  | cut -d' ' -f1,2 \
  | sort -k1,1r
```

![4.chronologie.webp](img/4.chronologie.webp)