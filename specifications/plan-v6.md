# Plan de la V6 du démonstrateur « Expression de besoin »

> Version 6.20 du 30/12/2026 (lot HY18c, documents : HY17 à HY18b constatés au poste ; DEB-A54, §7.2).
> Version 6.19 du 30/12/2026 (lot HY18, hors V6 : demande classée après un refus, DEB-Q459, DEB-A53, §7 ; classement de fin au reliquat, §8).
> Version 6.18 du 29/12/2026 (lot HY17b, hors V6 : non-réponse de l'agent, DEB-Q458, DEB-A46, DEB-A52 ; relevé DEB-A47 à DEB-A51, §7).
> Version 6.17 du 29/12/2026 (lot HY15b, documents, hors V6 : HY15 constaté avec l'IA réelle, DEB-Q457).
> Version 6.16 du 29/12/2026 (lot HY15, hors V6 : résumé demandé à l'IA par un appel dédié ; DEB-Q457, DEB-A45, §7).
> Version 6.15 du 29/12/2026 (lot HY14, hors V6 : résumé composé des rubriques retenues et proposées ; DEB-Q456, DEB-A44, §7).
> Version 6.14 du 29/12/2026 (lot HY13, hors V6 : schéma 6, colonne « Modèle », §6.1 ; DEB-Q453 renvoyée à l'historique).
> Version 6.13 du 28/12/2026 (lot HY10, hors V6 : version du serveur DÉCLARÉE par le développeur, §6.1 ; DEB-Q449 renvoyée à l'historique).
> Version 6.12 du 27/12/2026 (lot RF1b, documents : RF1 mesuré, §6.5 ; DEB-Q448, qui tranche DEB-Q312 : `release.yml` inchangé).
> Version 6.11 du 27/12/2026 (lot RF1 : RF ouvert par sa préparation, release sans site laissé hors ligne, procédure remise à jour, §6.5 ;
> DEB-Q446, DEB-Q447 ; DEB-A35 corrigée).
> Version 6.10 du 25/12/2026 (lot AC4, documents : AC clos avec une réserve, §5.5, DEB-Q445 ; AC3b mesuré, §5.4 ; procédure de
> déploiement à remettre à jour avant RF, §6.3).
> Version 6.9 du 25/12/2026 (lot AC3b, zip AC3b2, bâti sur `a0fae5f` : CSP, `nosniff`, hôtes admis, §5.4 ; AC3 mesuré, §5.3 ; DEB-Q442 à DEB-Q444 ; DEB-A36 corrigée ;
> nom du serveur au fichier des secrets avant RF, §6.3).
> Version 6.8 du 25/12/2026 (lot AC3 : débit par personne, nom de fichier hors du prompt, §5.3 ; AC3 scindé, AC3b ; essai d'AC2 dans
> Edge, §5.2 ; DEB-Q436 à DEB-Q440 ; DEB-A37 corrigée).
> Version 6.7 du 25/12/2026 (lot AC2b, documents : AC2 mesuré, §5.2 ; DEB-A39 ; IIS local démarré pendant une livraison).
> Version 6.6 du 25/12/2026 (lot AC2 : droits par le créateur, §5.2 ; mesures réelles d'AC1 au §5.1 ; DEB-Q435, qui révise DEB-Q425).
> Version 6.5 du 25/12/2026 (lot AC1 : AC ouvert, identité et origine, §5.1 ; mesures réelles de JL1 au §4.1 ; essai dans Edge, §6.4 ;
> DEB-Q432 tranchée, sonde RF0 versionnée ; DEB-Q433, DEB-Q434).
> Version 6.4 du 25/12/2026 (lot JL1 : journal sans contenu, §4.1 ; DEB-Q429 confirmée, DEB-Q430 à DEB-Q432 ; répétition locale
> de RF et sonde RF0 réécrite, §6.4).
> Version 6.3 du 25/12/2026 (lot CE3 : CE clos, §3.8 ; mesures réelles de CE2 au §3.7 ; DEB-A38 corrigée).
> Version 6.2 du 23/12/2026 (lot CE2 : page, §3.7 ; mesures réelles de CE1 au §3.6 ; DEB-Q428 soldée, DEB-Q429, DEB-A38).
> Version 6.1 du 23/12/2026 (lot CE1 : serveur, §3.6 ; DEB-Q422 à DEB-Q427 tranchées, « recommandations ok » ; DEB-Q428).
> Version 6.0 du 23/12/2026 (lot CE0, qui crée ce plan : ouverture de la V6, « ok pour la V6 » du développeur le 23/12/2026 ;
> DEB-Q420 à DEB-Q427, DEB-A31 à DEB-A37). La V5 est close (plan-v5 v5.9, figé). Les plans des V1 à V5 restent la référence des
> décisions DEB-Q1 à DEB-Q419 ; ce plan-ci n'ajoute que les chantiers de la V6 et leurs décisions (DEB-Q420 et suivantes).

## 1. Principe et fin de la V6

Origine : analyse critique du code à HEAD `7ed8791` (session `20261223-195611`), qui a trouvé une perte de mise à jour prouvée
au banc (§3.1). Règles des V1 à V5 inchangées (plan-v5 §1), plus une : **tout cas d'usage qui écrit est testé avec un écrivain
concurrent** (§3.5).

**Fin de la V6** (DEB-Q420) : les quatre chantiers du §2 clos, constatés par un contrôle de clôture (§9). Un autre chantier ne
s'ajoute que par décision du développeur. Toute idée nouvelle rejoint le reliquat (§8, prompt de reprise §6).

## 2. Chantiers de la V6

| Ordre | Chantier | Objet | État |
| --- | --- | --- | --- |
| 1 | **CE** — concurrence des écritures | Aucune écriture perdue sans le dire : version de la fiche, conflit détecté, décision pure rejouée ou 409 (DEB-A31) | ouvert le 23/12/2026 par CE0 (documents, `f70f6d6`) ; CE1 (serveur, `4122c07`) ; CE2 (page, `6f99195`) ; **clos** par CE3 le 25/12/2026 (§3.8) |
| 2 | **JL** — journal sans contenu, longueurs bornées | DEB-A32, DEB-A34 | ouvert le 25/12/2026 par JL1 (journal, `8926b9a`, §4.1) ; JL2 (longueurs) attend RF0 (DEB-Q431) |
| 3 | **AC** — accès à l'API | Identité partout, droits, contrôle d'origine, limite de débit, en-têtes (DEB-A33, DEB-A36, DEB-A37) | ouvert le 25/12/2026 par AC1 (§5.1, `2f0964c`), puis AC2 (droits, §5.2, `d51e90f`), AC3 (débit, §5.3, `1dd79ef`), AC3b (en-têtes, hôtes, §5.4, `49109f1`) ; **clos** par AC4 le 25/12/2026, une réserve (§5.5) |
| 4 | **RF** — reprise des fiches publiées le 11/12/2026 | Les fiches créées sur le serveur depuis cette publication sont gardées, lisibles et poursuivies en V6 (DEB-Q422, DEB-A35) | ouvert le 27/12/2026 par RF1 (préparation, §6.5, DEB-Q446) ; relevé RF0 dès que le serveur est accessible (§6.2) ; livraison en dernier |

Un chantier à la fois (DEB-Q141). Le relevé RF0 fait exception parce qu'il ne touche aucun code et que ses mesures servent aux
trois autres : état réel de la base, traces de DEB-A31, longueurs observées pour JL, fiches sans login pour AC.

## 3. Chantier CE — concurrence des écritures

### 3.1 Constat (code de `7ed8791`, banc de l'assistant)

`ServiceFiches` lit la fiche, décide, puis `Enregistrer` réécrit TOUTE la fiche (`ON CONFLICT (Id) DO UPDATE`, sans condition).
Pendant un tour, l'attente de l'IA dure des secondes (médiane 15,1 s pour un envoi de documents, plan-v5 §3.7). Domain et
Application compilés chez l'assistant (SDK 10.0.404), dépôt en mémoire qui reproduit cet upsert :

| # | Scénario | Résultat mesuré |
| --- | --- | --- |
| S1 | Rubrique saisie pendant un tour | saisie perdue, aucune erreur |
| S2 | Fiche soumise pendant un tour | statut revenu à `Brouillon`, numéro effacé, dernière transition tracée `Soumise` ; numéro ensuite donné à une AUTRE fiche |
| S3 | Deux soumissions simultanées de deux fiches | même numéro calculé ; en base, l'index unique refuse la seconde (503 `panne.technique`) |
| S4 | Deux décisions simultanées | `Validee` et `Refusee` rendues toutes deux ; une décision gardée, deux transitions tracées |

Lu dans le code, non joué : une fiche supprimée pendant un tour (ménage) est RECRÉÉE par l'upsert.
Portée : la page n'envoie qu'une requête à la fois (`etat.attente`) ; il faut deux onglets ou deux personnes sur la même fiche,
ce que la liste permet à tous.

### 3.2 Principe (DEB-Q423, DEB-Q424)

- **Schéma 5** : `Fiches.Version INTEGER NOT NULL DEFAULT 1`, par `ALTER TABLE` comme les migrations précédentes. La version est
  une donnée de STOCKAGE : le Domaine et le JSON v1 ne la connaissent pas.
- **Port** : `LireVersionnee` rend la fiche ET sa version (`Lire` reste, pour qui n'écrit pas) ; l'écriture est scindée en `Creer` (INSERT seul) et `Remplacer(fiche, versionLue, …)`
  (`UPDATE … SET Version = Version + 1 WHERE Id = $id AND Version = $versionLue`). Zéro ligne écrite → issue « conflit », dans la
  même transaction que les échanges et la transition : rien n'est écrit. L'adaptateur constate, il ne décide pas.
- **Sur conflit, relire et rejouer la décision PURE** sur l'état courant (trois essais au plus) : c'est ce que permet la
  séparation lire → décider → écrire. L'horloge n'est pas relue.

| Action | Sur conflit |
| --- | --- |
| Saisir, accepter, rejeter, changer de catégorie | rejouée : elle porte sur une rubrique, le résultat reste juste ; un refus du Domaine (`fiche.nonModifiable`) est rendu tel quel |
| Soumettre, décider, reprendre | l'agent engage ce qu'il a VU : la page envoie la version affichée ; différente → 409 `fiche.modifiee`, jamais rejouée |
| Tour (message, documents) | fusion rejouée sur la fiche relue, SANS rappeler l'IA, si la fiche est encore `Brouillon` et que l'historique n'a pas changé ; sinon 409, rien d'écrit |
| Numéro déjà pris (index unique) | numéro relu, décision rejouée ; jamais un 503 |

- **API** : `version` en dernier de `FicheVue` ; 409 `fiche.modifiee`, message « La fiche a été modifiée entre-temps : relisez-la
  avant de recommencer. » ; contrat partagé xUnit / Vitest.
- **Front** : sur ce 409, consultation relue, brouillons et message en cours gardés, confirmation décochée ; de même pour les autres refus d'une page
  dépassée (DEB-Q429).
- Écartés : verrou pessimiste tenu pendant l'appel de l'IA (bloque les autres écrivains, survit mal à une coupure) ; verrou en
  mémoire du processus (faux dès deux processus, ou pendant le recouvrement d'un recyclage IIS) ; « le dernier gagne » (état actuel).

### 3.3 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | S1 à S4 et la suppression pendant un tour, joués sur le VRAI dépôt SQLite, ordre des écritures imposé par le test | chaque test échoue sur le code de `7ed8791` (témoin), passe sur le lot |
| 2 | Aucun état incohérent | après chaque scénario : statut = dernière transition, une décision par transition de décision, numéro jamais effacé ni réattribué |
| 3 | Un seul appel de l'IA par tour, conflit compris | compté sur un faux assistant |
| 4 | Migration 4 → 5 | base migrée = base neuve ; contenus JSON identiques à l'octet |
| 5 | Contrat et front | xUnit et Vitest sur la même référence ; banc Chromium à DEUX onglets, témoin d'avant le lot en échec |
| 6 | Mutations détectées | dont : clause `Version = …` retirée, issue « conflit » ignorée, essais non bornés |
| 7 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; publié et sauvegardé | sortie du poste |

### 3.4 Lots

| Lot | Contenu |
| --- | --- |
| CE0 | Documents : ce plan, décisions, anomalies, réflexes ; `Session.Documents` : plan-v6 au lieu de plan-v5 |
| CE1 | Serveur : schéma 5, port, rejeu, numéro, 409, contrats, tests concurrents |
| CE2 | Front : version envoyée, 409, relecture ; banc à deux onglets |
| CE3 | Mesures, clôture de CE ; correction de DEB-A38 (page) |

### 3.5 Erreurs commises et réflexes à prendre (DEB-Q421)

**Ce qui a manqué** (constats, pour ne pas recommencer) :

| Erreur | Conséquence |
| --- | --- |
| DEB-Q26 (V1) : « pas de version optimiste », l'index unique jugé suffisant. L'index protège le NUMÉRO, pas la fiche | le reste de la fiche s'écrase sans erreur |
| DEB-Q26 non réexaminée quand les conditions ont changé : tours longs (A1), documents (PJ), plusieurs testeurs sur un serveur (W) | une décision juste pour un poste, fausse pour un serveur |
| « Transaction » confondue avec « protection » : `Enregistrer` est atomique, mais la lecture est HORS de la transaction | chaque écriture est complète et pourtant fausse |
| Blocage de la page (`etat.attente`) pris pour une garantie | un onglet de plus le contourne |
| 2305 tests, couverture 100 / 100, mutations : aucun test concurrent trouvé | la couverture mesure les lignes parcourues, pas les entrelacements |

**Réflexes**, à appliquer à chaque cas d'usage qui écrit :

1. **Repérer la fenêtre** : entre la lecture et l'écriture, y a-t-il une attente (`await` réseau, IA, saisie humaine) ? Plus elle est
   longue, plus le conflit est probable ; courte ne veut pas dire nulle.
2. **Se demander « et si un autre écrit ici ? »** à chaque ligne entre lire et écrire, et écrire la réponse dans le plan du lot.
3. **Toute écriture dit d'après quoi elle a été décidée** : `WHERE Version = lue` ; le nombre de lignes écrites est LU, jamais ignoré.
4. **Création et remplacement sont deux opérations** : un upsert cache la disparition ou l'existence de la ligne.
5. **Une valeur calculée depuis un maximum ou un compte** (numéro, rang, quota) se calcule dans la transaction qui l'écrit, ou se
   protège par une contrainte unique dont la violation est un conflit, pas une panne.
6. **Garder la décision pure** : elle seule peut être rejouée sur l'état relu. Les effets (IA, courriel) ne se rejouent pas.
7. **Choisir par action** : rejouer ce qui reste juste, refuser (409) ce qui engage une personne sur ce qu'elle a vu.
8. **Ne jamais compter sur le client** ni sur un verrou en mémoire pour l'intégrité.
9. **Borner le rejeu** : trois essais, puis refus explicite.
10. **Tester l'entrelacement, pas la chance** : un point d'arrêt dans le faux port (`TaskCompletionSource`, `Barrier`) impose l'ordre ;
    jamais de `Sleep`. Délai borné (règles §6). Le test doit avoir échoué sur l'ancien code.
11. **Écrire des invariants** (statut = dernière transition) et les contrôler sur la base réelle, pas seulement en test : sonde RF0.
12. **Changer d'environnement rouvre les décisions** : du poste au serveur, relire celles qui supposaient un seul utilisateur.

Les réflexes 1 à 12 sont génériques : à verser dans `regles-de-travail.md` (nouvelle règle au §6, ligne « Concurrence » à
l'annexe) par un lot du HARNAIS, dans une session ouverte avec `-AvecHarnais` ; leçon (s) du prompt de reprise §2.

### 3.6 Lot CE1 (serveur), vérifié chez l'assistant le 23/12/2026

| Couche | Livré |
| --- | --- |
| Application | `Concurrence` (pure : version attendue, vérification, fusion à trois voies, trois essais) ; `DecisionsFiches.Conclure` et `Rejouer` (pures) ; `ServiceFiches` : `Jouer` (effets une fois, conclusion rejouée) et `Modifier` ; port : `LireVersionnee`, `Creer`, `Remplacer`, `IssueEcriture` |
| Infrastructure | schéma 5, migration 4 → 5 sans réécriture d'un contenu ; `Insertion` et `Remplacement` conditionnel au lieu de l'upsert |
| Web | `version` en dernier de `FicheVue` (`null` dans un cas de sonde) ; `version` facultative de `soumettre`, `decision`, `reprendre` (DEB-Q428) ; 409 `fiche.modifiee` |
| Contrats | `version` ajoutée aux six références de fiche partagées ; la page actuelle l'ignore jusqu'à CE2 |

Banc de l'assistant : application entière compilée (SDK 10.0.404), vrais tests exécutés sur des SUBSTITUTS de xUnit, de
Microsoft.Data.Sqlite (sur la vraie bibliothèque SQLite) et de `WebApplicationFactory` (vrai Kestrel) ; Negotiate et trois
adaptateurs d'IA remplacés. Témoin sur `7ed8791` : 2216 cas joués, 18 échecs dus au banc (chemins Windows, valeur masquée,
adaptateurs remplacés). Avec CE1 : 2262 cas, les mêmes 18, aucun autre. Mutations M167 à M186 : 20 détectées sur 20, dont M167,
qui retire la condition de version.

Écart au critère 1 du §3.3 : les tests ne se lancent pas tels quels sur `7ed8791`, dont le port n'a pas ces opérations ; le témoin
est la mutation M167 (S1, S2, S4) et M170 (S3), avec les mesures du §3.1 sur l'ancien code.

**Constaté au poste** (commit `4122c07`, publié et sauvegardé) : Domain 702, Application 485, Infrastructure 602, Web 505,
Architecture 57, total 2351, 0 échec ; lignes 5132 sur 5132, branches 2280 sur 2280. NON vérifié : migration d'une vraie base (RF).

**Ne pas livrer CE1 sur le serveur avant RF** : la migration est sans retour pour une version antérieure (§6.1).

### 3.7 Lot CE2 (page), vérifié chez l'assistant le 23/12/2026

| Couche | Livré |
| --- | --- |
| Application | `Concurrence.Exiger` (pure) ; `Soumettre`, `Decider`, `Reprendre` prennent la version vue, NON facultative ; `Attendue` et `Engage` supprimés : une version vue dit à elle seule que l'action engage |
| Web | `version` absente → 422 `version.absente`, sur les trois routes (solde DEB-Q428) |
| Page, pur | `version` exigée par le lecteur du contrat ; `estDepassee`, `apresRefusDepasse`, événement `depassee` du réducteur : fiche, cycle et conversation du serveur ; message, saisies, commentaire et écran gardés ; confirmation décochée ; refus affiché |
| Page, coquille | relecture dans la même attente que l'action ; relecture en échec → le refus d'origine, page inchangée |

Banc Chromium à DEUX onglets, vrai Kestrel et vraie bibliothèque SQLite, IA imitée répondant en 1,5 s ; huit scénarios dans les deux
maquettes : parcours seul sans faux conflit ; soumission d'un contenu changé ailleurs ; fiche soumise pendant un tour ; saisie
pendant un tour ; deux décisions ; saisie sur une fiche soumise ailleurs ; proposition acceptée ailleurs ; relecture en échec. CE2 :
16 sur 16. Témoin (serveur et page de CE1) : 12 échecs sur 16 ; les 4 réussites sont le parcours seul et la saisie pendant un tour,
déjà justes depuis CE1.

Tests : 2257 cas sur substituts, les mêmes 18 échecs du banc qu'avant le lot, aucun autre ; Vitest 1083 sur 1083, `tsc` et
`vite build` verts. Mutations : M187 à M195, 9 sur 9 ; MF213 à MF227, 15 sur 15.

**Constaté au poste le 25/12/2026** (commit `6f99195`, publié et sauvegardé) : Domain 702, Application 479, Infrastructure 602,
Web 506, Architecture 57, total 2346, 0 échec ; lignes 5138 sur 5138, branches 2284 sur 2284 ; Vitest 1083 sur 1083 : égaux aux
estimations. NON constaté : essai dans Edge.

**Page ouverte pendant la mise à jour du site** : elle n'envoie pas de version ; ses soumissions, décisions et reprises reçoivent
422 « rechargez la page », rien n'est écrit.

### 3.8 Lot CE3 : DEB-A38 corrigée, clôture de CE (25/12/2026)

**DEB-A38** : `recevoir` (réducteur, pur) remet aussi `decision` à sa valeur initiale quand le statut change, comme la confirmation
et le commentaire. Un test figeait l'ancien comportement (« Refuser » gardé) : aligné. Banc Chromium (build servi sous
`/Demonstrateur/`, API imitée, deux maquettes) : compléments demandés, fiche reprise, soumise de nouveau → « Valider » proposé,
2 sur 2 ; témoin (build de `6f99195`) : « Demander des compléments » gardé, 2 sur 2. Vitest 1084 sur 1084, `tsc` et `vite build`
verts ; mutations MF228 à MF230, 3 sur 3. Aucun fichier C# modifié.

Critères du §3.3 :

| # | État | Preuve |
| --- | --- | --- |
| 1 | tenu, avec l'écart du §3.6 | S1 à S4 et suppression pendant un tour ; témoin : mutations M167 et M170 |
| 2, 3 | tenus | tests de CE1 (§3.6), rejoués au poste |
| 4 | tenu sur bases d'essai | migration 4 → 5 (§3.6) ; la vraie base relève de RF (§6.3) |
| 5 | tenu | contrats partagés ; banc à deux onglets, 16 sur 16, témoin en échec (§3.7) |
| 6 | tenu | M167 à M195, MF213 à MF227 |
| 7 | tenu | §3.6, §3.7 ; CE3 : commit `c6db67b`, publié et sauvegardé, 2346 tests, 0 échec ; sorties de Vitest et de la couverture non transmises |

**CE est clos** ; DEB-A31 close. CE1 à CE3 ne vont pas sur le serveur avant RF (§6.1). Essai dans Edge conforme (§6.4).
DEB-Q429 confirmée le 25/12/2026.

## 4. Chantier JL — journal sans contenu, longueurs bornées (cadre)

- **Journal** (DEB-A32) : `CorpsRequete.Diagnostic` ne rend plus que longueurs, statut, nombre de messages et empreinte ; révise
  DEB-Q114, contraire à DEB-Q373. Relire toute écriture au journal sous le même angle.
- **Longueurs** (DEB-A34) : refus PURS `message.tropLong`, `rubrique.tropLongue`, `commentaire.tropLong` ; réglages lus strictement ;
  plafond d'octets par route avant lecture. Valeurs fixées d'après RF0 (DEB-Q426) : aucune fiche existante ne doit devenir
  impossible à enregistrer.
- **Critère de fin** : un texte témoin envoyé dans un message et dans un document n'apparaît dans aucun journal, réponse vide
  comprise ; limites en table de vérité ; mutations détectées ; critère 7 du §3.3.

### 4.1 Lot JL1 (journal), vérifié chez l'assistant le 25/12/2026

**Constat** : DEB-A32 était plus large que son énoncé. Quatre chemins menaient un contenu au journal, les trois derniers par le message
d'une exception que la route ou le classifieur journalise entière :

| Chemin | Avant | Depuis JL1 |
| --- | --- | --- |
| `CorpsRequete.Diagnostic` (réponse vide) | requête et réponse entières | statut, tailles, nombre de messages, empreinte, `finish_reason` |
| `GestionnaireLimiteDebit` (échec classé) | 300 caractères du corps | classe, statut, taille, `type`, `code` |
| `TranscripteurWhisper` (échec, réponse illisible) | 300 caractères du corps, texte dicté possible | statut, taille, `type`, `code` |
| échec NON classé (400, 422, 500…) | message du client OpenAI, qui cite l'explication du serveur | levé par `GestionnaireCorpsRequete` : statut, taille, `type`, `code` |

`ResumeCorps` (pure) décrit un corps sans le citer (DEB-Q430) : un identifiant repris est ASCII, sans espace, 64 caractères au plus.
Rien ne change pour l'agent : mêmes codes 503, même nouvel essai. Relu sans rien trouver d'autre : `QuotaAlbert` (statut et longueur),
pannes de SQLite (code), `CodecFiche` (codes et noms de propriétés d'une base corrompue).

Banc de l'assistant : code réel d'`IA/`, du Domaine et de l'Application compilé (SDK 10.0.116 d'Ubuntu, nuget.org inaccessible), vrais
tests d'`IA/` sur des SUBSTITUTS de xUnit et du client OpenAI. Témoin (`c6db67b`) : 324 cas, 0 échec ; JL1 : 370, 0 échec. Tests de
`JournalSansContenuTests` joués sur l'ancien code : 12 échecs. Mutations M196 à M208, 13 sur 13.

**Constaté au poste le 25/12/2026** (commit `8926b9a`, publié et sauvegardé) : Domain 702, Application 479, Infrastructure 648, Web 506,
Architecture 57, total 2392, 0 échec ; lignes 5170 sur 5170, branches 2306 sur 2306 ; Vitest 1084 sur 1084 : égaux aux estimations.

## 5. Chantier AC — accès à l'API (cadre)

- Identité Windows exigée sur tout `/api` sauf `api/sante` (révise DEB-Q166) ; droits par une décision PURE (DEB-Q425).
- **Dans le même lot**, contrôle d'origine PUR des requêtes qui écrivent (`Origin`, `Sec-Fetch-Site`) : l'identité Windows part
  d'elle-même avec chaque requête ; l'exiger sans ce contrôle ouvrirait une falsification de requête (CSRF).
- Limite de débit par login sur les routes qui appellent Albert (DEB-Q436, DEB-Q437) ; CSP, `nosniff`, `frame-ancestors` ;
  `AllowedHosts` (DEB-A36, DEB-Q440) ; HSTS laissé au serveur (DEB-Q439) ; nom de fichier hors du prompt (DEB-A37, DEB-Q438).
- **Critère de fin** : sans identité, 401 partout sauf `api/sante` ; table de vérité des droits ; origine étrangère refusée ; débit
  dépassé → 429 lisible ; Edge sans invite sur l'IIS local ; aucune violation de CSP en console ; critère 7 du §3.3.

| Lot | Contenu |
| --- | --- |
| AC1 | Identité sur toute l'API sauf `api/sante` ; contrôle d'origine des écritures (§5.1) |
| AC2 | Droits (DEB-Q425, révisée par DEB-Q435) : décision pure par le login du créateur, 403, page en lecture seule pour les autres (§5.2) |
| AC3 | Limite de débit par personne ; nom de fichier hors de tout ce que lit l'IA (§5.3) |
| AC3b | CSP, `nosniff`, `frame-ancestors` ; `AllowedHosts`. À part : un hôte mal réglé fait échouer `api/sante`, donc la livraison. Fin : aucune violation de CSP en console, dictée et .docx compris ; hôte étranger → 400 (§5.4) |
| AC4 | Documents : mesures, clôture de AC |

### 5.1 Lot AC1 (identité, origine), vérifié chez l'assistant le 25/12/2026

| Pièce | Livré |
| --- | --- |
| Identité | `RequireAuthorization` posé UNE fois sur le groupe `/api`, et sur `api/quota` ; `api/sante` seule anonyme, explicitement. Garde mécanique : `AccesApiTests` lit la table des routes composée ; une route ouverte par oubli fait échouer le test |
| Origine | `ControleOrigine.Admise` (pure, DEB-Q433), appliquée AVANT l'authentification ; refus 403 `origine.refusee`, rien n'est lu ni écrit |
| Page | 401 sans corps → « Votre identité Windows n'a pas été reconnue : rechargez la page… » |
| Sonde RF0 | versionnée, `specifications/sondes/RF0/` (DEB-Q432) |

**Falsification de requête reproduite** (Chromium, vrai Kestrel, vraie bibliothèque SQLite, page d'une autre origine qui envoie un formulaire
vers `…/propositions/intitule/accepter`) : sur `8926b9a`, HTTP 200, proposition acceptée à l'insu de l'agent, version 2 → 3 ; avec AC1, HTTP
403, fiche intacte. Parcours normal (créer, dialoguer, accepter) : aucune erreur en console.

Banc de l'assistant : application web entière compilée, vues Razor comprises (SDK 10.0.116), vrais tests de Web sur des SUBSTITUTS de
xUnit, de Microsoft.Data.Sqlite (sur la vraie bibliothèque SQLite), de `WebApplicationFactory` (vrai Kestrel) et de Negotiate. Témoin
(`8926b9a`) : 506 cas, 12 échecs dus au banc (chemins Windows, verrou de fichier, `TestServer`). AC1 : 547 cas, les mêmes 12. Vitest 1086
sur 1086. Mutations M209 à M219, 11 sur 11 ; MF231, 1 sur 1.

**Constaté le 25/12/2026** (commit `2f0964c`, publié ; « tout est ok pour le lot AC1 », sorties des tests non transmises : comptes ESTIMÉS
2433, Vitest 1086) : livré sur l'IIS local (`0.1.0+2f0964c…`) ; sans identité, `api/sante` 200, `api/fiches` 401, écriture d'un autre
site 403 (témoin, JL1 encore servie : 200, 200, 401) ; Edge conforme, Negotiate réel compris.

**Conséquence hors dépôt** : une sonde qui appelle l'API envoie désormais l'identité à CHAQUE requête (`-UseDefaultCredentials`), et non à
la seule création ; à adapter avant de les rejouer. `Livrer-Executable` et la release ne lisent que `api/sante` : inchangés.

**Ce que AC1 ne fait pas** : toute personne authentifiée peut encore modifier la fiche d'une autre ; c'est l'objet d'AC2.

### 5.2 Lot AC2 (droits), vérifié chez l'assistant le 25/12/2026

| Sur une fiche | Lire, télécharger | Saisir, dialoguer, joindre, classer, soumettre, décider, reprendre |
| --- | --- | --- |
| dont on est le créateur | oui | oui |
| d'une autre personne | oui | non : 403 `fiche.autreAuteur` |
| sans login (antérieure à Y) | oui | oui, toute personne authentifiée ; elle reste sans créateur |

| Couche | Livré |
| --- | --- |
| Domaine | `Droits.PeutModifier`, `Droits.Exiger` (purs), `Personne` (login normalisé) ; casse du login ignorée, comme Windows |
| Application | `Personne` NON facultative dans les neuf cas d'usage qui écrivent une fiche existante ; droit jugé juste après l'existence, avant la version, la règle métier, l'extraction et l'IA : le quota d'Albert n'est pas entamé |
| Web | personne lue de l'identité, jamais de `X-Agent` ; `droits` (`modifier`, `creePar`) en dernier de la consultation ; `FicheVue` et cas de sonde inchangés, sans login |
| Page | bandeau « Lecture seule » avec le créateur ; zone de message, boutons, catégorie et circuit retirés ; refus `fiche.autreAuteur` → fiche relue |

Garde mécanique : `DroitsApiTests` joue TOUTE route d'écriture `{id}` de la table des routes sur la fiche d'une autre ; une route ajoutée
sans droit échoue. Banc : Domain, Application et Infrastructure 1844 cas, 0 échec (AC1 : 1829) ; Web 555, les 12 échecs du banc déjà là ;
Vitest 1098 ; mutations M220 à M231 et MF232 à MF242, 23 sur 23. Chromium, deux maquettes, 13 constats sur 13, page ouverte pendant un
changement de droits comprise ; l'autre créateur y est posé en base.

**Constaté au poste le 25/12/2026** (commit `d51e90f`) : Domain 713, Application 483, Infrastructure 648, Web 555, Architecture 57, total
2456, 0 échec ; Vitest 1098 sur 1098 : égaux aux estimations. Couverture : première mesure manquée (DEB-A39, §7.2), la seconde a permis le
commit, sortie non transmise. **Edge** (développeur, 25/12/2026) : sur sa propre fiche, saisie et décision ouvertes, ok ; fiche d'un AUTRE
compte Windows : non vérifiable ce jour, reste à constater (« Lecture seule », aucun bouton). AC2b : commit `a26c8a4`, publié.

**Première livraison de `d51e90f` manquée** : site IIS arrêté pendant `Livrer-Executable`, qui n'a pas pu lire `api/sante` et est revenu à
`2f0964c`. Ce HEAD ne se livre plus (HAR-Q40) : AC2 est servi par le HEAD d'AC2b. Règle : « site arrêté » désigne le `dotnet run` du
poste, dont les DLL sont verrouillées ; l'IIS local, qui lit `C:\inetpub\Demonstrateur`, RESTE DÉMARRÉ, et `api/sante` doit
répondre 200 avant une livraison.

**Hors du droit, à dessein** : ménage et dépôt des cas (poste seulement, DEB-Q148) portent sur toutes les fiches. La dictée ne vise aucune
fiche ; son débit relève d'AC3.

### 5.3 Lot AC3 (débit, nom de fichier), vérifié chez l'assistant le 25/12/2026

**Débit** (DEB-A33). Une limite par minute ne suffit pas : à 6 tours par minute et 2 appels par tour (mesuré dans Edge, plan-v4), une personne
épuiserait les 500 requêtes du jour en 42 minutes environ. D'où deux fenêtres glissantes :

| Par personne | Par minute | Par 24 heures | Poste (`Localhost`) |
| --- | --- | --- | --- |
| Tours (message ou documents) | 6 | 60 | 60 et 2 000 (une passe de sondes ≈ 208 requêtes) |
| Dictées | 10 | sans limite | 60 par minute |

| Couche | Livré |
| --- | --- |
| Application | `DecisionsDebit.Juger`, `Refuser` (purs) : passages, instant et limites en entrée ; un refus n'est pas compté ; la plus longue attente est rendue |
| Infrastructure | `CompteurDebit` : état en mémoire par login (casse ignorée) et par usage ; horloge, verdict et écriture sous UN verrou (réflexe 5 du §3.5) |
| Web | `LimiterDebit` sur les trois routes qui appellent Albert, avant le cas d'usage : 429 `debit.depasse`, `Retry-After` en secondes ; section `Debit` lue strictement, arrêt au démarrage ; garde mécanique : `DebitApiTests` |
| Page | aucun code : le refus s'affiche, le message saisi est gardé |

Limites connues : un recyclage du pool remet les comptes à zéro ; toute requête admise compte, même refusée ensuite (document trop lourd,
fiche d'une autre) ; cinq personnes au plafond du jour (≈ 120 requêtes chacune) dépassent encore le quota commun (le 503 `panne.quota` de K5 reste le dernier recours).

**Nom de fichier** (DEB-A37), plus large que son énoncé : outre la marque, il partait à CHAQUE tour suivant, dans la mention « Document
joint : … » relue comme un message de l'agent. Marque réduite au rang et à l'empreinte ; `DecisionsDocuments.PourIA` (pure) rend « Document
joint n° 1 (5 822 caractères) ». L'historique enregistré, l'API et la page gardent les noms : aucune migration, fiches existantes comprises.

Banc de l'assistant : SDK 10.0.116, vrais tests sur des SUBSTITUTS de xUnit, de `WebApplicationFactory` (vrai Kestrel), de Negotiate, des
adaptateurs OpenAI et du dépôt (en mémoire ; tests SQLite non joués, code inchangé). Témoin (`a26c8a4`) puis AC3 : Domain 713 et 713 ;
Application 483 et 523 ; Infrastructure 562 et 566, 6 échecs du banc ; Web 555 et 578, 13 échecs du banc ; les mêmes échecs, aucun
autre. Vitest 1099 sur 1099, `tsc` et `vite build` verts. Mutations M232 à M251, 20 sur 20. Chromium, limite à 1 par minute : refus
affiché, message gardé, aucune exception.

**Constaté au poste le 25/12/2026** (commit `1dd79ef`) : Domain 713, Application 523, Infrastructure 652, Web 578, Architecture 57, total
2523, 0 échec : égaux aux estimations. Non transmis : couverture, Vitest, Edge. NON vérifié : effet du nouveau prompt de documents sur
le modèle (sonde de lecture `…\PJ2d\Lecture\` à rejouer).

### 5.4 Lot AC3b (en-têtes, hôtes admis), vérifié chez l'assistant le 25/12/2026

| Pièce | Livré |
| --- | --- |
| Politique de contenu | `EnTetesSecurite.Politique` (pure), une constante par environnement, sans calcul par requête : rien que le site, images `data:`, le seul script en ligne admis par son empreinte, aucun cadre. En `Localhost`, élargie au serveur de Vite |
| `nosniff` | sur toute réponse, fichiers statiques et page d'erreur compris ; posés APRÈS `UseExceptionHandler`, qui efface les en-têtes |
| Hôtes admis | `CompositionHotes.Lire` (pure, stricte) : noms séparés par « ; » ; vide, `*`, `0.0.0.0`, port, schéma ou tableau JSON → arrêt au démarrage, valeur jamais citée, AVANT l'ouverture de la base (donc avant une migration) |
| Page | largeur de la jauge posée par le CSSOM : posée par attribut, la politique la bloquait et la jauge restait vide |
| Gardes mécaniques | `EnTetesSecuriteTests` : tout script en ligne du HTML rendu a son empreinte, aucun style en ligne ; `politiqueContenu.test.ts` : sources du front sans attribut `style`, `innerHTML`, `eval` ni `blob:` |

**Trouvé au banc, manqué à la lecture** : l'attribut `style` de la jauge. Sans Chromium, la régression serait partie sur le serveur.

Banc de l'assistant : SDK 10.0.116, VRAIES sources de `WebApplicationFactory` et de `TestServer` (dépôt d'ASP.NET Core, v10.0.0) ;
substituts de xUnit, de Microsoft.Data.Sqlite (sur la vraie bibliothèque SQLite), de Negotiate et des adaptateurs OpenAI. Web : témoin
(`1dd79ef`) 578 cas, 16 échecs du banc (chemins Windows, valeur masquée, adaptateurs remplacés) ; AC3b 616, les mêmes 16. Vitest 1107 sur
1107, `tsc` et `vite build` verts. Mutations M252 à M270 et MF243, 20 sur 20, dont deux (M256, M258) après renfort des tests.

Chromium, vrai Kestrel sous `/Demonstrateur/`, les deux maquettes :

| Constat | `1dd79ef` | AC3b |
| --- | --- | --- |
| Parcours : thème, message, dictée, document joint, soumission, décision, .docx, graphiques | conforme (.docx et document joint non rejoués) | conforme, 0 violation |
| Script injecté dans la page | exécuté | bloqué |
| Page encadrée par un autre site | affichée | bloquée |
| Hôte étranger sur `api/sante` | 200 | 400 |
| Poste (`Localhost`, vrai serveur de Vite) | non rejoué | 0 violation, rechargement à chaud d'une feuille de styles compris |

**Limites connues** : une requête HTTP/1.0 sans en-tête `Host` reste admise (défaut d'ASP.NET Core ; un navigateur l'envoie toujours) ; le
rechargement à chaud de Visual Studio, qui écoute sur un port variable, serait bloqué au poste (sans effet avec `dotnet run`).

**Constaté au poste le 25/12/2026** (commit `49109f1`, publié et sauvegardé) : Domain 713, Application 523, Infrastructure 652, Web 616,
Architecture 57, total 2561, 0 échec : égaux aux estimations. IIS local : `0.1.0+49109f1…` servie ; hôte étranger sur `api/sante` → 400.
Edge : « ok » du développeur. Sorties de la couverture et de Vitest non transmises.

### 5.5 Lot AC4 (documents) : clôture d'AC (25/12/2026)

Critère de fin du §5 :

| Critère | État | Preuve |
| --- | --- | --- |
| Sans identité, 401 partout sauf `api/sante` | tenu | `AccesApiTests` ; IIS local : 200 et 401 (§5.1) |
| Table de vérité des droits | tenu, une réserve | tests du Domaine, `DroitsApiTests`, Chromium (§5.2) ; réserve ci-dessous |
| Origine étrangère refusée | tenu | falsification reproduite puis refusée ; IIS local : 403 (§5.1) |
| Débit dépassé → 429 lisible | tenu au banc | `DebitApiTests`, Chromium (§5.3) ; non provoqué au poste |
| Edge sans invite sur l'IIS local | tenu | §5.1 |
| Aucune violation de CSP en console | tenu | Chromium, 0 violation ; Edge : « ok » (§5.4) |
| Critère 7 du §3.3 | tenu | AC1 à AC3b publiés, dernier HEAD sauvegardé, 2561 tests, 0 échec ; sorties de la couverture (AC2 à AC3b) et de Vitest (AC3, AC3b) non transmises |

**Réserve** (DEB-Q445) : dans Edge, la fiche d'un AUTRE compte Windows en lecture seule n'a pas été vue, faute d'un second compte. À lever à la
première occasion, au plus tard pendant RF, où plusieurs personnes utiliseront le site. Un écart constaté ouvrirait une anomalie, sans
rouvrir AC.

**AC est clos** ; DEB-A33, DEB-A36 et DEB-A37 closes. Rien d'AC ne va sur le serveur avant RF (§6.1). Suite : JL2 et RF attendent l'accès au
serveur (relevé RF0, §6.2).

## 6. Chantier RF — reprise des fiches publiées le 11/12/2026

### 6.1 Ce qui est connu

| Point | État |
| --- | --- |
| Date | 11/12/2026 selon le développeur (23/12/2026) ; le dépôt n'a que la déclaration du 12/12/2026 (DEB-Q319) |
| Lieu | développeur : « en production » ; le dépôt ne connaît que le serveur dit « de développement » (`appsettings.Development.json`) : lu comme le même (DEB-Q422) |
| Version servie | `9980f3c` selon le développeur (28/12/2026), donc schéma 4 ; à constater par `api/sante` et RF0 (jamais relevée jusque-là, DEB-Q319) |
| Écarts de cette version à la V6 | JSON v1 inchangé, champs ajoutés tous facultatifs (`documents`, depuis PJ2) ; schéma 4 → 6 en un démarrage : 5 (CE, colonne `Version`), 6 (HY13, colonne `Echanges.Modele`, vide pour les échanges antérieurs) |
| Texte relu comme un état | `Triage.QuestionPerimetre`, `Triage.ClassementManquant`, `Dialogue.HorsPerimetre`, questions du catalogue : relus dans les messages ENREGISTRÉS ; les reformuler casserait les dialogues en cours. FIGÉS pendant la V6 |
| Retour arrière | une version antérieure refuse une base au schéma 6 : il faut remettre la copie d'avant, donc perdre les fiches créées depuis |

### 6.2 Relevé RF0, hors dépôt, avant tout code

`C:\Dev\Sondes\Demonstrateur\RF0\` (`Sonder-Base.mjs`, `Sonde-Base.mjs`, `LISEZMOI.md`) : lit une COPIE de la base du serveur, en
lecture seule, et rend des comptes, des longueurs et des identifiants techniques, **jamais un contenu ni un login**. Relève :
schéma, intégrité, fiches par statut, brouillons dialogués, fiches à compléter, sans login, sans classement ; longueurs (médiane,
95e centile, maximum) ; numéros manquants ; écarts d'invariants (statut différent de la dernière transition, numéro effacé,
décision perdue, cycle rompu), c'est-à-dire les traces de DEB-A31. Relever aussi `api/sante` (`version`) du serveur.

### 6.3 Critère de fin

| # | Critère | Preuve |
| --- | --- | --- |
| 1 | Relevé RF0 inscrit ici | rapport JSON ; version servie |
| 2 | Répétition sur une COPIE, IIS local, code de la V6 | mêmes nombres de fiches, d'échanges et de transitions ; contenus JSON identiques à l'octet après migration ; chaque fiche consultée en 200 |
| 3 | Fiches POURSUIVIES, pas seulement lues | sur la copie, dans Edge : un brouillon dialogué reçoit un tour ; une fiche à compléter est reprise ; une fiche validée rend son .docx ; une fiche sans login suit DEB-Q425 |
| 4 | Fiches en écart (RF0) | liste arbitrée une à une par le développeur (DEB-Q427), aucune réparation automatique |
| 5 | Livraison sur le serveur | `AllowedHosts` (nom du site, celui de `Site.UrlSante` compris) déjà au fichier des secrets (§5.4) ; site arrêté, base copiée et la copie RELUE par RF0, migration, `api/sante` à la version livrée, RF0 rejouée : comptes égaux à ceux d'avant |
| 6 | Retour arrière répété sur l'IIS local | base au schéma d'avant remise, version précédente servie |

`release.yml` et `docs/deploiement-serveur-Demonstrateur.md` : faits par RF1 (§6.5). `download: build`
gardé tel quel (DEB-Q448, réserve de W3s levée sur documentation) ; à constater à la première release.

### 6.4 Préparation du 25/12/2026

**Sonde RF0** : la version du 23/12 n'a été retrouvée ni sur le poste, ni dans l'archive, ni dans le projet. Réécrite d'après le schéma
de production (`RF0c.zip`, puis versionnée par AC1, `specifications/sondes/RF0/`) : 29 lectures d'essai sur bases fictives, textes témoins jamais rendus. RF0b annonçait à tort
« copie modifiée » (SQLite crée un `-wal` vide en lisant) : corrigé.

**Répétition sur l'IIS local** (données d'essai du développeur, PJ3b → CE3) :

| Relevé | Avant | Après |
| --- | --- | --- |
| Schéma | 4 | 5 |
| Fiches, échanges, transitions | 27, 188, 66 | 27, 188, 66 |
| Statuts, longueurs, numéros | 12 brouillons, 15 validées ; 15 numéros sans trou | identiques |
| Fiches en écart | 0 | 0 |

`Livrer-Executable` : « LIVRAISON RÉUSSIE », `0.1.0+c6db67b…`. `fiches.db` a la même empreinte dans les deux relevés ; la migration tient
dans un `-wal` de 4 152 octets, une seule page : aucune fiche réécrite. Une copie SANS son `-wal` aurait perdu la migration.

Ces relevés ne remplacent ni RF0 ni le critère 2 : la base est celle du développeur, ses maximums (message 155, rubrique 1 208,
commentaire 52) ne fixent pas les longueurs de JL2. Le serveur n'est pas accessible le 25/12/2026 ; procédure complète (copie site
arrêté, relue par la sonde, puis répétition, puis livraison) dès qu'il l'est. Schéma 4 sur le serveur : déduit (Y y est validé,
DEB-Q319), à constater.

**Essai dans Edge sur l'IIS local** (CE3, base migrée, développeur, 25/12/2026) : fiche d'avant le 11/12 ouverte ; deux décisions
concurrentes, la seconde refusée et la page relue (EB-2026-0016 reste « Validée ») ; soumission d'une fiche modifiée ailleurs refusée, case
décochée ; « Valider » proposé après des compléments ; ancien brouillon poursuivi. Cinq gestes sur cinq conformes.

La copie de la base contient ce que des testeurs ont écrit et leurs logins : hors dépôt, jamais jointe à une session, supprimée à
la clôture de RF. Seul le rapport RF0 se transmet.

### 6.5 Lot RF1 (préparation de la release), vérifié chez l'assistant le 27/12/2026

**DEB-A35 était plus large que son énoncé** : le script n'avait aucune reprise sur erreur. Toute erreur entre la mise hors ligne et la
bascule laissait le site en maintenance (sauvegarde refusée, copie en échec ou tronquée, chemin physique refusé) ; une erreur pendant le
retour arrière aussi. Second défaut, trouvé en écrivant le banc : la base était copiée après une attente fixe de 5 s, alors qu'un tour en
cours a 10 s pour finir ; son écriture manquait à la copie, donc au retour arrière.

| Pièce | Livré |
| --- | --- |
| Décision, pure | `Get-Reprise` (dernière étape commencée → actions), `Test-Bloquante`, `Get-Conclusion` (message) |
| Coquille | chaque action de reprise est tentée même si la précédente échoue, sauf après une action bloquante ; chemin physique récrit seulement s'il diffère |
| Copie de la base | 15 s, puis ouverture EXCLUSIVE de chaque fichier (30 s au plus) : preuve que l'application l'a lâché ; taille relue, à l'aller comme au retour |
| `app_offline.htm` | gardé dans l'ancien dossier jusqu'au verdict |
| Banc | `specifications/sondes/RF1/Eprouver-Release.ps1` : script extrait du YAML tel quel, faux IIS, fausse base, horloge simulée, une panne à la fois |
| Documents | procédure de déploiement réécrite pour la V6 (relevé, répétition, retour arrière à la main) ; exemple des pipelines aligné |

Banc (PowerShell 7.4.6) : RF1 22 scénarios conformes sur 22 ; témoin (`24ba2c9`) 5 sur 22, dont 6 où le site reste hors ligne alors qu'il
pouvait être rétabli. Mutations M277 à M288, 12 sur 12. YAML relu par un analyseur ; aucune expression de modèle.

**Constaté au poste le 27/12/2026** (commit `897e1c7`) : 2566 tests, 0 échec ; banc 22 sur 22 sous Windows PowerShell 5.1.26100.

**NON vérifié** : vrai IIS, vrai agent, Azure DevOps. **Limite** : une release annulée
ou un agent arrêté en cours de route n'exécute aucune reprise ; procédure de déploiement §8.2.

## 7. Décisions et anomalies

### 7.1 Décisions

| N° | Décision |
| --- | --- |
| DEB-Q459 | (hors V6, 30/12/2026, proposée le 29/12, reprise du développeur valant accord, CONFIRMÉE le 30/12/2026 : « comportement attendu conforme » ; lot HY18, livré par HY18b ; RÉVISE DEB-Q195 et DEB-Q203 sur « au premier message seulement ») Après un refus du triage, tant que la fiche est sans catégorie, le message suivant est classé comme une nouvelle demande, sauf s'il est inexploitable (DEB-Q458). Juste après un refus ou la réponse fixe, il peut être refusé à son tour ; plus tard, jamais d'arrêt (DEB-Q234). Refus et essais manqués partagent la limite de trois appels. La réponse fixe (DEB-Q343) reste décidée sans appel. Écarté : classer à la fin du dialogue SEULEMENT (la catégorie choisit les questions, la qualification d'incident et l'arrêt). Limite : une fiche refusée par « non » à la question fixe garde sa catégorie à confirmer et n'est pas reclassée |
| DEB-Q458 | (hors V6, 29/12/2026, « oui » du développeur à la correction de DEB-A46 ; formes choisies par l'assistant ; lot HY17) Une non-réponse (« je ne sais pas », « ? ») n'est jamais proposée, même par l'IA. La rubrique est PASSÉE : marque sur la fiche (`passees`, JSON facultatif, sans migration), plus jamais questionnée, toujours obligatoire, nommée avant le résumé. Une réponse incertaine mais porteuse de contenu reste proposée. Écarté : relire la marque dans le texte des messages (fragile, §8) |
| DEB-Q457 | (hors V6, 29/12/2026, développeur : « le résultat, qq soit le modèle devrait être identique », puis « accord » ; lot HY15 ; CONSTATÉE le 29/12/2026 avec gemma et gpt-oss) « Résumé » envoyé après la relance qui y invite : UN appel, à la place de l'appel ordinaire, au schéma d'un seul champ obligatoire (`resume_fiche`), sur les rubriques retenues, à défaut proposées, sans le dialogue. Message fixe de l'application ; texte dans la seule rubrique Résumé. Résumé vide → composition de DEB-Q456. Tout autre message suit le dialogue ordinaire. Limite : l'emplacement, le message et la forme demandée ne dépendent plus du modèle, la rédaction si. Écarté : durcir les consignes ordinaires (effet propre à chaque modèle, à remesurer par sondes) |
| DEB-Q456 | (hors V6, 29/12/2026, « accord » du développeur ; lot HY14 ; RÉVISE DEB-Q451) Résumé oublié par l'IA : composé par l'application des valeurs retenues, à défaut des propositions en attente ; l'invitation à accepter d'abord est supprimée. DEB-Q451 les excluait parce que l'agent peut encore les rejeter, mais le résumé rédigé par l'IA les reprend déjà, et l'agent accepte ou corrige le résumé lui-même. Limite : une rubrique corrigée ensuite n'est pas répercutée dans le résumé |
| DEB-Q453 | (hors V6 : colonne « Modèle » de la liste, lot HY13 ; historique) |
| DEB-Q449 | (hors V6 : Albert en panne, lot HY10 ; historique) |
| DEB-Q448 | (27/12/2026, version relevée par le développeur, postérieure à 2022 ; l'application de RF1b vaut accord ; TRANCHE DEB-Q312) `release.yml` garde ses ressources `pipelines`, son environnement et `download: build`. D'après la documentation de Microsoft, `download` appelle la tâche des artefacts de BUILD quand l'artefact en est un (W3s) ; seuls les artefacts de PIPELINE sont refusés sur un serveur interne. La réserve de W3s, qui supposait le contraire, est retirée. À constater à la première release : le téléchargement précède tout effet sur le site. Repli s'il échoue : `DownloadBuildArtifacts@1`, `buildId` = `resources.pipeline.build.runID`. Version exacte non écrite ici (dépôt public) |
| DEB-Q447 | (27/12/2026, choix de l'assistant dans RF1 ; l'application du lot vaut accord) Pendant un retour arrière, si la base ou le chemin d'avant ne peut pas être remis, le site RESTE hors ligne, message à l'appui. Écarté : le remettre en ligne quand même (une version sur la base d'une autre : refus du schéma, ou `-wal` étranger, donc base corrompue) |
| DEB-Q446 | (27/12/2026, développeur : « avançons sur des sujets indépendants », Albert et le serveur indisponibles ; lot RF1 proposé juste avant) RF s'ouvre par sa seule préparation, JL restant ouvert : exception à DEB-Q141, comme RF0, car rien n'y dépend de JL2 |
| DEB-Q445 | (25/12/2026, proposée par l'assistant ; l'application d'AC4 vaut accord) AC clos avec une réserve écrite : lecture seule de la fiche d'un autre compte Windows, prouvée par les tests et au banc, non vue dans Edge. Écarté : garder AC ouvert jusqu'à disposer d'un second compte |
| DEB-Q444 | (25/12/2026, « recommandations ok » ; faite par AC3b) `AllowedHosts` vide ou `*` → arrêt au démarrage. ASP.NET Core lit une valeur vide comme « tous les hôtes », sans rien dire (relevé dans ses sources) |
| DEB-Q443 | (25/12/2026, « recommandations ok » ; faite par AC3b) Politique de contenu ÉLARGIE à Vite en `Localhost`, jamais émise ailleurs. Écarté : aucune politique au poste (une violation ne se verrait qu'après livraison) |
| DEB-Q442 | (25/12/2026, « recommandations ok » ; faite par AC3b) Script du thème admis par son EMPREINTE, constante vérifiée sur le HTML rendu. Écartés : nonce (un tirage par page, sans gain ici) ; fichier externe (requête bloquante ou éclair de thème) |
| DEB-Q441 | (hors V6 : tickets GitHub, lot HY7 ; historique) |
| DEB-Q440 | (25/12/2026, « recommandations ok » ; faite par AC3b) `AllowedHosts` = `localhost` par défaut ; le nom du serveur dans le fichier des secrets (`AllowedHosts`), jamais dans le dépôt public. Un oubli → 400, `api/sante` comprise, donc retour arrière de la livraison. À inscrire à la procédure de RF |
| DEB-Q439 | (25/12/2026, « recommandations ok » ; révise le §5) HSTS NON émis par l'application : il vaut pour tout le nom d'hôte et forcerait HTTPS sur les autres sites du serveur ; à l'administrateur d'en décider |
| DEB-Q438 | (25/12/2026, « recommandations ok » ; révise DEB-Q392 et DEB-Q395 pour ce que lit l'IA) Nom d'un fichier joint remplacé par le rang du document dans tout ce qui part à l'IA ; gardé en base et à l'écran. Écarté : échapper le nom (aucun échappement n'est sûr face à un modèle) |
| DEB-Q437 | (25/12/2026, « recommandations ok ») Débit par personne : 6 tours par minute et 60 par 24 heures glissantes, 10 dictées par minute ; plus large en `Localhost` |
| DEB-Q436 | (25/12/2026, « recommandations ok ») Débit jugé par une décision PURE, état en mémoire du processus. Écartés : `RateLimiter` d'ASP.NET Core (ne prend pas `TimeProvider` : tests liés à l'horloge réelle) ; compte en base (une écriture par tour pour une limite qui ne garantit aucune intégrité) |
| DEB-Q435 | (25/12/2026, développeur : « les fiches d'un autre auteur sont en lecture seule », « pour le poc, le créateur de la fiche peut aussi la valider », « le créateur d'une fiche est son seul valideur en l'état actuel du poc » ; RÉVISE DEB-Q425) La décision du chef, toujours simulée, revient au SEUL créateur de la fiche ; consigner le login du décideur devient sans objet. Fiches sans login : modifiables par toute personne authentifiée. Vaut pour le POC : un usage réel demanderait un agent et un chef distincts (§8) |
| DEB-Q434 | (25/12/2026, développeur : « oui, on cloisonne avec AC ») AC s'ouvre avant JL2, qui attend le serveur ; découpage en AC1 à AC4 (§5), choix de l'assistant |
| DEB-Q433 | (25/12/2026, choix de l'assistant dans AC1 ; lot validé par le développeur, son application valant accord) Origine d'une écriture jugée sur `Sec-Fetch-Site` (`same-origin` ou `none`), à défaut sur `Origin` comparé à l'hôte, port compris ; ni l'un ni l'autre : admise, car aucune page n'envoie une écriture d'un autre site sans eux (outils et sondes). Écartés : jeton anti-falsification (état et clés Data Protection à gérer, sans gain ici) ; refuser une requête sans en-tête (casserait les sondes sans protéger davantage) |
| DEB-Q432 | (25/12/2026, « oui » du développeur ; faite par AC1) Versionner la sonde RF0 (`specifications/sondes/RF0/`) : elle ne contient aucune donnée, et sa première version, hors dépôt, s'est perdue |
| DEB-Q431 | (25/12/2026, « recommandation ok ») JL en deux lots : JL1, journal, sans attendre RF0 ; JL2, longueurs, après RF0 (DEB-Q426 inchangée) |
| DEB-Q430 | (25/12/2026, « recommandation ok » ; révise DEB-Q114) D'un échange avec l'IA, le journal ne garde que le statut, la classe d'échec, les tailles, le nombre de messages, une empreinte et des identifiants courts (`type`, `code`, `finish_reason`) ; la phrase d'explication d'Albert est perdue. Écartés : l'extrait de 300 caractères (la fuite reste) ; le masquage (aucun n'est sûr sur un texte libre) |
| DEB-Q429 | (23/12/2026, choix de l'assistant dans CE2 ; CONFIRMÉE par le développeur le 25/12/2026) La page relit la fiche sur trois refus que seule une page dépassée provoque : `fiche.modifiee`, `fiche.nonModifiable`, `proposition.absente`. `version` exigée par l'API, 422 `version.absente`. Écartés : relire sur tout refus (une requête de plus, et une panne d'Albert ferait décocher la confirmation) ; comparer les statuts dans la page (règle métier, DEB-Q50) |
| DEB-Q428 | (SOLDÉE par CE2 le 23/12/2026 : `version` obligatoire) (23/12/2026, choix de l'assistant dans CE1) `version` FACULTATIVE dans `soumettre`, `decision` et `reprendre` jusqu'à CE2, qui la rendra obligatoire avec la page : la rendre obligatoire dès CE1 casserait la page entre les deux lots. Sans elle, la version lue au premier essai fait foi : deux décisions simultanées sont déjà départagées, mais une page restée ouverte sur un ancien état peut encore soumettre |
| DEB-Q427 | (23/12/2026, « recommandations ok ») Fiches déjà corrompues par DEB-A31 : signalées par RF0, corrigées une à une sur décision du développeur. Écarté : réparation automatique (l'état juste ne se déduit pas toujours des traces) |
| DEB-Q426 | (23/12/2026, « recommandations ok ») Longueurs maximales de JL fixées après RF0, au-dessus du maximum observé ; une valeur existante plus longue reste lisible |
| DEB-Q425 | (RÉVISÉE par DEB-Q435 : décision réservée au créateur) (23/12/2026, « recommandations ok ») Droits (AC) : lecture par toute personne authentifiée ; saisie, dialogue, soumission et reprise par le créateur (`creePar`) seul ; décision du chef toujours simulée (DEB-Q3), ouverte à toute personne authentifiée, son login consigné ; fiche sans login modifiable par toute personne authentifiée |
| DEB-Q424 | (23/12/2026, « recommandations ok ») Conflit traité PAR ACTION (§3.2) : saisie et tour rejoués ; soumission, décision et reprise refusées en 409 si la version affichée n'est plus la bonne |
| DEB-Q423 | (23/12/2026, « recommandations ok » ; révise DEB-Q26) Concurrence optimiste : colonne `Version` (schéma 5), conflit constaté par l'adaptateur, rejeu de la décision pure, trois essais au plus |
| DEB-Q422 | (23/12/2026, demande du développeur : « prendre en compte la reprise des fiches publiées en production le 11/12/2026 » ; lecture confirmée, « recommandations ok ») « Reprise » = la base du serveur est gardée en place, migrée, et ses fiches se poursuivent en V6 ; « production » = le serveur où le site a été publié (DEB-Q319). Chantier RF. Autre lecture possible : importer ces fiches dans une AUTRE base ; elle demanderait un outil d'import, avec les numéros à arbitrer |
| DEB-Q421 | (23/12/2026, demande du développeur : « inscrire les erreurs ou les réflexes à développer pour traiter la concurrence ») Inscrits au §3.5 ; à verser aux règles de travail par un lot du harnais |
| DEB-Q420 | (23/12/2026, développeur : « ok pour la V6 ») Ouverture de la **V6** : CE, JL, AC, RF, dans cet ordre ; plan `specifications/plan-v6.md`, créé par CE0 ; `Session.Documents` : prompt de reprise et ce plan |

### 7.2 Anomalies (analyse du 23/12/2026)

| N° | Anomalie | Chantier |
| --- | --- | --- |
| DEB-A31 | Écriture sans condition de version : mise à jour perdue, statut et numéro effacés, double décision (§3.1). CLOSE par CE1 et CE2 (§3.8) | CE |
| DEB-A32 | Réponse vide de l'IA : requête ENTIÈRE au journal (`CorpsRequete.Diagnostic`), texte des documents compris, contre DEB-Q373 ; trois autres chemins trouvés le 25/12/2026. CORRIGÉE par JL1 (§4.1) | JL |
| DEB-A33 | (identité et origine : AC1, §5.1 ; droits : AC2, §5.2 ; débit : AC3, §5.3 : CORRIGÉE) API anonyme sauf création et envoi de documents : lecture, saisie, soumission, décision et logins (`creePar`) ouverts à qui atteint le serveur ; quota d'Albert épuisable (500 requêtes, 25 par minute : 20 minutes) | AC |
| DEB-A34 | Aucune longueur maximale d'un message, d'une rubrique, d'un commentaire (au banc : message de 5 M de caractères remis à l'IA, intitulé de 20 M rendu par la liste) | JL |
| DEB-A35 | (CORRIGÉE par RF1, §6.5, au banc ; à constater à la livraison de RF) `release.yml` : une copie de la base en échec laisse le site hors ligne (`app_offline.htm` jamais retiré) | RF |
| DEB-A36 | (CORRIGÉE par AC3b, §5.4 ; HSTS laissé au serveur, DEB-Q439) Ni CSP, ni `nosniff`, ni protection contre l'encadrement, ni HSTS posés par l'application ; `AllowedHosts` = `*` | AC |
| DEB-A37 | Nom d'un fichier joint écrit dans la marque du prompt, hors du préfixe de DEB-Q408 ; effet sur le modèle non mesuré. Second chemin trouvé le 25/12/2026 : la mention relue dans l'historique. CORRIGÉE par AC3 (§5.3) | AC |
| DEB-A38 | (banc de CE2 ; antérieure à la V6) Après « Demander des compléments », la liste « Décision » garde ce choix à la soumission suivante de la même page, au lieu de « Valider ». CLOSE par CE3 (§3.8), l'application du lot valant accord | CE |
| DEB-A54 | (30/12/2026, vue sur l'écran de recette de HY18b, cause lue dans `vue.ts` ; OUVERTE, au reliquat, sans effet sur la fiche) Pendant une question d'incident (« Personnes touchées »), la fiche marque « question en cours » sur la prochaine RUBRIQUE (« Difficultés rencontrées »), qui n'est pas celle posée. Correction envisagée : aucune rubrique marquée tant qu'un fait est demandé | page |
| DEB-A53 | (29/12/2026, essai du développeur avec gemma ; antérieure aux lots HY17 ; CORRIGÉE par HY18) Première demande hors périmètre, puis vraie panne : jamais classée, donc dix rubriques au lieu de sept, incident non qualifié, aucune priorité | dialogue |
| DEB-A52 | (29/12/2026, essai du développeur avec gemma, défaut de HY17 ; CORRIGÉE par HY17b) Une rubrique passée renseignée dans le dialogue faisait composer le résumé par l'application, en liste, sans que l'agent l'ait demandé | dialogue |
| DEB-A51 | (29/12/2026, relecture du code, réplique SQLite ; OUVERTE, au reliquat) Version du schéma lue hors de la transaction de migration : de deux processus qui démarrent ensemble sur une base à migrer, le second échoue (« duplicate column name »), données intactes. Correction envisagée : relire la version dans la transaction | base |
| DEB-A50 | (29/12/2026, relecture ; OUVERTE, au reliquat) Quitter la page pendant un tour perd le message, quota consommé ; à la lecture du code, l'abandon est journalisé en erreur (`FiltrerPannes`). Correction envisagée : ne pas journaliser une annulation du client ; finir le tour malgré l'abandon, à décider | dialogue |
| DEB-A49 | (29/12/2026, relecture ; OUVERTE, au reliquat) Aucun délai global d'un tour : environ 150 s au pire (classement 30 s, deux appels de 60 s), sans progression ni annulation. Correction envisagée : un budget de temps par tour | dialogue |
| DEB-A48 | (29/12/2026, rejouée sur le vrai code ; OUVERTE, au reliquat) Un message ne dit pas à quel état il répond : envoyé d'un onglet dépassé, il est rangé dans la rubrique de la question suivante. Correction envisagée : version affichée exigée, comme DEB-Q424 | concurrence |
| DEB-A47 | (29/12/2026, rejouée ; OUVERTE, au reliquat) « Accepter » et « Rejeter » portent sur la proposition courante, même différente de celle affichée. Correction envisagée : version affichée exigée, avec DEB-A48 | concurrence |
| DEB-A46 | (29/12/2026, rejouée ; CORRIGÉE par HY17) Une fiche remplie de « je ne sais pas » devenait complète et se soumettait ; « résumé » envoyé trop tôt remplissait une rubrique | dialogue |
| DEB-A45 | (29/12/2026, essai du développeur avec gpt-oss ; hors V6 ; CORRIGÉE par HY15) Sauts de ligne d'une proposition perdus à l'écran : le résumé composé par l'application se lisait d'un bloc | dialogue |
| DEB-A44 | (29/12/2026, essai avec gpt-oss ; hors V6 ; CORRIGÉE par HY14) « Résumé » envoyé avant toute acceptation, comme l'application y invite : l'IA l'annonce sans le proposer, l'application refuse de le composer et répète la même invitation | dialogue |
| DEB-A43 | (29/12/2026, lue dans le code, non constatée ; OUVERTE, au reliquat) Une IA muette jusqu'au délai est annoncée « injoignable (réseau ou proxy) », comme une connexion impossible. Correction envisagée : un message distinct, choisi par `LimiteDebit.Classer`. Relu le 29/12/2026 : le délai de CONNEXION (10 s, `TransportHttp`) devrait lever lui aussi une `TimeoutException`, à prouver par un test ; à typer dans `GestionnaireLimiteDebit`, sinon un proxy muet passerait pour une IA lente | dialogue |
| DEB-A39 | (25/12/2026) Échec intermittent de deux tests SQLite d'Infrastructure (`Remplacer_avec_le_numero_d_une_autre_fiche…`, `Les_colonnes_des_transitions…`), vu une fois, sous la collecte de couverture ; 30 passages sans collecte, 0 échec. Message non relevé, cause NON établie ; hypothèse : `BaseTemporaire.Dispose` supprime le fichier en un seul essai (comme DEB-A20 côté Web). OUVERTE, non bloquante : lire le message à la prochaine occurrence avant de corriger | tests |

## 8. Hors de la V6 (reliquat)

Consignes de l'IA contradictoires sur le résumé (`PromptFiche`) : la règle 10 le limite aux valeurs retenues et à celles proposées dans la
même réponse, le guide de la rubrique admet toute valeur retenue ou proposée. À aligner sur le guide (DEB-Q456) quand les sondes reprendront,
gemma remesuré d'abord. Cause probable, non prouvée, de l'oubli de gpt-oss (DEB-A44). Sans effet depuis HY15 quand le résumé est demandé
comme l'application y invite (DEB-Q457).

Classement de FIN de dialogue (idée du développeur, 29/12/2026) : à la demande du résumé, si la catégorie manque ou reste à confirmer, la
PROPOSER d'après la fiche, jamais remplacer une catégorie nette. À mesurer avant : consignes éprouvées sur la demande initiale seulement.

État du dialogue porté par un type d'échange au lieu du texte des messages ; pagination de la liste (SQL rejoué : environ 90 ms
pour 5 000 fiches, 360 ms pour 20 000) ; classement des pannes d'Albert remonté au port (Web dépend d'`Infrastructure.IA`) ;
constructeurs de `ServiceFiches` gardés pour les seuls tests ; bancs du navigateur non versionnés ; analyseurs C# et ESLint absents ; audit NuGet bloquant et `packages.lock.json` ; sauvegarde
périodique de la base, purge et suppression d'une fiche (RGPD) ; séparation de l'agent et du chef de service qui décide (DEB-Q435).

## 9. Clôture de la V6

Sur le modèle du plan-v5 §6 : quatre chantiers clos, dernier lot appliqué, publié et sauvegardé, `Ouvrir-Session` conforme, tests
comptés sans échec → V6 close, ce plan figé.
