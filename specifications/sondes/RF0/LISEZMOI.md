# Sonde RF0 : relevé d'une copie de la base des fiches (plan-v6 §6.2)

Réécrite le 25/12/2026 : la version du 23/12/2026 n'a pas été retrouvée sur le poste. Schéma 6 admis
depuis HY13 (29/12/2026) ; les noms des modèles d'IA ne sont pas relevés.

**Ne jamais la lancer depuis le dépôt**, qui est public : elle écrit son rapport à côté d'elle. Copier d'abord ces fichiers dans
`C:\Dev\Sondes\Demonstrateur\RF0\`.

Elle lit une COPIE de `fiches.db` en lecture seule et écrit `rapport-RF0-<horodatage>.json` à côté du script. Le rapport ne
contient que des comptes, des longueurs, des dates par jour, des GUID et des numéros de fiche : ni texte, ni nom, ni login.

1. Sur le serveur, arrêter le site, copier `fiches.db` ET, s'ils existent, `fiches.db-wal` et `fiches.db-shm`, puis relancer.
   Sans le `-wal`, les dernières écritures peuvent manquer.
2. Avant ou après, relever `version` dans `api/sante` du serveur (site en marche).
3. Poser la copie dans `copie\`, à côté du script, puis : `node Sonder-Base.mjs copie\fiches.db`
4. Transmettre le seul rapport JSON. La copie de la base ne se transmet jamais ; elle est supprimée à la clôture de RF.

| Code de sortie | Sens |
| --- | --- |
| 0 | rapport écrit, même si des fiches sont en écart |
| 1 | usage incorrect, fichier absent, pas une base SQLite, ou schéma hors de 1 à 6 |
| 2 | base illisible ; seul le code SQLite est affiché |

Aucune dépendance npm : module `node:sqlite` de Node 24 ou 26.
