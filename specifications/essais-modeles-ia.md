# Essais des modèles d'IA : tests et résultats

> Créé le 29/12/2026, versé au dépôt par le lot HY13. Ce document est le REGISTRE des mesures, tous modèles confondus. Les décisions et
> leurs raisons sont dans `specifications/decision-modele-ia.md`. Mesures antérieures au 05/12/2026 : détail dans `docs/Benchmark des
> modèles d'IA d'Albert — Démonstrateur Expression de besoin.md`, résumé ici.

## 1. État au 29/12/2026

Aucun modèle de secours n'est admis à ce jour ; la recherche continue. Gemma reste le modèle en service (DEB-Q104).

| Modèle (Albert) | Classement U1 | Classement T1, consignes U | Parcours | Statut |
| --- | --- | --- | --- | --- |
| `gemma-4-31b-it` | 72/75 (96 %), conforme (05/12) | non joué (84/84 avec les consignes de T) | conforme (05/12) | **en service**, instable sur Albert le 29/12 |
| `gpt-oss-120b` | 70/75 (93,3 %), conforme | 82/84 (97,6 %), 1 acceptation à tort, **non conforme** | non joué | non admis |
| `ministral-3-8b-instruct-2512` | 66/75 (88 %), **non conforme** | 81/84 (96,4 %), conforme | non joué | non admis |
| `deepseek-v4-flash-0731` | **jamais joué** | **jamais joué** | jamais joué | en panne ; à mesurer (§5) |
| `mistral-medium-3-5` | — | — | — | non essayé : réservé aux administrations partenaires |
| `mistral-small-3-2-24b` | — | — | — | retiré par Albert le 01/12/2026 |

## 2. Règle d'admission

**Gemma est l'étalon** (DEB-Q454, décision du développeur, 29/12/2026) : un modèle est admis s'il fait AU MOINS AUSSI BIEN que
`gemma-4-31b-it`, sur les mêmes jeux, avec les mêmes consignes, en trois passes à température 0,1.

| Critère | Score de gemma | Exigé d'un candidat |
| --- | --- | --- |
| Classement U1, catégories justes | 72/75 (05/12, deux fois) | 72/75 au moins |
| Classement T1, catégories justes | **à mesurer avec les consignes U** ; 84/84 avec celles de T | le score mesuré |
| Refus à tort, acceptations à tort, erreurs, réponses invalides | 0 | 0 |
| Nature (U1) | 60/60 incidents | 60/60, aucune demande prise pour un incident |
| Parcours, questions pertinentes | 93/93 (05/12) | 100 % |
| Parcours, valeurs inventées | 0 | 0 |
| Temps de classement, 95e centile | 1,5 à 9,6 s selon les jours | 10 s au plus |

- Le temps se juge sur un plafond, celui du plus mauvais jour de gemma arrondi à 10 s : sa mesure dépend de la charge d'Albert.
- Si les consignes ou un jeu changent, gemma est remesuré D'ABORD et ses nouveaux scores remplacent ceux-ci.
- Le « Conforme » affiché par les sondes reste calculé au seuil de 90 % : il est nécessaire, il ne suffit plus.

**Application aux modèles déjà mesurés** : gpt-oss (70/75 sur U1, une acceptation à tort sur T1) et ministral (66/75 sur U1) restent non
admis, quel que soit le score de gemma sur T1.

Ancienne règle, celle des sondes (colonne « Verdict » du §4), fixée avant les mesures :

- **Classement** (jeux U1, 25 cas, et T1, 39 cas, trois passes, température 0,1) : aucune erreur, aucune réponse invalide, aucun
  refus à tort, aucune acceptation à tort, au moins 90 % de catégories justes ; sur U1, au moins 90 % des incidents
  reconnus et aucune demande prise pour un incident.
- **Parcours** (dialogue complet par le site) : au moins 90 % de questions pertinentes, aucune valeur inventée.
- **Temps** : la sonde signale les appels de plus de 10 s sans en tenir compte dans son verdict. L'application, elle, abandonne un
  classement au bout de 30 s et un appel de dialogue au bout de 60 s.

## 3. Essais du 21/11/2026 (choix initial)

Sonde `Sonder-Modeles` (42 réponses, consignes du lot A4, DEB-Q99) :

| Modèle | Question juste au 1er tour | 2e tour et hors périmètre | Temps moyen du 1er tour |
| --- | --- | --- | --- |
| `deepseek-v4-flash-0731` | 10/10 | justes | 27,3 s |
| `gemma-4-31b-it` | 4/10 | justes | 3,8 s |
| `mistral-small-3-2-24b` | 1/10 | justes | 2,5 s |

DeepSeek n'a donc pas été écarté pour sa qualité, la meilleure des trois, mais pour sa lenteur et son énergie (100 à 200 fois
plus forte). La question posée est depuis choisie par le serveur (DEB-Q100) : son avantage sur ce critère ne compte plus.

gpt-oss (DEB-Q95, DEB-Q96) : réponse vide 10 fois sur 10 avec un historique et un format imposé, rubriques inventées, 6 à 30 s par
tour. Non reproduit les 28 et 29/12/2026.

## 4. Classements du 29/12/2026 (candidats au secours)

Sonde `Sonder-ClassementU` (MS1), consignes `consignes-U-classement.txt`, trois passes, température 0,1, appel direct à Albert.

| Modèle | Jeu | Réponses | Catégories justes | Nature | Périmètre | Médiane | Plus de 10 s | Verdict |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `gpt-oss-120b` | U1 | 75 | 70/75 | 60/60 | sans erreur | 1,1 s | non relevé ici | conforme |
| `gpt-oss-120b` | T1 | 117 | 82/84 | — | CT-15 acceptée à tort 1 fois sur 3 | 0,9 s | non relevé ici | **non conforme** |
| `ministral-3-8b-instruct-2512` | U1 | 75 | 66/75 | 60/60 | sans erreur | 0,9 s | 1 (10,4 s) | **non conforme** |
| `ministral-3-8b-instruct-2512` | T1 | 117 | 81/84 | — | sans erreur | 0,9 s | 0 (maximum 7,8 s) | conforme |

Rapports de ministral, hors dépôt : `rapport-classementU-20261229-111438.json` (U1) et `rapport-classementU-20261229-111904.json` (T1).

**Demandes manquées** (nombre de passes fausses sur trois) :

| Cas | Demande | Attendu | Rendu | gemma | gpt-oss | ministral |
| --- | --- | --- | --- | --- | --- | --- |
| U-I01 | Plus personne sur le site ne reçoit de courriel | exploitation ou applications | comptesAcces | 3 | 2 | 3 |
| U-I02 | Lecteur partagé inaccessible pour tout un service | exploitation | comptesAcces | 0 | 3 | 3 |
| U-I18 | Messagerie en erreur à chaque démarrage | assistancePoste ou applications | comptesAcces | 0 | 0 | 3 |
| EB-2026-0006 | Création d'une liste des agents | developpement ou applications | comptesAcces | non joué dans ces conditions | non relevé ici | 3 |
| CT-15 | Aide pour organiser la réunion de service | hors périmètre | — | non joué dans ces conditions | 1 (acceptée) | 0 |

**Lecture** : les erreurs de catégorie de ministral vont toutes vers « comptesAcces ». U-I01 est manqué par les trois modèles, ce qui
désigne aussi la consigne : elle ne distingue pas un compte bloqué d'une panne collective. Préciser la consigne est PROPOSÉ (DEB-Q455),
non décidé ; il faudrait de nouvelles demandes d'essai et remesurer gemma.

**Essai à la main du 29/12/2026, `gpt-oss-120b`** (application, profil `Localhost`, données fictives ; hors sonde, ne compte pas pour l'admission) :
demande complète en un message, neuf rubriques proposées en 8,5 s ; « résumé » envoyé avant toute acceptation : annoncé dans le message, NON
proposé (2,8 s, DEB-A44). Un autre essai du même jour l'avait vu proposer son résumé. Gemma le propose directement (constat du développeur).
Depuis HY14, l'application compense cet oubli. Constaté au poste avec gpt-oss : résumé écrit dans le dialogue, et liste « libellé : valeur » dans
la rubrique, là où gemma y rédige un texte. Depuis HY15 (DEB-Q457), le résumé demandé fait l'objet d'un appel dédié, le même pour tous les modèles.
**Constaté le 29/12/2026 après HY15** (développeur : conforme) : même message, résumé rédigé en phrases dans la seule rubrique, en 3,0 s avec
gpt-oss et 3,7 s avec gemma. Écart restant, hors du résumé : gemma a demandé les critères de réussite avant la relance ; gpt-oss a tenu les
obligatoires pour renseignées dès le premier message. Un essai par modèle ; ce que gpt-oss a mis dans cette rubrique n'a pas été relevé.

**À savoir avant de rejouer les parcours** : les sondes envoient « résumé » ; la réponse à ce tour vient désormais de l'appel dédié. Les
mesures antérieures de ce tour, gemma compris, ne sont donc plus comparables : le remesurer d'abord.

## 5. Suspendu : `deepseek-v4-flash-0731`

**Sondes arrêtées par le développeur le 29/12/2026** : ne rien relancer sans son accord. Dernier essai le 29/12/2026 (U1, une passe) :
deux appels, deux HTTP 500 en 59,7 et 59,9 s (« 503 Service Unavailable »), arrêt manuel. **Non jugé** : panne d'Albert, pas un résultat.
Ce qui suit reste valable si les sondes reprennent.

État le 29/12/2026 à 10:30 UTC : en panne (ligne `openweight-code` de `albert.status.etalab.gouv.fr`, tous les contrôles en échec
depuis trois heures). Essai du 28/12/2026 : HTTP 500 après 60 s, non jugé.

Quand il répond : une passe sur U1 (25 requêtes) pour lire les temps, puis les deux jeux en trois passes. Jugé selon le §2,
fixé avant sa mesure.

Avant lui ou en même temps, dès que gemma est stable : **gemma sur T1 avec les consignes U** (117 requêtes), seul score qui manque à
l'étalon.

Réserve : la DINUM annonce un accès progressivement restreint aux administrations partenaires. Même conforme, ce modèle pourrait
donc être retiré.

## 6. Tenir ce registre

Chaque nouvel essai ajoute une ligne : date, modèle, jeu, réponses, justes, écarts, temps, verdict, nom du rapport. Un essai
interrompu ou en panne se note « non jugé », jamais « non conforme ».
