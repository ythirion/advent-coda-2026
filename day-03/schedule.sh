#!/usr/bin/env bash

# Arrête immédiatement le script en cas d'erreur, de variable non définie ou d'échec dans un pipe
set -euo pipefail

# Forcer le fuseau horaire UTC pour le cron afin de garantir une exécution à 06:00 UTC
CRON_TZ_LINE="CRON_TZ=UTC"

# Définition du job cron :
# ┌──────── minute (0)
# │ ┌────── heure (6 → 06:00)
# │ │ ┌──── jour du mois (* → tous)
# │ │ │ ┌── mois (* → tous)
# │ │ │ │ ┌ jour de la semaine (* → tous)
# │ │ │ │ │
# 0 6 * * *
# Commande exécutée :
# - Lance le script de sauvegarde
# - Ajoute la sortie standard au fichier de log
# - Redirige les erreurs vers la sortie standard
CRON_JOB="0 6 * * * backup.sh >> backup.log 2>&1"

# Installation de la crontab sans écraser les entrées existantes
(
  # Liste la crontab actuelle (si elle existe)
  # Supprime toute ancienne entrée liée au script de sauvegarde pour éviter les doublons
  crontab -l 2>/dev/null | grep -v "backup.sh" || true

  # Ajoute la définition du fuseau horaire UTC
  echo "$CRON_TZ_LINE"

  # Ajoute le job de sauvegarde quotidien
  echo "$CRON_JOB"
) | crontab -

# Confirmation visuelle pour l'utilisateur
echo "Sauvegarde configuré"

# Lister les entrées existantes
crontab -l