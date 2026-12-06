# Benchmark des modèles d'IA d'Albert — Démonstrateur Expression de besoin

Dec 5, 2026 · @Fa

## Synthèse

Le modèle de dialogue en service est **`gemma-4-31b-it` sur Albert API**, température 0,1, depuis le commit `bf75669` (lot A5, 21/11/2026 à 23:20). Il a été retenu le 21/11/2026, après comparaison de quatre modèles d'Albert (décisions DEB-Q84 et DEB-Q95 à DEB-Q104).

Le comparatif n'a pas désigné Gemma comme meilleur sur tous les critères. Sur le critère décisif (poser au premier tour une question juste), deepseek-v4-flash obtient 10/10, Gemma 4/10 et mistral-small 1/10. Ce critère a ensuite été retiré à l'IA : depuis DEB-Q100, le serveur choisit la rubrique questionnée et pose une question type, de façon déterministe. Sur ce qui reste confié à l'IA, les trois modèles sont justes, et Gemma offre le meilleur compromis entre temps de réponse (3,8 s contre 27,3 s pour deepseek) et qualité.

Depuis le choix, Gemma a été mesuré seul par les sondes T, K et U (29/11 au 05/12/2026). Il est conforme à chaque passe complète.

Périmètre de ce document : les mesures disponibles au 05/12/2026, avec leur source. Ce qui n'a pas été mesuré est signalé comme tel (dernière section).

## Sources

Chaque chiffre de ce document vient d'une des pièces ci-dessous. Une pièce « lue » a été examinée directement ; une pièce « citée » n'est connue que par le texte du commit `345a707` (A4b, 21/11/2026 23:06), qui consigne les décisions DEB-Q83 à DEB-Q107.

| Date | Pièce | Cible interrogée | Accès |
| --- | --- | --- | --- |
| 05/12/2026 | Rapports `rapport-classement…`, `rapport-classementU…`, `rapport-releve…`, `rapport-parcours…` (chantier U) | Albert direct, gemma ; parcours : le site | lue |
| 29/11 au 04/12/2026 | Rapports de classement et de parcours des chantiers T et K (11 et 6 rapports) | Albert direct, gemma ; parcours : le site | lue |
| 30/11/2026 | Sondes A14 et A14b (`GET /v1/limits`) | Albert | lue |
| 23/11/2026 | Journal du site `site-S1-albert.log` (fiche créée le 23/11 à 20:03 UTC) | le site, profil Albert | lue |
| 22/11/2026 | Sonde de la dictée | Albert direct, whisper-large-v3 | lue |
| 21/11/2026 | `Sonder-Modeles` (42 réponses), `Sonder-Consignes`, `Sonder-Tour1` | Albert direct, requête de l'adaptateur | citée (DEB-Q97 à DEB-Q99) ; rapports bruts non fournis |
| 21/11/2026 | Sondes de gpt-oss (trois sondes) | Albert direct | citée (DEB-Q95, DEB-Q96) |
| 21/11/2026 20:06 | `sonde-albert-20261121-200705.txt` | Albert direct, openweight-medium et openweight-large | lue |

Les alias d'Albert renvoient, au 21/11/2026, à : `openweight-medium` = mistral-small-3-2-24b-instruct-2506 ; `openweight-large` = gpt-oss-120b (liste `GET /models` de la sonde du 21/11).

## Modèles candidats

Au 21/11/2026, Albert listait sept modèles de génération de texte. Quatre ont été mesurés, deux sont hors sujet, un n'a pas été mesuré.

| Modèle (identifiant Albert) | Alias | Mesuré le 21/11 | Issue |
| --- | --- | --- | --- |
| gemma-4-31b-it | — | oui (`Sonder-Modeles`) | **retenu** (DEB-Q104) |
| deepseek-v4-flash-0731 | deepseek-v4-flash | oui (`Sonder-Modeles`) | écarté : 27,3 s au premier tour, énergie 100 à 200 fois plus forte |
| mistral-small-3-2-24b-instruct-2506 | openweight-medium | oui (sonde du 21/11, `Sonder-Modeles`, `Sonder-Consignes`, `Sonder-Tour1`) | retenu à A1 (DEB-Q84), remplacé par gemma (DEB-Q104) ; retiré par Albert le 01/12/2026 |
| gpt-oss-120b | openweight-large | oui (sonde du 21/11, trois sondes DEB-Q95) | écarté (DEB-Q96) |
| ministral-3-8b-instruct-2512 | openweight-small | **non** | aucune mesure |
| qwen3-coder-30b-a3b-instruct | openweight-code | non | hors sujet : modèle de code |
| lightonocr-2-1b | openweight-ocr | non | hors sujet : reconnaissance de caractères |

Le profil Claude prévu par A6 (DEB-Q106, DEB-Q107) n'apparaît dans aucune sonde fournie.

## Résultats comparatifs du 21/11/2026

Le premier tour départage les modèles : Gemma pose une question juste 4 fois sur 10, deepseek 10 fois sur 10 mais en 27,3 s. Au deuxième tour et pour le hors-périmètre, les trois modèles mesurés par `Sonder-Modeles` sont justes.

### Sonder-Modeles (DEB-Q99)

Conditions : 42 réponses, consignes du lot A4, requête exacte de l'adaptateur de l'application.

| Modèle | Question juste au 1er tour | 2e tour | Hors périmètre | Temps moyen du 1er tour |
| --- | --- | --- | --- | --- |
| deepseek-v4-flash-0731 | 10/10 | juste | juste | 27,3 s |
| gemma-4-31b-it | 4/10 | juste | juste | 3,8 s |
| mistral-small-3-2-24b | 1/10 | juste | juste | 2,5 s |

La répartition des 42 réponses entre le premier tour, le deuxième tour et le hors-périmètre n'est pas donnée par la source. Défaut commun des modèles rapides : ils posent leur question sur la rubrique qu'ils viennent eux-mêmes de proposer.

### Sonde Albert, 21/11/2026 à 20:06 (sortie contrainte par schéma JSON strict)

| Modèle | Cas | Temps | Conforme au schéma | Hors périmètre attendu / rendu | Rubriques proposées |
| --- | --- | --- | --- | --- | --- |
| openweight-large (gpt-oss) | évolution | 35 403 ms | oui | non / non | 7 |
| openweight-large (gpt-oss) | assistance | 5 362 ms | oui | oui / oui | 0 |
| openweight-medium (mistral-small) | évolution | 813 ms | oui | non / non | 0 |
| openweight-medium (mistral-small) | assistance | 1 588 ms | oui | oui / oui | 0 |

Sur le cas « évolution », gpt-oss remplit sept rubriques à partir d'une seule phrase ; mistral-small n'en remplit aucune et pose une question.

### Autres mesures du 21/11/2026

- **gpt-oss (DEB-Q96)** : Albert renvoie une réponse vide dès qu'un message de l'assistant figure dans l'historique avec un format imposé (10 essais sur 10) ; sans historique, sept rubriques remplies d'une seule phrase ; 6 à 30 s par tour.
- **mistral-small, consignes resserrées (DEB-Q97)** : aucun écart avec les consignes d'A4 (12 essais).
- **mistral-small, précision au premier message (DEB-Q98)** : « questionne la première rubrique que tu ne proposes pas » est sans effet (6 essais sur 6).

## Décision du 21/11/2026

Le défaut qui départageait les modèles a été retiré à l'IA plutôt que corrigé par un changement de modèle. Gemma a ensuite été retenu sur ce qui restait confié à l'IA.

1. **DEB-Q100 (« option a »)** : la question devient déterministe (lot A5). L'IA comprend la demande, propose des valeurs et nomme la prestation. Après la fusion des propositions, le serveur choisit la rubrique questionnée (`Dialogue.ProchaineRubrique`) et pose sa question type. Contrat de l'API, front, base et .docx inchangés.
2. **DEB-Q101** : la question type est une règle de l'application, portée par `DefinitionRubrique` dans le `Catalogue` du Domaine ; le rôle de la rubrique reste une consigne donnée à l'IA (`PromptFiche`).
3. **DEB-Q102** : relances fixes et testées (résumé à proposer, fiche à relire et à soumettre) ; aucune relance en cas de hors-périmètre.
4. **DEB-Q103** : garde-fou par fonction pure, qui retire du message de l'IA toute phrase terminée par « ? » avant la relance ; le message ainsi composé est celui qui est enregistré.
5. **DEB-Q104** : modèle `gemma-4-31b-it`, figé par son nom exact. Le risque de retrait, alors noté (statut « expérimentation » chez Albert), est levé depuis le 01/12/2026 (section suivante).
6. **DEB-D8, lot A6** : bascule de fournisseur ou de modèle par la seule configuration (`IA:Profil` parmi `IA:Profils`).

Configuration constatée le 05/12/2026 : `IA:Profil = "Albert"` dans les quatre `appsettings` d'environnement, aucune variable `IA__Profil`, aucun secret utilisateur `IA:`. Le profil Albert porte `Modele = gemma-4-31b-it`, `Temperature = 0.1`.

## Validation de Gemma après le choix

Toutes les passes complètes de classement depuis le 29/11/2026 à 20:04 sont conformes, avec 84 catégories justes sur 84 pour T et K. Ces sondes mesurent Gemma seul : aucun autre modèle n'a été rejoué dans ces conditions.

### Classement (appel direct à Albert, gemma, température 0,1, 3 passes)

| Rapport (heure locale) | Réponses | Erreurs | Catégories justes | Conforme | Médiane | 95e centile | Maximum | Appels au-delà de 10 s |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| U, nature, 05/12 19:34 | 75 | 0 | 72/75 | oui | 1 422 ms | 1 771 ms | 2 739 ms | 0 |
| U, référence, 05/12 19:08 | 75 | 0 | 72/75 | oui | 1 262 ms | 1 543 ms | 1 646 ms | 0 |
| K, 04/12 16:40 | 117 | 0 | 84/84 | oui | 1 842 ms | 9 591 ms | 25 435 ms | 5 |
| K, 03/12 14:08 | 117 | 0 | 84/84 | oui | 1 788 ms | 5 059 ms | 28 875 ms | 3 |
| K, 02/12 10:27 | 117 | 0 | 84/84 | oui | 1 420 ms | 2 825 ms | 20 557 ms | 1 |
| K, 02/12 09:45 | 117 | 0 | 84/84 | oui | 1 319 ms | 2 409 ms | 19 864 ms | 1 |
| K, 01/12 11:17 (passe incomplète) | 70 | 0 | 52/52 | oui | 1 306 ms | 2 343 ms | 4 549 ms | 0 |
| K1, 30/11 21:54 | 117 | 0 | 84/84 | oui | 1 413 ms | 2 902 ms | 3 465 ms | 0 |
| K1, 30/11 21:43 | 117 | 0 | 84/84 | oui | 1 432 ms | 2 606 ms | 4 274 ms | 0 |
| T1e, 30/11 20:16 | 117 | 0 | 84/84 | oui | non mesurée |  |  |  |
| T1c, 29/11 20:29 | 117 | 0 | 84/84 | oui | non mesurée |  |  |  |
| T1b, 29/11 20:04 | 108 | 0 | 78/78 | oui | non mesurée |  |  |  |
| T1, 29/11 19:57 | 108 | 26 (limite d'appels, 429) | 61/61 | non | non mesurée |  |  |  |

Latence = échange HTTP seul (`AppelMs`), mesurée depuis K1 ; seuil du chantier K : 10 000 ms. Classement U : les 60 passes d'incident sont lues « incident » (100 %) ; l'écart de catégorie porte sur le cas U-I01.

### Parcours (le site, profil Albert, réponses de l'agent rejouées)

| Rapport | Cas | Questions pertinentes | Valeurs suspectes d'invention | Conforme |
| --- | --- | --- | --- | --- |
| U, référence, 05/12 18:55 | 25 | 93/93 | 0 | oui |
| K3, 04/12 16:48 | 12 | 42/42 | 0 | oui |
| K3, 03/12 14:22 | 12 | 44/44 | 0 | oui |
| 02/12 21:43 (2 cas) | 2 | 8/8 | 0 | oui |
| T5, 30/11 20:33 | 12 | 43/43 | 0 | oui |
| Référence avant T2, 29/11 20:09 | 12 | 45/67 | 0 | non (attendu) |
| 29/11 19:51 | 12 | 30/42 | 0 | non (5 cas en erreur) |

La hausse de pertinence entre le 29/11 et le 30/11 vient du code (triage et grille par catégorie, chantier T), pas d'un changement de modèle.

### Relevé des faits (U, 05/12 19:39, gemma)

Avec les faits dans la demande : priorité exacte 60/60, faits justes 213/213, aucune invention, conforme. Sans les faits : priorité exacte 24/60, aucune invention ; ce contexte sert à estimer les questions à ajouter, il n'est pas jugé sur la priorité.

### Temps d'un tour de dialogue au site

Journal du 23/11/2026 (fiche créée après `bf75669`, donc sous gemma) : quatre tours `POST …/messages` de 7 220, 7 129, 5 267 et 4 149 ms. Ce temps comprend tout le traitement du tour par le site, pas seulement l'appel à Albert.
