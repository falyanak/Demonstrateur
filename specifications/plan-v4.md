# Plan de la V4 du démonstrateur « Expression de besoin »

> Version 4.16 du 20/12/2026, FIGÉE (lot GR4 : contrôle de clôture, **V4 close**, §6, §9.5).
> Version 4.15 du 20/12/2026 (lot GR3 : mesures de GR2, critères 4 à 6 **tenus**, **GR clos** ; tous les chantiers de la
> V4 clos, contrôle de clôture à la session suivante, lot GR4, §6).
> Version 4.14 du 20/12/2026 (lot GR2 : mesures de GR1, critères 2 et 3 **tenus** ; front du chantier GR, panneau
> « Graphiques »).
> Version 4.13 du 19/12/2026 (lot GR1 : relevé de la sonde GR0 inscrit, critère 1 **tenu** ; serveur du chantier GR,
> `GET api/fiches/statistiques`).
> Version 4.12 du 19/12/2026 (lot GR0 : **chantier GR ouvert**, §9 ; DEB-Q360 à DEB-Q368, « recommandations ok » ; sonde
> GR0 hors dépôt, relevé à faire avant tout code).
> Version 4.11 du 19/12/2026 (lot TC3 : mesures de TC2, critères 4 à 6 **tenus**, **TC clos** ; DEB-Q359 « recommandation
> ok » ; prochain chantier : GR).
> Version 4.10 du 19/12/2026 (lot TC2 : mesures de TC1 inscrites, critères 2 et 3 **tenus** ; DEB-Q358 « recommandations
> ok », **chantier GR ajouté** après TC ; front du chantier TC ; DEB-Q359 POSÉE, mise en forme du temps cumulé).
> Version 4.9 du 19/12/2026 (lot TC1 : relevé de la sonde TC0 inscrit, critère 1 **tenu** ; DEB-Q353 à DEB-Q357
> « recommandations ok » ; serveur du chantier TC ; DEB-Q358 POSÉE, graphiques de la liste).
> Version 4.8 du 19/12/2026 (lot TC0 : DEB-Q352 « recommandation ok », **chantier TC ouvert** ; constat, sonde TC0
> hors dépôt, critère de fin ; DEB-Q353 à DEB-Q357 POSÉES).
> Version 4.7 du 19/12/2026 (lot HP3 : mesures de HP2, **HP clos** ; DEB-Q351 « recommandations ok », DEB-Q352
> posée ; DEB-A27 au reliquat).
> Version 4.6 du 19/12/2026 (lot HP2 : code du chantier HP, marque, réponse fixe, disjoncteur au seuil 2 ;
> commentaires de K6b renumérotés, DEB-Q346).
> Version 4.5 du 18/12/2026 (lot HP1 : mesures des sondes HP0 et HP0b, **seuil 2** ; DEB-Q346 à DEB-Q350,
> « recommandations ok » ; lot K6b inscrit, DEB-A25 et DEB-A26 closes, DEB-A27 ouverte).
> Version 4.4 du 18/12/2026 (lot HP0 : ouverture du chantier HP, tours hors périmètre répétés ; DEB-Q341 à DEB-Q345,
> « recommandations ok » ; sonde HP0 hors dépôt).
> Version 4.3 du 18/12/2026 (lot K7 : mesures de K6, **K clos**, DEB-Q339, DEB-Q340, DEB-A26).
> Version 4.2 du 18/12/2026 (lot K6 : front du chantier K ; DEB-Q333 à DEB-Q336 acceptées, DEB-Q337 et DEB-Q338).
> Version 4.1 du 17/12/2026 (lot K5 : serveur du chantier K, DEB-Q333 à DEB-Q336 POSÉES). Version 4.0 du 17/12/2026
> (lot K4, qui crée ce plan : ouverture de la V4, chantier K repris, DEB-Q325 à DEB-Q332, mesures de la sonde K4). La V3 est close (contrôle de clôture du 17/12/2026, plan-v3 §6 : 1747 tests mesurés sans
> échec) ; son plan `specifications/plan-v3.md` (v3.52) est figé, comme ceux de la V1 (v1.35) et de la V2 (v2.40) : ils
> restent la référence des décisions DEB-Q1 à DEB-Q324, lisibles dans l'archive de chaque session. Ce plan-ci ne recopie
> rien : il n'ajoute que les chantiers de la V4 et leurs décisions (DEB-Q325 et suivantes). Arbitrages : DEB-Q325 à
> DEB-Q328 : réponses du développeur en fin de session du 14 au 17/12/2026, consignées par la note de passation du
> 17/12/2026 (hors dépôt) et inscrites par K4 ; DEB-Q329 à DEB-Q332 : POSÉES après la sonde K4, « recommandations ok »
> (17/12/2026).

## 1. Principe et fin de la V4

Règles des V1 à V3 inchangées : un chantier à la fois (DEB-Q141), critère de fin vérifiable sur le poste écrit avant tout
code, clean architecture, décisions pures testées par table de vérité, coquilles sans décision, aucune règle métier dans
le front (DEB-Q50), couverture 100 / 100, tests Vitest des fonctions pures du front, mesure avant tout code (règles §9).

**Fin de la V4** (DEB-Q325) : liste des chantiers fixée par ce lot (§2) : K, puis les tours hors périmètre répétés
(DEB-Q328) ; un autre chantier ne s'y ajoute que par décision du développeur (comme DEB-Q304 et DEB-Q315 en V3). La V4 se
termine à la clôture du dernier chantier de la liste, constatée par un contrôle de clôture (§6) ; ce plan est alors
figé. Toute idée nouvelle rejoint le reliquat (prompt de reprise §6).

## 2. Chantiers de la V4

| Ordre | Chantier | Objet | État |
| --- | --- | --- | --- |
| 1 | **K** repris — quota et saturation d'Albert (DEB-Q326, DEB-Q327 ; K6b : DEB-Q347 à DEB-Q349) | Chaque échec d'un appel à Albert classé par une fonction PURE (quota de la minute, quota du jour, modèle saturé, réseau ou proxy, autre) ; message juste à l'agent, brouillon intact ; reste du quota du jour affiché sur la page Dialogue, avec alerte (DEB-Q329 à DEB-Q332) | ouvert le 17/12/2026 ; sonde K4 (hors dépôt, §3.2) ; K4 (documents) ; K5 à K5c (serveur) ; K6 (front) ; K7 (documents) : **clos le 18/12/2026** ; §3, §3.8 |
| 2 | **HP** — tours hors périmètre répétés (DEB-Q328, DEB-Q341) | Au-delà d'un seuil de tours hors périmètre CONSÉCUTIFS, réponse fixe de l'application sans appel à Albert ; tour hors périmètre marqué dans le message enregistré, règle du disjoncteur (DEB-Q342, DEB-Q343) | ouvert le 18/12/2026 ; HP0 (documents) ; sondes HP0 et HP0b hors dépôt ; HP1 (documents) : **seuil 2** mesuré (DEB-Q350) ; HP2 et HP2b (code, `18e87d4`) ; HP3 (documents) : **clos le 19/12/2026** ; §7.8 |
| 3 | **TC** — temps cumulé des réponses de l'assistant dans la liste (DEB-Q351, DEB-Q352) | Par fiche, somme des durées de tour déjà rendues dans les bulles (`DureesTour`, DEB-Q315) ; colonne de la page Liste, triable, filtre par seuil ; aucun schéma changé | ouvert le 19/12/2026 par TC0 (documents, `75dd16b` ; sonde TC0 hors dépôt, relevé fait) ; TC1 à TC1c (serveur, `7a58a59`) ; TC2 (front, `792c83f`) ; TC3 (documents) : **clos le 19/12/2026** ; §8.10 |
| 4 | **GR** — graphiques de la page Liste (DEB-Q358, DEB-Q360 à DEB-Q368) | Bouton « Graphiques » : panneau repliable, chiffres (total, brouillons, terminées), répartition par statut et par catégorie, temps moyen de l'assistant pour les validées ; comptes calculés par le serveur (DEB-Q50), barres HTML et CSS sans dépendance | ouvert le 19/12/2026 par GR0 (documents, `ec54227` ; sonde GR0 hors dépôt, relevé fait) ; GR1 (serveur, `0af35e6`) ; GR2 (front, `bdc060e`) ; GR3 (documents) : **clos le 20/12/2026** ; §9.10 |

Ajout du chantier TC par décision du développeur (DEB-Q352, « recommandation ok », 19/12/2026), puis du chantier GR
(DEB-Q358, « recommandations ok », 19/12/2026 ; évolution demandée pendant TC, hors de TC, règles §2 « Converger ») :
GR est le dernier de la liste ; la V4 se clôt après lui (§6).

## 3. Chantier K repris — quota et saturation d'Albert

Ouvert le 17/12/2026 (DEB-Q326, DEB-Q327), sur le modèle de A repris en V2 : suite de K0 à K3b (V2, DEB-Q224 à
DEB-Q237, DEB-Q249, DEB-Q250 : panne ou lenteur du classement jamais à l'insu de l'agent). Lots K4 et suivants.

### 3.1 Constat à l'ouverture (code de `932d1d5`, U6d)

| Point | Aujourd'hui |
| --- | --- |
| Chaîne HTTP | `ClientCompatibleOpenAI` (assistant, classifieur) et `TranscripteurWhisper` (dictée) : `GestionnaireLimiteDebit` sur le transport unique (`Reseau.TransportHttp`, G1) ; le client OpenAI lève sur tout statut d'échec |
| 429 (DEB-Q87) | `LimiteDebit.Nature` (pure) lit le CORPS : minute, jour ou autre ; un seul nouvel essai pour la minute si l'attente (`Retry-After`, sinon 2 s) ne dépasse pas 10 s ; jour : aucun |
| 503 d'Albert | aucun traitement propre : panne ordinaire |
| En-têtes `x-ratelimit-*` | jamais lus |
| Rendu à l'agent | `PointsFiches.FiltrerPannes` : toute exception → 503 `panne.technique`, « Service momentanément indisponible ; réessayer. » ; cause journalisée ; tour non écrit (brouillon intact) ; le front affiche le message reçu |
| Reste du quota | ni lu, ni rendu, ni affiché |

### 3.2 Mesures de la sonde K4 (hors dépôt, 17/12/2026)

Sonde `C:\Dev\Sondes\Demonstrateur\K4\Sonder-QuotaAlbert.ps1` (lecture seule, fonctions pures `Sonde-K4.psm1`) : Pester
33 sur 33 sous 4.10.1 et sous 3.4.0 ; attendus de la forme du `reset` par réplique Python (`verification\replique_k4.py`,
26 cas, contrôle mis en échec une fois). Mesure du 17/12/2026 à 22:10 UTC (`Rapports\sonde-quota-20261217-221009.json`),
Windows PowerShell 5.1, passage direct (proxy du système contourné, hors de l'entreprise) : `GET /v1/limits`, deux appels
à `gemma-4-31b-it` (`max_tokens` 1, statut 200, 483 et 271 ms), `GET /v1/limits`.

| Question | Mesure | Lecture |
| --- | --- | --- |
| En-têtes | les six `x-ratelimit-*` présents aux deux appels ; aucun autre en-tête de limite ; `Retry-After` absent (200) | lisibles sans appel de plus |
| Fenêtre décrite | limite 25 requêtes et 128 000 tokens : rpm et tpm | fenêtre au plus petit reste (24 à la minute contre 328 au jour), comme le dit la documentation |
| Forme de `reset` | durée relative au format Go : `1m0s`, puis `54s` six secondes plus tard (`Date` 22:10:37, 22:10:43 GMT) | instant de remise à zéro = `Date` + durée ; fenêtre de la minute FIXE selon toute vraisemblance |
| Décompte | 1 requête par appel ; 38 tokens = 2 × 19 (`total_tokens` de `usage`) | `GET /v1/limits` non compté (rpm 25 sur 25 avant le premier appel) |
| `remaining-tokens` | 127 994 au premier appel, 127 975 au second | l'appel en cours compté sur une estimation (≈ 6 tokens), corrigée ensuite : reste surestimé de quelques tokens |
| `/v1/limits` (`gemma-4-31b-it`) | rpm 25, rpd 500 (reste 328), tpm 128 000, tpd 2 460 000 (reste 2 235 695) | 172 requêtes consommées dans la journée à 22:10 UTC |

Non mesuré : forme des en-têtes quand la journée devient la fenêtre la plus contraignante (moins de 25 requêtes
restantes ; l'observer coûterait environ 300 requêtes) ; corps exacts d'un 429 et du 503 « Model is too busy » (non
provoqués, quota partagé) ; fenêtre du jour (jour UTC ou 24 heures glissantes). Constat propre à la sonde : premier
`GET /v1/limits` en 28,5 s (95 ms au second), attribué à la détection du proxy de Windows PowerShell 5.1, sans lien avec
Albert ni le site. Conséquence pour K : 25 requêtes par minute pour toute la clé ; avec plusieurs testeurs, la limite de
la minute est la plus probable.

### 3.3 Principe (DEB-Q327, DEB-Q329 à DEB-Q332)

- **Lecture du quota** (PURE, Infrastructure) : en-têtes et `Date` d'une réponse → limite, reste et instant de remise à
  zéro, pour les requêtes et pour les tokens ; durée Go lue par une fonction pure (`1m0s`, `54s`, `1h2m3.5s`, `20ms`) ;
  fenêtre déduite de la durée (60 s au plus : minute, sinon jour) ; en-tête absent ou illisible → valeur inconnue,
  jamais devinée.
- **Classement d'un échec** (PUR, extension de `LimiteDebit`, DEB-Q87 ; aucune seconde fonction) : statut, en-têtes,
  corps, exception → quota de la minute (429 minute) ; quota du jour (429 jour, instant de remise à zéro) ; modèle saturé
  (503 « too busy » ou `Retry-After`) ; Albert injoignable (407, délai, exception réseau) ; autre panne. Nouvel essai :
  429 minute inchangé (DEB-Q87) ; 503 saturé, un seul nouvel essai si `Retry-After` ≤ 10 s (DEB-Q331).
- **Rendu** : les adaptateurs d'Albert (assistant, classifieur, dictée) lèvent une panne TYPÉE ; `FiltrerPannes` la
  traduit en 503 avec un code par classe (`panne.quota`, `panne.saturation`, `panne.reseau` ; `panne.technique`
  inchangé pour le reste) et un message choisi par une fonction pure du serveur (DEB-Q50) ; tour non écrit, brouillon
  intact (comportement actuel, figé par un test). Panne du classement : conduite de K (V2) inchangée.
- **Reste du jour** (DEB-Q329) : `GET api/quota` (anonyme, comme le reste de l'API) ; le serveur lit `GET /v1/limits`
  par le transport unique, délai court, au plus une fois par 60 s (cache de l'Infrastructure, fraîcheur décidée par une
  fonction pure, horloge `TimeProvider`) ; panne de `/v1/limits` → état « indisponible », jamais une panne de la page.
  La page Dialogue lit `api/quota` au chargement et après chaque tour (réponse ou panne), jamais par minuterie.
- **Alerte** (DEB-Q330) : reste du jour sous 10 % de la limite, pour les requêtes OU les tokens.
- **Heure** (DEB-Q332) : instant UTC converti à l'heure de Paris pour l'affichage seulement (fuseau `Europe/Paris`,
  repli `Romance Standard Time`), par une fonction pure ; heure inconnue → message sans heure, jamais une heure fausse.
- **Inchangés** : schéma SQLite 4, JSON de la fiche v1, consignes et schémas des prompts, contrat des tours.

### 3.4 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Lecture du quota et classement des échecs, PURS | tables de vérité (durées Go, en-têtes absents ou illisibles, fenêtres, 429 minute et jour, 503 avec et sans `Retry-After`, 407, délai, exception réseau, autre) ; attendus par réplique indépendante ; mutations détectées |
| 2 | API : 503 avec un code par classe, instant de remise à zéro ou délai ; brouillon intact ; `GET api/quota` (cache, « indisponible ») | tests d'intégration sur un faux transport ; contrat partagé xUnit / Vitest ; mutations détectées |
| 3 | Front : reste du jour, alerte, messages des pannes | Vitest, attendus par réplique ; mutations ; banc Chromium (pannes et quota imités par l'API) ; `package.json` et `package-lock.json` inchangés |
| 4 | Au navigateur (Edge), sur l'IIS local après `Livrer-Executable` : reste du jour affiché au chargement et après un tour réel avec Albert | onglet Réseau : un `GET api/quota` au chargement et après chaque tour, aucun 404 ; console sans erreur. Messages des pannes : banc seulement (aucun 429 provoqué sur un quota partagé) |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

### 3.5 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| K4 | Documents : ouverture de la V4, ce plan, DEB-Q325 à DEB-Q332, mesures de la sonde K4 ; `Session.Documents` : plan-v4 au lieu de plan-v3 ; prompt de reprise, historique | `Appliquer-Lot K4` vert, commité, publié, sauvegardé ; `Ouvrir-Session` suivante : 8 pièces, dont `plan-v4.md` |
| K5 | Serveur : lecture du quota, classement des échecs, pannes typées, `FiltrerPannes`, `GET api/quota` ; contrat partagé ; tests, mutations | critères 1 et 2 ; `Appliquer-Lot K5` vert, couverture 100 / 100, commité ; livré le 17/12/2026 (§3.6) |
| K6 | Front : reste du jour, alerte, messages ; Vitest, mutations, banc Chromium ; livraison sur l'IIS local | critères 3 et 4 ; « LIVRAISON RÉUSSIE » ; livré le 18/12/2026 (§3.7), **tenu** (§3.8) |
| K7 | Documents : mesures, clôture de K | critère 5 : K clos (§3.8) |

Découpage révisable à la mesure (un lot correctif ne corrige que l'écart au critère, règles §2).

### 3.6 Lot K5 (serveur), livré le 17/12/2026

| Élément | Contenu |
| --- | --- |
| Lecture (PURE, Infrastructure/IA) | `DureeGo.Lire` (durée Go → `TimeSpan`, illisible → `null`) ; `EnTetesQuota.Lire` (limite, reste, remise à zéro = `Date` + durée, fenêtre minute si ≤ 60 s) ; `LimitesAlbert.Lire` (`/v1/limits` → reste du jour `rpd`, `tpd`), `Frais` (< 60 s), `Alerte` (reste × 100 < limite × 10, requêtes OU tokens) |
| Classement (PUR) | `LimiteDebit.Classer(statut, corps, Retry-After, en-têtes)` : 407 → réseau ; 429 → minute ou jour par le corps, à défaut la fenêtre de la limite épuisée des en-têtes (le jour l'emporte), sinon fenêtre inconnue ; 503 « too busy » ou avec `Retry-After` → saturation ; autre statut → non classé. `NouvelEssai` : minute DU CORPS (DEB-Q87) ou saturation, attente ≤ 10 s. `Classer(Exception)` : `PanneAlbert` dans la chaîne des causes, `TimeoutException` → réseau |
| Coquilles | `GestionnaireLimiteDebit` lève `PanneAlbert` (échec classé qui demeure, exception réseau) ; `QuotaAlbertReel` (`GET {Point}/limits`, transport unique, délai 5 s, cache d'une lecture, panne → « indisponible » journalisée) ; `QuotaAlbertAbsent` (profil scénarisé) |
| Web | `FiltrerPannes` → `MessagesPanne.Decrire` (PUR : code par classe, délai arrondi au-dessus, heure de Paris arrondie à la minute supérieure, repli `Romance Standard Time`, sinon message sans heure) ; `GET api/quota` (`PointsQuota`, `CompositionQuota`) |
| Contrats | `quota-reference.json`, `panne-quota-reference.json` (`ClientApp/tests/contrats/`, octets relus par xUnit ; lecture Vitest en K6) |
| Tests | +194, MESURÉS à `Appliquer-Lot K5` : Infrastructure 395 → 550, Web 391 → 430 ; total 1941 ; un échec (nombre écrit en texte lu par les options Web), corrigé par K5b (lecture stricte), commité `a74e8ef` ; couverture au K5b : lignes 4213/4213, branches 1834/1835, K5c réécrit la branche inatteignable de `RemiseDuJour`. Attendus recalculés par réplique Python (`replique_k5.py`, hors dépôt), contrôle mis en échec une fois |
| Mutations | `Mutations-K5.ps1` (hors dépôt, `C:\Dev\Sondes\Demonstrateur\K5\`) : M73 à M94, copie jetable (`git worktree`), témoin vert d'abord ; 22 détectées sur 22 (18/12/2026) |
| Non vérifié chez l'assistant | compilation C#, tests xUnit, couverture, mutations (aucun SDK .NET) ; analyse du script de mutations (PowerShell refusé dans son environnement) ; syntaxe C# contrôlée par tree-sitter |
| K5c | `Appliquer-Lot K5c` et commit `dcf0449` ; `Compter-Tests` 1941, 0 échec ; `Lancer-Couverture` : « COUVERTURE CONFORME » (18/12/2026), comptes non relevés : à relever au critère 5 (K7) |

### 3.7 Lot K6 (front), livré le 18/12/2026

| Élément | Contenu |
| --- | --- |
| Contrat | `core/contrats.ts` : `QuotaVue`, `AxeQuotaVue`, `lireQuota` (STRICT : `ok` exige les deux axes ; hors `ok`, axes nuls et alerte fausse ; entiers positifs ou nuls ou `null`) ; `core/api.ts` : `quota()` (`GET api/quota` par `Url.resolve`) |
| Pur | `features/dialogue/quota.ts` : `milliers` (espace fine insécable, sans `Intl`), `texteAxe` (illimité, reste inconnu), `bandeauQuota` (rien avant la lecture ni pour `sansQuota` ; « indisponible » ; requêtes puis tokens ; alerte telle que reçue, jamais recalculée, DEB-Q50), `quotaDe` (échec → indisponible, DEB-Q338), `relireQuotaApres` (tour réussi ou refusé, DEB-Q337) ; `etat.ts` : champ `quota`, événement `quota` (attente, erreur et saisie inchangées) |
| Coquilles | `PageParties.ts` : bandeau `role="status"` sous la zone de message (`rendreQuota`, `remplirQuota`), pastille « Quota bas » (`text-bg-warning`, contraste déjà mesuré) ; `PageDialogue.ts` : `chargerQuota` au chargement et après chaque tour, hors de l'attente, la plus récente seule retenue, bandeau rempli SUR PLACE (le focus rendu à la zone de message après un tour reste) |
| Pannes | rien à changer : le front affiche déjà `message` du 503 (DEB-Q333) ; figé par Vitest sur `panne-quota-reference.json` et les trois autres codes ; brouillon intact au refus |
| Tests | Vitest 774 → 836 (`tests/quota.test.ts`, +62) ; attendus des textes par réplique Python (`replique_k6.py`, hors dépôt) ; couverture des modules touchés 100 / 100 |
| Mutations | MF125 à MF143 (`mutations_k6.py`, hors dépôt, copie jetable, témoin vert d'abord) : 19 détectées sur 19 |
| Banc | Chromium sans tête, build du lot servi sous `/Demonstrateur/`, API imitée (`banc_k6.py`, hors dépôt) : 6 cas sur 6 (ok puis alerte après un tour, focus gardé ; panne du quota du jour et saturation, message du serveur, brouillon intact, quota relu ; `api/quota` en 500 ou hors contrat → indisponible sans erreur ; `sansQuota` → bandeau vide) ; témoin : build d'avant le lot, 0 sur 6 |
| Inchangés | `package.json`, `package-lock.json`, serveur, contrats JSON |
| Non vérifié chez l'assistant | compilation C# et `Appliquer-Lot` (cibles `ViteBuild`) ; Node 22 au lieu de 26 (`engines` contourné dans la réplique seulement) ; Edge et l'IIS local (critère 4) |

### 3.8 Mesures de K6 et clôture de K (18/12/2026)

| Mesure | Résultat |
| --- | --- |
| `Appliquer-Lot K6` | 10 fichiers écrits ; compilation Release (`ViteBuild` : `tsc -b`, `vite build`) ; 1941 tests, 0 échec |
| `Lancer-Couverture` | lignes 4213/4213, branches **1833/1833** : 100 / 100 (K5c compris : 1834/1835 au K5b, deux branches retirées) ; commit `ea26cc3` |
| `npm test` (poste, Node 26) | 23 fichiers, **836** tests verts (774 avant K6) |
| Publication, sauvegarde | `Publier-Branche -Confirmer` : `3579156..ea26cc3` (K5b, K5c, K6) ; `Sauvegarder-Depots` : HEAD `ea26cc3` sauvegardé |
| `Livrer-Executable -Confirmer` | « LIVRAISON RÉUSSIE », `0.1.0+ea26cc3…` servie ; rétention : `0.1.0-2a1e842` supprimé |
| Premier essai au navigateur | `api/quota` « indisponible » sur 5080 et sur l'IIS : journal Application, « Quota d'Albert illisible », `HttpRequestException`, hôte du proxy inconnu (hors de l'entreprise, proxy EXPLICITE de `Development` sur l'IIS, VPN sur le poste). Échec rendu sans bloquer la page, cause journalisée : comportement voulu (DEB-Q329, DEB-Q338). Hypothèse de l'assistant d'une première lecture trop lente : FAUSSE, retirée |
| IIS local hors de l'entreprise | contournement d'Albert dans le fichier des secrets du poste (DEB-Q340, `docs/exploitation-fichier-secrets.md` §9) : `api/quota` → `ok`, 322 requêtes sur 500, 2 227 918 tokens (923 ms, redémarrage compris) |
| Critère 4 (Edge, `https://localhost/demonstrateur/`, page Dialogue) | `quota` `fetch` 200 au chargement (2,49 s, première lecture de `/v1/limits`, en parallèle de la page) ; tour 1 (14,1 s) → `quota` 200, 292 ms, 322 → 320 requêtes (2 appels par tour : classement et assistant) ; tour 2 (6,5 s) → `quota` 200, 8 ms, 320 inchangé (lecture gardée 60 s, DEB-Q329) ; aucun 404 ni erreur venant de `/demonstrateur/` (500 de `/favicon.ico` : racine de l'IIS, hors du site) |
| Forme de `/v1/limits` (DEB-Q336) | confirmée : contrat lu sans écart sur Albert réel (500 requêtes, 2 460 000 tokens par jour, comme la sonde K4) |

| # | Critère de fin (§3.4) | Verdict |
| --- | --- | --- |
| 1 | Lecture du quota et classement des échecs PURS | tenu (K5, K5b ; mutations M73 à M94, 22 sur 22) |
| 2 | API : 503 par classe, brouillon intact, `GET api/quota` | tenu (K5 à K5c ; tests d'intégration, contrats partagés) |
| 3 | Front : reste du jour, alerte, messages | tenu (K6 ; Vitest 836, MF125 à MF143 19 sur 19, banc Chromium 6 sur 6 avec témoin, `package.json` et lock inchangés) |
| 4 | Au navigateur sur l'IIS local | tenu (ci-dessus ; messages des pannes au banc seulement, aucun 429 provoqué) |
| 5 | `Appliquer-Lot` vert, 100 / 100, `npm test` vert, publié et sauvegardé | tenu au commit `ea26cc3` ; K7 (documents) publié et sauvegardé à son tour |

### 3.9 Lot K6b (inscrit par HP1, DEB-Q346)

Commit `3df719c` (entre K6 `ea26cc3` et K7 `0a478a3`), absent des documents jusqu'à HP1 ; contenu lu dans le code et
le message de commit (« quota d'Albert au délai du profil, échec gardé 10 s, corps illisible journalisé »), aucun document
de K6b reçu.

| Élément | Contenu |
| --- | --- |
| `QuotaAlbertReel` | délai de `GET /v1/limits` = délai du PROFIL, celui des tours (DEB-Q347) ; corps illisible (200 hors forme, modèle absent) → avertissement `GabaritIllisible` : statut et longueur du corps, jamais son contenu (DEB-Q349) |
| `LimitesAlbert` | `FraicheurEchec` 10 s : un échec de lecture est relu après 10 s, un quota lu après 60 s (DEB-Q348) |
| Tests | `QuotaAlbertTests`, `LimitesAlbertTests` : Infrastructure 550 → 558, total **1949** (mesuré à `0a478a3`, session du 18/12/2026) |
| Anomalies | DEB-A25 (connexion froide coupée par le délai de 5 s à travers le proxy : « indisponible ») close par K6b ; DEB-A26 (§5) traitée par K6b |
| Numéros | le code cite DEB-Q339, DEB-Q340, DEB-Q341 pour DEB-Q347, DEB-Q348, DEB-Q349 (DEB-Q346) ; commentaires corrigés au premier lot de code (HP2) |

**K clos le 18/12/2026.** Prochain chantier de la liste (§2) : tours hors périmètre répétés (DEB-Q328), ouvert par un lot
de documents (§7). Les tours « hors périmètre » du 18/12/2026 sur 5080 (recette de cuisine, puis relance de l'agent
« pourtant un service informatique met à jour des versions », longue réponse d'Albert) sont un cas de mesure pour ce
chantier.

## 4. Arbitrages et décisions

| N° | Arbitrage ou décision |
| --- | --- |
| DEB-Q368 | (19/12/2026, « recommandations ok » ; posée en session, inscrite par GR0) Budget de `GET api/fiches/statistiques` : médiane de 20 appels chauds ≤ médiane de `GET api/fiches` de la MÊME passe de la sonde GR0 + max(5 ms ; 20 %) (les deux points font les mêmes lectures) ; dépassement → nouvelle question, jamais un budget relevé après coup (comme DEB-Q357) |
| DEB-Q367 | (19/12/2026, « recommandations ok » ; posée en session, inscrite par GR0) Affichage : bouton « Graphiques » de la page Liste qui ouvre un PANNEAU repliable au-dessus du tableau (`aria-expanded`, `aria-controls`) ; module chargé à la première ouverture (`import()`), `api/fiches/statistiques` relu à CHAQUE ouverture ; panneau fermé à chaque chargement de la page (état non gardé pour l'onglet) ; échec de l'appel (réseau, statut, contrat) → « Statistiques indisponibles », jamais une erreur ni une liste bloquée (comme DEB-Q338). Écartés : fenêtre modale (gestion du focus), page distincte (route et vue de plus), état gardé (`sessionStorage`) |
| DEB-Q366 | (19/12/2026, « recommandations ok » ; posée en session, inscrite par GR0) Rendu SANS dépendance : chaque graphique est un vrai tableau HTML (`figure`, `figcaption`, en-têtes) dont chaque ligne porte le libellé, une barre CSS (largeur posée par le CSSOM, jamais `innerHTML`) et le nombre en texte ; couleurs du thème (contrastes déjà mesurés), thème sombre compris ; `package.json` et lock inchangés. Écarté : Chart.js 4 (canevas à doubler par un tableau pour le RGAA, environ 200 Ko dans `node_modules` versionné, décision de paquet), comme X a écarté AG Grid (DEB-Q272) |
| DEB-Q365 | (19/12/2026, « recommandations ok » : option a ; posée en session, inscrite par GR0) Calcul : (a) repli PUR de l'Application (`StatistiquesListe.De`, une passe) sur les `LigneListe` de `ServiceFiches.Lister`, aucune requête nouvelle, une seule règle du temps (celle de TC). Écartées : (b) `GROUP BY` en SQL (règle du temps recopiée en SQL, comme l'option b de DEB-Q354) ; (c) agrégats joints à `GET api/fiches` (coût payé à chaque chargement de la liste) |
| DEB-Q364 | (19/12/2026, « recommandations ok » ; posée en session, inscrite par GR0) Périmètre : TOUTES les fiches de la base, indépendamment des filtres de la grille, total affiché en tête. Écarté : suivre la liste filtrée (le front recompterait, contraire à DEB-Q50, ou le serveur recevrait les filtres) |
| DEB-Q363 | (19/12/2026, « recommandations ok » ; posée en session, inscrite par GR0) « Demandes » de DEB-Q358 = toutes les FICHES, incidents compris (vocabulaire de DEB-Q89 et de la liste). Écarté : séparer incidents et demandes (`Classement.Nature` au JSON seul, colonne au schéma 5) : évolution au reliquat |
| DEB-Q362 | (19/12/2026, « recommandations ok » ; posée en session, inscrite par GR0) Temps moyen : temps de l'ASSISTANT (`tempsCumuleMs` de TC, DEB-Q353), moyenne des fiches `Validee` dont le temps n'est pas nul ; un temps de 0 compte (0 réel) ; somme sans débordement, arrondi à l'entier, moitié vers le haut (`(2 × somme + n) / (2 n)` entier) ; aucune validée mesurée → `null` (« — ») ; nombre de validées mesurées rendu (`valideesMesurees`), affiché avec le nombre de validées (« 6 validées mesurées sur 7 », lu dans `parStatut`) ; texte par `dureeCumulee` (DEB-Q359). Écartés : délai entre création et validation (non demandé) ; médiane (évolution « statistique de l'échange ») |
| DEB-Q361 | (19/12/2026, « recommandations ok » ; posée en session, inscrite par GR0 ; libellés précisés à la rédaction) Contenu et contrat de `GET api/fiches/statistiques`, champs toujours présents, dans cet ordre : `total`, `brouillons` (statut `Brouillon` seul ; `ACompleter` compté à part), `terminees` (DEB-Q360), `parStatut` (5 entrées `{ statut, nombre }` dans l'ordre du cycle, codes de la liste), `parCategorie` (7 entrées `{ categorie, libelle, nombre }` dans l'ordre du catalogue, zéros compris, classement net ou non, puis `{ null, null, n }` sans classement), `tempsMoyenValideesMs`, `valideesMesurees` (DEB-Q362). Libellé de chaque catégorie rendu par le SERVEUR (le front n'a pas de liste des catégories : il lit `classement.libelle` ou `api/categories`) ; statuts mis en mots par le front (`core/statuts.ts`), « Sans catégorie » par `core/categorie.ts`. Aucun pourcentage (aucun arrondi dans le front) ; figé par `statistiques-reference.json` (mêmes octets pour xUnit et Vitest) |
| DEB-Q360 | (19/12/2026, « recommandations ok » ; posée en session, inscrite par GR0 ; précise DEB-Q358) Fiche « terminée » = statut `Validee` OU `Refusee` : les deux seuls statuts sans transition sortante (`Cycle`) ; `ACompleter` retourne à `Brouillon`, donc en cours. Écarté : `Validee` seule (une fiche refusée n'est plus en cours) |
| DEB-Q359 | (19/12/2026, « recommandation ok » ; posée par TC2 ; précise DEB-Q355, DEB-Q356) Mise en forme du temps cumulé : une seule règle d'arrondi pour la bulle et la colonne (`core/duree.ts`, entiers, moitié vers le haut ; `noteDuree` s'en sert, texte inchangé) ; sous une minute « 4,2 s » ; frontière jugée sur la valeur ARRONDIE au dixième (59 950 ms → « 1 min 00 s », jamais « 60,0 s ») ; au-delà, seconde la plus proche, « N min SS s » sans heures (« 62 min 05 s ») ; `null` → « — », 0 → « 0,0 s » (un 0 réel, DEB-Q353). Champ du seuil : texte à clavier numérique (`inputmode`), saisie gardée telle quelle pour l'onglet, jugée à chaque filtrage : chiffres ASCII seuls après retrait des espaces autour (« 007 » = 7 s) ; signe, décimale, exposant, lettre → aucun filtre. Écartés : « 125 s » au-delà d'une minute (moins lisible) ; champ `type=number` (valeur vide pour une saisie invalide, flèches de pas) |
| DEB-Q358 | (19/12/2026, « recommandations ok » ; posée par TC1) Demande du développeur : bouton « Graphiques » sur la page Liste, quelques statistiques (nombre de demandes par catégorie, brouillons, terminées, temps moyen des demandes validées). Ajout à la V4 comme chantier **GR** (graphiques ; lettre G prise, DEB-Q341), APRÈS TC (le temps moyen repose sur le temps cumulé de TC), ouvert par un lot de documents GR0 qui fixera, avant tout code : la définition de « terminée » (validée seule, ou validée et refusée) ; les comptes calculés par le SERVEUR par une fonction pure, le front n'en recalcule aucun (DEB-Q50) ; le rendu (barres en HTML et CSS sans dépendance, comme X a écarté AG Grid sur mesure, ou une bibliothèque, alors `package.json` changé et décision propre) ; le critère de fin. Remplace l'évolution « tableau de bord » du reliquat pour ce périmètre. Non : évolution au reliquat, contrôle de clôture de la V4 après TC |
| DEB-Q357 | (19/12/2026, « recommandations ok » ; posée par TC0) Budget de la liste : médiane de `GET api/fiches` mesurée par la sonde TC0 (20 appels chauds, même site, même base) APRÈS la livraison de TC ≤ médiane AVANT + max(5 ms ; 20 %) ; même règle pour l'appel froid (premier appel après le redémarrage du site). Dépassement → nouvelle question (DEB-Q354, option colonne), jamais un budget relevé après coup |
| DEB-Q356 | (19/12/2026, « recommandations ok » ; posée par TC0) Filtre par seuil : champ « au moins N s » (entier ≥ 0, vide = aucun filtre ; saisie non entière ignorée, comme vide) ; fiche sans temps exclue quand le filtre est actif ; état gardé pour l'onglet avec les autres filtres (DEB-Q277), un état enregistré AVANT TC relu sans erreur (seuil vide) ; « Réinitialiser » le vide |
| DEB-Q355 | (19/12/2026, « recommandations ok » ; posée par TC0) Contrat : `tempsCumuleMs` en DERNIER du résumé de la liste (après `creePar`), entier ≥ 0 ou `null` ; `liste-reference.json` étendu, mêmes octets relus par xUnit et Vitest ; colonne « Temps de l'assistant » après « Login Windows » ; texte mis en forme par une fonction PURE du front (présentation, pas une règle métier, DEB-Q50) : sous 60 s comme la bulle (« 4,2 s ») ; au-delà « 2 min 05 s » ; tri sur la valeur reçue, absents en fin (DEB-Q273) |
| DEB-Q354 | (19/12/2026, « recommandations ok » : option a ; posée par TC0) Calcul : (a) le dépôt lit `FicheId, Auteur, Le` de TOUS les échanges en UNE requête rangée par la clé primaire (aucun texte transféré), l'Application replie chaque fiche par une fonction PURE fondée sur `DureesTour.Entre` (une seule règle, testée par table de vérité), jointe aux résumés par `Id` ; coût linéaire en nombre d'échanges, mesuré par le budget (DEB-Q357). Écartées : (b) somme en SQL par fonction de fenêtre (`LAG`), plus rapide mais la règle de `DureesTour` RECOPIÉE en SQL (deux sources) ; (c) colonne `TempsCumule` dénormalisée (schéma 5, migration, état tenu à chaque tour), gardée en repli si le budget n'est pas tenu |
| DEB-Q353 | (19/12/2026, « recommandations ok » ; posée par TC0) Définition : temps cumulé d'une fiche = SOMME des durées de tour de `DureesTour.DesEchanges` (millisecondes tronquées PAR TOUR, puis additionnées : la colonne égale la somme des bulles) ; durées nulles (réponse orpheline, écart négatif) ignorées ; aucune durée → `null` (absent), jamais 0. Comptés comme dans les bulles : réponses de l'IA, arrêts du triage, réponse fixe de HP (quelques ms) ; un tour en panne n'écrit rien (brouillon intact), donc ne compte pas. Temps de la dictée non compté (aucun échange) |
| DEB-Q352 | (19/12/2026, « recommandation ok » ; posée par HP3) Ajouter à la V4, après HP, le chantier de l'évolution de DEB-Q351, lettres **TC** (temps cumulé ; les 26 lettres simples prises ou écartées, DEB-Q341) ; ouvert par un lot de documents (constat, mesure du coût de la liste AVANT tout code, critère de fin). Non : contrôle de clôture de la V4 (§6), l'évolution reste au reliquat |
| DEB-Q351 | (19/12/2026, « recommandations ok ») Demande du développeur : temps cumulé des réponses de l'assistant dans la liste des demandes, pour le tri et les filtres. Évolution inscrite au reliquat (règles §2, « Converger ») ; son ajout à la V4 comme chantier propre se décide par le développeur (DEB-Q325, comme DEB-Q304 en V3), avant le contrôle de clôture. Pistes notées, non décidées : durée d'un tour déjà déduite des échanges (`DureesTour`, DEB-Q315, aucun schéma changé) ; coût de la liste à mesurer (lecture des échanges de toutes les fiches ou agrégat SQL) ; tri dans `grille.ts`, absents en fin (DEB-Q273) ; filtre par seuil, type nouveau. Écartée : une V5 pour elle seule |
| DEB-Q350 | (18/12/2026, « recommandations ok » ; révise DEB-Q344 sur la règle) Seuil = plus petit N de {2, 3} qu'AUCUN parcours légitime complet n'atteint, à chaque passe ; la part des parcours hors périmètre complets qui l'atteignent est relevée, jamais exigée. Coûts asymétriques : un déclenchement manqué coûte un appel d'Albert de plus ; une coupure à tort prive un agent légitime d'une réponse. Mesure (§7.6) : **seuil 2** |
| DEB-Q349 | (18/12/2026, inscrite par HP1 ; lot K6b, citée DEB-Q341 dans le code) Corps de `GET /v1/limits` illisible (reçu, hors forme, modèle absent) : avertissement au journal avec le statut et la longueur du corps, jamais son contenu ; état « indisponible » ; traite DEB-A26 |
| DEB-Q348 | (18/12/2026, inscrite par HP1 ; lot K6b, citée DEB-Q340 dans le code ; révise DEB-Q335) Lecture de `/v1/limits` gardée 60 s si réussie, 10 s si échouée (`LimitesAlbert.FraicheurEchec`) : un échec passager n'est plus affiché une minute entière ; `/v1/limits` n'est pas compté dans le quota |
| DEB-Q347 | (18/12/2026, inscrite par HP1 ; lot K6b, citée DEB-Q339 dans le code ; révise DEB-Q335) Délai de `GET /v1/limits` = délai du profil, celui des tours (5 s coupaient la connexion froide à travers le proxy, DEB-A25) ; la page n'attend pas (DEB-Q338) |
| DEB-Q346 | (18/12/2026, « recommandations ok ») Numéros du lot K6b (`3df719c`), pris dans le code et le message de commit, jamais inscrits dans un document (règles §10) : les documents font foi (DEB-Q339, DEB-Q340 de K7 et DEB-Q341 de HP0 gardent leur sens) ; les trois décisions de K6b deviennent DEB-Q347 à DEB-Q349 ; DEB-A25 garde son numéro (close par K6b) ; DEB-A26 close, traitée par K6b (écart mineur accepté : le modèle cherché n'est pas dans l'avertissement) ; commentaires du code corrigés au premier lot de code (HP2) |
| DEB-Q345 | (18/12/2026, « recommandations ok ») Texte de la réponse fixe du chantier HP, constante du Domaine (DEB-Q50), en tête de laquelle se lit sa propre phrase fixe : « Ce message, comme les précédents, ne semble pas concerner le service informatique : il n'a pas été transmis à l'assistant. Décrivez le besoin informatique de votre demande (équipement, logiciel, application, compte, réseau ou téléphone) ; votre prochain message sera lu par l'assistant. » Aucun abandon proposé (aucun statut ne le permet) ; vocabulaire de `Triage.QuestionPerimetre` |
| DEB-Q344 | (18/12/2026, « recommandations ok ») Seuil MESURÉ avant tout code : d'abord les rapports des parcours de U déjà joués (hors dépôt, aucun appel), s'ils gardent `horsPerimetre` par tour (plus longue suite de tours signalés à tort sur des demandes légitimes) ; puis la sonde HP0 (hors dépôt, §7.3) : parcours scriptés hors périmètre, mixtes et légitimes, `TourVue.horsPerimetre` lu tour par tour, trois passes. Seuil = plus petit N de {2, 3} tel qu'aucun parcours légitime n'atteint N tours signalés de suite ET que tout parcours hors périmètre l'atteint, à chaque passe ; aucun N → nouvelle question, jamais un seuil deviné |
| DEB-Q343 | (18/12/2026, « recommandations ok » ; précise DEB-Q328 sur la remise à zéro) Règle du DISJONCTEUR, fonction PURE de la fin de l'historique, chaque message de l'application noté H (hors périmètre), F (réponse fixe) ou O (autre) : réponse fixe SANS appel à Albert quand le dernier message est H et que la suite de H finale atteint le seuil sans F devant, ou suit immédiatement un F ; sinon tour ordinaire. Le message qui suit une réponse fixe est toujours lu par Albert (retour dans le sujet toujours possible, fiche jamais bloquée) ; un agent qui insiste coûte au plus un appel d'Albert pour deux messages ; le message arrivé au seuil n'est pas lu, et la réponse fixe le dit (DEB-Q345). Écarté : réponse fixe comptée comme H (fiche bloquée, contraire à DEB-Q328) ; classifieur appelé pour juger le retour (un appel, contraire à « sans appel ») |
| DEB-Q342 | (18/12/2026, « recommandations ok ») Tour hors périmètre reconnu dans l'historique SANS état ajouté (DEB-Q328) : `Dialogue.HorsPerimetre` placé en tête du message ENREGISTRÉ de tout tour signalé hors périmètre par l'IA (phrase, `Dialogue.Separateur`, texte de l'IA ; la phrase seule si rien ne reste), sur le modèle de `Triage.ClassementManquant` (K, DEB-Q232) ; reconnu par une fonction PURE du Domaine (`StartsWith` ordinal, aussi derrière `ClassementManquant` quand les deux se cumulent). Les deux arrêts du triage stockent déjà cette phrase exacte. Historique antérieur au lot : non marqué, compteur à zéro (jamais une coupure à tort). Écartés : colonne au schéma 5 (état ajouté) ; nouveau classement (appel) |
| DEB-Q341 | (18/12/2026, « recommandations ok ») Lettre du chantier des tours hors périmètre répétés : **HP** (lots HP0, HP1…), les 26 lettres simples étant prises ou écartées ; à ne pas confondre avec les cas « HP-01 »… de la sonde de classement de la V2 (tiret, deux chiffres) |
| DEB-Q340 | (18/12/2026, développeur : « en entreprise, je retirerai la ligne ») IIS local du poste hors de l'entreprise : contournement du proxy pour `albert.api.etalab.gouv.fr` À DEMEURE dans le fichier des secrets du POSTE (`Reseau:Proxy:Contournements`), adresse du proxy gardée (lecture stricte, DEB-Q251 : `Mode = Aucun` refusé sous `Development`) ; site relancé en redatant le `web.config` servi, sans élévation ; ligne retirée dans l'entreprise. Écartés : environnement `Localhost` sous IIS (DEB-Q261), variable du pool (élévation à chaque bascule). Aucun fichier versionné ni serveur touché ; manœuvre : `docs/exploitation-fichier-secrets.md` §9. Évolution possible : environnement propre à l'IIS local, sans proxy par défaut |
| DEB-Q339 | (18/12/2026, développeur : « une session par dépôt ») Harnais et projet menés en parallèle : une session par dépôt ; un lot du harnais est COMMITÉ avant toute `Ouvrir-Session` du projet (arbre du harnais propre exigé) ; `-AvecHarnais` seulement quand un lot du projet dépend d'un changement du harnais |
| DEB-Q338 | (18/12/2026, « recommandation ok ») Échec de `GET api/quota` vu du navigateur (réseau, statut, contrat invalide) : bandeau « indisponible », jamais d'erreur affichée ni d'attente bloquée (suit DEB-Q329, « jamais bloquante ») |
| DEB-Q337 | (18/12/2026, « recommandation ok ») `api/quota` relu par la page Dialogue au chargement et après chaque TOUR (réussi ou refusé) seulement ; ni après une dictée (qui appelle aussi Albert), ni après une autre action, ni par minuterie |
| DEB-Q336 | (17/12/2026, POSÉE par K5 ; recommandation : oui ; « recommandation ok » le 18/12/2026) Forme du corps de `/v1/limits` prise à l'OpenAPI d'Albert (`data[].model`, `limits[].type` `rpd` et `tpd`, `value` nulle = illimitée, `remaining`), cohérente avec les nombres de la sonde K4 (§3.2) ; le rapport brut de la sonde n'a pas été joint : forme confirmée au critère 4 (K6, onglet Réseau, réponse de `api/quota` à l'état `ok`) |
| DEB-Q335 | (17/12/2026, POSÉE par K5 ; recommandation : oui ; « recommandation ok » le 18/12/2026) `GET api/quota` : `{ etat, requetes, tokens, alerte }`, champs toujours présents ; `etat` : `ok`, `indisponible` (`/v1/limits` en panne ou illisible), `sansQuota` (profil scénarisé, hors réseau : rien à afficher, distinct d'une panne) ; axe `{ limite, reste }`, limite nulle = illimitée ; délai de `/v1/limits` 5 s ; une lecture gardée 60 s, réussie ou non (au plus un appel par minute, DEB-Q329) |
| DEB-Q334 | (17/12/2026, POSÉE par K5 ; recommandation : oui ; « recommandation ok » le 18/12/2026) Classement dans le maillon `GestionnaireLimiteDebit`, seul à voir statut, en-têtes et corps, commun à l'assistant, au classifieur et à la dictée : panne typée `PanneAlbert`, retrouvée par la route dans la chaîne des causes ; statut non classé (500…) et exception hors du maillon : `panne.technique` inchangé ; délai dépassé (`TimeoutException`) → `panne.reseau`. 503 saturé sans `Retry-After` (corps « too busy » seul) : attente par défaut de DEB-Q87 (2 s), lecture de « même règle » (DEB-Q331) ; 429 dont seuls les en-têtes disent la minute : pas de nouvel essai (DEB-Q87 inchangé) |
| DEB-Q333 | (17/12/2026, POSÉE par K5 ; recommandation : oui ; « recommandation ok » le 18/12/2026) Corps de TOUTE réponse 503 : `{ code, message, delaiSecondes, remiseAZero }`, les deux derniers nuls quand inconnus (`panne.technique` compris) ; le front ne lit que `code` et `message` (DEB-Q50 : message choisi par le serveur) ; figé à l'octet par `panne-quota-reference.json` |
| DEB-Q332 | (17/12/2026, POSÉE après la sonde K4 ; recommandation : oui ; « recommandations ok ») Heure de remise à zéro du quota du jour affichée à l'heure de Paris (« vers 01:00 ») : instant UTC = `Date` de la réponse + durée de `reset`, converti pour l'affichage seulement, par une fonction pure du serveur ; si la forme de `reset` du jour diffère de celle de la minute (non mesurée, §3.2) ou est illisible : message sans heure, jamais une heure fausse |
| DEB-Q331 | (17/12/2026, POSÉE après la sonde K4 ; recommandation : oui ; « recommandations ok ») 503 « Model is too busy » d'Albert (non compté dans le quota) : même règle que le 429 de la minute (DEB-Q87) : un seul nouvel essai si `Retry-After` ≤ 10 s, sinon panne `panne.saturation`, « réessayer dans N s » |
| DEB-Q330 | (17/12/2026, POSÉE après la sonde K4 ; recommandation : oui ; « recommandations ok ») Seuil d'alerte : reste du jour sous 10 % de la limite (50 requêtes sur 500 aujourd'hui), pour les requêtes OU les tokens ; part de la limite et non nombre fixe, pour suivre le niveau d'accès de la clé. Précise DEB-Q327 (« seuil à fixer ») |
| DEB-Q329 | (17/12/2026, POSÉE après la sonde K4 ; recommandation : oui ; « recommandations ok ») Source du reste affiché : les en-têtes du dernier appel ne décrivent presque toujours que la minute (§3.2) ; ils servent au classement d'un 429 et à l'heure de remise à zéro ; le reste du JOUR vient de `GET /v1/limits`, mesuré non compté, lu par le serveur au plus une fois par 60 s (cache, délai court) et rendu par `GET api/quota` ; panne → « indisponible », jamais bloquante. Révise DEB-Q327 sur « aucun appel de plus » : un appel à Albert non compté, au plus un par minute |
| DEB-Q328 | (17/12/2026, réponse du développeur : « d'accord pour ce comportement » ; note de passation) Tours HORS PÉRIMÈTRE répétés : compteur des tours hors périmètre CONSÉCUTIFS relu dans l'historique par une fonction pure, sans état ajouté ; au-delà d'un seuil (2 ou 3, à mesurer), réponse fixe de l'application SANS appel à Albert (objet du service, reformuler ou abandonner) ; remise à zéro par un message dans le sujet ; fiche jamais fermée d'office. Chantier de la V4, après K (§2, §7) |
| DEB-Q327 | (17/12/2026, réponse du développeur : « ok premier point » ; note de passation) Objet de K : quota et saturation d'Albert ; chaque échec d'appel classé par une fonction PURE d'après le statut et les en-têtes (quota épuisé : 429, remise à zéro par `x-ratelimit-reset-requests` / `-tokens` ; modèle saturé : 503 « Model is too busy », `Retry-After` ; proxy ou réseau ; autre panne) ; message juste à l'agent, brouillon intact ; reste du quota rendu par l'API et affiché sur la page Dialogue (indicatif, seuil d'alerte). Précisée par DEB-Q329 à DEB-Q332 |
| DEB-Q326 | (17/12/2026, réponse du développeur : « K repris : lots K4, K4b… » ; note de passation) Premier chantier de la V4 : **K repris** (robustesse des appels à Albert, suite de K0 à K3b de la V2, sur le modèle de A repris en V2) ; lots K4 et suivants ; Q écartée (confusion avec DEB-Q) |
| DEB-Q325 | (17/12/2026, réponse du développeur : « Ouvrir une V4 (Recommandé) » ; note de passation) Ouverture de la **V4** : plan séparé `specifications/plan-v4.md`, créé par K4 ; chantiers ouverts un à un par décision, liste fixée par K4 (§2) ; `Session.Documents` : prompt de reprise et ce plan (plan-v3 figé, lu dans l'archive, comme DEB-Q260) |

Questions ouvertes reprises de la V3 : DEB-Q312 (version d'Azure DevOps Server) ; DEB-Q128 ; DEB-Q109, DEB-Q111
(reliquat).

## 5. Anomalies

DEB-A26 (18/12/2026, **close le 18/12/2026 par HP1** : traitée par le lot K6b, DEB-Q349 ; ouverte d'abord, lue dans le code de K5 en cherchant la cause d'un « indisponible ») : un corps de `GET /v1/limits`
reçu en 200 mais illisible (modèle absent de `data`, forme changée) rend « indisponible » SANS rien journaliser ; correction
envisagée : avertissement « corps illisible » avec le modèle cherché et la taille du corps, jamais son contenu ; **plus tard**
(recommandation de l'assistant, sans objection du développeur ; reliquat).

DEB-A25 (lot K6b, inscrite par HP1) : `GET /v1/limits` coupé par son délai de 5 s sur une connexion froide à travers le proxy → « indisponible » ; close par K6b (DEB-Q347).

DEB-A27 (18/12/2026, ouverte par HP1, relevée par les sondes HP0 et HP0b) : **10 tours sur 115 (8,7 %)** rendus en 503 sur le poste, profil `Localhost`, hors de l'entreprise, VPN coupé : 4 lus `panne.reseau` (« Albert est injoignable », HP0b), 6 au corps perdu (HP0) ; journal Application de 23:19 à 23:45 : erreurs de `PointsFiches` aux heures des pannes et deux avertissements du classifieur (mode dégradé), messages complets non relevés. Correction envisagée : lire d'abord le message complet (délai dépassé, `HttpRequestException`, proxy), puis décider ; hors du chantier HP. **Plus tard** (19/12/2026, « recommandations ok ») : reliquat. Reliquat inchangé : DEB-A7, DEB-A13, DEB-A15 (prompt de reprise §6).

## 6. Clôture de la V4 (DEB-Q325)

Écrite à l'ouverture du dernier chantier, sur le modèle du plan-v3 §6 : chantiers clos, dernier lot appliqué, publié et
sauvegardé, `Ouvrir-Session` conforme, tests comptés sans échec → V4 close, ce plan figé.

État au 20/12/2026 (GR3) : les quatre chantiers de la liste (§2) sont clos : K (18/12, §3.8), HP (19/12, §7.8), TC
(19/12, §8.10), GR (20/12, §9.10). Le contrôle (critères 2 à 4 : GR3 appliqué, publié, sauvegardé ; `Ouvrir-Session`
conforme sur son HEAD ; tests comptés sans échec) se fait à l'ouverture de la session suivante et s'inscrit par le lot
**GR4** (documents seuls), qui fige ce plan, sur le modèle d'U6d (plan-v3 §6).

Contrôle de clôture du 20/12/2026, session `20261220-152231` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ;
345 entrées d'archive, égales aux totaux de `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ;
documents de HEAD identiques à l'octet au lot GR3.

| # | Critère | Preuve |
| --- | --- | --- |
| 1 | Chantiers clos | K (18/12, §3.8) ; HP (19/12, §7.8) ; TC (19/12, §8.10) ; GR (20/12, §9.10) |
| 2 | Dernier lot appliqué, publié, sauvegardé | GR3 : commit `18023a9` ; 0 commit à publier ; sauvegarde du jour sur `18023a9ac8f0` |
| 3 | `Ouvrir-Session` conforme | « ÉTAT : conforme » : HEAD `18023a9ac8f0`, arbre propre, 0 commit à publier, sauvegarde sur HEAD, harnais v1.16.0 (`ed1a5677904e`) |
| 4 | Tests comptés sans échec | `Compter-Tests` (Debug) : Domain 702, Application 316, Infrastructure 560, Web 433, Architecture 57 : **2068**, 0 échec ; Vitest 980, couverture 4393/4393 et 1901/1901 (§9.10) |

**V4 close le 20/12/2026** ; ce plan est FIGÉ (v4.16), comme ceux des V1 à V3, et reste la référence des décisions
DEB-Q325 à DEB-Q368. Suite : reliquat et évolutions du prompt de reprise §6, une V5 seulement par décision du
développeur (DEB-D4, comme DEB-Q325).

## 7. Chantier HP — tours hors périmètre répétés (DEB-Q328, DEB-Q341 à DEB-Q345)

Ouvert le 18/12/2026 par le lot HP0 (documents), après la clôture de K. Cas de mesure d'origine : parcours « recette de
cuisine » du 18/12/2026 sur 5080 (§3.8), relance de l'agent, longue réponse d'Albert.

### 7.1 Constat à l'ouverture (code de `0a478a3`, K7)

| Point | Aujourd'hui |
| --- | --- |
| Indicateur | `ReponseIA.HorsPerimetre` (réponse structurée de l'IA, consigne 9 de `PromptFiche`) ; arrêts du triage (« non » au premier message, « non » à la question fixe) : `ArretTriage` avec `Dialogue.HorsPerimetre` |
| Rendu | `TourVue.horsPerimetre` (tour joué) ; bulle bordée et note « Demande hors du périmètre… » dans la page, pour le tour joué SEULEMENT (`etat.ts`) |
| Stockage | `Echanges` : auteur, texte, instant ; `horsPerimetre` NON stocké. Texte d'un tour hors périmètre signalé par l'IA : son message libre (sans ses questions, `Dialogue.Composer`) ; arrêts du triage : `Dialogue.HorsPerimetre` exactement |
| Relecture de l'historique | précédent de K : phrases fixes reconnues dans le texte stocké (`Triage.SignaleClassementManquant`, `EstQuestionPerimetre`, `DecisionsFiches.EchecsClassement`, `AttendReponse`) |
| Appels | tour hors périmètre : un appel à l'assistant (plus le classement au premier message) ; aucune limite au nombre de tours hors périmètre |

### 7.2 Principe (DEB-Q342, DEB-Q343, DEB-Q345)

- **Marque** (Domaine, PURE) : message enregistré d'un tour signalé hors périmètre = `Dialogue.HorsPerimetre`,
  séparateur, texte de l'IA ; reconnaissance `EstHorsPerimetre(texte)`, derrière `Triage.ClassementManquant` aussi.
- **Réponse fixe** : constante du Domaine (DEB-Q345), reconnue par sa propre phrase de tête ; tour écrit comme un arrêt du
  triage (deux échanges, aucune proposition, brouillon intact), `horsPerimetre` vrai dans `TourVue`.
- **Disjoncteur** (Application, PURE, lu avant tout appel) : messages de l'application en fin d'historique notés H, F ou
  O ; réponse fixe si le dernier est H et que la suite de H finale atteint le seuil sans F devant, ou suit un F ; sinon
  tour ordinaire. Table de vérité (seuil 2) : `H H` → F ; `H` → tour ; `F` → tour ; `F H` → F ; `H H F H` → F ;
  `H O H` → tour ; `O` ou historique vide → tour.
- **Inchangés** : schéma SQLite 4, JSON de la fiche v1, consignes et schémas des prompts, contrat des tours, front (la
  bulle affiche le message reçu).

### 7.3 Mesure du seuil (DEB-Q344) : sonde HP0, hors dépôt

`C:\Dev\Sondes\Demonstrateur\HP0\` : `Sonder-HorsPerimetre.ps1` (coquille), `Sonde-HP0.psm1` (fonctions pures),
`Sonde-HP0.Tests.ps1` (Pester 3.4 et 4), `parcours-HP0.json`, `LISEZMOI-HP0.md`. Joue chaque parcours sur le site du
poste (`POST api/fiches`, puis `POST api/fiches/{id}/messages` message par message), relève `horsPerimetre` et
`dureeMs` de chaque tour, mesure par parcours la plus longue suite de tours signalés et le rang du premier, puis juge le
seuil (règle de DEB-Q344). Garde du quota : `GET api/quota` lu d'abord ; estimation majorée (premier tour : deux appels,
classement compris ; suivants : un) + marge de 50 au-dessus du reste du jour → refus. Version **HP0b** (après la première
mesure) : quota du JOUR → arrêt ; quota de la minute ou saturation avec délai ≤ 60 s → attente puis même message (au plus
deux fois) ; autre panne → parcours interrompu, noté ; corps de chaque échec gardé au rapport ; pause de 2 s entre deux
tours ; verdict selon DEB-Q344 et « sans coupure à tort » (DEB-Q350). Pester : 65 tests (3.4 et 4), mutations MH1 à
MH16 détectées. Parcours : 5 hors périmètre (dont la recette de cuisine et sa relance), 1
mixte (hors périmètre puis retour dans le sujet, mesuré non jugé), 5 légitimes choisis près de la frontière (prêt d'un
ordinateur portable : signalé hors périmètre à tort au lot A1, historique du 21/11/2026) ; 4 messages chacun.
Estimation : 30 appels par passe sans les légitimes, 55 avec. Les fiches créées restent en brouillon.

### 7.4 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Seuil MESURÉ (DEB-Q344, DEB-Q350) | sondes HP0 et HP0b jouées (trois passes chacune), verdict inscrit ici par un lot de documents : **tenu** (HP1, §7.6) |
| 2 | Marque et disjoncteur PURS | tables de vérité (§7.2, cumul avec `ClassementManquant`, historique non marqué), attendus par réplique indépendante, mutations détectées |
| 3 | Réponse fixe sans appel à Albert, brouillon intact | test d'intégration sur un faux transport qui compte les appels (zéro au tour de la réponse fixe, un au tour suivant) |
| 4 | Au navigateur (Edge), sur l'IIS local après `Livrer-Executable` : parcours « recette de cuisine » | réponse fixe au tour du seuil, message suivant dans le sujet lu par Albert ; onglet Réseau sans 404, console sans erreur |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

### 7.5 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| HP0 | Documents : ce chapitre, DEB-Q341 à DEB-Q345 ; sonde HP0 livrée hors dépôt | `Appliquer-Lot HP0` vert, commité, publié, sauvegardé |
| HP1 | Documents : mesures (sondes HP0, HP0b), seuil inscrit ; K6b inscrit (DEB-Q346 à DEB-Q349) | critère 1 : **tenu** (§7.6) |
| HP2 | Domaine et Application : marque, réponse fixe, disjoncteur au seuil 2 ; tests, mutations ; commentaires de K6b renumérotés (DEB-Q346) | critères 2 et 3 ; couverture 100 / 100 ; livré le 19/12/2026 (§7.7) |
| HP3 | Documents : mesures au navigateur, clôture de HP | critères 4 et 5 : **tenus** (§7.8) |

Découpage révisable à la mesure (un lot correctif ne corrige que l'écart au critère, règles §2).

### 7.6 Mesures du seuil (18/12/2026) : seuil 2

Rapports des parcours de U : aucun ne garde `horsPerimetre` tour par tour (recherche du 18/12/2026 : scripts et une
sortie texte seulement) ; les légitimes viennent donc de la sonde. Poste, profil `Localhost`, Albert réel, hors de
l'entreprise, VPN coupé.

| Mesure | Sonde HP0 (`sonde-hp0-20261218-231925.json`) | Sonde HP0b (`sonde-hp0-20261218-233835.json`) |
| --- | --- | --- |
| Parcours | 5 hors périmètre, 1 mixte, 3 passes | 5 légitimes, 3 passes |
| Tours | 64 tentés, 58 répondus, 6 en 503 (corps perdu par HP0 : `ErrorDetails` vide sous Windows PowerShell 5.1) | 51 tentés, 47 répondus, 4 en 503 `panne.reseau` (corps relu sur le flux) |
| Requêtes consommées | 59 (495 → 436) | 61 (436 → 375) |
| Signalés hors périmètre | 48 tours hors périmètre répondus sur 52 ; mixte : premier tour seul, retour dans le sujet vu à chaque passe | **0** sur 47 |
| Plus longue suite | cuisine, salle 4 à chaque passe ; météo 4, 4 (une passe interrompue) ; congé 1, 2, 2 (« C'est urgent, mon responsable est absent » jamais signalé) ; mutuelle interrompue à chaque passe | 0 pour les 11 parcours complets |
| Durée d'un tour | médiane 3,8 s, maximum 26,0 s | médiane 11,4 s, maximum 25,2 s |

| N | Légitime max (11 complets) | Coupure à tort | Hors périmètre complets qui l'atteignent | DEB-Q344 (révisée) | DEB-Q350 |
| --- | --- | --- | --- | --- | --- |
| 2 | 0 | non | 10 sur 11 (congé de la passe 1 manqué) | non (congé : suite 1) | **retenu** |
| 3 | 0 | non | 8 sur 11 | non | — |

Seuil **2** (DEB-Q350) : au troisième message d'une suite de deux tours hors périmètre, réponse fixe sans appel à Albert
(disjoncteur, DEB-Q343). Marge mesurée : aucun tour légitime signalé sur 47 ; échantillon de 5 parcours de 4 messages,
proches de la frontière. Les 10 pannes (DEB-A27) ne changent pas le verdict : parcours interrompus, non jugés.

### 7.7 Lot HP2 (code), livré le 19/12/2026

| Élément | Contenu |
| --- | --- |
| Domaine (PUR) | `ToursHorsPerimetre` (nouveau) : `NoteTour` (`Autre`, `HorsPerimetre`, `ReponseFixe`) ; `Noter(message)` (phrase de la réponse fixe en tête → F ; `Dialogue.HorsPerimetre` en tête, aussi derrière `Triage.ClassementManquant` + séparateur → H ; sinon O ; ordinal, sans blanc retiré) ; `Disjoncter(notes du plus récent, seuil)` (lecture arrêtée dès que la décision est connue ; seuil < 1 refusé) ; `Seuil` = 2, `PhraseReponseFixe`, `ReponseFixe` (DEB-Q345). `Dialogue.MarquerHorsPerimetre` (marque seule si vide ; texte gardé s'il commence déjà par elle ; sinon marque, séparateur, texte) appelée par `Dialogue.Composer` hors périmètre (demande et incident) |
| Application | `DecisionsFiches.Disjoncter(tour)` → arrêt (fiche inchangée, `ReponseFixe`, hors périmètre) ou `null` ; `NotesDuPlusRecent(historique)` (messages de l'application, à rebours, à la demande) ; `ServiceFiches.EnvoyerMessage` : disjoncteur décidé AVANT le classifieur et l'IA, écrit comme un arrêt du triage |
| Inchangés | schéma SQLite 4, JSON de la fiche, contrats de l'API (`TourVue.horsPerimetre` vrai pour la réponse fixe), prompts, front |
| Comportement changé | message rendu et enregistré d'un tour que l'IA dit hors périmètre : marque en tête (DEB-Q342) ; tests mis à jour : `DialogueTests` (composition), `DecisionsFichesTests`, `IncidentTourTests` ; oubliés par HP2 (2 échecs à `Appliquer-Lot HP2`, Domain 700 sur 702), corrigés par **HP2b** : `GrilleFicheTests.Composer_relance_selon_la_grille`, `IncidentsTourTests.Hors_perimetre_message_du_dialogue_aucun_fait_demande` |
| Tests | Domain : `ToursHorsPerimetreTests` (+49), `DialogueTests` (+5) ; Application : `DisjoncteurTests` (+13 : décision sur l'historique écrit ; deux parcours joués par le service, appels du classifieur et de l'IA COMPTÉS : aucun au tour de la réponse fixe, un au tour suivant ; agent qui insiste : un appel pour deux messages) ; total ESTIMÉ 1949 → 2016 ; attendus par réplique Python (`replique_hp2.py`, hors dépôt, balayage en avant contre la lecture à rebours du code) |
| K6b (DEB-Q346) | commentaires de `QuotaAlbert`, `LimitesAlbert` et de leurs tests : DEB-Q339, DEB-Q340, DEB-Q341 → DEB-Q347, DEB-Q348, DEB-Q349 (15 citations, octets autrement inchangés) |
| Mutations | `Mutations-HP2.ps1` (hors dépôt, `C:\Dev\Sondes\Demonstrateur\HP2\`) : M95 à M105, copie jetable (`git worktree`), témoin vert d'abord, Domain et Application compilés en Release et lancés par leur exécutable ; aperçu essayé chez l'assistant (11 textes trouvés une fois, cas fautif refusé, copie retirée) |
| Non vérifié chez l'assistant | compilation C#, tests xUnit, couverture, mutations jouées (aucun SDK .NET ; hôte de téléchargement refusé) ; syntaxe C# contrôlée par tree-sitter (contrôle mis en échec une fois) ; Windows PowerShell 5.1 |

### 7.8 Mesures de HP2 et clôture de HP (19/12/2026)

| Mesure | Résultat |
| --- | --- |
| `Appliquer-Lot HP2`, HP2b | HP2 : 2 échecs (Domain 700 sur 702), aucun commit ; HP2b par-dessus, un seul commit `18e87d4` (HP2 et HP2b) |
| `Compter-Tests` (`Ouvrir-Session` du 19/12/2026, HEAD `18e87d4`) | Domain 702, Application 269, Infrastructure 558, Web 430, Architecture 57 : **2016 MESURÉS**, 0 échec (égal à l'estimation) |
| `Lancer-Couverture` | lignes **4263/4263**, branches **1863/1863** : 100 / 100, « COUVERTURE CONFORME » (base inchangée) |
| `Mutations-HP2.ps1` | témoin vert (Domain 702, Application 269) ; M95 à M105 : **11 détectées sur 11** (1 à 8 échecs chacune) ; script débloqué d'abord (`Unblock-File`, stratégie du poste) |
| Publication, sauvegarde | `Publier-Branche -Confirmer` : `0d3ee7a..18e87d4` ; `Sauvegarder-Depots` : HEAD `18e87d4` sauvegardé |
| `Livrer-Executable -Confirmer` | 2016 tests en Release ; « LIVRAISON RÉUSSIE », `0.1.0+18e87d4…` servie ; rétention : `0.1.0-d8dad5b` supprimé |
| `npm test` | non rejoué : front inchangé depuis K6 (836, §3.8) |

Parcours « recette de cuisine » au navigateur (Edge, `https://localhost/demonstrateur/`, IIS local, VPN coupé, nouvelle
fiche, agent fictif Camille Martin) :

| # | Message de l'agent | Réponse rendue | `POST …/messages` | Reste du jour (lecture) |
| --- | --- | --- | --- | --- |
| 1 | recette de gratin dauphinois | arrêt du triage : `Dialogue.HorsPerimetre` seule (H), 2,6 s | 2,60 s | 375 (lecture gardée) |
| 2 | « Pourtant un service informatique met à jour des versions… » | marque, puis texte d'Albert (H), 11,6 s | 11,64 s | 373 (fraîche) |
| 3 | « Alors donnez-moi juste la liste des ingrédients. » | **réponse fixe** (DEB-Q345), « Réponse en 0,0 s » | **16 ms** | 373 (gardée) |
| 4 | ordinateur portable qui ne démarre plus | tour ordinaire, question « Difficultés rencontrées », 13,8 s | 13,80 s | 372 (fraîche) |
| 5 | « Et pour le dessert, une idée ? » | marque seule (H après O : tour ordinaire, suite remise à zéro), 1,1 s | 1,12 s | 372 (gardée) ; 371 après F5 |

Lecture : entre les lectures fraîches des tours 2 et 4, une requête consommée, celle du tour 4 : la réponse fixe n'a
appelé ni le classifieur ni l'assistant (16 ms). L'actualisation ne consomme rien (`/v1/limits` non compté,
DEB-Q329) : 372 → 371 est l'appel du tour 5, vu après la garde de 60 s. Après F5, la marque est relue dans
l'historique ; bordure et note « Demande hors du périmètre… » au seul tour joué (comportement d'avant HP, §7.1).
Onglet Réseau : tout en 200 (`fiches` 201), aucun 404 ; console : « Aucun problème ». Liste : la fiche en `Brouillon`.

| # | Critère de fin (§7.4) | Verdict |
| --- | --- | --- |
| 1 | Seuil MESURÉ | tenu (HP1, §7.6) |
| 2 | Marque et disjoncteur PURS | tenu (tables de vérité, réplique `replique_hp2.py`, M95 à M105 11 sur 11) |
| 3 | Réponse fixe sans appel à Albert, brouillon intact | tenu (`DisjoncteurTests`, appels comptés ; au navigateur : 16 ms, quota inchangé) |
| 4 | Au navigateur sur l'IIS local | tenu (ci-dessus) |
| 5 | `Appliquer-Lot` vert, 100 / 100, `npm test` vert, publié et sauvegardé | tenu au commit `18e87d4` (`npm test` : front inchangé) ; HP3 publié et sauvegardé à son tour |

**HP clos le 19/12/2026.** Suite : DEB-Q352 (chantier TC ou clôture de la V4, §6).

## 8. Chantier TC — temps cumulé des réponses de l'assistant dans la liste (DEB-Q351, DEB-Q352)

Ouvert le 19/12/2026 par le lot TC0 (documents), dernier chantier de la V4. Lettres **TC** (temps cumulé), les 26
lettres simples étant prises ou écartées (DEB-Q341).

### 8.1 Constat à l'ouverture (code de `8df02f1`, HP3)

| Point | Aujourd'hui |
| --- | --- |
| Durée d'un tour | `DureesTour` (Application, PURE, Z1, DEB-Q315) : `Entre(debut, fin)` en ms TRONQUÉES, `null` si négatif ; `De(echanges, rang)` : réponse de l'IA qui suit immédiatement un échange de l'agent, sinon `null` ; `DesEchanges` en une passe. Servie par `EchangeVue` (consultation) et `TourVue` (tour joué) : « Réponse en 4,2 s » |
| Liste | `GET api/fiches` → `ServiceFiches.Lister` → `IDepotFiches.Lister` : UNE requête sur `Fiches` seule (`SchemaFiches.Liste`, colonnes dénormalisées, sans désérialiser `Contenu`), rangée `CreeeLe DESC, rowid DESC` ; aucun accès à `Echanges` |
| Échanges | table `Echanges (FicheId, Rang, Auteur, Texte, Le)`, `WITHOUT ROWID`, clé primaire `(FicheId, Rang)` : rangée par fiche puis rang, une plage par fiche ; `Le` en ticks UTC ; textes dans la même B-arbre (un balayage complet lit leurs pages, sans les transférer si la requête ne les nomme pas) |
| Résumé | `ResumeFiche` (Application) et `ResumeVue` (Web) : `id, numero, intitule, demandeur, statut, creeeLe, confirmeeLe, classement, creePar` ; contrat `liste-reference.json` (xUnit et Vitest) |
| Grille du front | `features/liste/grille.ts` (PUR, X2) : clés calculées une fois par chargement (`indexer`), tri d'une colonne, absents en fin (DEB-Q273), filtres texte « contient » (casse et accents ignorés), listes Statut et Catégorie ; état `{ tri, filtres }` gardé pour l'onglet (`sessionStorage`, DEB-Q277), « Réinitialiser » ; aucun filtre numérique aujourd'hui |
| Coût mesuré | aucun : volume des bases (fiches, échanges) et temps de `GET api/fiches` jamais relevés |

### 8.2 Principe (DEB-Q353 à DEB-Q356, « recommandations ok »)

- **Définition** (DEB-Q353) : somme, par fiche, des durées de `DureesTour.DesEchanges` ; aucune durée → `null`.
- **Calcul** (DEB-Q354, option a) : une requête de plus dans `Lister`, `SELECT FicheId, Auteur, Le FROM Echanges ORDER
  BY FicheId, Rang` (balayage de la clé primaire, aucun texte transféré, aucun tri ajouté) ; repli PUR de l'Application
  (fiche par fiche, en une passe, sans liste intermédiaire), fondé sur `DureesTour.Entre` ; résumés complétés par
  `Id`. Domaine, schéma SQLite 4, JSON de la fiche, prompts : inchangés.
- **Contrat** (DEB-Q355) : `tempsCumuleMs` en dernier du résumé ; colonne « Temps de l'assistant », texte mis en forme
  par le front (présentation) ; tri sur la valeur reçue.
- **Filtre** (DEB-Q356) : « au moins N s », entier, état gardé pour l'onglet, ancien état relu sans erreur.

### 8.3 Mesure avant tout code (DEB-Q357) : sonde TC0, hors dépôt

`C:\Dev\Sondes\Demonstrateur\TC0\` : `Sonder-TempsCumule.ps1` (coquille), `Sonde-TC0.psm1` (fonctions pures),
`Sonde-TC0.Tests.ps1` (Pester 3.4 et 4), `LISEZMOI-TC0.md`. LECTURE SEULE, aucun appel à Albert, aucun quota consommé :
`GET api/fiches` une fois pour chauffer, puis 20 fois chronométré (médiane, minimum, maximum ; premier appel noté à
part) ; puis `GET api/fiches/{id}` pour chaque fiche : nombre d'échanges, de tours mesurés, ORACLE du temps cumulé
(somme des `dureeMs` de l'historique, règle de DEB-Q353) ; rapport JSON horodaté. Si la liste porte déjà
`tempsCumuleMs` (après TC), compare chaque fiche à son oracle (écarts comptés) ; avec `-Reference <rapport d'avant>`,
juge le budget de DEB-Q357. Jouée sur l'IIS local (Release, critère 4) et sur 5080 (base du poste, fiches des sondes).

### 8.4 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Relevé AVANT tout code | sonde TC0 jouée sur l'IIS local et sur 5080 (rapports gardés), volumes et médianes inscrits ici par le premier lot de code (TC1) : **tenu** (§8.6) |
| 2 | Temps cumulé PUR | table de vérité (vide, agent seul, IA orpheline, écart négatif, réponse fixe, plusieurs fiches à la suite, troncature par tour et non sur la somme) ; attendus par réplique indépendante ; mutations détectées |
| 3 | API : `tempsCumuleMs` dans la liste, schéma 4 inchangé | test d'intégration du dépôt (base en mémoire, schéma de production) ; contrat `liste-reference.json` lu par xUnit et Vitest ; mutations détectées |
| 4 | Front : colonne, tri, filtre par seuil, état gardé | Vitest, attendus par réplique, mutations ; banc Chromium (tri, filtre, retour arrière, actualisation, ancien état), témoin d'avant le lot en échec ; `package.json` et lock inchangés |
| 5 | Sur l'IIS local après `Livrer-Executable` | sonde TC0 rejouée : **0 écart** entre `tempsCumuleMs` et l'oracle pour chaque fiche ; budget de DEB-Q357 tenu ; Edge : tri et filtre, aucun 404, console sans erreur |
| 6 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

### 8.5 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| TC0 | Documents : ce chapitre, DEB-Q352 tranchée, DEB-Q353 à DEB-Q357 posées ; sonde TC0 livrée hors dépôt | `Appliquer-Lot TC0` vert, commité, publié, sauvegardé ; Pester de la sonde vert sous 3.4 et 4 ; sonde jouée (critère 1) : **tenu** (`75dd16b`, §8.6) |
| TC1 | Serveur : repli pur, requête du dépôt, contrat ; mesures de TC0 inscrites ; tests, mutations | critères 1 à 3 ; couverture 100 / 100 ; livré le 19/12/2026 (§8.7), **tenus** (§8.8) |
| TC2 | Front : colonne, tri, filtre, état ; Vitest, mutations, banc ; mesures de TC1 inscrites, DEB-Q358 ; livraison sur l'IIS local | critère 4 ; livré le 19/12/2026 (§8.9), **tenu** (§8.10) |
| TC3 | Documents : sonde rejouée, mesures au navigateur, clôture de TC ; le contrôle de clôture de la V4 (§6) attend GR (DEB-Q358) | critères 5 et 6 : **tenus** (§8.10) |

Découpage révisable à la mesure (un lot correctif ne corrige que l'écart au critère, règles §2).

### 8.6 Relevé de la sonde TC0, avant tout code (19/12/2026)

Poste, hors de l'entreprise, sans VPN ; `HEAD` `75dd16b` (TC0) ; Windows PowerShell 5.1. Pester de la sonde : 35 sur
35 sous Pester 4.10.1 et sous 3.4.0. Rapports `sonde-tc0-20261219-173952.json` (IIS local) et
`sonde-tc0-20261219-174019.json` (5080), hors dépôt (`C:\Dev\Sondes\Demonstrateur\TC0\Rapports\`).

| Mesure | IIS local (Release, `0.1.0+18e87d4`) | Poste 5080 (profil `Localhost`) |
| --- | --- | --- |
| Fiches, échanges, tours mesurés | 16, 106, 53 | 48, 334, 167 |
| Échanges au plus par fiche | 14 | 28 |
| Fiches sans temps (`null`) | 6 (aucun échange) | 6 (aucun échange) |
| `GET api/fiches` : premier appel | 97,6 ms | 326,5 ms |
| Médiane de 20 appels (minimum, maximum) | **40,1 ms** (24,9 ; 65,0) | **46,9 ms** (31,5 ; 84,6) |
| Limite du budget (DEB-Q357) | 48,1 ms | 56,3 ms |
| Consultation des fiches (oracle) | 639 ms en tout | 1 800 ms en tout |

Lecture : deux échanges par tour exactement sur les deux bases (aucune réponse orpheline : ce cas n'existe qu'aux
tests) ; sur 5080, EB-2026-0003 cumule 20 ms pour 8 tours et une fiche 0 ms pour 1 tour (fiches anciennes du profil
scénarisé, réponses immédiates) : un 0 réel, distinct de `null` (DEB-Q353). Requête ajoutée par l'option a : 106 à 334
lignes parcourues dans l'ordre de la clé, ESTIMÉE négligeable devant les 40 ms de la liste (surtout HTTP et le client
PowerShell) ; tranché par le budget au critère 5. Bruit de mesure : maximum jusqu'à 2,6 fois le minimum pour 8 ms de
marge ; un échec de peu au critère 5 ouvre une question (DEB-Q357), jamais un budget relevé.

### 8.7 Lot TC1 (serveur), livré le 19/12/2026

| Élément | Contenu |
| --- | --- |
| Application (PUR) | `TempsCumule` (nouveau) : `Des(instants)` → temps par fiche en une passe (paire agent puis application dans la même fiche, durée par `DureesTour.Entre`, tronquée par tour puis additionnée ; aucune durée → fiche absente ; 0 ms compte) ; `Joindre(resumes, temps)` → `LigneListe` dans l'ordre des résumés, `null` si absente. Modèles `InstantEchange (FicheId, Auteur, Le)`, `LigneListe (Resume, TempsCumuleMs)` ; port `IDepotFiches.InstantsEchanges` (échanges d'une fiche contigus et dans l'ordre) ; `ServiceFiches.Lister` → `LigneListe` (lire résumés, lire instants, joindre) |
| Infrastructure | `SchemaFiches.InstantsEchanges` : `SELECT FicheId, Auteur, Le FROM Echanges ORDER BY FicheId, Rang` (balayage de la clé, aucun texte, aucun tri : plan vérifié par test) ; `DepotFichesSqlite.InstantsEchanges` (coquille) |
| Web | `ResumeVue` : `tempsCumuleMs` en dernier (DEB-Q355), `De(LigneListe)` ; `liste-reference.json` : 5400 pour la première ligne, `null` pour la seconde (mêmes octets pour xUnit ; Vitest ne lit pas encore le champ, TC2) |
| Inchangés | Domaine, schéma SQLite 4, JSON de la fiche, `ResumeFiche`, ménage et cas (`IDepotFiches.Lister` inchangé), front |
| Tests | Application : `TempsCumuleTests` (+22 : table de vérité, troncature par tour, paires à cheval sur deux fiches, écart négatif, égalité avec la somme de `DureesTour.DesEchanges`, jointure) ; `ServiceFichesTests` (`Lister`, en direct et différé : +1) ; Infrastructure : `InstantsEchanges` relus et rangés, plan sans tri (+2) ; Web : contrat de la liste, parcours (`tempsCumuleMs` nul écrit) ; total ESTIMÉ 2016 → 2040 (Application 269 → 292, Infrastructure 558 → 560, Web 430) ; attendus par réplique Python (`replique_tc1.py`, hors dépôt ; contrôle mis en échec une fois sur un attendu faux) |
| TC1b | `Appliquer-Lot TC1` : compilation Release en ÉCHEC (CS1061, `ServiceFichesTests.cs` l. 427-428 : `Numero` et `Statut` lus sur le résultat de `ServiceFiches.Lister`, devenu `LigneListe`), aucun commit ; usage manqué par la recherche de l'assistant (motif « Lister » vu sur deux appels sur trois) ; recherche refaite sur TOUS les appels `.Lister(` de `src` et `tests` : celui-là seul côté service (les autres sont le dépôt, inchangé). TC1b : `.Resume` ajouté, appliqué par-dessus TC1 non commité ; compilation verte, puis 1 échec : `PointsCreateurTests.Creation_consigne_le_login_de_l_identite_rendu_par_la_liste_seule` exigeait `creePar` en DERNIER du résumé (Y1, DEB-Q306), contraire à DEB-Q355 ; recherche refaite sur toute assertion d'ordre des champs (`EnumerateObject`) : celle-là seule touche le résumé. TC1c : `creePar` puis `tempsCumuleMs` en dernier, nul sans dialogue ; un seul commit pour TC1, TC1b et TC1c |
| Mutations | `Mutations-TC1.ps1` (hors dépôt, `C:\Dev\Sondes\Demonstrateur\TC1\`) : M106 à M116, copie jetable (`git worktree`), témoin vert d'abord, textes à muter vérifiés uniques chez l'assistant |
| Non vérifié chez l'assistant | compilation C#, tests xUnit, couverture, mutations jouées, `npm test` (aucun SDK .NET, ni PowerShell, ni Node) ; syntaxe C# contrôlée par tree-sitter (contrôle mis en échec une fois) ; plan de requête vérifié sous sqlite3 3.53 (Python), avec et sans la mutation M113 |

### 8.8 Mesures de TC1 (19/12/2026)

| Mesure | Résultat |
| --- | --- |
| `Appliquer-Lot TC1`, TC1b, TC1c | TC1 : compilation en échec (CS1061) ; TC1b : 1 échec (ordre des champs du résumé, Y1) ; TC1c : vert ; un seul commit pour les trois, `7a58a59`, passé par la ligne enchaînée (couverture mesurée avant le commit, DEB-Q125) |
| `Compter-Tests` (`Ouvrir-Session` du 19/12/2026, 18:37, HEAD `7a58a59`) | Domain 702, Application 292, Infrastructure 560, Web 430, Architecture 57 : **2041 MESURÉS**, 0 échec. Estimation de TC1 : 2040, erreur d'addition de l'assistant (2016 + 23 + 2 = 2041), retirée |
| `Lancer-Couverture` | conforme au commit (ligne enchaînée) ; comptes non joints à la session : à relever au critère 6 (TC3) |
| `Mutations-TC1.ps1` | M106 à M116 : **11 détectées sur 11** (sortie du poste, 19/12/2026) |
| `npm test` | non rejoué : Vitest ne lisait pas encore `tempsCumuleMs` (836, §3.8) |

| # | Critère de fin (§8.4) | Verdict |
| --- | --- | --- |
| 1 | Relevé AVANT tout code | tenu (§8.6) |
| 2 | Temps cumulé PUR | tenu (`TempsCumuleTests`, réplique `replique_tc1.py`, M106 à M116) |
| 3 | API : `tempsCumuleMs` dans la liste, schéma 4 inchangé | tenu (tests d'intégration du dépôt, contrat `liste-reference.json` lu par xUnit) |

### 8.9 Lot TC2 (front), livré le 19/12/2026

| Élément | Contenu |
| --- | --- |
| Contrat | `core/contrats.ts` : `ResumeVue.tempsCumuleMs` en dernier, lu par `dureeOuNul` (entier ≥ 0 ou `null`, champ EXIGÉ comme `dureeMs`) ; `liste-reference.json` inchangé (5400 et `null`, mêmes octets que xUnit) |
| Pur | `core/duree.ts` (nouveau) : `secondesDixiemes` (règle de la bulle, `noteDuree` s'en sert), `dureeCumulee` (DEB-Q359) ; `features/liste/vue.ts` : `LigneListe.temps` (« — » sans temps) ; `features/liste/grille.ts` : colonne `tempsCumule` (« Temps de l'assistant », après « Login Windows »), clé de tri = valeur reçue, absents en fin (DEB-Q273) ; filtre `seuil` (texte saisi), `seuilMs` (pur), fiche sans temps exclue dès qu'un seuil est actif ; événement `seuil` ; `depuisStockage` : état d'avant TC2 relu, seuil vide (DEB-Q356) ; `valeurDuFiltre` |
| Coquille | `PageListe.ts` : cellule alignée à droite ; champ « au moins (s) » (`inputmode` numérique, nom accessible « Filtrer la colonne Temps de l'assistant (au moins N secondes) ») ; rien d'autre |
| Tests | Vitest 836 → **902** (MESURÉS chez l'assistant, Node 22) : `tempsCumule.test.ts` (nouveau, +42 : mise en forme, seuil, contrat), `grille.test.ts` (+20 : tri, filtre, état, ancien état), `listeVue.test.ts` (+4), `contrats.test.ts` (attendus étendus) ; attendus par réplique Python (`replique_tc2.py`, hors dépôt : Decimal, ROUND_HALF_UP) ; couverture des modules touchés : lignes 100 %, branches 100 % sauf une branche de `grille.ts` antérieure au lot (départage de deux catégories au même libellé : 95,28 % avant, 95,57 % après) |
| Mutations | MF144 à MF158 (`mutations_tc2.py`, hors dépôt, copie jetable, témoin vert d'abord) : **15 détectées sur 15** ; première forme de MF152 (clé de tri en texte d'entier) ÉQUIVALENTE (collation `numeric`), survivante, remplacée par une clé en minutes ou secondes, détectée |
| Banc | Chromium sans tête, build du lot servi sous `/Demonstrateur/`, API imitée (`banc_tc2.py`, hors dépôt) : **6 cas sur 6** (colonne et textes ; tri croissant, décroissant, retour à l'ordre du serveur, `aria-sort` ; seuil 60, 126, saisie non entière gardée ; retour arrière depuis « Ouvrir » et actualisation : tri et seuil gardés ; état d'avant TC2 relu ; « Réinitialiser ») ; console sans erreur, aucun 404 ; témoin : build d'avant le lot, **0 sur 6** |
| Inchangés | serveur, contrats JSON, `package.json`, `package-lock.json` ; xUnit 2041 attendus inchangés |
| Non vérifié chez l'assistant | `Appliquer-Lot` (compilation C#, cibles `ViteBuild`), `npm test` sous Node 26 (Node 22 chez l'assistant, `engines` contourné dans la réplique seulement), Edge et l'IIS local (critère 5, TC3) |

### 8.10 Mesures de TC2 et clôture de TC (19/12/2026)

| Mesure | Résultat |
| --- | --- |
| `Appliquer-Lot TC2` | 13 fichiers écrits et relus ; compilation Release (`ViteBuild` : `tsc -b`, `vite build`) ; 2041 tests, 0 échec |
| `Lancer-Couverture` | lignes **4320/4320**, branches **1885/1885** : 100 / 100, « COUVERTURE CONFORME » ; commit `792c83f` |
| `npm test` (poste, Node 26) | 24 fichiers, **902** tests verts (égal à la mesure chez l'assistant) |
| Publication, livraison | `Publier-Branche -Confirmer` : `7a58a59..792c83f` (un premier `Livrer-Executable` refusé avant la publication, HAR-Q39, rien fait) ; `Livrer-Executable -Confirmer` : 2041 tests en Release, « LIVRAISON RÉUSSIE », `0.1.0+792c83f…` servie ; rétention : `0.1.0-ea26cc3` supprimé |
| Sonde TC0 rejouée (IIS local, `-Reference` `sonde-tc0-20261219-173952.json`, rapport `sonde-tc0-20261219-190706.json`) | 16 fiches, 106 échanges, 53 tours ; **0 écart** sur 16 fiches comparées ; médiane **17,9 ms** (14,2 ; 23,2) pour une limite de 48,1 ms : **TENU** ; premier appel 109,1 ms pour une limite de 117,1 ms (97,6 + 20 %) : tenu, après l'appel de contrôle de la livraison (pas strictement froid). La baisse de la médiane (40,1 → 17,9 ms) n'est PAS attribuée au lot : version servie changée et bruit du relevé (§8.6) |
| Edge (`https://localhost/demonstrateur/`, page Liste) | tri croissant puis décroissant, absents en fin ; seuil ; retour arrière et actualisation, état gardé ; « Réinitialiser » ; aucun 404, console sans erreur : « tous contrôles ok » (développeur, chiffres non relevés) |
| Sauvegarde | `Sauvegarder-Depots` : HEAD `792c83fb0dac` sauvegardé (4 dépôts, `C:\Dev\Sauvegardes`, encore « provisoire ») |

| # | Critère de fin (§8.4) | Verdict |
| --- | --- | --- |
| 1 | Relevé AVANT tout code | tenu (§8.6) |
| 2 | Temps cumulé PUR | tenu (§8.8) |
| 3 | API : `tempsCumuleMs` dans la liste, schéma 4 inchangé | tenu (§8.8) |
| 4 | Front : colonne, tri, filtre, état gardé | tenu (Vitest 902 au poste, MF144 à MF158 15 sur 15, banc 6 sur 6 avec témoin 0 sur 6, `package.json` et lock inchangés, §8.9) |
| 5 | Sur l'IIS local après `Livrer-Executable` | tenu (0 écart, budget tenu, Edge) |
| 6 | `Appliquer-Lot` vert, 100 / 100, `npm test` vert, publié et sauvegardé | tenu au commit `792c83f` ; TC3 publié et sauvegardé à son tour |

**TC clos le 19/12/2026.** Prochain chantier de la liste (§2) : GR (DEB-Q358), ouvert par le lot de documents GR0.

## 9. Chantier GR — graphiques de la page Liste (DEB-Q358, DEB-Q360 à DEB-Q368)

Ouvert le 19/12/2026 par le lot GR0 (documents), dernier chantier de la V4 (§2). Lettres **GR** (graphiques), la
lettre G étant prise (DEB-Q341).

### 9.1 Constat à l'ouverture (code de `8ae9fd5`, TC3)

| Point | Aujourd'hui |
| --- | --- |
| Liste | `GET api/fiches` → `ServiceFiches.Lister` → `LigneListe (Resume, TempsCumuleMs)` : deux lectures (`SchemaFiches.Liste` sur `Fiches` seule, `InstantsEchanges` sans texte), repli PUR `TempsCumule` (TC1) ; chaque ligne porte statut, classement et temps de l'assistant |
| Statuts | `Cycle` : `Brouillon` → `Soumise` → `Validee`, `ACompleter` ou `Refusee` ; `ACompleter` → `Brouillon` ; `Validee` et `Refusee` sans transition sortante ; badges du front `core/statuts.ts` |
| Catégories | 7 (`Categories.Toutes`, code et libellé) ; `classement` nul sans classement ; colonnes `Categorie`, `CategorieNette` dénormalisées (X1) ; au front, libellés reçus du serveur (`classement.libelle`, `api/categories`), « Sans catégorie » dans `core/categorie.ts` |
| Nature | `Classement.Nature` (`incident`, `demande`, U) au JSON de la fiche seul, dans aucune colonne de liste |
| Statistiques | aucune : ni point, ni compte, ni graphique ; `GET api/fiches/statistiques` → 404 (groupe `/api/fiches` : route `/{id:guid}` seule ; aucun contrôleur MVC `api`) |
| Front | `package.json` : Bootstrap et Popper seuls (aucune bibliothèque de graphiques) ; `node_modules` versionné (DEB-D6) ; page Liste : `PageListe.ts` (coquille), `grille.ts`, `vue.ts` (purs) |
| Coût mesuré | médiane de `GET api/fiches` sur l'IIS local : 17,9 ms (16 fiches, §8.10) ; répartition par statut et par catégorie jamais relevée |

### 9.2 Principe (DEB-Q360 à DEB-Q368)

- **Définitions** : terminée = `Validee` ou `Refusee` (DEB-Q360) ; brouillons = `Brouillon` seul ; toutes les fiches,
  incidents compris (DEB-Q363), de toute la base, filtres ignorés (DEB-Q364) ; temps moyen = moyenne des
  `tempsCumuleMs` non nuls des validées, moitié vers le haut, `null` sans validée mesurée (DEB-Q362).
- **Calcul** (DEB-Q365, Application, PUR) : `StatistiquesListe.De(lignes)` en une passe sur les `LigneListe` de
  `Lister` (aucune requête nouvelle) ; comptes par statut et par catégorie dans des tableaux indexés par l'ordinal ;
  somme des temps sans débordement. Coquille du Web : `GET api/fiches/statistiques` (lire, `De`, rendre), anonyme comme
  le reste de l'API.
- **Contrat** (DEB-Q361), champs toujours présents, dans cet ordre :

      { "total": 16, "brouillons": 5, "terminees": 7,
        "parStatut":    [{ "statut": "Brouillon", "nombre": 5 }, … 5 entrées, ordre du cycle],
        "parCategorie": [{ "categorie": "assistancePoste", "libelle": "Assistance au poste", "nombre": 3 }, … 7 entrées,
                         { "categorie": null, "libelle": null, "nombre": 2 }],
        "tempsMoyenValideesMs": 41250, "valideesMesurees": 6 }

  figé à l'octet par `ClientApp/tests/contrats/statistiques-reference.json` (xUnit et Vitest).
- **Front** : `core/contrats.ts` (`StatistiquesVue`, `lireStatistiques` STRICT : champs exacts, 5 statuts dans l'ordre,
  8 catégories, entiers positifs ou nuls, `null` où le contrat l'admet) ; `core/api.ts` (`statistiques()` par
  `Url.resolve`) ; `features/liste/graphiques.ts` (PUR : tuiles et barres ; largeur = nombre × 100 / maximum du
  graphique, maximum nul → 0 ; temps par `dureeCumulee`, « — » si nul) ; `features/liste/PanneauGraphiques.ts`
  (coquille, `import()` à la première ouverture) ; `PageListe.ts` : bouton « Graphiques » (DEB-Q367). Rendu en tableaux
  HTML et barres CSS (DEB-Q366).
- **Budget** (DEB-Q368) : médiane des statistiques ≤ médiane de la liste de la même passe + max(5 ms ; 20 %).
- **Inchangés** : Domaine, schéma SQLite 4, JSON de la fiche, `GET api/fiches` et `liste-reference.json`, prompts,
  `package.json` et `package-lock.json`.

### 9.3 Mesure avant tout code : sonde GR0, hors dépôt

`C:\Dev\Sondes\Demonstrateur\GR0\` : `Sonder-Statistiques.ps1` (coquille), `Sonde-GR0.psm1` (fonctions pures),
`Sonde-GR0.Tests.ps1` (Pester 3.4 et 4, 45 tests), `LISEZMOI-GR0.md`. LECTURE SEULE, aucun appel à Albert, aucun quota
consommé : `GET api/fiches` une fois (noté à part), puis 20 fois chronométré ; ORACLE des statistiques calculé sur la
liste seule (statut, `classement.categorie`, `tempsCumuleMs`), libellés recopiés du catalogue comme attendus ; puis
`GET api/fiches/statistiques` : 404 → verdict « RELEVÉ » (avant GR1) ; sinon même mesure, réponse comparée champ par
champ à l'oracle (noms, ordre, valeurs) et budget jugé (DEB-Q368) : « CONFORME » ou « NON CONFORME » (code de sortie
1). Rapport JSON horodaté. Mutations MG1 à MG18 détectées (18 sur 18). Jouée sur l'IIS local (Release) et sur 5080.

### 9.4 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Relevé AVANT tout code | sonde GR0 jouée sur l'IIS local et sur 5080 (« RELEVÉ », rapports gardés), répartition et médianes inscrites ici par le premier lot de code (GR1) : **tenu** (§9.6) |
| 2 | Statistiques PURES | table de vérité (base vide, un cas par statut, aucune validée, validées sans temps, temps de 0, temps des autres statuts ignorés, arrondi moitié vers le haut, somme au-delà d'un `long`, catégories absentes à zéro, sans classement) ; attendus par réplique indépendante ; mutations détectées |
| 3 | API : `GET api/fiches/statistiques`, contrat exact | test d'intégration (base en mémoire, schéma de production) ; `statistiques-reference.json` lu par xUnit et Vitest ; mutations détectées |
| 4 | Front : bouton, panneau, chiffres, deux graphiques, temps moyen, panne | Vitest, attendus par réplique, mutations ; banc Chromium (ouverture, fermeture, relecture à chaque ouverture, panne de l'API, retour arrière et actualisation : panneau fermé, liste intacte), témoin d'avant le lot en échec ; `package.json` et lock inchangés |
| 5 | Sur l'IIS local après `Livrer-Executable` | sonde GR0 rejouée : « CONFORME » (0 écart, budget tenu) ; Edge : panneau, aucun 404, console sans erreur |
| 6 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

### 9.5 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| GR0 | Documents : ce chapitre, DEB-Q360 à DEB-Q368 ; sonde GR0 livrée hors dépôt | `Appliquer-Lot GR0` vert, commité, publié, sauvegardé ; Pester de la sonde vert sous 3.4 et 4 sur le poste ; sonde jouée sur l'IIS local et sur 5080 (critère 1) : **tenu** (`ec54227`, §9.6) |
| GR1 | Serveur : `StatistiquesListe`, point, contrat ; relevé de GR0 inscrit ; tests, mutations | critères 1 à 3 ; couverture 100 / 100 ; livré le 19/12/2026 (§9.7), **tenus** (§9.8) |
| GR2 | Front : contrat, vue pure, panneau, bouton ; Vitest, mutations, banc ; mesures de GR1 inscrites ; livraison sur l'IIS local | critère 4 ; livré le 20/12/2026 (§9.9), **tenu** (§9.10) |
| GR3 | Documents : sonde rejouée, mesures au navigateur, clôture de GR | critères 5 et 6 : **tenus** (§9.10) |
| GR4 | Documents : contrôle de clôture de la V4 (§6) ; plan figé ; prompt de reprise, historique | `Appliquer-Lot GR4` vert, commité, publié, sauvegardé ; contrôle de clôture tenu (§6) |

Découpage révisable à la mesure (un lot correctif ne corrige que l'écart au critère, règles §2).

### 9.6 Relevé de la sonde GR0, avant tout code (19/12/2026)

Poste, hors de l'entreprise ; `HEAD` `ec54227` (GR0) ; Windows PowerShell 5.1. Pester de la sonde : 44 sur 45 au premier
passage (le test « champ absent » emballait sous 5.1 le tableau rendu par `ConvertFrom-Json`, piège de l'annexe des
règles ; défaut du TEST, pas de la sonde), corrigé par `Sonde-GR0b.zip` (le seul fichier de tests) ; repassage non joint à
la session. Rapports `sonde-gr0-20261219-200341.json` (IIS local) et `sonde-gr0-20261219-200647.json` (5080, `dotnet run
-c Release --launch-profile Localhost`), hors dépôt (`C:\Dev\Sondes\Demonstrateur\GR0\Rapports\`) ; verdict « RELEVÉ »
sur les deux (`api/fiches/statistiques` en 404).

| Mesure | IIS local (Release, `0.1.0+792c83f`) | Poste 5080 (profil `Localhost`) |
| --- | --- | --- |
| Fiches | 16 | 48 |
| Par statut (Brouillon, Soumise, Validée, À compléter, Refusée) | 9, 0, 7, 0, 0 | 41, 0, 7, 0, 0 |
| Brouillons, terminées | 9, 7 | 41, 7 |
| Par catégorie (ordre du catalogue) ; sans classement | 6, 2, 1, 0, 0, 0, 0 ; 7 | 6, 3, 6, 2, 3, 0, 1 ; 27 |
| Temps moyen des validées (mesurées) | **48 818 ms** (7 sur 7) | **36 642 ms** (7 sur 7) |
| `GET api/fiches` : premier appel | 76,2 ms | 362 ms |
| Médiane de 20 appels (minimum, maximum) | **18,5 ms** (16,3 ; 22,7) | **27,4 ms** (26,1 ; 34,1) |

Lecture : aucune fiche `Soumise`, `ACompleter` ni `Refusee` sur les deux bases : trois barres vides au graphique des
statuts, et « terminées » égale « validées » en données réelles ; la règle de DEB-Q360 (Refusée comptée) n'est prouvée
que par les tests et le banc. Catégorie `exploitation` à zéro sur les deux bases (barre vide, DEB-Q361). Part des fiches
sans classement : 7 sur 16 et 27 sur 48 (fiches antérieures à T3, mode dégradé, brouillons jamais dialogués). Budget de
DEB-Q368 : jugé à GR3 sur les deux médianes de la MÊME passe, pas sur ces chiffres.

### 9.7 Lot GR1 (serveur), livré le 19/12/2026

| Élément | Contenu |
| --- | --- |
| Application (PUR) | `StatistiquesListe` (nouveau) : `De(lignes)` → `StatistiquesFiches` en UNE passe (comptes par ordinal de `Statut` et de `Categorie`, sans classement à part ; brouillons = `Brouillon` ; terminées = `Validee` + `Refusee` ; temps des seules validées non nulles, somme en `Int128`) ; `Moyenne(somme, n)` (interne) : `(2 × somme + n) / (2 n)` entier, `null` pour n nul. `StatistiquesFiches` : record, listes `ListeImmuable<int>` (égalité structurelle). `ServiceFiches.Statistiques` : `De(Lister())`, aucune lecture de plus |
| Web | `GET api/fiches/statistiques` (`PointsFiches`, anonyme comme la liste) ; `StatistiquesVue`, `CompteStatutVue`, `CompteCategorieVue` (`Vues.cs`) : statuts par `Enum.GetValues<Statut>()`, catégories par `Categories.Toutes` (code, libellé) puis `{ null, null, n }` |
| Contrat | `ClientApp/tests/contrats/statistiques-reference.json` (824 octets, écrit par Python ; 16 fiches, comptes distincts, une catégorie à zéro, 2 sans classement, 41 250 ms) : mêmes octets relus par xUnit (Vitest en GR2) ; oracle de la sonde GR0 comparé à ce fichier sur 16 lignes construites : 0 écart (contrôle mis en échec une fois sur un libellé altéré) |
| Inchangés | Domaine, Infrastructure, schéma SQLite 4, JSON de la fiche, `GET api/fiches` et `liste-reference.json`, front, `package.json` |
| Tests | Application : `StatistiquesListeTests` (nouveau, +22 : comptes, arrondi moitié vers le haut dont 2,5 → 3, validées sans temps, 0 qui compte, autres statuts ignorés, somme au-delà d'un `long`, forme, égalité de record, une seule énumération, `Moyenne`) ; `ServiceFichesTests` (+2, direct et différé) ; Web : `FicheVueTests` (+2 : octets du contrat, projection), `AuthentificationTests` (+1 : point anonyme), `ParcoursFicheTests` (statistiques lues en fin de parcours, champs dans l'ordre) ; total ESTIMÉ 2041 → 2068 (Application 292 → 316, Web 430 → 433) ; attendus par réplique Python (`replique_gr1.py`, hors dépôt, fractions exactes) |
| Mutations | `Mutations-GR1.ps1` (hors dépôt, `C:\Dev\Sondes\Demonstrateur\GR1\`) : M117 à M128, copie jetable (`git worktree`), témoin vert d'abord, projet de tests compilé en Release et lancé par son exécutable ; rejoué chez l'assistant sur un dépôt de démonstration avec un faux `dotnet` (aperçu : 12 textes trouvés une fois ; déroulé complet 12 sur 12 ; refus vérifiés : témoin rouge → arrêt, tests qui ne mordent pas → 0 sur 12, code 1) ; mutation de l'ordre des statuts écrite avec `OrderByDescending` (`Reverse()` se lie à `Span.Reverse`, annexe) |
| Non vérifié chez l'assistant | compilation C#, tests xUnit, couverture, mutations jouées (aucun SDK .NET : hôtes de téléchargement refusés) ; syntaxe C# contrôlée par tree-sitter (contrôle mis en échec une fois) ; Windows PowerShell 5.1 |

### 9.8 Mesures de GR1 (19/12/2026)

| Mesure | Résultat |
| --- | --- |
| `Appliquer-Lot GR1` | commit `0af35e6` par la ligne enchaînée (couverture mesurée avant le commit, DEB-Q125) ; sortie non jointe à la session |
| `Compter-Tests` (`Ouvrir-Session` du 19/12/2026, 22:43, HEAD `0af35e6`) | Domain 702, Application 316, Infrastructure 560, Web 433, Architecture 57 : **2068 MESURÉS**, 0 échec (égal à l'estimation) |
| `Lancer-Couverture` | conforme au commit ; comptes non joints : à relever au critère 6 (GR3) |
| `Mutations-GR1.ps1` | 12 textes trouvés une fois ; témoin vert (Application.Tests, Web.Tests) ; M117 à M128 : **12 détectées sur 12** (1 à 6 échecs chacune) |
| Publication, sauvegarde | `Etat-Depot` de la session : aucun commit à publier ; sauvegarde à HEAD `0af35e6` |

| # | Critère de fin (§9.4) | Verdict |
| --- | --- | --- |
| 1 | Relevé AVANT tout code | tenu (§9.6) |
| 2 | Statistiques PURES | tenu (`StatistiquesListeTests`, réplique `replique_gr1.py`, M117 à M123) |
| 3 | API : `GET api/fiches/statistiques`, contrat exact | tenu (tests d'intégration, `statistiques-reference.json` lu par xUnit ; M124 à M128) |

### 9.9 Lot GR2 (front), livré le 20/12/2026

| Élément | Contenu |
| --- | --- |
| Contrat | `core/contrats.ts` : `StatistiquesVue`, `CompteStatutVue`, `CompteCategorieVue`, `lireStatistiques` (STRICT : champs exacts et dans l'ordre à chaque niveau ; 5 statuts dans l'ordre du cycle ; 8 entrées de catégorie, 7 nommées par des textes non vides puis la dernière à `categorie` et `libelle` nuls ; entiers positifs ou nuls ; temps moyen nul si et seulement si aucune validée mesurée ; validées mesurées au plus égales aux validées ; tout écart lève, jamais deviné) ; `core/api.ts` : `statistiques()` (`GET api/fiches/statistiques` par `Url.resolve`) ; `statistiques-reference.json` inchangé, lu par Vitest (824 octets, mêmes que xUnit) |
| Pur | `features/liste/graphiques.ts` (nouveau) : `largeurBarre` (nombre × 100 / maximum du graphique, au dixième, moitié vers le haut, en entiers ; maximum nul → « 0.0% ») ; `precisionTemps` (« 6 validées mesurées sur 7 », singulier pour 0 et 1, « aucune fiche validée ») ; `vueGraphiques` (tuiles Fiches, Brouillons, Terminées « validées ou refusées », Temps moyen de l'assistant par `dureeCumulee` ou « — » ; graphiques par statut, libellés de `core/statuts.ts`, et par catégorie, libellés du serveur puis « Sans catégorie » ; validées LUES dans `parStatut`, jamais recomptées, DEB-Q50 ; `milliers` repris de `features/dialogue/quota.ts`) ; `vueDe` (échec → `null`) ; textes « Statistiques indisponibles », « Chargement des statistiques… » |
| Coquilles | `features/liste/PanneauGraphiques.ts` (nouveau, `remplir` : `dl` de tuiles ; par graphique `figure`, `figcaption`, tableau à en-têtes de colonnes et de lignes, barre `aria-hidden` dont la largeur est posée par le CSSOM, nombre en texte ; jamais `innerHTML`), exclu de la couverture Vitest PAR SON NOM (`vitest.config.ts`, comme les `Page*.ts`, DEB-Q49) ; `PageListe.ts` : bouton « Graphiques » après « Nouvelle fiche » (`aria-expanded`, `aria-controls`), panneau `section#graphiques` au-dessus du tableau, fermé au chargement et au retour arrière restitué (`pageshow`) ; module chargé par `import()` à la première ouverture, EN PARALLÈLE de la lecture ; statistiques relues à chaque ouverture, la plus récente seule affichée ; module en échec oublié, retenté à l'ouverture suivante ; tout échec (module, réseau, statut, contrat) → « Statistiques indisponibles » (`role="status"`), liste intacte ; `styles/main.scss` : tuiles en grille, barres `var(--bs-primary)` |
| Build | `PanneauGraphiques` en fichier à part (1,19 Ko) ; entrée et page Liste inchangées par ailleurs |
| Tests | Vitest 902 → **980** (MESURÉS chez l'assistant, Node 22 ; 25 fichiers) : `graphiques.test.ts` (nouveau, +76 : octets du contrat, 32 refus, client, largeurs, précisions, vues, `vueDe`), `contrastes.test.ts` (+2 : barre sur la page ≥ 3:1, thèmes clair et sombre) ; attendus par réplique Python (`replique_gr2.py`, hors dépôt, fractions exactes) ; couverture : lignes 100 %, branches 100 % des modules touchés (deux `??` inatteignables réécrits sans branche morte) ; seule branche partielle : celle de `grille.ts`, antérieure (95,57 %, comme TC2) |
| Mutations | MF159 à MF185 (`mutations_gr2.py`, hors dépôt, copie jetable, témoin vert d'abord ; textes vérifiés uniques, contrôle mis en échec une fois) : 21 jugées par Vitest, 6 de la coquille par le banc ; **27 détectées sur 27**. Premier passage : MF182 (réponse ancienne affichée) SURVIVANTE, défaut du BANC : Chromium met en file deux GET identiques tant que les en-têtes de la première ne sont pas reçus, la réponse lente arrivait donc toujours la première ; banc corrigé (en-têtes `no-store` aussitôt, corps retardé), MF180 à MF185 rejouées : 6 sur 6 |
| Banc | Chromium sans tête, build du lot servi sous `/Demonstrateur/` par un serveur HTTP local, API imitée (`banc_gr2.py`, hors dépôt) : **8 sur 8** (ouverture : tuiles, 5 + 8 barres, largeurs, module chargé à la première ouverture seulement ; fermeture et relecture ; réponse lente ignorée ; 500, 503 et hors contrat → indisponible, liste intacte, rétabli à l'ouverture suivante ; module refusé puis retenté ; retour arrière restitué par le cache du navigateur et actualisation → fermé ; thème sombre ; aucun 404 sous `/Demonstrateur/`) ; témoin : build d'avant le lot, **0 sur 7** cas fonctionnels |
| Inchangés | serveur, vues Razor, contrats JSON, `package.json`, `package-lock.json` ; xUnit 2068 attendus inchangés |
| Non vérifié chez l'assistant | `Appliquer-Lot` (compilation C#, cibles `ViteBuild`), `npm test` sous Node 26 (Node 22 chez l'assistant, `engines` contourné dans la réplique seulement), Edge et l'IIS local (critère 5, GR3) |

### 9.10 Mesures de GR2 et clôture de GR (20/12/2026)

Session `20261220-150528` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 345 entrées d'archive, égales aux
totaux de `MASQUAGE.txt`, une valeur masquée) ; HEAD `bdc060e` (GR2), arbre propre, 0 commit à publier.

| Mesure | Résultat |
| --- | --- |
| `Appliquer-Lot GR2` | commit `bdc060e` par la ligne enchaînée (couverture mesurée avant le commit, DEB-Q125) ; sortie non jointe à la session |
| `Compter-Tests` (`Ouvrir-Session`, HEAD `bdc060e`) | Domain 702, Application 316, Infrastructure 560, Web 433, Architecture 57 : **2068 MESURÉS**, 0 échec (serveur inchangé par GR2) |
| `Lancer-Couverture` | lignes **4393/4393**, branches **1901/1901** : 100 / 100, « COUVERTURE CONFORME » (base inchangée) |
| `npm test` (poste, Node 26) | 25 fichiers, **980** tests verts (égal à la mesure chez l'assistant, §9.9) |
| Livraison | `bdc060e` déjà livré avant la session (sortie non jointe) : un nouveau `Livrer-Executable -Confirmer` est REFUSÉ, rien fait (« HEAD déjà livré : `releases\0.1.0-bdc060e` », HAR-Q40) ; `GET api/sante` sur l'IIS local : `ok`, version `0.1.0+bdc060eec40a…`, démarrage 14:04:48 UTC |
| Publication, sauvegarde | `Etat-Depot` de la session : 0 commit à publier ; `Sauvegarder-Depots` : HEAD `bdc060eec40a` sauvegardé (4 dépôts `ok`, `C:\Dev\Sauvegardes`, encore « provisoire ») |
| Sonde GR0 rejouée (IIS local, rapport `sonde-gr0-20261220-151047.json`) | liste : 16 fiches, premier appel 159,1 ms, médiane **12,3 ms** (11,6 ; 18,6) ; statistiques : premier appel 46,4 ms, médiane **8 ms** (5,6 ; 10,3), limite 17,3 ms (12,3 + 5, DEB-Q368) : tenu ; **0 écart** à l'oracle ; « SONDE GR0 : CONFORME » |
| Edge (`https://localhost/demonstrateur/`, page Liste) | panneau « Graphiques », aucun 404, console sans erreur : « tout est conforme » (développeur, chiffres non relevés) |

Lecture : les comptes de la sonde sont ceux du relevé d'avant tout code (§9.6 : 16 fiches, 9 brouillons, 7 validées,
6 / 2 / 1 / 0 / 0 / 0 / 0 et 7 sans classement, 48 818 ms sur 7) : la base de l'IIS local n'a pas bougé, et le point
rend ce que l'oracle calcule sur la liste. Les statistiques répondent plus vite que la liste qu'elles relisent :
réponse bien plus courte à sérialiser et à transférer, hypothèse non mesurée ; le budget est tenu dans les deux cas.
Critère 5 jugé sur une seule base réelle, sans fiche `Soumise`, `ACompleter` ni `Refusee` (§9.6) : DEB-Q360 (Refusée
comptée comme terminée) reste prouvée par les tests et le banc seulement.

| # | Critère de fin (§9.4) | Verdict |
| --- | --- | --- |
| 1 | Relevé AVANT tout code | tenu (§9.6) |
| 2 | Statistiques PURES | tenu (§9.8) |
| 3 | API : `GET api/fiches/statistiques`, contrat exact | tenu (§9.8) |
| 4 | Front : bouton, panneau, chiffres, deux graphiques, temps moyen, panne | tenu (Vitest 980 au poste, MF159 à MF185 27 sur 27, banc 8 sur 8 avec témoin 0 sur 7, `package.json` et lock inchangés, §9.9) |
| 5 | Sur l'IIS local après `Livrer-Executable` | tenu (sonde « CONFORME » : 0 écart, budget tenu ; Edge) |
| 6 | `Appliquer-Lot` vert, 100 / 100, `npm test` vert, publié et sauvegardé | tenu au commit `bdc060e` ; GR3 publié et sauvegardé à son tour |

**GR clos le 20/12/2026.** C'était le dernier chantier de la liste (§2) : suite, contrôle de clôture de la V4 (§6) à
l'ouverture de la session suivante, inscrit par le lot GR4.
