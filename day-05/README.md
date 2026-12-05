# Chapitre 5 - Un classement sous influence

## MCD
![mcd.webp](mcd.webp)

Voici la query permettant de faire le classement :

```sql
-- Définition d'une CTE (Common Table Expression) appelée elf_stats
WITH elf_stats AS (
    SELECT
        e.workshop,
        e.name AS elf_name,
        -- Calcul du score total : quantité × qualité pour toutes les productions de l'elfe
        SUM(p.quantity * p.quality_score) AS total_score,
        MAX(pd.produced_at) AS last_production_date,
        -- On attribue un rang (ROW_NUMBER) à chaque elfe par atelier
        ROW_NUMBER() OVER (
            PARTITION BY e.workshop  -- Le classement repart à zéro pour chaque atelier
            ORDER BY SUM(p.quantity * p.quality_score) DESC  -- Classement décroissant selon le score total
        ) AS rank
    FROM elves e
             JOIN productions p ON e.id = p.elf_id
             JOIN production_dates pd ON p.id = pd.production_id
    GROUP BY e.id, e.name, e.workshop
)

-- Sélection finale depuis la CTE elf_stats
SELECT workshop, elf_name, total_score, last_production_date
FROM elf_stats
WHERE rank <= 3
ORDER BY workshop, total_score DESC;
```

Et le résultat :

| workshop    | elf\_name | total\_score | last\_production\_date |
|:------------|:----------|:-------------|:-----------------------|
| East-Puzzle | Max4      | 40235        | 2024-12-30             |
| East-Puzzle | Hopper130 | 35412        | 2024-12-31             |
| East-Puzzle | Steve84   | 33848        | 2024-12-31             |
| East-Train  | Lucas56   | 41835        | 2024-12-28             |
| East-Train  | Joyce6    | 36853        | 2024-12-24             |
| East-Train  | Nancy39   | 35487        | 2024-12-29             |
| North-1     | Dustin113 | 43148        | 2024-12-31             |
| North-1     | Max83     | 33719        | 2024-12-30             |
| North-1     | Eleven54  | 33633        | 2024-12-31             |
| North-2     | Eleven145 | 42600        | 2024-12-29             |
