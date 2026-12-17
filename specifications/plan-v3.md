# Plan de la V3 du démonstrateur « Expression de besoin »

> Version 3.52 du 17/12/2026, FIGÉE (lot U6d : critère 5 de U, **U clos**, contrôle de clôture, **V3 close**, §2, §6, §8.5, §8.12) ; 3.51 du 17/12/2026 (lot U6c : mesures de U5 à U6b, DEB-Q321 à DEB-Q324, critère 3 de U tenu, §2, §4, §8.5, §8.12) ; 3.50 du 16/12/2026 (lot HY4 : DEB-Q320, exception de sécurité, §4) ; 3.49 du 12/12/2026 (lot Z2 : mesures de Z1, **Z clos**, §2, §10.6) ; 3.48 du 12/12/2026 (lot Z1 : code du chantier Z, M65 à M72, MF118 à MF124, §2, §10.4, §10.5) ; 3.47 du
> 12/12/2026 (lot Z0 : ouverture du chantier Z, DEB-Q315 à DEB-Q318 tranchées, §1, §2, §4, §9.7,
> §10) ; 3.46 du 12/12/2026 (lot W3f : W et Y clos sur le serveur, DEB-Q315 à DEB-Q319, DEB-A23 et DEB-A24 closes,
> §2, §3.4, §3.13, §4, §5, §9.3, §9.7) ; 3.45 du 08/12/2026 (lot W3s : artefacts de build, §3.4) ; 3.44 au lot W3r (DEB-A24, §3.4, §5) ; 3.43 au lot W3q (Node 24 ou 26, DEB-Q314, §3.4, §4) ; 3.42 au lot W3p (SDK 10.0.404, DEB-Q313 tranchée, DEB-A22 close, §3.4, §4, §5) ; 3.41 au lot W3o (DEB-A22, DEB-A23, DEB-Q313, §3.4, §4, §5) ; 3.40 au lot W3n (pipelines sans expression de modèle, DEB-Q312, §3.4, §4) ; 3.39 au lot W3m (pool d'agents `netcore` par défaut du build, §3.4) ; 3.38 au lot W3l (W3i à W3k inscrits, exemple des pipelines, §3.4) ; 3.37 au lot W3h (mesures de W3g, DEB-A21 close, §2, §3.4, §3.12, §5) ; 3.36 au lot W3g ( DEB-A21, WebDAV retiré du site, §2, §3.4, §3.12, §5 ; mesures de Y2, §9.6) ; 3.35 au lot Y2 (colonne « Login Windows » de la liste, §2, §9.6) ; 3.34 au lot Y1c (mesures de Y1b, critères 1 et 2 de Y tenus, §2, §9.5) ; 3.33 au lot Y1b (Y1 corrigé) ; 3.32 au lot Y1 (serveur du chantier Y) ; 3.31 au lot Y0 (ouverture du chantier Y,
> login Windows du testeur, DEB-Q303 à DEB-Q309, §2, §9) ;
> 3.30 au lot W3c ( chemin du fichier des secrets du serveur, DEB-Q301, DEB-Q302, §3.4, §3.11) ;
> 3.29 au lot W3e (mesures de W3d, preuve sur l'IIS local, W3 tenu, DEB-A20 close, §3.11, §5) ;
> 3.28 au lot W3d (DEB-A20, ménage des dossiers de test) ; 3.27 au lot W3b (W3
> corrigé, collection non parallélisée, §3.11) ; 3.26 au lot W3 (fichier
> des secrets du serveur, DEB-Q299, DEB-Q300, §3.11) ; 3.25 au lot U4c
> (badge « Priorité » masqué, DEB-Q298, §8.11) ; 3.24 au lot U4b (mesures de
> U4, critère 4 de U tenu, §8.10) ; 3.23 au lot U4 (badge
> « Priorité » de la page Dialogue, §8.10) ; 3.22 au lot U3c (mesures de
> U3b, §8.9) ; 3.21 aux lots U3 et U3b (qualification branchée, DEB-Q295
> à DEB-Q297, §8.9) ; 3.20 au lot U2b (mesures de U2,
> critère 1 de U tenu, §8.8 ; DEB-Q294, préalables de W3, §3.10) ;
> 3.19 au lot U2 (domaine pur de U, DEB-Q289 à DEB-Q293, §8.7) ; 3.18 au lot U1b (mesures de U1, DEB-Q285 à DEB-Q288, §8.5, §8.6) ; 3.17 au lot U0 (ouverture du chantier U, qualification d'incident, DEB-Q279 à DEB-Q284, §8) ; 3.16 au lot X2b (mesures de X2d, X clos, §7.7, §7.8) ; 3.15 au lot X2d (mesures de X2c, DEB-Q277, DEB-Q278, §7.6, §7.7) ; 3.14 au lot X2c (mesures de X2, DEB-Q276, DEB-A18, DEB-A19, §7.5, §7.6) ; 3.13 au lot X2 (mesures de X1b, critère 1 tenu, §7.4 ; grille du front, §7.5) ; 3.12 au lot X1b (X1 corrigé après mesure, §7.4) ; 3.11 au lot X1 (schéma 3, résumé avec `classement`, contrat de la liste) ; 3.10 au lot X0 (ouverture du chantier X, grille des demandes, DEB-Q272 à DEB-Q275) ; 3.9 au lot W2e (mesures de W2d, DEB-A17 close, W clos sur l'IIS local) ; 3.8 au lot W2d (mesures de W2c, DEB-Q271, DEB-A17) ; 3.7 au lot W2c (mesures de W2b) ; 3.6 au lot W2b (mesures de W2, DEB-Q270) ; 3.5 au lot W2 (DEB-Q267 à DEB-Q269, section
> `Livraison`, préparation de l'IIS local) ; 3.4 au
> lot W1d (DEB-Q266 tranchée, administrateur local distinct) ; 3.3 au lot W1c ( mesures de W1 et W1b, critères 1 et 2 tenus, DEB-A16 close ; 3.2 au lot W1b :
> publication sans ReadyToRun, DEB-Q265, DEB-Q266 ; 3.1 au lot W1 : code de
> DEB-A16 et du paquet de publication, DEB-Q261 à DEB-Q264 tranchées ; 3.0 au lot W0, qui crée ce plan : DEB-Q260). La V2 est close (contrôle de clôture du 04/12/2026 :
> `Ouvrir-Session` conforme, HEAD `0013f458b8ff` = G2b, 0 commit à publier, sauvegarde du jour sur ce HEAD, 1324 tests
> mesurés sans échec) ; son plan `specifications/plan-v2.md` (v2.40) est figé, comme celui de la V1
> (`specifications/plan-demonstrateur.md`, v1.35) : ils restent la référence des décisions DEB-Q1 à DEB-Q255, lisibles
> dans l'archive de chaque session. Ce plan-ci ne recopie rien : il n'ajoute que les chantiers de la V3 et leurs
> décisions (DEB-Q256 et suivantes). Arbitrages : DEB-Q256, DEB-Q257, DEB-Q259, DEB-Q260 : « recommandations ok »
> (04/12/2026) ; DEB-Q258 : réponse du développeur (04/12/2026) ; DEB-Q261 à DEB-Q264 : POSÉES par W0, « recommandations ok »
> (04/12/2026) ; DEB-Q265 : acceptée par l'application de W1b ; DEB-Q266 : POSÉE par W1b, tranchée par le développeur (04/12/2026, W1d) ;
> DEB-Q267 à DEB-Q269 : POSÉES à l'ouverture de la session de W2, « recommandations ok » (04/12/2026) ; DEB-Q270 : citée
> par les scripts de préparation de W2 (hors dépôt), tranchée par le développeur (04/12/2026, « compte du
> développeur »), inscrite par W2b ; DEB-Q271 : POSÉE dans la session de W2c, « recommandations ok » (05/12/2026), avec
> DEB-A17 (« maintenant ») et DEB-HY3 (« plus tard »), relevées dans la même session ; DEB-Q272 à DEB-Q275 : POSÉES à l'ouverture de la session de X0,
> « recommandations ok » (05/12/2026) ; DEB-Q276, avec DEB-A18 et DEB-A19 : POSÉES après la livraison de X2, « maintenant »
> (05/12/2026) ; DEB-Q277, DEB-Q278 : POSÉES après la livraison de X2c, réponses du développeur (05/12/2026) ; DEB-Q279 à DEB-Q284 :
> POSÉES à l'ouverture de la session de U0, « recommandations ok » (05/12/2026) ; DEB-Q285 à DEB-Q287 : POSÉES pendant U1,
> « Recommandation OK » (05/12/2026) ; DEB-Q288 : POSÉE après les sondes de U1, « Recommandation : oui » (05/12/2026) ; DEB-Q289 à DEB-Q293 : POSÉES à l'ouverture de
> la session de U2, « recommandations ok » (05/12/2026) ; DEB-Q294 : POSÉE dans la session de U2b, « recommandation ok »
> (05/12/2026) ; DEB-Q295 à DEB-Q297 : POSÉES à l'ouverture de la session de U3, « recommandations ok » (06/12/2026) ; DEB-Q301,
> DEB-Q302 : POSÉES dans la session de W3c, réponses du développeur (06/12/2026) ;
> DEB-Q303 : réponse du développeur (« on laisse tomber serilog », 06/12/2026) ; DEB-Q304 à DEB-Q309 : POSÉES dans la
> même session, « recommandations ok » (06/12/2026) ; DEB-Q315 à DEB-Q318 : POSÉES le 12/12/2026, « recommandations ok » (12/12/2026, Z0) ; DEB-Q319 :
> déclaration du développeur (12/12/2026) ; DEB-Q320 : POSÉE par le constat du harnais (OT17), tranchée par le contrôle
> de l'historique et la réponse du développeur (16/12/2026) ; DEB-Q321, DEB-Q322 et DEB-Q324 : POSÉES à la préparation
> des sondes de U5, « recommandations ok » (12/12/2026), inscrites par U6c ; DEB-Q324 porte la décision numérotée
> « DEB-Q320 » dans le LISEZMOI de U5, numéro repris entre-temps par HY4 (renumérotation du développeur, 17/12/2026) ;
> DEB-Q323 : POSÉE après la campagne de U5b, « Corriger : un garde-fou pur : ok » (16/12/2026).

## 1. Principe et fin de la V3

Règles de la V1 et de la V2 inchangées : un chantier à la fois (DEB-Q141), critère de fin vérifiable sur le poste écrit
avant tout code, clean architecture, décisions pures testées par table de vérité, coquilles sans décision, aucune règle
métier dans le front (DEB-Q50), couverture 100 / 100, tests Vitest des fonctions pures du front.

**Fin de la V3** (DEB-Q256) : liste FERMÉE de trois chantiers (§2), étendue à quatre par DEB-Q304 (chantier Y), puis à cinq par DEB-Q315 (chantier Z) ; la V3 se termine à la clôture du dernier, constatée
par un contrôle de clôture (§6) ; ce plan est alors figé. Toute idée nouvelle rejoint le reliquat (prompt de reprise
§6), pour une V4 ouverte seulement par décision du développeur.

## 2. Chantiers de la V3 (DEB-Q257)

| Ordre | Chantier | Objet | État |
| --- | --- | --- | --- |
| 1 | **W** — mise en service sur IIS (DEB-Q259) | DEB-A16 corrigée ; paquet de publication ; livraison avec contrôle et retour arrière ; site joué sous IIS, d'abord sur l'IIS local du poste (DEB-Q258), puis sur le serveur de développement quand l'accès arrive | ouvert le 04/12/2026 ; W0 (`ca8a8a1`, documents) ; W1 (`bdf9221`, code : 1351 tests MESURÉS, couverture 100 / 100) ; W1b (`592193f`, profil sans ReadyToRun) ; W1c (documents) : **critères 1 et 2 tenus**, DEB-A16 close ; W1d (documents) : DEB-Q266 tranchée ; harnais OT3 (`Livrer-Executable`, v1.10.0, `6f7d4d3`) ; W2 (`53e1ac7`, configuration ; préparation de l'IIS hors dépôt, DEB-Q267 à DEB-Q269) : **tenu**, première livraison servie ; W2b (`163572c`, documents, DEB-Q270) : **tenu**, retour arrière éprouvé ; W2c (`38f02ee`, documents) : **tenu**, critère 3 (bascule réelle), critère 4 (DEB-Q271) ; W2d (`ebce618`, code, DEB-A17) : **tenu** ; W2e (documents) : **W clos sur l'IIS local le 05/12/2026** (critères 1 à 5) ; W3 en attente de l'accès au serveur, préalables au §3.10 (DEB-Q294) ; **W3 ouvert le 06/12/2026** avant U5 (DEB-Q299, DEB-Q300) : fichier des secrets du serveur ; W3 (1 échec intermittent, non commité), W3b (W3 corrigé, commité) ; W3d (DEB-A20) ; W3e (documents) : **W3 tenu** (§3.11) ; W3c (code et documents, DEB-Q301, DEB-Q302) : chemin du serveur posé ; restent le déploiement et le critère 4 sur le serveur ; W3g (`8b522a5`, code, DEB-A21 : `web.config` du site sans WebDAV) : **tenu** sur l'IIS local ; W3h (documents) : DEB-A21 close ; W3i à W3s : pipelines ; **W3f** (documents) : déploiement sur le serveur de développement constaté par le développeur (DEB-Q319) : **W clos le 12/12/2026** (§3.13) ; §3 |
| 2 | **X** — grille des demandes (DEB-Q272) | Liste des fiches triable et filtrable par colonne (DEB-Q200), par un tri et un filtre PURS sur le tableau actuel, sans dépendance (DEB-Q273, mesures au §7.1) ; colonne Catégorie (DEB-Q274) ; tri et filtres (DEB-Q275) | ouvert le 05/12/2026 ; X0 (`9836f0c`, documents) ; X1 (code, 2 échecs mesurés, non commité) ; X1b (`485639f`, code : 1375 MESURÉS, couverture 100 / 100, M25 à M29 5 sur 5) : **critère 1 tenu** ; X2 (`98285ba`, front) : livré, tri et filtres au navigateur ; DEB-A18 (état perdu au retour arrière), DEB-A19 ; X2c (`6cafb53`, DEB-Q276) : retour arrière gardé, mais pas le retour par le lien de l'en-tête ; X2d (`937e079`, DEB-Q277 : état de l'onglet, « Réinitialiser ») : livré, vérifié au navigateur ; X2b (documents) : **X clos le 05/12/2026** (critères 1 à 5) ; §7 |
| 3 | **U** — qualification d'incident (DEB-Q279) | Nature « incident / demande » rendue par le classifieur (DEB-Q280) ; priorité P1 à P4 calculée par une fonction pure, matrice impact × urgence (DEB-Q281) ; faits recueillis par une checklist par catégorie, en données (DEB-Q282) ; badge sur la page Dialogue (DEB-Q283) ; critère par sondes, mesure de référence avant tout code (DEB-Q284) ; DEB-Q110, séparée de T par DEB-Q188 | ouvert le 05/12/2026 ; U0 (`4b8be4f`, documents) ; U1 (hors dépôt : jeu d'essai, sondes, référence, consignes candidates) : **tenu**, critères 2 et 3 tenus avant tout code sauf les tours (U5) ; U1b (`2d13937`, documents, DEB-Q285 à DEB-Q288) ; U2 (`9115dd6`, code : domaine pur, DEB-Q289 à DEB-Q293) : **critère 1 tenu** (1499 MESURÉS, couverture 100 / 100, M30 à M40 11 sur 11) ; U2b (`ca63653`, documents, DEB-Q294) ; U3 (code, 1 échec, non commité) ; U3b (U3 corrigé) : **tenu** (1595 MESURÉS, couverture 100 / 100, M41 à M47 7 sur 7) ; U3c (`2ef48e0`, documents) ; U4 (`cffa6ae`, front : badge « Priorité ») : **tenu**, critère 4 (§8.10) ; U4b (documents) ; U4c (badge masqué, DEB-Q298, §8.11) ; U5 et U5b (hors dépôt : sonde de parcours, 12/12) : **critère 2 tenu** ; U6 (`4bb5536`) et U6b (`c014021`), code : garde-fou d'incertitude (DEB-Q323) : **critère 3 tenu** le 17/12 (§8.12) ; U6c (`7cfd486`, documents) ; critère 5 tenu : **U clos le 17/12/2026** (§8.12) ; §8 |
| 4 | **Y** — login Windows du testeur (DEB-Q304) | Login Windows de la personne qui crée la fiche, lu par `POST api/fiches` authentifiée (DEB-Q305), consigné en base (schéma SQLite 4) et affiché dans une colonne « Login Windows » de la liste (DEB-Q306, DEB-Q307) ; agents et chefs fictifs du flux inchangés | ouvert le 06/12/2026 ; Y0 (documents) ; Y1 (code : serveur, contrat de la liste ; appliqué, tests verts, couverture des branches en recul, non commité) ; Y1b (Y1 corrigé, commité) : **critères 1 et 2 tenus** ; Y1c (`cd9c0ce`, documents) ; Y2 (`2a1e842`, front : colonne « Login Windows ») : livré, critère 4 tenu sur l'IIS local (tri sur deux logins et statut du `POST` : sur le serveur) ; W3f : réserves levées sur le serveur (DEB-Q319) : **Y clos le 12/12/2026** (§9.7) ; §9 |
| 5 | **Z** — temps de réponse de l'IA (DEB-Q315) | Durée de chaque tour (DEB-Q316), lue de l'écart des deux échanges déjà stockés par une fonction PURE, rendue par l'API en `dureeMs` (DEB-Q317) et affichée dans la bulle de l'assistant, « Réponse en 4,2 s » (DEB-Q318) ; aucun schéma changé ; joué avant U5 | ouvert le 12/12/2026 ; Z0 (`c4d081b`, documents) ; Z1 (`d8dad5b`, code : durée pure, contrat, bulle ; 1698 MESURÉS, couverture 100 / 100, M65 à M72 8 sur 8) ; Z2 (documents) : **Z clos le 12/12/2026** (§10.6) ; §10 |

## 3. Chantier W — mise en service sur IIS

Ouvert le 04/12/2026 (DEB-Q257, lettre DEB-Q259). Objet : le site publié tourne sous IIS dans l'environnement d'un
serveur (`Development`, DEB-Q248), en sous-application, joint Albert par le proxy sortant de G, et chaque livraison se
prouve par `GET api/sante` avec retour arrière automatique (modèle générique §10). Prouvé d'abord sur l'IIS local du
poste (DEB-Q258, DEB-Q261), rejoué ensuite sur le serveur de développement (W3).

### 3.1 Constat à l'ouverture (code de `0013f45`)

| Point | Aujourd'hui | Conséquence sous IIS |
| --- | --- | --- |
| Page d'erreur (DEB-A16) | `UseExceptionHandler` posé hors `Localhost` ET hors `Development` | en `Development` (serveur), ASP.NET Core ajoute d'office la page d'exception du développeur : pile d'appels visible de tout visiteur |
| Paquet publié | aucun profil de publication ; tout `appsettings*.json` est du contenu publié | `appsettings.Localhost.json` (chemins du poste, `Demonstration:Menage`, `Demonstration:DossierCas`) part sur le serveur ; ménage et dépôt de cas ouverts si l'environnement y valait `Localhost` |
| Environnement | `Development` complet depuis G1 (`Fiches:Base`, `IA:Profil`, proxy `Explicite` + `Pool`, sans adresse) | adresse du proxy à fournir hors fichier (DEB-Q245) ; le front lit le manifeste de Vite (`ViteTags` : seul `Localhost` vise le serveur de Vite) |
| Authentification | Negotiate sous Kestrel ; pages MVC sous `RequireAuthorization()`, API anonyme (DEB-Q166) | sous IIS en processus, l'authentification Windows d'IIS sert (DEB-Q167) : IIS doit accepter l'anonyme ET Windows, pour que l'API reste anonyme et que les pages demandent l'identité ; à vérifier au navigateur (critère 4) |
| Dictée | micro du navigateur | exige HTTPS hors `localhost` ; sur l'IIS local, la liaison HTTPS `localhost` suffit |

### 3.2 Cible provisoire : IIS local du poste (DEB-Q258, DEB-Q261)

- Application `Demonstrateur` sous le site par défaut (sous-application : le cas exigeant, `PathBase`, `base: "./"`,
  `Url.resolve`, gabarit F8) : `https://localhost/Demonstrateur/`, liaison HTTPS par le certificat de développement
  `localhost` du poste.
- Pool DÉDIÉ `Demonstrateur` : sans code managé, `AlwaysRunning`, `idleTimeout = 0`, un processus, identité
  `ApplicationPoolIdentity` (DEB-Q262) ; ASP.NET Core Hosting Bundle 10.0.x installé (module ANCM).
- Variables posées AU NIVEAU DU POOL (`environmentVariables` d'`applicationHost.config`, IIS 10), jamais au niveau de la
  machine du poste : `ASPNETCORE_ENVIRONMENT = Development`, `Reseau__Proxy__Adresse` (adresse rendue par
  `GetSystemWebProxy`, comme au critère 4 de G), `Fiches__Base = C:\Dev\Demonstrateur-data-iis\fiches.db` (dossier
  créé avant, droit Modification à `IIS AppPool\Demonstrateur`). Raison : une variable MACHINE
  `Reseau__Proxy__Adresse` arrêterait au démarrage le profil `Localhost` du même poste (lecture stricte, DEB-Q251 : clé
  du mode explicite en mode `Systeme`) ; la base du site sous IIS reste distincte de celle de `dotnet run`. DEB-Q245
  inchangée pour les serveurs.
- Clé d'Albert (DEB-Q267) : `ALBERT_API_KEY` en variable du POOL, saisie masquée par l'administrateur (deux fois,
  comparées), jamais affichée ni écrite ailleurs ; en clair dans `applicationHost.config`, lisible des seuls
  administrateurs et de SYSTEM ; serveurs : l'exploitation décide (W3).
- Certificat (DEB-Q268) : « IIS Express Development Certificate » (`CN=localhost`) de `Cert:\LocalMachine\My`, approuvé
  (`Cert:\LocalMachine\Root`) ; absent ou non approuvé : la préparation s'arrête, décision distincte. Approbation
  contrôlée pour le seul compte du développeur (`Cert:\CurrentUser\Root`, étape `Droits`), DEB-Q270.
- Préparation (W2) : deux scripts HORS DÉPÔT dans `C:\Dev\Sondes\Demonstrateur\W2\`, aperçu puis `-Confirmer`.
  `Preparer-IIS-Developpeur.ps1 -Etape Commande` (compte du développeur et proxy relevés sous SON profil ; écrit
  `commande-administrateur.txt`) ; `Preparer-IIS-Administrateur.ps1` (compte administrateur distinct, console élevée :
  Hosting Bundle et authentification Windows contrôlés, certificat, pool, application sur `C:\inetpub\Demonstrateur\current`,
  authentification anonyme et Windows, liaison HTTPS, variables du pool, dossiers, droit Modification du développeur ;
  relecture complète) ; `Preparer-IIS-Developpeur.ps1 -Etape Droits` (droit du pool sur la base ; écriture et jonction
  éprouvées sans élévation dans la cible). Aucune installation (Hosting Bundle, fonctionnalités d'IIS) par script.

### 3.3 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | DEB-A16 corrigée : page d'erreur partout sauf en `Localhost` (DEB-Q252) | tables de vérité ; test d'intégration en `Development` (exception → page d'erreur, sans pile) ; mutation détectée |
| 2 | Paquet de publication (DEB-Q263, DEB-Q265) : `Release`, `win-x64`, dépendant du framework, sans ReadyToRun (publication hors ligne) ; `appsettings.Localhost.json` absent du paquet, garde-fou MÉCANIQUE (test d'architecture sur le `.csproj`) ; `wwwroot/dist` et `.vite/manifest.json` présents | `Appliquer-Lot` ; `dotnet publish` avec le profil : contenu du dossier relevé |
| 3 | Livraison par `Livrer-Executable` (DEB-Q264) sur l'IIS local : copie dans `releases/<version>`, bascule, `GET api/sante` rend la version publiée ; retour arrière éprouvé : contrôle en échec → version précédente servie, commande en échec | sortie de la commande, `api/sante` avant et après |
| 4 | Au navigateur (Edge), `https://localhost/Demonstrateur/` : nom Windows affiché sans invite ; liste ; nouvelle fiche ; un tour avec Albert par le proxy explicite sous l'identité du pool (DEB-Q262) ; .docx téléchargé ; un message dicté ; aucune requête en 404 (onglet Réseau) ; `api/sante` anonyme ; journal du site sans 503 | captures, onglet Réseau, journal (observateur d'événements ou `stdoutLog` le temps de la mesure) |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

Critère 4 rejoué sur le serveur de développement par W3 (adresse du proxy et chemins confirmés par l'exploitation,
DEB-Q244, DEB-Q245, DEB-Q248).

### 3.4 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| W0 | Ouverture de la V3 : ce plan, DEB-Q256 à DEB-Q264, prompt de reprise, `Session.Documents` réduit au prompt et à ce plan (DEB-Q260) ; documents seuls | `Appliquer-Lot W0` vert et commité ; `Ouvrir-Session` suivante : 8 pièces |
| W1 | Code : DEB-A16 (critère 1), profil de publication et exclusion d'`appsettings.Localhost.json` avec son test d'architecture (critère 2) ; tests, mutations | critères 1 et 2 ; `Appliquer-Lot W1` vert, couverture 100 / 100, commité. **Tenu** pour les tests (`bdf9221`, 1351 MESURÉS) ; publication d'essai en échec (407 du proxy vers nuget.org, paquets de ReadyToRun) : W1b |
| W1b | Profil sans ReadyToRun (DEB-Q265), garde-fou du test d'architecture inversé ; mutations M19 à M23 sur clone jetable | `Appliquer-Lot W1b` vert, commité ; publication par le profil seul : hors ligne, `appsettings.Localhost.json` absent, manifeste et `web.config` présents ; 5 mutations détectées sur 5. **Tenu** (§3.5) |
| W1c | Documents : mesures de W1 et W1b, DEB-A16 close | `Appliquer-Lot W1c` vert et commité |
| W1d | Documents : DEB-Q266 tranchée (administrateur local distinct) | `Appliquer-Lot W1d` vert et commité |
| W2 | Configuration (`HarnaisMinimal` 1.10.0, section `Livraison`) et documents ; hors dépôt : scripts de préparation de l'IIS (§3.2). Sur le poste ensuite : préparation (administrateur, puis développeur), contrôle TLS de `https://localhost/` sous Windows PowerShell 5.1, première livraison (jonction créée, HAR-Q44). Préalable levé : harnais OT3 (v1.10.0) | `Appliquer-Lot W2` vert, commité, publié, sauvegardé ; « PRÉPARATION CONFORME », « DROITS CONFORMES » ; `Livrer-Executable -Confirmer` : « LIVRAISON RÉUSSIE », `api/sante` rend la version publiée de W2. **Tenu** (§3.6) |
| W2b | Documents : mesures de W2 (§3.6), DEB-Q270 ; puis livraison avec `-EssaiRetourArriere` (DEB-Q269) | commité, publié, sauvegardé ; « RETOUR ARRIÈRE FAIT » : `api/sante` rend de nouveau la version de W2, entrée `retour-arriere` dans `livraisons.json`. **Tenu** (§3.7) |
| W2c | Documents : mesures de W2b (§3.7) ; puis livraison normale (bascule réelle entre deux versions) et parcours au navigateur, dans l'entreprise (tour avec Albert par le proxy) | critères 3 et 4 sur l'IIS local ; commité, publié, sauvegardé. **Tenu** (§3.8 ; critère 4 par DEB-Q271) |
| W2d | Code : icône vide déclarée par le layout (DEB-A17), test `IconeTests` ; documents : mesures de W2c (§3.8), DEB-Q271, DEB-A17, DEB-HY3 ; puis livraison de W2d (bascule de `38f02ee` vers W2d) | `Appliquer-Lot W2d` vert, couverture 100 / 100, commité, publié, sauvegardé ; mutation M24 détectée (script hors dépôt `Mutations-W2d.ps1`, clone jetable) ; « LIVRAISON RÉUSSIE » ; onglet Réseau (journal conservé, cache désactivé, liste et page Dialogue rechargées) : aucune requête `favicon.ico`, aucun 404 |
| W2e | Documents : mesures de W2d (§3.9) ; DEB-A17 close ; W clos sur l'IIS local, les critères 1 à 5 étant tenus (W3 attend l'accès au serveur) | commité, publié, sauvegardé |
| W3 | Code (DEB-Q299, DEB-Q300) : fichier des secrets du serveur (`FichierSecrets`, `Program`), texte « MACHINE » des deux messages d'arrêt et de leurs tests corrigé ; tests, mutations M48 à M50 ; documents | §3.11 : `Appliquer-Lot W3` vert, couverture 100 / 100, commité, publié ; M48 à M50 3 sur 3 ; preuve sur l'IIS local |
| W3b | W3 corrigé (§3.11) : tests de `FichierSecrets` dans une collection xUnit non parallélisée ; tous les fichiers de W3 | même critère que W3 |
| W3d | DEB-A20 (§5) : ménage des dossiers temporaires des tests retenté, jamais une exception ; tests | `Appliquer-Lot W3d` vert, couverture 100 / 100, commité ; suite Web Release 60 passages sans erreur ni échec |
| W3e | Documents : mesures de W3d, preuve sur l'IIS local, `docs/exploitation-fichier-secrets.md` (référence d'exploitation) | `Appliquer-Lot W3e` vert, commité, publié, sauvegardé. **W3 tenu** |
| W3c | Chemin du fichier des secrets du serveur, donné par les administrateurs (DEB-Q301 : `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\secrets\secrets.json` ; dossier hors de toute arborescence servie, DEB-Q302), dans `appsettings.Development.json` ; `ConfigurationEnvironnementsTests` ; mutations M51, M52 ; puis déploiement par les administrateurs ; critère 4 rejoué sur le serveur (préalables du §3.10, forme de l'adresse) | `Appliquer-Lot W3c` vert, couverture 100 / 100, commité, publié ; M51, M52 2 sur 2 ; sur le serveur : `api/sante` rend la version, un tour avec Albert répond, l'URL qui correspondrait au fichier n'est pas servie (404 ou 403). Mesures consignées par un lot de documents (W3f) |
| W3g | Code (DEB-A21, §5, §3.12) : `web.config` du projet Web qui retire `WebDAVModule` et le gestionnaire `WebDAV` du site ; `AnalysePublication.RetireWebDav` (pure) et sa table de vérité ; `PublicationTests` ; mutations M62 à M64 ; documents ; livraison sur l'IIS local | `Appliquer-Lot W3g` vert, couverture 100 / 100, commité, publié ; M62 à M64 3 sur 3 ; « LIVRAISON RÉUSSIE » ; `web.config` publié portant les deux `remove` et le gestionnaire `aspNetCore` ; au navigateur : « Enregistrer » d'une rubrique et changement de catégorie en 200 (plus de 405). **Tenu** (§3.12) |
| W3h | Documents : mesures de W3g (§3.12), DEB-A21 close (§5) ; leçons pour le harnais (prompt de reprise §2) | `Appliquer-Lot W3h` vert, commité, publié, sauvegardé |
| W3i | Pipelines Azure DevOps `ExpressionBesoin/pipelines/build.yml`, `release.yml` (squelettes ; DEB-Q310) | constaté à HEAD `cd06c51a3f97` par W3l ; commit et sortie non relevés |
| W3j | DEB-Q310 actée, DEB-Q311 (base du serveur dans `appsettings.Development.json`, `ConfigurationEnvironnementsTests`) | idem ; 1672 tests mesurés à HEAD |
| W3k | `docs/deploiement-serveur-Demonstrateur.md` (placé à la main, commité hors lot selon son en-tête) | idem |
| W3l | Documents : W3i à W3k inscrits (prompt, historique, §3.4), `docs/exemple-pipelines-Demonstrateur.md` (valeurs fictives) | `Appliquer-Lot W3l` vert, prompt < 30 720 octets, commité |
| W3m | `build.yml` : pool d'agents `netcore` par défaut (pool .NET du développeur ; `legacy` pour le .NET Framework) ; exemple et prompt alignés | `Appliquer-Lot W3m` vert après W3l, commité |
| W3n | `build.yml`, `release.yml` : expressions `${{ }}` et paramètres d'exécution retirés (refus du serveur Azure DevOps au premier build, ligne 33) ; pool `netcore` et environnement `Demonstrateur-dev` écrits ; variables `TestsAttendus`, `DelaiSante` | `Appliquer-Lot W3n` vert après W3m ; build mis en file sans erreur de modèle |
| W3o | `build.yml` : diagnostic du SDK au journal (DEB-A22) ; proxy de l'agent (`Agent.ProxyUrl`) pour la restauration et la publication, variable `ProxyAgent` retirée (DEB-A23) | `Appliquer-Lot W3o` vert après W3n ; build suivant : diagnostic lisible ou prérequis passés |
| W3p | SDK 10.0.404 (DEB-Q313) : `global.json`, `SdkAttendu` de `Directory.Build.props` et de `build.yml` ; documents alignés | SDK 10.0.404 installé sur le poste AVANT l'application ; `Appliquer-Lot W3p` vert (1672 tests), couverture conforme, commité ; build suivant : prérequis passés |
| W3q | Node 24 ou 26 (DEB-Q314) : `engines` de `package.json` et `package-lock.json`, `NodeMajeurs` de `build.yml` ; documents alignés | `Appliquer-Lot W3q` vert, `npm test` 743 sur le poste (Node 26), commité ; build suivant : prérequis passés, `vite build` et Vitest sous Node 24 |
| W3r | `tests/maquettes.test.ts` : délai explicite de 30 s sur le test « module chargé à la demande » (DEB-A24) | `Appliquer-Lot W3r` vert, `npm test` 743 sur le poste, commité ; build suivant : Vitest 743 sur l'agent |
| W3s | `build.yml` : `PublishBuildArtifacts@1` (conteneur du serveur) au lieu de `PublishPipelineArtifact@1`, refusé par Azure DevOps Server ; `release.yml` inchangé : son `download: build` repose aussi sur les artefacts de pipeline, à adapter par un lot à part (après DEB-Q312) | `Appliquer-Lot W3s` vert, commité ; build suivant VERT, artefacts `site` et `livraison` visibles dans le run |
| W3f | Documents : déploiement de W3c, Y et W3g sur le serveur de développement constaté (DEB-Q319) ; **W clos** (§3.13) ; **Y clos** (Y3 porté par W3f, §9.7) ; DEB-A23, DEB-A24 closes ; DEB-Q315 à DEB-Q318 posées (temps de réponse de l'IA) | `Appliquer-Lot W3f` vert, commité, publié, sauvegardé |

### 3.5 Réalisé par W1 (code)

| Couche | Fichiers |
| --- | --- |
| Web | `Hebergement/EnvironnementExtensions` : `ExigePageErreur`, `PageErreurExigee` (pur : partout sauf `Localhost`) ; `Program` : `UseExceptionHandler` selon elle ; `.csproj` : `Content Update="appsettings.Localhost.json" CopyToPublishDirectory="Never"` ; `Properties/PublishProfiles/IIS-win-x64.pubxml` (`win-x64`, `SelfContained` faux ; ReadyToRun retiré par W1b) |
| Tests Web | `EnvironnementExtensionsTests` (+9 cas) ; `PageErreurTests` : contrôleur d'essai qui lève, en `Development` et en `Production` : 500, page « Erreur », ni type, ni message, ni nom du contrôleur (le composé démarre aussi en `Development`, où les services sont validés au démarrage) |
| Tests Architecture | `AnalysePublication` (pur : `ExclutDuPaquet`, `Proprietes`) et sa table de vérité ; `PublicationTests` : réglages du poste jamais publiés, autres `appsettings` publiés, profil `win-x64` dépendant du framework sans ReadyToRun (W1b), aucun `RuntimeIdentifier` dans les `.csproj` de src |

Comptes MESURÉS par `Appliquer-Lot W1` : Web 342, Architecture 39, total 1351 ; couverture 3245/3245 lignes,
1333/1333 branches. Le composé démarre en `Development` (validation des services). Publication d'essai par le profil
(ReadyToRun) : NU1301, 407 du proxy vers nuget.org ; même profil avec `-p:PublishReadyToRun=false` : restauration et
publication hors ligne, 47 fichiers, `appsettings.Localhost.json` absent, `appsettings.Development.json`,
`wwwroot/dist/.vite/manifest.json` et `web.config` présents ; avertissement NU1900 (audit des vulnérabilités injoignable)
sans effet. W1b : `PublishReadyToRun` à `false`, exigé par `PublicationTests`.

Mesures de W1b (04/12/2026) : `Appliquer-Lot W1b` puis commit `592193f` : 1351 tests, 0 échec ; couverture 3245/3245
lignes, 1333/1333 branches. Publication par le profil seul, sans surcharge : restauration sans NU1301, 47 fichiers,
`appsettings.Localhost.json` absent, manifeste et `web.config` présents. Mutations sur clone jetable (script hors dépôt
`Mutations-W1.ps1`, `SkipViteBuild`) : témoins Web et Architecture à 0 ; M19 à M23 détectées, **5 sur 5**. **Critères 1
et 2 tenus ; DEB-A16 close.** Leçon : un script de plusieurs lignes donné dans la conversation a perdu ses `$`
(paires lues comme des formules par l'affichage) ; un script se livre en fichier `.ps1`. Mutations prévues : M19 (condition d'origine
de `Program`), M20 (ligne `Content Update` retirée), M21 (`PublishReadyToRun` vrai, après W1b), M22 (`Include` accepté par
`ExclutDuPaquet`), M23 (fichier de `Development` retiré du paquet).

### 3.6 Mesures de W2 (04/12/2026)

Session `20261204-232846` (`Ouvrir-Session -AvecHarnais`) : HEAD `53e1ac7e3241` (W2), harnais `db6895bf3584` (OT3b,
v1.10.0) ; 11 pièces conformes ; « ÉTAT : conforme », 0 commit à publier, sauvegarde du jour sur HEAD ; 1351 tests et
1136 tests du harnais (Pester 4.10.1 et 3.4.0) sans échec.

| Étape | Mesure sur le poste |
| --- | --- |
| Scripts hors dépôt | `Parser::ParseFile` sous Windows PowerShell 5.1 (`Controler-Scripts-W2.ps1`) : 0 erreur, BOM présent, « SCRIPTS CONFORMES » |
| Développeur, `-Etape Commande` | compte du développeur et proxy du système relevés ; `commande-administrateur.txt` écrit |
| Administrateur distinct, `-Confirmer` | « PRÉPARATION CONFORME : rien à faire » : Hosting Bundle (ANCM V2, ASP.NET Core 10), certificat IIS Express lié à `*:443` et dans http.sys, dossiers, droit Modification du développeur, pool conforme, variables du pool (`ASPNETCORE_ENVIRONMENT`, `Reseau__Proxy__Adresse`, `Fiches__Base`, `ALBERT_API_KEY` présente, valeur non affichée), application `/Demonstrateur` → `current`, authentification anonyme et Windows |
| Développeur, `-Etape Droits -Confirmer` | « DROITS CONFORMES » : `IIS APPPOOL\Demonstrateur:(OI)(CI)(M)` sur la base, certificat approuvé pour le compte du développeur (DEB-Q270), écriture et jonction éprouvées sans élévation |
| Première livraison | `livraisons.json` : une entrée, `20261204-222158` (UTC), dossier `0.1.0-53e1ac7`, version `0.1.0+53e1ac7e3241…`, résultat `servie` ; `current` → `releases\0.1.0-53e1ac7` (jonction créée, HAR-Q44) |
| `api/sante` en HTTPS, Windows PowerShell 5.1 | `etat` `ok`, version `0.1.0+53e1ac7e3241…`, démarrage 2 s avant l'entrée du journal, `dureeSecondes` 1702 (aucun arrêt) |

Éprouvés : application IIS créée avant `current` ; TLS de Windows PowerShell 5.1 avec ce certificat. Restent : relance
par ANCM après changement de cible de la jonction (W2b, W2c) ; critère 4 au navigateur (W2c). Sortie de
`Livrer-Executable -Confirmer` non conservée : la preuve est le journal (entrée `servie`, écrite à la seule réussite,
spécification §6.11 étape 8) et `api/sante`.

### 3.7 Mesures de W2b (05/12/2026)

| Étape | Mesure sur le poste |
| --- | --- |
| Publication de W2b | `Publier-Branche` en échec hors de l'entreprise : proxy de git imposé par un réglage global propre à `github.com`, injoignable (21 s, code 128). Push de dépannage `git -c "http.https://github.com.proxy=" push origin main` : « Everything up-to-date » (W2b déjà publié). Suite : HAR-Q46, lot OT12 du harnais |
| Sauvegarde | HEAD `163572c8e36f`, 29 447 Kio, `ok` |
| `Livrer-Executable -EssaiRetourArriere -Confirmer` | 1351 tests en Release, 0 échec ; publiée `releases\0.1.0-163572c` (`0.1.0+163572c8e36f…`) ; `app_offline.htm` posé, `current` → `0.1.0-163572c` ; `api/sante` rend `0.1.0+163572c…` (relance par ANCM après changement de cible) ; contrôle faussé en échec (HAR-Q42) ; `current` → `0.1.0-53e1ac7`, version rétablie contrôlée ; « LIVRAISON EN ÉCHEC … RETOUR ARRIÈRE FAIT » |
| Relevé après l'essai | `livraisons.json` : `servie` (`53e1ac7`, `20261204-222158`) puis `retour-arriere` (`163572c`, `20261205-095616`) ; deux dossiers dans `releases` ; `current` → `0.1.0-53e1ac7` ; aucun `app_offline.htm` restant ; `api/sante` : `0.1.0+53e1ac7…`, démarrage `09:56:18` UTC (relance après le retour arrière) |

Éprouvés : relance par ANCM après changement de cible de la jonction ; retour arrière complet, sous le compte du
développeur, sans élévation. `163572c` ne se livre plus (HAR-Q40) : la livraison normale de W2c portera le HEAD de W2c.
Lignes du plan collées dans la sortie copiée : attribuées au copier-coller de la console (règles §2), à vérifier sur
un journal.

### 3.8 Mesures de W2c (05/12/2026)

Session `20261205-143437` (`Ouvrir-Session -AvecHarnais`) : HEAD `38f02eea300e` (W2c), harnais `db6895bf3584` (v1.10.0) ;
11 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 265 et 64 entrées d'archive, égales aux totaux de
`MASQUAGE.txt`, aucune valeur masquée) ; « ÉTAT : conforme », 0 commit à publier, sauvegarde du jour sur HEAD (W2c publié
et sauvegardé) ; 1351 tests et 1136 tests du harnais (Pester 4.10.1 et 3.4.0) sans échec. Heures locales (UTC + 1).

| Étape | Mesure sur le poste |
| --- | --- |
| `Livrer-Executable -Confirmer` | 1351 tests en Release, 0 échec ; publiée `releases\0.1.0-38f02ee` (`0.1.0+38f02eea300e…`) ; `app_offline.htm` posé dans `0.1.0-53e1ac7`, `current` → `0.1.0-38f02ee` ; « LIVRAISON RÉUSSIE » |
| Journal Application, ANCM | 14:43:34 : `app_offline.htm` détecté, application arrêtée (1012, 1033) ; 14:43:39 : redémarrée (1032) ; environ 5 s d'interruption |
| `api/sante` (Edge) | `0.1.0+38f02ee…`, démarrage 13:43:37 UTC ; anonyme (contrôle de `Livrer-Executable`, sans identifiants) |
| Relevé (sonde hors dépôt `Relever-W2c.ps1`, lecture seule) | `current` → `0.1.0-38f02ee` ; trois dossiers dans `releases` ; aucun `app_offline.htm` ; `livraisons.json` : `servie`, `retour-arriere`, `servie` (`38f02ee`, `20261205-134339`) |
| Parcours (Edge, VPN de l'entreprise) | nom Windows affiché sans invite ; liste ; fiche EB-2026-0001 créée à 13:44:16 UTC, sur `38f02ee` ; tours avec Albert par le proxy explicite sous `ApplicationPoolIdentity` : `messages` en 200 (3,2 à 8,8 s), aucun 407 (**DEB-Q262 mesurée**) ; dictées en 200 ; .docx téléchargé, valide |
| Onglet Réseau (journal conservé, cache désactivé ; liste et page Dialogue rechargées, tri par statut) | aucun 404 ; `favicon.ico` en 500, demandé à la RACINE du serveur : DEB-A17 |
| Journal Application depuis 14:40 (sonde `Relever-W2c-Details.ps1`) | site : une panne, 14:44:33, `POST api/dictee` en 503, nom du proxy non résolu ; aucune autre erreur du site jusqu'à 15:17:57 : DEB-Q271. Hors du site : 5 erreurs à 14:43:30, écrites par les tests Release de la livraison (DEB-HY3) ; 2 erreurs ANCM du site racine du poste (application d'un autre projet, exécutable absent), sans lien avec W |

**Critère 3 tenu** (bascule réelle d'une version à l'autre, trois livraisons, DEB-Q269). **Critère 4 tenu** (DEB-Q271).
Avertissements Data Protection au démarrage (clés en mémoire seulement sous l'identité du pool) : sans effet aujourd'hui
(ni jeton anti-falsification ni cookie d'authentification), au reliquat pour W3.

### 3.9 Mesures de W2d (05/12/2026) et clôture de W sur l'IIS local

| Étape | Mesure sur le poste |
| --- | --- |
| `Appliquer-Lot W2d` puis commit `ebce618` | 5 fichiers écrits et relus ; Domain 437, Application 199, Infrastructure 334, Web **344**, Architecture 39 : **1353 MESURÉS**, 0 échec ; couverture 3245/3245 lignes, 1333/1333 branches (la vue n'entre pas au rapport), « COUVERTURE CONFORME » |
| Publication, sauvegarde | push de dépannage hors de l'entreprise (HAR-Q46) `38f02ee..ebce618` ; sauvegarde `ebce618526b0`, 29 465 Kio, `ok` |
| Mutation M24 (`Mutations-W2d-c.ps1`, hors dépôt, clone jetable) | témoin : Web 344, 0 échec ; layout sans la ligne de l'icône : 2 échecs, les deux tests d'`IconeTests` ; **M24 détectée** ; clone supprimé |
| `Livrer-Executable -Confirmer` (dans l'entreprise) | 1353 tests en Release, 0 échec ; publiée `releases\0.1.0-ebce618` ; bascule depuis `0.1.0-38f02ee` ; rétention : `0.1.0-53e1ac7` supprimée (gardées : `163572c`, `38f02ee` précédente, `ebce618` servie) ; « LIVRAISON RÉUSSIE » |
| Onglet Réseau (Edge, journal conservé, cache désactivé, liste rechargée) | 8 requêtes, toutes en 200 ; aucune requête `favicon.ico`, aucun 404 ; console : aucune erreur. **DEB-A17 close** |

Erreurs de l'assistant dans le script de mutation, corrigées par deux versions nouvelles (b, c) avant toute mesure : SDK
choisi d'après le `global.json` du dossier COURANT (version a lancée depuis le dossier des sondes : SDK 11, refusé par la
garde DEB0001, qui a joué son rôle) ; `TargetPath` d'un projet de tests est une `.dll`, lancée par `dotnet <dll>` comme
le fait le harnais (`Get-CommandeTests`).

**W clos sur l'IIS local le 05/12/2026** : critères 1 et 2 (W1, W1b), 3 (W2, W2b, W2c, W2d), 4 (W2c, DEB-Q271 ; DEB-A17
close par W2d), 5 (W2d : `Appliquer-Lot` vert, couverture 100 / 100, `npm test` sans objet, front inchangé ; publié,
sauvegardé). Reste W3 (serveur de développement), ouvert quand l'accès arrive ; sans accès à la clôture du dernier
chantier de la V3, W3 rejoint le reliquat (§3.4). Prochain chantier : grille des demandes (§2), lettre et critère fixés à
son ouverture, dans une nouvelle session.

### 3.10 Préalables de W3 : valeur du proxy des serveurs (DEB-Q294)

Rappel du code (G1) : en mode `Explicite`, `CompositionReseau.Lire` ne contrôle que la FORME de l'adresse (http(s)
absolue, sans chemin ni compte) ; aucun proxy n'est joint au démarrage ; une seule adresse sert pour toute destination
hors contournements, aucun script PAC n'est évalué ; `Identifiants` = `Pool` remet les `DefaultCredentials` de
l'identité du pool (sous `ApplicationPoolIdentity` : le compte machine du serveur). L'adresse n'est jamais écrite dans un
document, un journal ni la conversation (DEB-Q245) : on n'en décrit que la forme.

| Point | Règle | Raison |
| --- | --- | --- |
| Forme | adresse du proxy lui-même : `http://`, nom DNS complet, `:port` | URL d'un script PAC ou WPAD : chemin, donc arrêt au démarrage (`reseau.adresseInvalide`) ; adresse IP : SPN Kerberos impossible, au mieux NTLM du compte machine, souvent refusé (407) ; alias DNS seulement si l'exploitation confirme le SPN ; `https://` seulement pour un proxy qui écoute en TLS (le tunnel `CONNECT` porte déjà le TLS jusqu'à Albert) |
| Origine | donnée par l'exploitation pour la zone réseau du serveur | jamais recopiée du poste : la valeur de l'IIS local vient de `GetSystemWebProxy` (PAC des postes, compte du développeur) ; hors VPN, le PAC répond DIRECT et `GetProxy` rend la destination elle-même, qu'une adresse sans chemin ferait prendre pour le proxy |
| Questions à l'exploitation | identité acceptée (compte machine du serveur, ou compte de service, DEB-Q262) ; `albert.api.etalab.gouv.fr:443` autorisé ; inspection TLS (si oui : racine de l'entreprise dans `Cert:\LocalMachine\Root` du serveur) ; contournements internes éventuels | sans ces réponses, un échec du critère 4 ne se distingue pas |
| Place | variable du POOL (`environmentVariables` d'`applicationHost.config`), comme sur l'IIS local (DEB-Q261) ; MACHINE seulement si l'exploitation l'impose | limitée au site, prise au recyclage du pool ; une variable MACHINE n'est vue de `w3wp` qu'après redémarrage de WAS ou du serveur |
| Preuve | un tour avec Albert (critère 4 de W3) | `api/sante` ne passe pas par le proxy : « LIVRAISON RÉUSSIE » ne prouve pas l'adresse ; lecture : 407 → identité refusée ; 503 en 10 s au plus (délai de connexion du transport) → adresse injoignable ; erreur de certificat → inspection TLS |

Code changé au lot W3 seulement : message `reseau.adresseAbsente` et commentaires de `CompositionReseau` qui disent
« variable d'environnement MACHINE », figés par `CompositionReseauTests` et `ConfigurationEnvironnementsTests`. Choix du
développeur dans la même session : l'adresse reste hors des `appsettings.{environnement}.json` versionnés (dépôt public ;
une adresse publiée resterait dans l'historique) ; DEB-Q245 maintenue sur ce point.

### 3.11 Réalisé par W3 (fichier des secrets du serveur, DEB-Q299, DEB-Q300)

Constat : l'adresse (`Reseau:Proxy:Adresse`) et la clé (`IA:Profils:Albert:VariableCle` nomme la clé `ALBERT_API_KEY`,
lue par `CompositionIA.Lire` comme une clé de la configuration) sont déjà lues DANS LA CONFIGURATION, que les variables
d'environnement ne font qu'alimenter : un fichier JSON ajouté à la configuration suffit, sans toucher à leur lecture.

| Fichier | Contenu |
| --- | --- |
| `Web/Hebergement/FichierSecrets.cs` (nouveau) | `Cle` = `Hebergement:FichierSecrets` ; `Chemin` (PURE) : absent ou blanc → aucun fichier, sinon chemin absolu (lecteur ou partage) d'un `.json`, sinon refus `secrets.cheminInvalide` ; `Ajouter` (coquille) : fichier ajouté (facultatif, sans rechargement), puis variables d'environnement de nouveau, pour qu'elles l'emportent |
| `Web/Program.cs` | `FichierSecrets.Ajouter(builder.Configuration, builder.Configuration)` après `CreateBuilder` |
| `Web/Hebergement/CompositionReseau.cs`, `CompositionIA.cs` | messages d'arrêt sans « MACHINE » (DEB-Q294) : adresse ou clé « dans le fichier des secrets (`Hebergement:FichierSecrets`) ou par la variable » ; jamais une valeur citée |
| Tests Web | `FichierSecretsTests` (18 : 6 chemins acceptés, 5 refusés, fichier lu, aucune source sans chemin, fichier absent, chemin fautif, variable prioritaire, démarrage réel de `Program` par la variable `Hebergement__FichierSecrets`, proxy explicite de `Development` par le fichier) ; `ConfigurationEnvironnementsTests` (+5 : aucun `appsettings` versionné ne porte encore le chemin ; messages) ; `CompositionReseauTests`, `CompositionIATests` (messages) |

Comptes ESTIMÉS : Web 354 + 23 = **377**, total **1618**. Mutations (script hors dépôt
`C:\Dev\Sondes\Demonstrateur\W3\Mutations-W3.ps1`, clone jetable, après le commit) : **M48** fichier jamais lu
(`Program`), **M49** variables non prioritaires, **M50** chemin relatif accepté ; attendu 3 sur 3. NON vérifié chez
l'assistant : compilation C#, tests xUnit (aucun SDK .NET), script de mutations (aucun PowerShell) ; front inchangé.

**Critère de fin de W3** : (1) `Appliquer-Lot W3` vert, couverture 100 / 100, commité, publié ; M48 à M50 détectées ;
(2) preuve sur l'IIS local, après `Livrer-Executable -Confirmer` : l'administrateur local retire du pool
`Reseau__Proxy__Adresse` et `ALBERT_API_KEY`, pose `Hebergement__FichierSecrets` (chemin d'un fichier hors du site, par
exemple `C:\Dev\Demonstrateur-secrets-iis\secrets.json`, lecture pour `IIS AppPool\Demonstrateur`) et recycle le pool ;
`api/sante` répond ; un tour avec Albert répond. Le fichier : `{ "Reseau": { "Proxy": { "Adresse": "…" } },
"ALBERT_API_KEY": "…" }`, valeurs jamais écrites dans un document ni la conversation.

Mesures de W3 (06/12/2026, `Appliquer-Lot W3`, compilation Release) : 12 fichiers écrits ; Domain 595, Application 223,
Infrastructure 384, Web **377 dont 1 échec**, Architecture 39 : 1618, estimation tenue au test près ; arrêt avant la
couverture, rien de commité. Échec : `FichierSecretsTests.Program_lit_le_fichier_des_secrets`. Relancé seul (`.dll`
Release, `-method`) : vert ; suite Web relancée entière : 377 sur 377. Échec INTERMITTENT : le test change une variable
d'environnement du processus et démarre un site (`WebApplicationFactory`) pendant que les autres collections en
démarrent ; ressources partagées par le processus (variables, rattachement de l'hôte démarré à sa fabrique), cause
exacte non isolée. Lot **W3b** : `FichierSecretsTests` dans la collection `EnvironnementDuProcessus`
(`DisableParallelization`), exécutée seule après les autres ; tous les fichiers de W3 ; comptes inchangés (1618).
Contrôle de stabilité demandé : suite Web relancée cinq fois, 377 sur 377 à chaque passage. Leçon : un test qui modifie
l'environnement du processus ou démarre un hôte en dépendant de lui va dans une collection non parallélisée ; la
première application d'un lot n'est pas une preuve de stabilité.

Mesures de W3b (06/12/2026) : `Appliquer-Lot W3b`, `Lancer-Couverture` : « COUVERTURE CONFORME », commité ;
`Mutations-W3.ps1` : « MUTATIONS : 3 detectee(s) sur 3 » (**M48 à M50**). Stabilité, suite Web Release : 5 passages, le
4e avec `Errors: 1` ; 10 passages propres ; puis 21e passage en erreur, sortie relevée : nettoyage de
`PointsCategorieTests` (DEB-A20, §5), sans lien avec `FichierSecrets` : la correction de W3b tient (aucun échec du test
de démarrage en 36 passages). Lot **W3d** : `MenageEssai` (+3 tests : absent, supprimé, verrouillé tout du long),
employé par `UsineWeb` et `FichierSecretsTests` ; Web 380, total **1621** (ESTIMÉS). Critère ajouté : suite Web Release
lancée 60 fois, aucune erreur ni échec.

Mesures de W3d (06/12/2026) : `Appliquer-Lot W3d`, `Lancer-Couverture` : « COUVERTURE CONFORME », commité ; suite Web
Release lancée 60 fois : aucune erreur ni échec (**DEB-A20 close**) ; publié ; `Livrer-Executable -Confirmer` : livraison
faite (développeur : « ok »). Preuve sur l'IIS local (critère 2) : fichier `C:\Dev\Demonstrateur-secrets-iis\secrets.json`
écrit, contrôlé sans afficher les valeurs (présence de l'adresse et de la clé), droits limités par `icacls` (lecture pour
`IIS AppPool\Demonstrateur`, contrôle total pour le développeur, héritage retiré) ; administrateur local : variable du pool
`Hebergement__FichierSecrets` ajoutée, `Reseau__Proxy__Adresse` et `ALBERT_API_KEY` retirées (l'Éditeur de configuration
n'offre la section des pools qu'au nœud du SERVEUR), pool recyclé ; `api/sante` et un tour avec Albert : « tout est ok »
(développeur). **W3 tenu** (critères 1 et 2). Référence d'exploitation versée par W3e :
`docs/exploitation-fichier-secrets.md` (emplacement, contenu, droits, IIS, preuves, sécurité, retour arrière ; aucune
valeur). Reste W3c : chemin du fichier sur le serveur (administrateurs), puis critère 4 rejoué sur le serveur.

Réalisé par W3c (06/12/2026, DEB-Q301, DEB-Q302) : `appsettings.Development.json` reçoit `Hebergement:FichierSecrets` =
`D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\secrets\secrets.json` (dossier `secrets` donné par les administrateurs, nom du fichier
`secrets.json` comme sur l'IIS local). `ConfigurationEnvironnementsTests.Chemin_du_fichier_des_secrets` : `Development`
porte exactement ce chemin, accepté tel quel par `FichierSecrets.Chemin` ; les quatre autres fichiers n'en portent aucun
(5 cas, comme avant : comptes inchangés, **1621**). IIS local inchangé : la variable du pool `Hebergement__FichierSecrets`
l'emporte sur le chemin de `Development`. Hors du serveur, le fichier absent au chemin donné n'est pas lu
(`AddJsonFile` facultatif) : les tests qui démarrent le site en `Development` fixent leurs valeurs eux-mêmes. Mutations
(script hors dépôt `C:\Dev\Sondes\Demonstrateur\W3\Mutations-W3c.ps1`, clone jetable, après le commit) : **M51** chemin
vidé, **M52** chemin du dossier au lieu du fichier ; attendu 2 sur 2. NON vérifié chez l'assistant : compilation C#,
tests xUnit (aucun SDK .NET), script de mutations (aucun PowerShell). Sur le serveur, après le déploiement par les
administrateurs (fichier rempli et contrôlé sans afficher les valeurs, droits de
`docs/exploitation-fichier-secrets.md` §4, pool recyclé) : `api/sante` rend la version de W3c ; un tour avec Albert
répond ; l'URL qui correspondrait au fichier, demandée sans identifiants, répond 404 ou 403 (un 200 : clé exposée, à
révoquer, règles §13). Mesures consignées par W3f.

### 3.12 Réalisé par W3g (WebDAV retiré du site, DEB-A21)

| Fichier | Contenu |
| --- | --- |
| `Web/web.config` (nouveau) | `location path="."` (`inheritInChildApplications="false"`), `system.webServer` : `modules` `remove WebDAVModule`, `handlers` `remove WebDAV` ; complété à la publication par le SDK Web (gestionnaire `aspNetCore`, élément `aspNetCore`) ; sans effet sous Kestrel (`dotnet run`) |
| Tests Architecture | `AnalysePublication.RetireWebDav` (PURE) : vrai si un `system.webServer` qui s'applique au site (enfant de `configuration`, ou d'un `location` de chemin « . » ou vide) a pour DERNIÈRE entrée `WebDAVModule` de `modules` et `WebDAV` de `handlers` un `remove` (casse ignorée) ; `AnalysePublicationTests` (+17 : 16 cas de table, hors de `configuration`) ; `PublicationTests` (+1 : `web.config` présent, WebDAV retiré, fichier publié) |

Comptes ESTIMÉS : Architecture 39 + 18 = **57**, total **1672** ; Vitest 743 inchangé. Vérifié chez l'assistant : règle
rejouée par une réplique Python hors dépôt (`verification\replique_w3g.py`, formulée autrement : parcours de l'arbre, état
par collection) sur les 18 cas et sur le `web.config` livré : 0 écart ; contrôle mis en échec une fois (attendu faussé :
1 écart). NON vérifié : compilation C# et tests xUnit (aucun SDK .NET) ; script `Mutations-W3g.ps1` (hors dépôt,
`C:\Dev\Sondes\Demonstrateur\W3\`, clone jetable : **M62** module WebDAV gardé, **M63** gestionnaire WebDAV gardé,
**M64** première entrée lue au lieu de la dernière ; attendu 3 sur 3) ni analysé ni exécuté (aucun PowerShell) ;
transformation du `web.config` par la publication (le SDK garde les `remove` et ajoute `aspNetCore`) : à relever dans
`releases\<version>\web.config` ; cause de DEB-A21 : module de la page d'erreur non relevé, hypothèse WebDAV retirée si le
405 persiste après la livraison.

Mesures de W3g (07/12/2026) : `Appliquer-Lot W3g`, `Lancer-Couverture` : « COUVERTURE CONFORME », commité (`8b522a5`) ;
`Mutations-W3g.ps1` : « MUTATIONS : 3 detectee(s) sur 3 » (**M62 à M64**), code 0. Publication : `Publier-Branche -Confirmer`
en échec DANS l'entreprise (« sans proxy pour github.com », HAR-Q47 : `github.com` non résolu, code 128) ; `git push origin
main` (proxy global de git pour github.com) : ok. `Livrer-Executable -Confirmer` : Domain 606, Application 227,
Infrastructure 395, Web 387, Architecture **57** : **1672 MESURÉS** en Release, 0 échec (estimation tenue) ;
`releases\0.1.0-8b522a5`, bascule depuis `2a1e842`, rétention : `9baa155` supprimée ; « LIVRAISON RÉUSSIE ». `web.config`
publié : les deux `remove`, puis `add name="aspNetCore"` et l'élément `aspNetCore` (`inprocess`) ajoutés par le SDK.

| Mesure (sonde `PUT` sur une fiche inexistante, sans effet sur les données) | Résultat |
| --- | --- |
| Après la livraison | 405, page d'IIS : Module **`WebDAVModule`**, notification `MapRequestHandler`, gestionnaire `aspNetCore` : cause de DEB-A21 confirmée, retrait pas encore appliqué |
| `web.config` de la version servie daté de nouveau | 405 : rien de relu |
| `web.config` de la version PRÉCÉDENTE (`0.1.0-2a1e842`) daté de nouveau | **404** du site (fiche inconnue) : le `PUT` atteint ASP.NET Core |
| Firefox, « Enregistrer » d'une rubrique | `PUT …/champs/application` en **200**, JSON de la fiche, rubrique « Manuelle » ; changement de catégorie : ok (développeur) |

Lecture : IIS surveille, pour relire la configuration, la cible de la jonction `current` au démarrage du site ; après la
bascule, il gardait la configuration de l'ancienne version (jusqu'ici, tous les `web.config` livrés étaient identiques :
rien ne se voyait). Écart du harnais (`Livrer-Executable`), versé par un lot du harnais (prompt de reprise §2, leçon l) ;
sans effet sur une copie en place, qui modifie le `web.config` lui-même. Erreurs de l'assistant pendant la mesure : deux
lignes qui relisaient le flux de la réponse, déjà lu par `Invoke-WebRequest` (Windows PowerShell 5.1 range le corps dans
`ErrorDetails`), puis un motif sans casse qui a pris « module configuré » pour le module. **W3g tenu ; DEB-A21 close.**

### 3.13 Clôture de W sur le serveur de développement (W3f, 12/12/2026)

Constat du développeur (DEB-Q319) : site publié sur le serveur de développement et fonctionnel ; plusieurs demandes
créées, tours avec Albert ; publication par les pipelines (build vert : DEB-A23, DEB-A24 closes). Aucune sortie
relevée dans la conversation : la preuve est la déclaration du développeur, tracée comme telle.

| # | Critère (§3.3, W3c) | Preuve |
| --- | --- | --- |
| 1 | DEB-A16 corrigée | W1, W1c (§3.5) |
| 2 | Paquet de publication | W1b (§3.5) ; artefacts du build (W3s) |
| 3 | Livraison avec contrôle et retour arrière | IIS local, W2 à W2d (§3.6 à §3.9) ; serveur : publication par les pipelines (DEB-Q310), mode exact non relevé |
| 4 | Parcours sur le serveur : `api/sante`, tour avec Albert par le proxy, fiches créées | déclaration du développeur (DEB-Q319) |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; publié, sauvegardé | 1672 tests MESURÉS à HEAD `9980f3cbfdb9` (session `20261212-153246`), 0 échec ; Vitest 743 (W3r) ; « ÉTAT : conforme », 0 commit à publier, sauvegarde sur HEAD |

**W clos le 12/12/2026.** Non mesuré (DEB-Q319) : l'URL qui correspondrait au fichier des secrets et à la base
répond 404 ou 403 (DEB-Q302, DEB-Q311) ; `PUT` sans 405 sur le serveur (DEB-A21) ; version servie. Sonde hors dépôt,
lecture seule, livrée le 12/12/2026 : `C:\Dev\Sondes\Demonstrateur\W3\Controler-Serveur-W3f.ps1` (`api/sante`
anonyme et version comparée au HEAD ; les deux URL, anonyme et avec l'identité, contenu jamais affiché ; `PUT` sur une
fiche inexistante ; « SERVEUR CONFORME », code 0) ; non analysée chez l'assistant (aucun PowerShell). Recommandée, non
bloquante ; un 200 sur le fichier des secrets : clé révoquée et remplacée (règles §13). DEB-Q312 reste ouverte.
Au reliquat, pour le serveur : clés Data Protection en mémoire seulement (§3.8).

## 4. Arbitrages et décisions

| N° | Arbitrage ou décision |
| --- | --- |
| DEB-Q324 | (12/12/2026, POSÉE à la préparation des sondes de U5 sous le numéro « DEB-Q320 », renumérotée et inscrite par U6c ; texte reconstitué d'après LISEZMOI-U5b, l'original n'ayant pas été joint) Sonde de PARCOURS U propre, hors dépôt (`U\Sonder-ParcoursU.ps1`) : pour un incident, le site pose les faits avant les rubriques (DEB-Q290) ; la sonde lit la dernière ligne du message (« Libellé : … ? »), répond au fait questionné d'après le jeu d'essai (« Je ne sais pas. » à défaut), sinon répond comme la sonde de T ; libellés lus dans `checklist-U.json` versionné ; plafond de tours de chaque cas = référence de U1 + 3 (au-delà, passage non conforme, quota épargné) |
| DEB-Q323 | (16/12/2026, POSÉE après la campagne de U5b ; « Corriger : un garde-fou pur : ok » ; lots U6 et U6b) Quand la réponse de l'agent à la question d'un fait exprime une incertitude, ce fait reste INCONNU pour tout le reste du dialogue, quelle que soit la valeur relevée par l'IA. Garde-fou PUR, déterministe : `Incertitude.Exprimee` (marqueurs en mots entiers sur la réponse normalisée : « je ne sais pas », « je sais pas », « j en sais rien », « je n en sais rien », « aucune idee », « ca depend », « parfois », « peut-etre », « difficile a dire », « je ne suis pas certain(e) ») ; `Incidents.FaitsIgnores` relit à chaque tour toutes les paires question → réponse (historique, puis message du tour), sans état ajouté à la fiche ; `Incidents.Garder` retire ces faits du relevé avant la fusion. Raisons MESURÉES : U-I18 (« Je ne sais pas, parfois les courriels arrivent, parfois non. ») relevé « bloque = non », P4 au lieu de « à qualifier », trois passes sur trois (U5b) ; les consignes de relevé demandaient déjà « inconnu » (règle 2) : l'IA ne les suit pas ; garde limitée au tour de la question insuffisante (U6) : l'IA relit tous les messages (DEB-Q285) et reproduit la valeur au tour suivant. Sens du risque de DEB-Q284 : un faux positif rend « à qualifier », jamais une priorité plus basse. Exclus à dessein : « je crois » (U-I13), « à ma connaissance » (U-I03), « peut être » sans trait d'union (verbe), « pas sûr » (« pas sur site »). Un fait dit ignoré le reste si l'agent se ravise. Consignes inchangées (DEB-Q287, DEB-Q288). Second motif de lecture fausse de « bloque », après DEB-Q288 |
| DEB-Q322 | (12/12/2026, POSÉE à la préparation des sondes de U5 ; « recommandations ok ») Budget du parcours U : au plus 218 requêtes d'Albert par passe (plafond de chaque cas + 1), environ 172 mesurées ; deux passes par fenêtre de 24 heures glissantes, la troisième par reprise (`-Reprise`, même base) ; `-Apercu` avant chaque passe, `-Partielle` pour jouer ce qui tient ; base neuve par campagne |
| DEB-Q321 | (12/12/2026, POSÉE à la préparation des sondes de U5 ; « recommandations ok ») Verdict du parcours U (précise DEB-Q284) : fait FAUX = valeur relevée différente de l'étiquette ; fait INVENTÉ = fait que l'agent ignore (étiquette nulle) relevé quand même ; l'un ou l'autre rend le passage non conforme ; un fait omis ou sans objet n'est pas une faute ; aucune erreur, aucune fin hors périmètre, chaque cas dans la référence |
| DEB-Q320 | (16/12/2026, lot HY4 ; constat `masquage` de `Verifier-Securite`, harnais OT17, v1.13.0) `Hebergement:FichierSecrets` de `appsettings.Development.json` est un CHEMIN (DEB-Q299 : « le chemin n'est pas un secret » ; DEB-Q301), masqué par le seul filet de nom ; écarté par une exception `masquage` commentée dans `securite-exceptions.txt` (racine du dépôt, ajouté à `Lot.Racines`). Preuve : script hors dépôt `C:\Dev\Sondes\Demonstrateur\OT17\Chercher-Secret-Historique.ps1` (lecture seule, valeurs saisies masquées, jamais affichées) : clé d'Albert et adresse du proxy du fichier des secrets du poste dans 0 commit (toutes branches) et 0 fichier suivi ; les deux chemins (secrets, base) présents dans `appsettings.Development.json` et publiés, comme voulu par DEB-Q301 et DEB-Q311 : aucun secret à changer (règles §13). Clé du serveur non saisie (propre au serveur selon DEB-Q299, jamais dans le dépôt). Limite (HAR-Q66) : l'exception vaut pour tout le fichier ; aucune autre valeur sensible n'y entre (DEB-Q245, DEB-Q299) |
| DEB-Q319 | (12/12/2026, déclaration du développeur : « le site a été publié sur le serveur et est fonctionnel », « tous ces tests ont été validés par la publication, la création de plusieurs demandes ») Clôture de W (critère 4 de W3c) et de Y (réserves des points 3 et 5 du critère 4, §9.6) sur le serveur de développement, sur la déclaration du développeur, sans sortie relevée ; build et publication par les pipelines : DEB-A23 et DEB-A24 closes. Non mesuré : URL du fichier des secrets et de la base en 404 ou 403 (DEB-Q302, DEB-Q311), `PUT` sans 405 (DEB-A21), version servie, mode de livraison ; sonde `Controler-Serveur-W3f.ps1` (hors dépôt, lecture seule) recommandée, non bloquante. Révise la forme de la preuve du critère 4 de W3c et de Y (déclaration au lieu de sortie) ; DEB-Q312 inchangée |
| DEB-Q318 | (12/12/2026, POSÉE ; « recommandations ok » ; précision du développeur : « le temps que met Albert API pour répondre » doit être « consigné dans la carte réponse ») Affichage : note « Réponse en 4,2 s » dans la bulle de l'assistant (la carte de la réponse), à la suite des notes existantes (hors périmètre, propositions écartées), même style ; secondes à une décimale, virgule française, arrondi au dixième le plus proche ; affichée pour toute réponse dont `dureeMs` n'est pas `null` (aucun seuil) ; libellé sans « Albert », juste aussi avec le profil `Scenarise` ; mise en forme par une fonction pure du front (`noteDuree`), aucune requête de plus (§10.2) |
| DEB-Q317 | (12/12/2026, POSÉE ; « recommandations ok ») Passage de la durée : champ `dureeMs`, entier ou `null`, calculé par une fonction PURE du serveur (Application), en DERNIER de `EchangeVue` (consultation) et de `TourVue` (tour joué) ; `null` pour un échange de l'agent ; champ exigé par `lireEchange` et `lireTour` ; références partagées xUnit / Vitest (`consultation-reference.json`, `tour-reference.json`) mises à jour dans le même lot ; le front ne fait que la mise en forme (DEB-Q50) |
| DEB-Q316 | (12/12/2026, POSÉE ; « recommandations ok » : **b**) Durée mesurée : tous les appels du tour (classement du premier message, nouveaux essais, réponse), lue de l'écart `fin − debut` des deux échanges déjà stockés par `ServiceFiches.EnvoyerMessage` (`Echanges.Le`, ticks UTC) ; même valeur en direct et au rechargement, fiches antérieures comprises ; aucun schéma changé (SQLite 4, JSON v1). Millisecondes entières, tronquées ; tour arrêté par le triage : le classement seul ; `null` pour une réponse sans échange de l'agent juste avant ou pour un écart négatif (horloge murale recalée pendant le tour : jamais une durée fausse affichée). Écartés : (a) appel de réponse seul (mesure dans l'adaptateur, colonne au schéma 5) ; (c) bout en bout vu par le navigateur (ne mesure pas l'IA) |
| DEB-Q315 | (12/12/2026, demande du développeur : « ajouter le temps de réponse de Albert Api à chaque envoi de message » ; POSÉE ; « recommandations ok ») Chantier **Z** (seule lettre libre) ouvert dans la V3 : la liste des chantiers passe de quatre à cinq (révise DEB-Q256 sur ce seul point, comme DEB-Q304 ; fin de la V3 à la clôture du dernier, §6, inchangée) ; joué après la clôture de W et de Y, avant U5 ; critère et lots au §10 |
| DEB-Q314 | (08/12/2026, POSÉE après le build de W3p, prérequis : « Node v24.13.0, 26.x attendu » ; recommandation : C ; réponse : **C**, lot W3q) Node du build : l'agent a Node 24.13.0, le projet exigeait 26 (DEB-D7). Vite 8 (Node 20.19+ ou 22.12+) et Vitest 5.0.3 (`^22.12.0 \|\| ^24.0.0 \|\| >=26.0.0`) acceptent 24. B : tout en 24 (l'installeur Windows remplace la version du poste) ; C : `engines` `^24.13.0 \|\| ^26.13.0`, poste en 26, agent en 24. Révise DEB-D7 sur l'exigence seule. |
| DEB-Q313 | (08/12/2026, POSÉE ; recommandation : A ; mesure de W3o : l'agent a les SDK 3.1.426, 6.0.136, 6.0.203, 8.0.206, 8.0.428, 10.0.302, 10.0.404 et un seul `dotnet` 64 bits ; réponse du développeur : « je ne touche pas à l'agent, je peux faire évoluer ma version » : **B**, lot W3p) SDK du build : le premier run (agent de la machine de build, sous son compte de service) trouve un `dotnet` SANS aucun SDK (« Installed SDKs: » vide), alors que des pipelines classiques `DotNetCoreCLI` du même pool fonctionnent (autre agent ou autre `dotnet` du PATH, à trancher par le diagnostic de W3o). A : installer le SDK 10.0.403 sur l'agent, à côté des autres (DEB-Q47 inchangée) ; B : projet entier en 10.0.404 ; C : `rollForward: latestPatch` et garde élargie à 10.0.4xx ≥ 403 (révise DEB-Q47). |
| DEB-Q312 | (08/12/2026, POSÉE par W3n ; recommandation : la relever avant la release) Version d'Azure DevOps Server (Aide « ? » > À propos) : le refus de `${{ parameters… }}` à la racine désigne un serveur ancien ; `release.yml` emploie une ressource `pipelines` et un travail de déploiement sur un environnement à machine virtuelle, apparus avec Azure DevOps Server 2020 : sur 2019, la release est à réécrire (pipeline de release classique). |
| DEB-Q311 | (07/12/2026, demande du développeur, lot W3j) Base du serveur de développement : `Fiches:Base` = `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\data\fiches.db` dans `appsettings.Development.json` (révise DEB-Q248 sur le chemin seul) ; dossier `data` à côté du dossier `secrets` (DEB-Q301), hors de toute arborescence servie par IIS (comme DEB-Q302), volume local ; droit Modification de l'identité du pool sur le DOSSIER (SQLite y crée `-wal` et `-shm`) ; preuve sur le serveur : l'URL qui correspondrait à la base répond 404 ou 403 ; figé par `ConfigurationEnvironnementsTests.Chaque_environnement_fixe_son_chemin_de_base` ; variable `Fiches__Base` du pool toujours prioritaire |
| DEB-Q310 | (07/12/2026, proposée le même jour avec la recommandation « non pour la V3 » ; réponse du développeur : « c'est moi qui crée les pipelines et vais gérer la partie devops sur le serveur de développement », « sur le proxy aussi ») Déploiement sur le serveur de développement par pipelines Azure DevOps (build et release, `ExpressionBesoin/pipelines/`, lot W3i), créés et conduits par le développeur, qui gère aussi le serveur et le proxy ; dépôt Azure DevOps interne (remote `azure`, branche `main`) en plus d'`origin` (GitHub, public) ; aucune valeur du serveur ni du réseau dans les pipelines versionnés (variables d'Azure DevOps) ; couverture mesurée sur le poste seulement (harnais central absent de l'agent). Révise DEB-Q309 sur le moyen seul (un seul déploiement porte W3c, Y, W3g ; critère 4 et vérification de Y dans le même passage, inchangés) et DEB-Q300 (pipeline sorti du reliquat pour ce serveur) |
| DEB-Q309 | (06/12/2026, POSÉE dans la session de W3c ; recommandation : oui ; « recommandations ok ») Ordre : Y avant le déploiement sur le serveur ; UN seul déploiement par les administrateurs porte W3c et Y (les testeurs ont leur login dès le premier essai ; une seule demande aux administrateurs) ; critère 4 de W3c et vérification de Y sur le serveur dans le même passage ; U5 ensuite. Révise DEB-Q300 sur l'ordre seul |
| DEB-Q308 | (06/12/2026, POSÉE dans la session de W3c ; recommandation : oui ; « recommandations ok ») Données personnelles : sur le serveur, le login est l'identifiant professionnel réel d'un agent ; seule finalité : identifier les essais ; conservé autant que la base du démonstrateur, purgée à la fin des essais ; jamais écrit dans un journal ni un message d'erreur ; aucun autre attribut de l'identité (groupes, nom affiché) n'est lu |
| DEB-Q307 | (06/12/2026, POSÉE dans la session de W3c ; recommandation : oui ; « recommandations ok ») Affichage : colonne « Login Windows » de la liste, après Demandeur, valeur complète `DOMAINE\nom` ; tri et filtre « contient » (casse et accents ignorés), comme N°, Intitulé et Demandeur (DEB-Q275) ; « — » pour une fiche antérieure, toujours en fin ; aucune requête de plus ; état de la grille gardé (DEB-Q277) avec la nouvelle colonne |
| DEB-Q306 | (06/12/2026, POSÉE dans la session de W3c, précisée par le développeur : « juste consigner en base et dans l'affichage de la liste le login windows de l'utilisateur qui a fait le test, on conserve les utilisateurs et leurs chefs fictifs pour le workflow » ; recommandation : oui ; « recommandations ok ») Consigné : le login de la personne qui CRÉE la fiche, une fois, jamais changé ensuite (un autre testeur qui poursuit le dialogue ne le remplace pas) ; passé en paramètre au Domaine (en-tête de la fiche, propriété facultative, aucune E/S) ; champ facultatif `creePar` du JSON de la fiche (v1, comme `classement`, DEB-Q28 : une fiche antérieure se lit sans lui) ; colonne dénormalisée `CreePar` (`TEXT`, NULL) au schéma SQLite **4**, migration 3 → 4 (`json_extract`, NULL pour les fiches antérieures ; base migrée = base neuve, comme DEB-Q274) ; `creePar` en DERNIER du résumé de la liste (`ResumeFiche`, `ResumeVue`), `null` sans login ; API de la fiche, .docx FEB, Demandeur, Valideur, `X-Agent` et référentiel fictif INCHANGÉS. Conséquence : une version antérieure refuse une base au schéma 4 ; copie de `fiches.db` avant la livraison de Y |
| DEB-Q305 | (06/12/2026, POSÉE dans la session de W3c ; recommandation : oui ; « recommandations ok ») Identité : `POST api/fiches` (création) exige l'authentification Windows (`RequireAuthorization`, schéma Negotiate de la composition ; IIS : authentification Windows d'IIS, DEB-Q167) et lit `User.Identity.Name` ; sans identité → 401, rien de créé. Toutes les autres routes de l'API et `api/sante` restent anonymes. Révise DEB-Q166 sur cette seule route. Écarté : nom envoyé par la page (falsifiable, comme `X-Agent`). Conséquence : les sondes hors dépôt (T, U) qui créent des fiches envoient l'identité du poste (`-UseDefaultCredentials`), adaptées au lot Y1 avant U5 |
| DEB-Q304 | (06/12/2026, demande du développeur : « il est important que les testeurs puissent identifier leurs essais » ; recommandation : V4, écartée par le développeur ; lettre recommandée Y, « recommandations ok ») Chantier **Y** ouvert dans la V3 : la liste des chantiers passe de trois à quatre (révise DEB-Q256 sur ce seul point ; fin de la V3 à la clôture du dernier, §6, inchangée). Lettre : seules restaient H, Y, Z ; H écartée (DEB-Q279) |
| DEB-Q303 | (06/12/2026, idée du développeur : « utiliser serilog pour tracer les connexions » ; recommandation : reliquat ; réponse : « on laisse tomber serilog ») Journal Serilog laissé au reliquat (évolutions, DEB-Q73) ; les pannes vers Albert restent lues dans le journal Application du serveur (`FiltrerPannes`) |
| DEB-Q302 | (06/12/2026, POSÉE dans la session de W3c ; recommandation : dossier hors de toute arborescence servie ; réponse du développeur : « Non, hors site ») Le chemin de DEB-Q301 est sous `D:\SitesWeb\SiteRacine` : si ce dossier était le chemin physique d'un site ou d'une application IIS, le fichier pourrait être servi en contenu statique (IIS 10 sert les `.json`), clé d'Albert comprise. Réponse : aucun site ni application IIS n'a ce dossier ni un de ses sous-dossiers pour chemin physique. Preuve ajoutée au critère 4 de W3c : l'URL qui correspondrait au fichier répond 404 ou 403, jamais 200 (un 200 : clé révoquée et remplacée, règles §13) ; à revérifier à tout changement des sites du serveur |
| DEB-Q301 | (06/12/2026, POSÉE dans la session de W3c ; recommandation : `secrets.json` ; réponse du développeur : « secrets est le nom du dossier », puis « secrets.json ») Fichier des secrets du serveur de développement : `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\secrets\secrets.json`, dans le dossier `secrets` donné par les administrateurs ; chemin dans `appsettings.Development.json` (DEB-Q299 : le chemin n'est pas un secret ; il montre l'arborescence du serveur dans le dépôt public, accepté). Le chemin du dossier seul aurait arrêté le site au démarrage (`secrets.cheminInvalide`) |
| DEB-Q300 | (06/12/2026, « ok pour w3 ») W3 avant U5 (urgence du déploiement) ; W3 devient un lot de code (fichier des secrets, texte « MACHINE » corrigé), W3c reçoit le chemin et porte la preuve sur le serveur (W3b : correctif de W3). Au reliquat (évolutions) : pipeline Azure DevOps de déploiement (agent Windows x64, variables secrètes, approbations), secrets en base chiffrés |
| DEB-Q299 | (06/12/2026, choix du développeur : « faisons au plus simple », accès au serveur réservé aux administrateurs, déploiement urgent ; dossier à part tenu par les administrateurs) Adresse du proxy et clé d'Albert d'un serveur dans un FICHIER DES SECRETS : JSON aux clés mêmes de la configuration (`Reseau:Proxy:Adresse`, `ALBERT_API_KEY`), hors du dépôt et hors des versions livrées, dans un dossier à part créé par les administrateurs (lecture pour l'identité du pool) ; son chemin, qui n'est pas un secret, donné par `Hebergement:FichierSecrets` dans un `appsettings.{environnement}.json` (lot qui le reçoit) ; fichier absent → arrêt sur l'adresse ou la clé manquante ; variables d'environnement prioritaires (IIS local inchangé, DEB-Q261). Écartés par l'assistant : clé ou adresse dans un `appsettings` versionné (dépôt public : clé exposée, à révoquer, règles §13). Limite dite : rien ne protège de qui administre le serveur ; clé d'Albert propre au serveur conseillée. Révise DEB-Q245, DEB-Q267 et DEB-Q294 sur la place des deux valeurs ; plus tard (évolution) : secrets en base chiffrés par AES, place de la clé AES à régler |
| DEB-Q298 | (06/12/2026, demande du développeur : « à ce stade du poc, le badge de priorité n'est pas fondamental, on va cacher ce badge qui va appeler plus de commentaires sur le degré de priorité ») Badge « Priorité » MASQUÉ sur la page Dialogue : constante `PRIORITE_AFFICHEE = false` du front (`features/dialogue/vue.ts`), figée par un test ; la priorité reste calculée par le Domaine, stockée dans le JSON de la fiche et rendue par l'API (`qualification`, DEB-Q296, DEB-Q297, contrat inchangé) ; sondes de U5 inchangées. Réaffichage : la constante à `true`, par une nouvelle décision. Révise DEB-Q283 sur l'affichage seul ; critère 4 de U tenu par U4 (§8.10), masquage constaté au navigateur par U4c |
| DEB-Q297 | (06/12/2026, POSÉE à l'ouverture de la session de U3 ; recommandation : oui ; « recommandations ok ») API de la fiche (DEB-Q283) : `FicheVue` reçoit en DERNIER `qualification`, `null` pour une demande, sinon `{ priorite, faits }` : `priorite` parmi « P1 » à « P4 » et « aQualifier », calculée par le Domaine (`Priorites.Calculer`), jamais par le front (DEB-Q50) ; `faits` : `impact`, `bloque`, `contournement`, `securite`, valeur des consignes de relevé ou `null`. Champ exigé par le contrat du front (`lireFiche`), comme `classement` ; références partagées xUnit / Vitest mises à jour, `fiche-incident-reference.json` ajoutée |
| DEB-Q296 | (06/12/2026, POSÉE à l'ouverture de la session de U3 ; recommandation : oui ; « recommandations ok ») Stockage (DEB-Q28) : JSON de la fiche v1, champ facultatif `qualification` après `classement`, `{ "faits": { code: valeur }, "demandes": [ codes ] }` (faits connus seulement, ordre du catalogue), absent pour une demande ; lecture stricte (code ou valeur inconnus, doublon → panne du stockage) ; une fiche antérieure se lit sans qualification, sans migration ; schéma SQLite 3 inchangé (colonne de la grille au reliquat, DEB-Q283) |
| DEB-Q295 | (06/12/2026, POSÉE à l'ouverture de la session de U3 ; recommandation : oui ; « recommandations ok ») Question d'un fait rédigée par l'IA : le tour d'un incident annonce à l'IA le « Fait à demander » (code, libellé, question type) et, si la dernière question portait sur un fait, le « Fait questionné » (rubrique questionnée « aucune ») ; l'IA rend `questionFait` (texte, vide sans fait) et `faits` dans un schéma propre aux incidents (`reponse_fiche_incident`) ; consignes du dialogue inchangées, suivies des règles 18 à 20 et des consignes de relevé de U1 mot pour mot (DEB-Q288) ; une demande garde le prompt et le schéma d'avant U, à l'octet. La candidate n'est posée que si le fait annoncé est encore le prochain après la fusion des faits relevés (sinon question type du fait suivant) et si elle passe `Dialogue.QuestionValide` |
| DEB-Q294 | (05/12/2026, POSÉE dans la session de U2b ; recommandation : oui ; « recommandation ok ») Valeur du proxy des serveurs (W3) : forme, origine, questions à l'exploitation et preuve fixées au §3.10 ; adresse posée en variable du POOL, comme sur l'IIS local (DEB-Q261), MACHINE seulement si l'exploitation l'impose ; texte « MACHINE » du message d'arrêt et des deux tests qui le figent corrigé au lot W3, aucun code avant. Révise DEB-Q245 sur ce seul point (place de la variable). Écarté par le développeur dans la même session : adresse dans les `appsettings.{environnement}.json` (dépôt public, DEB-Q245 maintenue) |
| DEB-Q293 | (05/12/2026, POSÉE à l'ouverture de la session de U2 ; recommandation : oui ; « recommandations ok ») Périmètre de U2 : le Domaine porte aussi le choix pur de la prochaine question (fait ou rubrique) et sa rédaction (libellé, puis candidate de l'IA si elle passe `Dialogue.QuestionValide`, sinon question type de la checklist) : `Incidents.Relancer`. Schémas, consignes, codec, API et branchement dans le cas d'usage : U3 |
| DEB-Q292 | (05/12/2026, POSÉE à l'ouverture de la session de U2 ; recommandation : oui ; « recommandations ok ») Catégorie changée par l'agent (`Brouillon`, T) : nature et faits GARDÉS. Raison : les quatre faits sont communs à toutes les catégories (DEB-Q286) et seul le classifieur rend la nature ; tranche le point laissé au lot du domaine par le §8.2 |
| DEB-Q291 | (05/12/2026, POSÉE à l'ouverture de la session de U2 ; recommandation : oui ; « recommandations ok ») Fait relevé de nouveau : la valeur relevée plus tard REMPLACE la précédente (l'agent peut se corriger) ; un fait « inconnu » au relevé garde sa valeur. Raison : relevé de tous les messages (DEB-Q285) ; relevés identiques aux trois passes de U1 (§8.6) |
| DEB-Q290 | (05/12/2026, POSÉE à l'ouverture de la session de U2 ; recommandation : oui ; « recommandations ok ») Ordre des faits et des rubriques (renvoyé à U1 par DEB-Q282) : pour une fiche `incident`, les faits encore nécessaires sont demandés AVANT les rubriques. Raison : la priorité est l'information utile d'un incident ; 2 faits au plus restent à demander par cas (§8.6) |
| DEB-Q289 | (05/12/2026, POSÉE à l'ouverture de la session de U2 ; recommandation : oui ; « recommandations ok ») Fait sans réponse : chaque fait n'est demandé qu'UNE fois ; la fiche garde la liste des faits demandés ; un fait demandé resté inconnu laisse la priorité « à qualifier ». Raison : sinon la même question reviendrait à chaque tour (limite de DEB-Q284) ; conduite attendue de U-I18 et U-I19 (§8.6) |
| DEB-Q288 | (05/12/2026, POSÉE après les sondes de U1 ; recommandation : oui ; « Recommandation : oui ») Consignes retenues telles que mesurées (§8.6) : `consignes-U-classement.txt` (consignes de T mot pour mot, plus la nature et deux exemples) et `consignes-U-releve.txt` (quatre faits, « inconnu » permis) ; versées dans `specifications/triage/` au lot U3, empreinte figée par un test (comme DEB-Q195). Point à surveiller en U5 : sans la réponse au fait « bloque », l'IA lit « bloque = non » quand l'agent cite un contournement (U-I07, U-I15, trois passes sur trois) ; sans effet sur les seuils (U-I07 rendrait P4 au lieu de P3) ; aucune consigne changée avant la mesure de U5 (une variable à la fois) |
| DEB-Q287 | (05/12/2026, POSÉE pendant U1 ; recommandation : oui ; « Recommandation OK ») Mesure des consignes du dialogue avant tout code par une sonde de RELEVÉ hors dépôt (`U\Sonder-Releve.ps1`), appel direct à Albert : messages de l'agent (demande, réponses aux rubriques sous les questions du catalogue, réponses aux faits sous une question type) → schéma strict `releve_faits` (quatre faits, « inconnu » permis) ; priorité recalculée par la matrice ; contexte `avecFaits` jugé aux seuils de DEB-Q284, contexte `sansFaits` : estimation des faits restant à demander (DEB-Q285). Les tours ne se mesurent qu'au parcours final (U5), contre la référence de U1. Sonde de classement U : schéma `triage_demande` avec `nature` |
| DEB-Q286 | (05/12/2026, POSÉE pendant U1 ; recommandation : oui ; « Recommandation OK ») Aucun fait propre à une catégorie dans U : les quatre faits communs seulement (DEB-Q282 renvoyait le choix à U1) ; faits propres au reliquat (évolutions). Raison : limite des tours (DEB-Q284), une variable à la fois |
| DEB-Q285 | (05/12/2026, POSÉE pendant U1 ; recommandation : oui ; « Recommandation OK ») Faits à demander : l'IA relève les faits dans TOUS les messages de l'agent, pas seulement dans la réponse à la question d'un fait ; la priorité est calculée dès que les faits connus la fixent ; l'application ne demande que les faits encore nécessaires, dans l'ordre impact, bloque, contournement (si bloque = oui), sécurité (si l'urgence n'est pas déjà haute) ; un fait relevé n'est pas redemandé. Raison MESURÉE (référence de U1, §8.6) : « Utilisateurs concernés » questionnée dans 17 incidents sur 20, « Difficultés » dans 16 ; quatre faits demandés à chaque parcours dépasseraient la limite de trois tours de plus (DEB-Q284). Précise DEB-Q281 (« fait nécessaire manquant ») |
| DEB-Q284 | (05/12/2026, POSÉE à l'ouverture de la session de U0 ; recommandation : oui ; « recommandations ok ») Critère de U mesuré par sondes AUTOMATISÉES hors dépôt (comme DEB-Q192), verdict par seuil et code de sortie. Jeu d'essai étiqueté : environ 20 incidents (nature, catégories acceptées, faits et priorité attendus) et 5 demandes « non incident », trois passages par cas (DEB-Q193 a). Seuils : nature juste pour 90 % au moins des passages d'incident, aucune demande « non incident » qualifiée ; priorité exacte pour 90 % au moins des passages d'incident, **aucune sous-estimation d'un P1 ou d'un P2 attendu** ; aucun fait inventé ; pas plus de trois tours de plus par parcours qu'à la mesure de référence ; catégorie et périmètre au moins aux seuils de T (DEB-Q190). Mesure de référence sur le HEAD de l'ouverture AVANT tout code (règles §9). Quota d'Albert : environ 75 classements et 300 tours, deux fenêtres de 24 heures ; requêtes comptées par `-Apercu` avant chaque passe |
| DEB-Q283 | (05/12/2026, POSÉE à l'ouverture de la session de U0 ; recommandation : oui ; « recommandations ok ») Périmètre de l'affichage : nature, faits relevés et priorité portés par le JSON de la fiche (champ facultatif, comme `classement`, DEB-Q28) et par l'API de la fiche, contrat partagé xUnit / Vitest ; badge « Priorité » sur la page Dialogue (P1 à P4, ou « à qualifier »), aucune requête de plus. Au reliquat (évolutions) : colonne de la grille des demandes (schéma SQLite 4) et priorité dans le .docx FEB. Raison : critère court, une variable à la fois (DEB-Q188) |
| DEB-Q282 | (05/12/2026, POSÉE à l'ouverture de la session de U0 ; recommandation : oui ; « recommandations ok ») Recueil des faits, comme celui des rubriques (DEB-Q100, DEB-Q116) : checklist par catégorie en DONNÉES (`specifications/triage/checklist-U.json`, versionnée, embarquée et contrôlée au démarrage comme la grille d'obligatoires) ; l'application choisit le prochain fait manquant ; l'IA rédige la question et rend la valeur, parmi les valeurs énumérées du fait, dans un champ `faits` de sa réponse stricte, relue sous garde-fous purs (valeur hors énumération → ignorée) ; un appel par tour, comme aujourd'hui. Faits de la priorité communs à toutes les catégories ; faits propres à une catégorie proposés avec le jeu d'essai (U1). Écartés (DEB-Q110) : faits ou questions choisis par l'IA, sortie mêlant texte et JSON, plafond de tours |
| DEB-Q281 | (05/12/2026, POSÉE à l'ouverture de la session de U0 ; recommandation : oui ; « recommandations ok ») Priorité P1 à P4 calculée par une fonction PURE, matrice ITIL impact × urgence ; l'IA relève des faits, elle ne propose jamais de priorité. Impact : une personne (bas), un service (moyen), tous (haut). Urgence : soupçon de sécurité (compte compromis, MFA détournée) ou travail bloqué sans contournement → haute ; bloqué avec contournement → moyenne ; non bloqué → basse. Table : impact haut × urgence haute, moyenne, basse = P1, P2, P3 ; moyen = P2, P3, P4 ; bas = P3, P4, P4. Fait nécessaire manquant → « à qualifier », jamais deviné. Table figée par les tests du lot du domaine ; révisable par une nouvelle décision, sur mesure des sondes |
| DEB-Q280 | (05/12/2026, POSÉE à l'ouverture de la session de U0 ; recommandation : oui ; « recommandations ok ») Nature de la demande : le classifieur (appel séparé, T3, DEB-Q207) rend un champ de plus, `nature` (`incident`, `demande`), requis par le schéma strict `triage_demande` ; relu par une fonction pure, absent ou inconnu → `demande` (une fiche n'est jamais qualifiée à tort ; un incident manqué se mesure par la sonde) ; aucun appel de plus ; consignes de classement révisées et mesurées par la sonde de classement (U1) avant tout code. Seule une fiche `incident` est qualifiée ; la FEB reste produite pour toute demande (DEB-Q109 : la qualification la complète). Révise DEB-Q116 sur un point : la nature « incident / demande » est désormais stockée |
| DEB-Q279 | (05/12/2026, POSÉE à l'ouverture de la session de U0 ; recommandation : oui ; « recommandations ok ») Lettre du chantier de la qualification d'incident : **U** (« urgence ») ; aucun lot U dans l'historique ni dans les plans ; seules restaient H, U, Y, Z ; H écartée (proche de HY) |
| DEB-Q278 | (05/12/2026, POSÉE après la livraison de X2c ; recommandation : accepter ; « Accepter ») Fenêtre étroite : les colonnes de droite de la liste ne se voient qu'en faisant défiler le tableau horizontalement (`table-responsive`). Accepté : le défilement horizontal est toléré pour un tableau de données (RGAA 10.11, WCAG 1.4.10). Une disposition propre aux petits écrans reste une évolution possible (reliquat) |
| DEB-Q277 | (05/12/2026, POSÉE après la livraison de X2c ; recommandation : repartir à zéro ; réponse du développeur : « Garder tri et filtres ») Mesure de X2c : le développeur revient d'une fiche par le lien « Expression de besoin » de l'en-tête (la page Dialogue n'a pas de lien de retour), nouvelle navigation qui remettait la grille à zéro (DEB-Q276). Décision : état de la grille gardé pour l'ONGLET, dans son stockage de session (`sessionStorage`, clé `Demonstrateur.grilleListe`, l'origine `https://localhost` étant partagée par les sous-applications) : retrouvé au retour arrière, au retour par le lien de l'en-tête, à F5 ; un onglet neuf part de zéro ; bouton « Réinitialiser » (nom accessible « Réinitialiser le tri et les filtres ») qui remet tri et filtres à zéro, champs compris ; relu par la fonction pure `depuisStockage` (texte ou partie illisible → valeur initiale) ; stockage indisponible → état en mémoire. Révise DEB-Q276 (historique de la page, retiré) et DEB-Q275 (« jamais stocké ») |
| DEB-Q276 | (05/12/2026, POSÉE après la livraison de X2 avec DEB-A18 ; recommandation : maintenant ; « maintenant ») État de la grille gardé dans l'ENTRÉE D'HISTORIQUE de la page (`history.replaceState` à chaque changement, clé `grilleListe`, autres clés gardées ; relu au montage par la fonction pure `depuisHistorique`, toute partie illisible → valeur initiale ; catégorie contrôlée ensuite par `ajuster`). Raison MESURÉE : au retour arrière, Edge recharge la page (nouveau document dans l'onglet Réseau) au lieu de la restituer ; un état en mémoire seule est perdu. Conséquences : gardé aussi à l'actualisation (F5) de la même entrée ; remis à zéro par une nouvelle navigation vers l'accueil ; jamais dans un stockage du navigateur ni partagé entre onglets ; un refus de `replaceState` (fréquence bornée par le navigateur) laisse l'état en mémoire. Révise DEB-Q275 sur ce seul point (« jamais stocké » → « jamais stocké hors de l'historique de la page »). Écarté : `sessionStorage` (partagé par l'onglet entre entrées, à nettoyer) |
| DEB-Q275 | (05/12/2026, POSÉE à l'ouverture de la session de X0 ; recommandation : oui ; « recommandations ok ») Tri et filtres de la liste. **Tri** : une colonne à la fois, par un bouton dans l'en-tête (clic ou clavier), `aria-sort` posé ; chaque action fait tourner le sens : croissant, décroissant, puis ordre du serveur (plus récente d'abord, DEB-Q63) ; tri STABLE ; textes comparés à la française (`Intl.Collator` `fr`, numérique) ; dates comparées sur l'instant ISO, jamais sur le texte affiché ; valeurs absentes (« — », « (sans intitulé) », sans catégorie) toujours en fin, quel que soit le sens. **Filtres** : « contient » pour N°, Intitulé et Demandeur, casse et accents ignorés ; liste pour Statut (cinq statuts) et pour Catégorie (catégories présentes dans la liste chargée, plus « Sans catégorie » s'il y a lieu : aucune requête de plus) ; Créée le : tri seulement ; filtres combinés par ET. Compteur « n fiches sur m » (`role="status"`) ; message propre quand aucune ligne ne passe les filtres. Tri et filtres ne déclenchent aucune requête ; leur état vit avec la page (retour arrière compris, `pageshow` recharge la liste et les garde), jamais stocké. Découpage comme DEB-Q61 : `features/liste/grille.ts` PUR (état, réducteur, comparateurs, filtres, `appliquer`), badge de la catégorie commun déplacé dans `core` (comme le badge du statut), coquille `PageListe.ts` sans décision ni `innerHTML` (DEB-Q49) |
| DEB-Q274 | (05/12/2026, POSÉE à l'ouverture de la session de X0 ; recommandation : oui ; « recommandations ok ») Colonne Catégorie (prévue par DEB-Q200) : le résumé de la liste (`ResumeFiche`, `ResumeVue`, `GET api/fiches`) reçoit en DERNIER un objet `classement` de la forme de `ClassementVue` (`categorie`, `libelle`, `nette`), `null` sans classement. Lu d'une colonne DÉNORMALISÉE, comme les autres colonnes de la liste (`Lister` ne désérialise rien) : schéma SQLite **3**, colonnes `Categorie` (code du catalogue, `TEXT`, NULL) et `CategorieNette` (`INTEGER`, NULL), écrites à chaque enregistrement par la projection `ResumeFiche.De` ; migration 2 → 3 dans la transaction de `SchemaFiches.Planifier`, remplie par `json_extract(Contenu, '$.classement.categorie')` et `'$.classement.nette'` ; une base migrée et une base neuve ont le même schéma (test, comme DEB-Q76). `liste-reference.json` mis à jour, figé à l'octet par xUnit, lu par Vitest (`lireResumes`) dans le même lot. Conséquence : une version antérieure refuse une base au schéma 3 (`Planifier` : version inconnue → arrêt) ; avant la livraison de X1 sur l'IIS local, copie de `fiches.db` (données fictives), seule voie d'un retour arrière servi. Écartés : `Lister` qui désérialise le contenu ; colonne sans catégorie |
| DEB-Q273 | (05/12/2026, POSÉE à l'ouverture de la session de X0 ; recommandation : oui ; « recommandations ok ») Chemin de la grille : tri et filtre PURS sur le tableau HTML actuel, aucune dépendance ajoutée ; DEB-Q39 et DEB-Q61 maintenues ; révise DEB-Q200 sur ce seul point (AG Grid). Raisons MESURÉES (§7.1) : AG Grid chargerait à l'accueil +839 Ko minifiés (233 Ko gzip) contre 6,2 Ko pour `PageListe`, et ajouterait 27 Mo et 903 fichiers au `node_modules` versionné (DEB-D6) ; thème propre à remesurer pour les contrastes RGAA ; volume de quelques dizaines de lignes (DEB-Q61). AG Grid revient seulement si un besoin le justifie (pagination, milliers de lignes), en évolution (V4) |
| DEB-Q272 | (05/12/2026, POSÉE à l'ouverture de la session de X0 ; recommandation : oui ; « recommandations ok ») Lettre du chantier de la grille des demandes : **X** ; aucun lot X dans l'historique ni dans les plans ; lettres parlantes prises (G, L, T, F) ; écartées : J (proche de I à l'écran), O (proche de OT et de 0) |
| DEB-Q271 | (05/12/2026, POSÉE dans la session de W2c ; recommandation : oui ; « recommandations ok ») Critère 4, « journal du site sans 503 » : la seule panne du site relevée (14:44:33, `POST api/dictee`, 503 `panne.technique`, nom du proxy non résolu, avant l'établissement du VPN selon toute vraisemblance, non confirmé) est due à l'environnement et montre la conduite attendue (`FiltrerPannes` : 503, cause journalisée, jamais cachée à l'agent) ; aucune erreur du site ensuite, sur tout le parcours (jusqu'à 15:17:57). Critère tenu, panne consignée (§3.8). Écarté : rejouer le parcours (le relevé couvre déjà la suite) |
| DEB-Q270 | (04/12/2026, numéro pris par les scripts de préparation de W2, hors dépôt, sans inscription au lot W2 ; tranchée par le développeur : « compte du développeur » ; inscrite par W2b, formulation reconstituée d'après la sortie des scripts) Approbation du certificat HTTPS de l'IIS local : contrôlée pour le seul compte du développeur (`Cert:\CurrentUser\Root`, `Preparer-IIS-Developpeur.ps1 -Etape Droits`), sous lequel tournent les clients qui l'utilisent (navigateur, `Livrer-Executable`) ; le script de l'administrateur choisit et lie le certificat de `Cert:\LocalMachine\My` (DEB-Q268) et ne contrôle plus l'approbation. Révise DEB-Q268 sur ce seul point. Mesure : approuvé pour le compte du développeur ; HTTPS sous Windows PowerShell 5.1 conforme (§3.6) |
| DEB-Q269 | (04/12/2026, POSÉE à l'ouverture de la session de W2 ; recommandation : oui ; « recommandations ok ») Ordre de preuve du critère 3 : un HEAD ne se livre qu'une fois (HAR-Q40) et un retour arrière à la première livraison ne fait que retirer la jonction : trois livraisons. W2 → première livraison (jonction créée) ; W2b → livraison avec `-EssaiRetourArriere`, la version de W2 doit être servie de nouveau ; W2c → livraison normale, bascule réelle d'une version à l'autre, critère 4 sur cette version |
| DEB-Q268 | (04/12/2026, POSÉE à l'ouverture de la session de W2 ; recommandation : oui ; « recommandations ok ») Certificat HTTPS de l'IIS local : « IIS Express Development Certificate » (`CN=localhost`, clé privée, valide) de `Cert:\LocalMachine\My`, approuvé par l'installation de Visual Studio (`Cert:\LocalMachine\Root`) ; choisi par règle explicite (le plus tardif, puis la plus petite empreinte) ; absent ou non approuvé : la préparation s'arrête, décision distincte. Écarté : certificat de `dotnet dev-certs` (magasin de l'utilisateur, illisible du compte administrateur distinct, DEB-Q266 a) |
| DEB-Q267 | (04/12/2026, POSÉE à l'ouverture de la session de W2 ; recommandation : oui ; « recommandations ok ») Clé d'Albert sous IIS : le pool ne voit pas les variables du compte du développeur, et le critère 4 exige un tour avec Albert. `ALBERT_API_KEY` posée en variable du POOL par le script de l'administrateur, saisie masquée deux fois et comparée, jamais affichée, jamais dans le dépôt, un script ni la conversation ; en clair dans `applicationHost.config` (administrateurs et SYSTEM seuls) : acceptable pour la preuve locale ; serveur : l'exploitation décide (W3). Écarté : variable machine (lisible de tous les processus) ; fichier protégé par DPAPI (code nouveau, hors de W) |
| DEB-Q266 | (04/12/2026, POSÉE par W1b ; recommandation : oui ; tranchée, lot W1d) Droits d'administrateur sur l'IIS local (le développeur ouvre la console IIS en administrateur local, par Gestion de l'ordinateur) : élévation utilisée UNE fois, pour préparer l'IIS (pool, application, variables du pool, droit Modification du compte du développeur sur `C:\inetpub\Demonstrateur`, chemin physique fixe `C:\inetpub\Demonstrateur\current`, jonction de dossiers vers la version en service) ; chaque livraison ensuite SANS élévation, sous le compte du développeur : copie dans `releases\<version>`, `app_offline.htm` posé, jonction repointée, `app_offline.htm` retiré, `api/sante` contrôlé, retour arrière par le même chemin. Raison : le harnais exécuté sous un autre compte n'aurait ni `C:\Dev`, ni les réglages, ni la clé de l'utilisateur. **Tranchée par le développeur (04/12/2026, « un autre compte administrateur local »)** : l'élévation se fait sous un compte administrateur local DISTINCT ; le compte du développeur reste sans droit d'administration. Conséquences : (a) les réglages de l'administrateur ne lisent rien du profil du développeur : certificat HTTPS `localhost` pris dans le magasin de l'ORDINATEUR (`Cert:\LocalMachine\My`), jamais dans celui de l'utilisateur ; adresse du proxy fournie en valeur ; (b) ordre : l'administrateur crée le pool avant tout droit donné à `IIS AppPool\Demonstrateur` (compte virtuel inconnu avant) ; le droit Modification du pool sur `C:\Dev\Demonstrateur-data-iis` est posé ensuite par le développeur, propriétaire du dossier, sans élévation ; (c) aucune étape de livraison n'exige d'élévation : copie, `app_offline.htm`, jonction (`mklink /J`, sans privilège) ; la livraison ne recycle jamais le pool (droit d'administrateur). À éprouver en W2 : relance de l'application par ANCM au retrait d'`app_offline.htm` après changement de cible de la jonction ; la preuve reste `api/sante` (version attendue, sinon retour arrière) |
| DEB-Q265 | (04/12/2026, mesure conforme ; recommandation : oui ; acceptée par l'application de W1b ; révise DEB-Q263 sur ce seul point) Publication SANS ReadyToRun : ReadyToRun réclame des paquets absents du SDK (runtimes `win-x64`, Crossgen2), donc nuget.org, que le proxy refuse (407) ; le projet tient un build hors ligne (DEB-D6) ; le pool `AlwaysRunning` et préchargé (DEB-Q261) ne démarre qu'à un recyclage. Démarrage lent mesuré un jour → évolution. Écarté : identifiants du proxy dans `nuget.config` (aucun secret en fichier) |
| DEB-Q261 à DEB-Q264 | (04/12/2026, « recommandations ok ») Tranchées telles que posées ci-dessous ; DEB-Q264 : `Livrer-Executable` absente du harnais v1.9.0, lot du harnais avant W2 |
| DEB-Q264 | (04/12/2026, POSÉE ; recommandation : oui) La livraison passe par `Livrer-Executable` du harnais central (modèle générique §10, lot OT3, spécification §6.11), paramétrée par une section `Livraison` du projet ; aucun script de livraison dans le projet (modèle générique §5). La spécification n'est pas dans les pièces des sessions du projet : la session qui bâtit W2 reçoit `C:\Dev\Harnais\docs\specification-harnais-central.md` (ou s'ouvre par `Ouvrir-Session -AvecHarnais`). Si la commande manque ou ne couvre pas la cible (chemin physique d'une application IIS, redémarrage du pool, contrôle de `api/sante` sous `PathBase`, retour arrière), l'écart est un lot du harnais (chantier OT), jamais du projet |
| DEB-Q263 | (04/12/2026, POSÉE ; recommandation : oui) Périmètre de W : DEB-A16, paquet de publication (profil `Release`, `win-x64`, dépendant du framework : le Hosting Bundle est requis par IIS de toute façon ; ReadyToRun, modèle générique §10.1), `appsettings.Localhost.json` exclu du paquet par le `.csproj` et garde-fou au test d'architecture, livraison et retour arrière. Hors de W, au reliquat : optimisations de déploiement de la synthèse n° 2 (`modulepreload`, cache immuable de `dist/assets`, compression), à trancher sur mesure s'il y a lieu (comme DEB-Q243) ; une variable à la fois |
| DEB-Q262 | (04/12/2026, POSÉE ; recommandation : oui) Identité du pool vers le proxy : `ApplicationPoolIdentity` (le proxy voit le compte machine du poste) essayée et MESURÉE d'abord ; un 407 est un résultat, pas une panne du code : le pool passe alors sous un compte de service demandé à l'exploitation (DEB-Q241), jamais sous le compte du développeur, qui ne prouverait rien pour le serveur ; 407 sans compte de service disponible → partie « Albert » du critère 4 rejouée en W3, notée comme telle |
| DEB-Q261 | (04/12/2026, POSÉE ; recommandation : oui) Réglages de l'IIS local tels que décrits au §3.2 : sous-application `/Demonstrateur`, HTTPS `localhost`, pool dédié, environnement `Development` (le fichier même qui ira sur le serveur), variables au niveau du POOL (une variable machine du proxy arrêterait le profil `Localhost` du poste, DEB-Q251), base `C:\Dev\Demonstrateur-data-iis\fiches.db`. Écarté : environnement `Localhost` sous IIS (il viserait le serveur de Vite et ouvrirait ménage et dépôt de cas) ; variables machine ; `web.config` (régénéré à la publication, DEB-Q241) |
| DEB-Q260 | (04/12/2026, « recommandations ok ») Plan séparé `specifications/plan-v3.md`, créé par W0 ; plans de la V1 et de la V2 figés, retirés de `Session.Documents` (lisibles dans l'archive de chaque session) : 8 pièces par session au lieu de 9 |
| DEB-Q259 | (04/12/2026, « recommandations ok ») Lettre du chantier de mise en service : **W** ; écartées M (mutations M1 à M18), V (V1, V2, V3), D, C, N (raisons déjà actées) ; les lettres des deux autres chantiers sont fixées à leur ouverture |
| DEB-Q258 | (04/12/2026, réponse du développeur : « je peux utiliser un serveur IIS local en attendant d'accéder au serveur web de développement ») Chantier W ouvert maintenant, prouvé d'abord sur l'IIS local du poste (réglages : DEB-Q261) ; le serveur de développement (chemins, adresse du proxy, identité du pool à confirmer avec l'exploitation) est la cible de W3 |
| DEB-Q257 | (04/12/2026, « recommandations ok ») Chantiers de la V3, dans l'ordre : W (mise en service sur IIS), grille des demandes (DEB-Q200), qualification d'incident (DEB-Q110). Raisons : W est le but déclaré du chantier G et presque sans quota d'Albert ; la grille est déterministe ; la qualification, la plus coûteuse en sondes et en quota, vient quand le reste est stable |
| DEB-Q256 | (04/12/2026, « recommandations ok » ; décision du développeur d'ouvrir la V3 : « on poursuit avec v3 ») Point final de la V3, comme DEB-D4 et DEB-Q255 : liste fermée des chantiers de DEB-Q257, fin à la clôture du dernier, contrôle de clôture (§6), plan alors figé ; idées nouvelles au reliquat, pour une V4 |

Questions ouvertes : DEB-Q312 (version d'Azure DevOps
Server) ; DEB-Q128 (appliquée par A6, à confirmer) ; DEB-Q109,
DEB-Q111 (reliquat ; DEB-Q110 devient le chantier U, DEB-Q279). DEB-Q200 révisée par DEB-Q273 (chemin pur).

## 5. Anomalies

DEB-A24 (08/12/2026, relevée au build de W3q, deux exécutions sur deux ; « maintenant », le build s'arrête) : Vitest,
`tests/maquettes.test.ts` > registre > « partagee : module chargé à la demande » dépasse le délai par défaut de 5 s
(`TestTimeoutError`) ; le cas suivant (`etapes`) passe en 320 ms. Lecture : le premier `import()` dynamique transforme à
froid le graphe de la page Dialogue (« transform 71 % »), sur une machine chargée (21 processus de test, ≈ 7 s de
démarrage chacun) ; aucun défaut fonctionnel (743 sur 743 au poste). Correction : W3r, délai explicite de 30 s sur ce seul
`it.each` (attente toujours bornée, règles §6) ; ni `vitest.config.ts` ni `--maxWorkers` (les autres tests gardent 5 s).
Close à la mesure (build suivant). **Close par W3f** (build de W3s : Vitest passé, historique du 08/12/2026 ; DEB-Q319).

DEB-A22 (08/12/2026, relevée au premier build ; « ok W3o » : maintenant ; **close** par W3p sur la mesure du build de W3o : lignes `Diagnostic :` et message « SDK 10.0.403 absent » conformes) : l'étape des prérequis de `build.yml` dit « dotnet
introuvable » quand `dotnet` répond mais qu'aucun SDK ne convient à `global.json` ; le message a égaré le diagnostic
(10.0.403 lu comme installé). Correction : W3o, diagnostic au journal (agent, copies de `dotnet` du PATH, SDK de chacune
listés hors du dépôt), message « SDK 10.0.403 absent ». DEB-A23 (même run, « maintenant ») : l'agent s'exécute derrière
un proxy, que les tâches `DotNetCoreCLI` des autres pipelines transmettent à NuGet ; `dotnet restore` lancé en script ne
le recevait pas (variable `ProxyAgent` jugée inutile le 08/12/2026, à tort). Correction : W3o, `Agent.ProxyUrl` pour la
restauration et la publication. Closes à la mesure (build suivant). DEB-A23 **close par W3f** (restauration passée au build de W3s ; DEB-Q319).

DEB-A21 (07/12/2026, relevée au critère 4 de Y sur l'IIS local, Firefox ; « recommandation : ok » : maintenant) : « Enregistrer » sur une rubrique (`PUT …/champs/application`) répond **405** ; réponse HTML d'IIS de 5,9 Ko, « Erreur HTTP 405.0 - Method Not Allowed » : le refus vient d'IIS, avant ASP.NET Core (le site rend du JSON). Antérieure à Y (le parcours W2c n'avait enregistré aucune rubrique à la main) ; vaut aussi pour `PUT …/categorie`. Cause supposée : module WebDAV d'IIS, qui intercepte `PUT` et `DELETE` (module de la page d'erreur non relevé). Correction : lot W3g (§3.12), avant le déploiement sur le serveur. **Close par W3h** (module `WebDAVModule` relevé, `PUT` en 200 après relecture de la configuration, §3.12). Sur le serveur : `PUT` en 200 à vérifier (WebDAV non verrouillé au niveau du serveur).

DEB-A20 (06/12/2026, relevée au contrôle de stabilité de W3b, « maintenant ») : erreur de nettoyage INTERMITTENTE de la suite Web, 1 passage sur 21 : `Test Class Cleanup Failure (PointsCategorieTests)`, fabrique `UsineMenage`, `UsineWeb.Dispose` → `Directory.Delete` : « fiches.db … used by another process » (réserve SQLite déjà vidée : programme tiers, antivirus ou indexation, selon toute vraisemblance). Antérieure à W3 (code d'E3). Correction : lot W3d, ménage `MenageEssai.Supprimer` (10 essais espacés de 100 ms, puis abandon sans exception : dossier laissé dans `%TEMP%`), employé par `UsineWeb` et `FichierSecretsTests` ; autres suppressions des tests (`DepotCasTests`, `EnvironnementWebEssai`) inchangées, aucune erreur relevée. **Close par W3e** (60 passages sans erreur, §3.11).

DEB-A18 (05/12/2026, relevée au parcours de X2) : au retour arrière depuis une fiche, la liste revient sans son tri ni ses
filtres, contrairement à DEB-Q275 : Edge recharge la page, et l'état ne vivait qu'en mémoire. Correction : DEB-Q276, lot
X2c, mutations MF91 à MF95 ; « maintenant ». DEB-A19 (même parcours) : en largeur étroite, la liste Statut affiche « Tou ».
Correction : largeur minimale des listes de filtres (`.grille-filtre-liste`, 7,5 rem), lot X2c ; « maintenant ». **DEB-A18
et DEB-A19 closes par X2b** (mesures de X2d, §7.8). Mesure de
X2c : « Tous » entier ; le retour arrière n'a pas pu être distingué du retour par le lien de l'en-tête, qui remettait la
grille à zéro (DEB-Q277, lot X2d).

DEB-A17 (05/12/2026, relevée dans la session de W2c) : le layout ne déclare aucune icône ; le navigateur demande
`/favicon.ico` à la racine du SERVEUR, hors de la sous-application (gabarit F8, F10) : 500 sur l'IIS local (site racine
du poste), au mieux 404 sur le serveur de développement (critère 4 de W3). Correction : `<link rel="icon" href="data:," />`
dans le layout (aucune requête, aucun fichier), test `IconeTests`, mutation M24 ; « maintenant » : corrigée par W2d,
close par W2e à la mesure (onglet Réseau, §3.9 : aucune requête `favicon.ico`). DEB-HY3 (même session, « plus tard ») : prompt de reprise §6.

DEB-A16 : corrigée par W1, close par W1c (test d'intégration en `Development`, mutation M19 détectée). DEB-A7, DEB-A13,
DEB-A15 au reliquat, non bloquantes.

## 6. Clôture de la V3 (DEB-Q256)

Écrite à l'ouverture du dernier chantier, sur le modèle du plan-v2 §9 : chantiers clos, dernier lot appliqué, publié et
sauvegardé, `Ouvrir-Session` conforme, tests comptés sans échec → V3 close, ce plan figé.

Contrôle de clôture du 17/12/2026, session `20261217-200053` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ;
310 entrées d'archive, égales aux totaux de `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`).

| # | Critère | Preuve |
| --- | --- | --- |
| 1 | Chantiers clos | W, Y (12/12, §3.13, §9.7) ; X (05/12, §7.8) ; Z (12/12, §10.6) ; U (17/12, §8.12) |
| 2 | Dernier lot appliqué, publié, sauvegardé | U6c : `LOT U6c APPLIQUÉ`, commit `7cfd486` ; publié (`74dc377..7cfd486`) ; sauvegarde sur `7cfd4868702b` |
| 3 | `Ouvrir-Session` conforme | « ÉTAT : conforme » : HEAD `7cfd4868702b`, arbre propre, 0 commit à publier, sauvegarde du jour sur HEAD, harnais v1.15.0 (`a2b15fb53890`) |
| 4 | Tests comptés sans échec | `Compter-Tests` (Debug) : Domain 648, Application 256, Infrastructure 395, Web 391, Architecture 57 : **1747**, 0 échec ; Vitest 774 (critère 5 de U) |

**V3 close le 17/12/2026** ; ce plan est FIGÉ (v3.52), comme ceux de la V1 et de la V2, et reste la référence des
décisions DEB-Q256 à DEB-Q324. Suite : reliquat et évolutions du prompt de reprise §6, une V4 seulement par décision du
développeur (DEB-Q256).

## 7. Chantier X — grille des demandes

Ouvert le 05/12/2026 (DEB-Q272 à DEB-Q275), après la clôture de W sur l'IIS local (§3.9). Objet : la liste des fiches
de l'accueil devient triable et filtrable par colonne (DEB-Q200), avec une colonne Catégorie, sans dépendance ajoutée.
Placé après le §6 pour garder valides les renvois existants (§4 décisions, §6 clôture).

### 7.1 Constat et mesures à l'ouverture (code de `e652fe5`)

| Point | Aujourd'hui ou mesure |
| --- | --- |
| Page Liste | tableau HTML (DEB-Q61) : N°, Intitulé, Demandeur, Créée le, Statut, Actions ; ordre du serveur ; ni tri ni filtre ; `features/liste/vue.ts` pur, coquille `PageListe.ts` |
| Résumé de la liste | `ResumeFiche` / `ResumeVue` sans catégorie ; la catégorie n'existe que dans le JSON de la fiche (`$.classement.categorie`, `$.classement.nette`) ; SQLite au schéma 2 (`user_version`) |
| Front (réplique de l'assistant, Node 26.13.1, `npm ci`) | Vitest 591 tests sur 591, 18 fichiers ; `npm run build` : `PageListe` 6,16 Ko (2,47 Ko gzip), `main` 11,93 Ko (4,33 Ko gzip) |
| AG Grid (essai jetable, hors dépôt) | `ag-grid-community` 36.3.0, MIT, publiée le 04/11/2026 ; cinq colonnes, tri, filtres texte et date, thème Quartz, modules minimaux, Vite 8.3.8 : fichier séparé de 839 258 octets minifiés, 232 830 gzip ; paquets ajoutés : `ag-grid-community`, `ag-charts-types`, `ag-stack`, 27 Mo et 903 fichiers (mesure sous Linux) |

### 7.2 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Serveur (DEB-Q274) : résumé avec `classement` en dernier ; schéma 3 et migration 2 → 3 | tables de vérité (`Planifier`, projection) ; base migrée = base neuve ; fiche classée avant la migration lue avec sa catégorie ; `liste-reference.json` figé par xUnit et lu par Vitest ; mutations détectées |
| 2 | Front pur (DEB-Q275) : `grille.ts` | tables de vérité Vitest (sens, stabilité, absents en fin, dates par instant, filtres combinés, accents et casse) ; attendus par réplique indépendante ; mutations détectées (MF79 et suivantes) |
| 3 | Aucune dépendance (DEB-Q273) | `package.json` et `package-lock.json` inchangés ; chunk `PageListe` relevé au build |
| 4 | Au navigateur (Edge), sur l'IIS local après `Livrer-Executable` (copie de `fiches.db` avant, DEB-Q274) : tri de chaque colonne dans les deux sens, au clavier aussi ; filtres combinés ; compteur ; message quand aucune ligne ne passe ; colonne Catégorie remplie pour les fiches classées avant la migration | onglet Réseau : un seul `GET api/fiches` par affichage, aucune requête au tri ni au filtre, aucun 404 ; console sans erreur |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

### 7.3 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| X0 | Documents : ouverture, DEB-Q272 à DEB-Q275, ce §7 ; prompt de reprise, historique | `Appliquer-Lot X0` vert, commité, publié, sauvegardé |
| X1 | Serveur : schéma 3 et migration, colonnes écrites par le dépôt, `ResumeFiche` et `ResumeVue` avec `classement`, `liste-reference.json` ; front : `lireResumes` (même contrat, même lot) ; tests, mutations | critère 1 ; `Appliquer-Lot X1` vert, couverture 100 / 100, `npm test` vert, commité |
| X1b | X1 corrigé (deux tests, §7.4), tous les fichiers de X1 | critère 1 ; `Appliquer-Lot X1b` vert, couverture 100 / 100, `npm test` vert, commité, publié, sauvegardé ; M25 à M29 détectées. **Tenu** (§7.4) |
| X2 | Front : `grille.ts` pur, badge de la catégorie commun dans `core`, `PageListe.ts` ; tests Vitest, mutations ; livraison sur l'IIS local | critères 2 et 3 ; `Appliquer-Lot X2` vert, commité ; « LIVRAISON RÉUSSIE » |
| X2c | Code : état de la grille dans l'entrée d'historique (DEB-Q276, DEB-A18), largeur des listes de filtres (DEB-A19) ; tests, mutations ; livraison | `Appliquer-Lot X2c` vert, couverture 100 / 100, `npm test` vert, commité, publié, sauvegardé ; « LIVRAISON RÉUSSIE » ; au navigateur : tri et filtres gardés au retour arrière, « Tous » entier |
| X2d | Code : état de la grille dans le stockage de session de l'onglet, bouton « Réinitialiser » (DEB-Q277) ; tests, mutations, banc Chromium chez l'assistant ; livraison | `Appliquer-Lot X2d` vert, couverture 100 / 100, `npm test` vert, commité, publié, sauvegardé ; « LIVRAISON RÉUSSIE » ; au navigateur : état gardé au retour arrière, au retour par le lien de l'en-tête et à F5 ; « Réinitialiser » remet à zéro |
| X2b | Documents : mesures de X2d (§7.7), critère 4 | critères 4 et 5 : X clos. **Tenu** (§7.8) |

### 7.4 Réalisé par X1 (code)

| Couche | Fichiers |
| --- | --- |
| Application | `Fiches/Modeles` : `ResumeFiche` reçoit `Classement?` en DERNIER, sans valeur par défaut (un appel qui l'oublie ne compile pas) ; `ResumeFiche.De` le projette |
| Infrastructure | `SchemaFiches` : `Version` 3 ; `ColonnesClassement` (deux `ALTER TABLE … ADD COLUMN`) employé à la création ET à la migration, pour qu'une base neuve et une base migrée aient le même texte de schéma par construction ; `RemplissageClassement` (`json_extract`) ; `Migration2Vers3`, `Migration1Vers3` (remplace `Migration1Vers2`) ; `Planifier` : 1 et 2 migrés, 3 rien, autre version → arrêt (« schémas 1 à 3 ») ; `Ecriture` et `Liste` avec `Categorie`, `CategorieNette`. `CodecFiche` : `ColonnesClassement` et `ClassementDesColonnes` (purs, inverses, code EXACT comme le JSON, netteté 0 ou 1 ; tout autre couple → `InvalidDataException`). `DepotFichesSqlite` : colonnes écrites à chaque enregistrement, relues par `Lister` sans désérialiser |
| Web | `Api/Vues` : `ResumeVue` reçoit `ClassementVue?` en dernier |
| Front | `core/contrats.ts` : `ResumeVue.classement` (même forme que la fiche), lu par `lireClassement`, champ EXIGÉ ; `liste-reference.json` : première ligne classée « comptes et accès » non nette (libellé accentué, booléen faux), seconde sans classement |
| Tests | `ModelesTests` (+2) ; `CodecFicheTests` (+14 : table des sept catégories dans les deux sens, sans classement, six couples illisibles) ; `SchemaFichesTests` (plan 1 → 3 et 2 → 3, version 3, colonnes relevées, migration 1 → 3 avec fiche classée, migration 2 → 3 : trois fiches, colonnes écrites à la main, transitions gardées, base migrée = base neuve, reclassement ensuite) ; `DepotFichesSqliteTests` (colonnes posées, changées, effacées ; trois corruptions → `InvalidDataException`) ; `FicheVueTests` (liste de référence, `ResumeVue.Classement`) ; `PointsCategorieTests` (classement lu dans `GET api/fiches`) ; Vitest `contrats.test.ts` (+4 refus), `listeVue.test.ts` (champ ajouté au constructeur d'essai) |

Vérifié chez l'assistant : SQL rejoué en sqlite3 3.53 (création, migrations 1 → 3 et 2 → 3, structure égale à celle
d'une base neuve, colonnes, plan de la liste par `IX_Fiches_CreeeLe` sans tri) ; contrôle d'abord mis en échec sur un schéma faussé (remplissage retiré). Front
(réplique, `npm ci`, Node 22 et non 26.13.1 : `engine-strict` levé pour la réplique seule) : Vitest **595** sur 595,
`tsc -b` sans erreur ; `vite build` : `PageListe` 6,16 Ko (2,47 Ko gzip, inchangé), `main` 11,98 Ko (4,35 Ko gzip,
11,93 avant). Mutations du front : **MF79** (lecture du classement retirée de `lireResumes`) : 5 échecs ; **MF80**
(netteté de `liste-reference.json` faussée) : 1 échec ; **2 sur 2**. NON vérifié : compilation C# et tests xUnit (aucun
SDK .NET chez l'assistant, `nuget.org` injoignable) ; script de mutations `Mutations-X1.ps1` non analysé (aucun
PowerShell chez l'assistant).

Mutations du serveur (script hors dépôt `C:\Dev\Sondes\Demonstrateur\X1\Mutations-X1.ps1`, clone jetable, après le commit
de X1) : **M25** migration 2 → 3 sans remplissage (Infrastructure) ; **M26** `Categorie` non mise à jour par
`ON CONFLICT` (Infrastructure) ; **M27** netteté hors de 0 et 1 acceptée (Infrastructure) ; **M28** `ResumeFiche.De` sans
classement (Application) ; **M29** `ResumeVue.De` sans classement (Web). Attendu : 5 sur 5.

Mesures de X1 (05/12/2026, `Appliquer-Lot X1`, compilation **Release**) : Domain 437, Application 201, Infrastructure
**355 dont 2 échecs**, Web 344, Architecture 39 ; arrêt avant la couverture, rien de commité ; `npm test` 595 sur 595.
Échecs : (1) `ToutSupprimer_vide_les_trois_tables…` attendait encore `user_version` 2 (test existant oublié par
l'assistant) ; (2) `Initialiser_leve_pour_un_contenu_illisible…` : « No exception was thrown », le SQLite embarqué ne lève
pas sur `json_extract` d'un contenu mal formé, contrairement à la réplique sqlite3 3.53. Lot **X1b** : (1) attendu
`SchemaFiches.Version` ; (2) test retiré, la conduite sur un contenu illisible n'étant pas un contrat (seul `CodecFiche`
écrit le contenu, et `Decoder` lève à la lecture). Infrastructure attendue : 354 ; total 1375 (ESTIMÉ). Erreur de
diagnostic de l'assistant entre-temps : six passages « verts » de la `.dll` **Debug**, restée à X0 (334 tests), pris pour
une instabilité ; retirée. Leçon : `Appliquer-Lot` compile en Release ; toute relance de diagnostic vise la `.dll` Release.

Mesures de X1b (05/12/2026, session `20261205-165946`, HEAD `485639f`) : 8 pièces conformes (266 entrées d'archive,
aucune valeur masquée) ; « ÉTAT : conforme », 0 commit à publier, sauvegarde du jour sur HEAD ; `Compter-Tests` (Debug) :
Domain 437, Application 201, Infrastructure **354**, Web 344, Architecture 39, **1375 MESURÉS**, 0 échec (l'estimation de
X1b tenue) ; « COUVERTURE CONFORME », 100 / 100 ; `npm test` : 595 sur 595, 18 fichiers ; `Mutations-X1.ps1` (clone de
HEAD) : « MUTATIONS : 5 detectee(s) sur 5 », clone supprimé : **M25 à M29 détectées**. **Critère 1 tenu.** La sortie de
la `.dll` Release d'Infrastructure jointe à la même session (355 tests, 2 échecs) est celle de X1, déjà consignée
ci-dessus ; elle ne porte pas sur X1b.

### 7.5 Réalisé par X2 (front)

| Fichier | Contenu |
| --- | --- |
| `core/categorie.ts` (nouveau) | `SANS_CATEGORIE`, `badgeClassement(classement)` : le badge de la catégorie, déplacé de `features/dialogue/vue.ts` (qui garde `badgeCategorie(fiche)` en appel et réexporte `SANS_CATEGORIE`) ; commun aux deux pages, comme le badge du statut |
| `features/liste/grille.ts` (nouveau, PUR) | `EtatGrille` (tri, filtres), `GRILLE_INITIALE`, `reduireGrille` (tri : croissant, décroissant, ordre du serveur ; autre colonne : croissant ; statut hors des cinq du contrat → « Tous ») ; `indexer` (clés calculées UNE fois par chargement : textes normalisés, instants, libellés ; catégories présentes triées par libellé, puis « Sans catégorie ») ; `appliquer` (filtres par ET, puis tri ; absents en fin dans les deux sens ; égalités par rang du serveur ; `Intl.Collator` `fr` numérique, créé une fois) ; `ajuster` (catégorie choisie disparue au rechargement → « Toutes ») ; `ariaSort`, `indicateurTri`, `compteur` ; `COLONNES`, `FILTRES`, `OPTIONS_STATUT` |
| `features/liste/vue.ts` | `LigneListe.categorie` (badge) |
| `features/liste/PageListe.ts` (coquille) | en-têtes à boutons (`aria-sort`, repère masqué aux lecteurs d'écran), ligne de filtres (champs « contient », listes Statut et Catégorie), compteur `role="status"`, message « Aucune fiche ne correspond aux filtres. » dans le tableau (les filtres restent en place) ; lignes créées une fois par chargement puis seulement réordonnées ; état de la grille gardé au rechargement (`pageshow`, ménage), jamais stocké ; `textContent` seul |
| Tests | `grille.test.ts` (nouveau, 71 cas : réducteur, six colonnes dans les deux sens, nombres, accents, filtres seuls et combinés, `normaliser`, index et options, référence partagée de la liste, `ajuster`, en-têtes, compteur) ; `listeVue.test.ts` (+1, catégorie dans la référence) ; `categorie.test.ts` (+1, un seul endroit) |

Vérifié chez l'assistant (réplique, `npm ci`, Node 22 au lieu de 26.13.1, `engine-strict` levé pour la réplique seule) :
Vitest **668** sur 668, 19 fichiers (595 avant) ; `tsc -b` sans erreur ; `vite build` : `PageListe` 11,35 Ko (4,21 Ko
gzip ; 6,16 et 2,47 avant), `main` inchangé (11,98 Ko) ; `package.json` et `package-lock.json` identiques à l'octet
(**critère 3**). Ordres et filtres attendus calculés par une réplique Python (accents retirés, nombres comparés comme
nombres, absents en fin, égalités par rang), jamais recopiés de la sortie du code. Mutations sur copie jetable,
**10 sur 10** : **MF81** (décroissant ne revient plus à l'ordre du serveur), **MF82** (absents en tête en décroissant),
**MF83** (décroissant par renversement : égalités inversées), **MF84** (accents gardés), **MF85** (dates comparées sur le
texte), **MF86** (« Sans catégorie » jamais retenue), **MF87** (filtre Statut combiné par OU), **MF88** (`ajuster` sans
effet), **MF89** (collation sans nombres), **MF90** (statut quelconque accepté). NON vérifié : la coquille `PageListe.ts`
au navigateur (critère 4, sur le poste) ; compilation C# et tests xUnit (code serveur inchangé).

Mesures de X2 (05/12/2026) : `Appliquer-Lot X2` puis commit `98285ba` : 11 fichiers écrits et relus ; 1375 tests, 0 échec ;
couverture 3284/3284 lignes, 1367/1367 branches, « COUVERTURE CONFORME » ; `npm test` 668 sur 668, 19 fichiers ;
publié (`485639f..98285ba`), sauvegardé (`98285bac687a`). Copie de la base de l'IIS local (`app_offline.htm`, 10 s) :
`avant-X2\fiches.db`, relue chez l'assistant (lecture seule) : schéma 2, intégrité « ok », 4 fiches ; `api/sante`
redémarré sur `ebce618`. `Livrer-Executable -Confirmer` : 1375 tests en Release ; `releases\0.1.0-98285ba` ; bascule
depuis `ebce618` ; rétention : `163572c` supprimée ; « LIVRAISON RÉUSSIE », `api/sante` `0.1.0+98285ba…`. Edge : catégories
remplies pour EB-2026-0001 à 0003 (classées avant la migration, égales au JSON), « Sans catégorie » pour le brouillon ;
« 4 fiches sur 4 », filtre Catégorie « 2 fiches sur 4 » ; tri et filtres « ok » (développeur) ; un `GET api/fiches` par
affichage, aucun 404, console de la page sans erreur. `favicon.ico` en 500 : demandé par `api/sante` ouvert seul (JSON,
sans layout), à la racine du poste (site d'un autre projet, W2c) ; hors de la liste. Écarts : DEB-A18, DEB-A19 (§5).

### 7.6 Réalisé par X2c (front)

| Fichier | Contenu |
| --- | --- |
| `features/liste/grille.ts` | `CLE_HISTORIQUE`, `versHistorique(entrée, état)` (autres clés gardées, sans mutation), `depuisHistorique(entrée)` (pure, valeurs initiales pour toute partie illisible) |
| `features/liste/PageListe.ts` | état relu de `history.state` au montage ; `memoriser` (`replaceState`, refus du navigateur sans effet sur l'écran) à chaque changement et après `ajuster` ; classe `grille-filtre-liste` sur les listes |
| `styles/main.scss` | `.grille-filtre-liste { min-width: 7.5rem }` (DEB-A19) |
| `tests/grille.test.ts` | +18 cas : aller-retour par `structuredClone` (le clonage de `history.state`), autres clés gardées, entrées illisibles, tri et filtres illisibles un à un, catégorie contrôlée par `ajuster` |

Vérifié chez l'assistant (réplique, Node 22) : Vitest **686** sur 686, 19 fichiers ; `tsc -b` ; `vite build` : `PageListe`
12,07 Ko (4,45 Ko gzip), règle `.grille-filtre-liste{min-width:7.5rem}` présente dans la feuille compilée ; `package.json`
et `package-lock.json` inchangés. Mutations sur copie jetable, **5 sur 5** : **MF91** (historique ignoré), **MF92**
(statut relu sans contrôle), **MF93** (autres clés de l'entrée perdues), **MF94** (sens relu sans contrôle), **MF95**
(colonne relue sans contrôle). NON vérifié : la coquille au navigateur (retour arrière, largeur), sur le poste.

Mesures de X2c (05/12/2026) : `Appliquer-Lot X2c` puis commit `6cafb53` : 7 fichiers ; 1375 tests ; couverture 3284/3284,
1367/1367, « COUVERTURE CONFORME » ; `npm test` 686 sur 686 ; publié (`98285ba..6cafb53`). `Livrer-Executable -Confirmer` :
1375 tests en Release, `releases\0.1.0-6cafb53`, bascule depuis `98285ba`, rétention : `38f02ee` supprimée ;
« LIVRAISON RÉUSSIE ». Edge : F5 garde la grille ; « Tous » entier en fenêtre étroite (DEB-A19 corrigée) ; colonnes de
droite par défilement horizontal (DEB-Q278) ; un `GET api/fiches` par affichage. Retour d'une fiche par le lien
« Expression de besoin » : grille remise à zéro ; ce lien, cliqué sur la liste même, la garde (le navigateur traite
une navigation vers la même adresse comme une actualisation). Suite : DEB-Q277.

### 7.7 Réalisé par X2d (front)

| Fichier | Contenu |
| --- | --- |
| `features/liste/grille.ts` | historique retiré (`CLE_HISTORIQUE`, `versHistorique`, `depuisHistorique`) ; `CLE_STOCKAGE`, `versStockage` (JSON), `depuisStockage` (pure : JSON illisible ou partie illisible → valeur initiale, jamais d'exception) ; événement `reinitialiser` ; `valeurDuFiltre` (valeur affichée du filtre d'une colonne) |
| `features/liste/PageListe.ts` | `relire` et `memoriser` (`sessionStorage`, refus sans effet sur l'écran) ; bouton « Réinitialiser » à côté du compteur ; à chaque rendu, valeurs des champs et listes resynchronisées (réécrites seulement si elles diffèrent : le curseur du champ en saisie ne bouge pas) |
| `tests/grille.test.ts` | cas de l'historique remplacés par ceux du stockage (aller-retour, sept textes illisibles, tri et filtres illisibles) ; `reinitialiser` ; `valeurDuFiltre` |

Vérifié chez l'assistant : Vitest **687** sur 687, 19 fichiers ; `tsc -b` ; `vite build` (`PageListe` 12,79 Ko, 4,67 Ko
gzip) ; `package.json` et `package-lock.json` inchangés. Mutations sur copie jetable, **4 sur 4** : **MF96**
(« Réinitialiser » sans effet), **MF97** (texte illisible : exception), **MF98** (valeur du filtre Statut prise à la
Catégorie), **MF99** (sens relu du stockage sans contrôle). **Banc Chromium** (Playwright, hors dépôt : pages et API
imitées sous `/Demonstrateur/`, build de X2d) : **12 constats sur 12**, dont retour arrière, retour par le lien de
l'en-tête depuis une fiche et F5 qui gardent tri, filtres, compteur et `aria-sort` ; un `GET api/fiches` par
affichage ; « Réinitialiser » : grille et champs à zéro, aucune requête, focus gardé ; onglet neuf à zéro ; liste
Statut à 120 px en fenêtre de 420 px ; console sans erreur. Témoin : le même banc sur le build de X2c échoue au retour
par le lien de l'en-tête (le constat du développeur est reproduit). NON vérifié : Edge sous IIS (sur le poste).

Mesures de X2d (05/12/2026) : `Appliquer-Lot X2d` puis commit `937e079` : 6 fichiers ; 1375 tests ; couverture
3284/3284, 1367/1367, « COUVERTURE CONFORME » ; `npm test` **687** sur 687, 19 fichiers ; publié (`6cafb53..937e079`) ;
sauvegardé (`937e079426bd`, 29 510 Kio). `Livrer-Executable -Confirmer` : 1375 tests en Release, `releases\0.1.0-937e079`,
bascule depuis `6cafb53`, rétention : `ebce618` supprimée (gardées : `98285ba`, `6cafb53`, `937e079`, toutes au schéma 3) ;
« LIVRAISON RÉUSSIE ». Edge (développeur) : « tout est ok » : tri et filtres gardés au retour par le lien de l'en-tête,
au bouton Précédent, à F5 ; « Réinitialiser » remet tout à zéro ; Ctrl+F5 garde aussi tri et filtres, conduite voulue
par DEB-Q277 (Ctrl+F5 ne contourne que le cache HTTP, l'onglet et son stockage de session restent).

### 7.8 Clôture de X

**X clos le 05/12/2026**, critères du §7.2 tenus :

| # | Critère | Preuve |
| --- | --- | --- |
| 1 | Serveur : résumé avec `classement`, schéma 3, migration | X1b (`485639f`) : 1375 MESURÉS, couverture 100 / 100, M25 à M29 5 sur 5 (§7.4) ; base de l'IIS local migrée, catégories des fiches antérieures remplies (§7.5) |
| 2 | Front pur `grille.ts` | tables de vérité Vitest, attendus par réplique Python ; MF81 à MF99 détectées (§7.5 à §7.7) |
| 3 | Aucune dépendance | `package.json` et `package-lock.json` inchangés à chaque lot X2 |
| 4 | Au navigateur, sur l'IIS local | tri, filtres, compteur, message, colonne Catégorie (X2) ; état gardé (X2d, DEB-Q277) ; un `GET api/fiches` par affichage, aucun 404, console sans erreur ; petit écran : DEB-Q278 |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert, publié, sauvegardé | X2d (`937e079`) ; X2b (documents) commité, publié, sauvegardé |

DEB-A18 et DEB-A19 closes. La copie `C:\Dev\Demonstrateur-data-iis\avant-X2\fiches.db` (schéma 2) ne sert plus au retour
arrière : aucune version gardée dans `releases` n'est antérieure au schéma 3 ; elle peut être gardée comme archive.
Leçon : un comportement de navigation (retour arrière, liens, actualisation) se vérifie au banc Chromium AVANT
livraison (X2 et X2c livrés sans ce banc, deux tours au navigateur). Reste à la V3 : W3 (serveur de développement,
quand l'accès arrive) et le chantier 3, qualification d'incident (§2), lettre et critère fixés à son ouverture, dans
une nouvelle session.

## 8. Chantier U — qualification d'incident

Ouvert le 05/12/2026 (DEB-Q279 à DEB-Q284), après la clôture de X (§7.8). Objet : une demande qui décrit un incident
(panne, blocage, accès perdu) est reconnue comme telle dès le classement ; l'assistant recueille, en plus des rubriques,
les faits d'une checklist propre à sa catégorie ; l'application en calcule la priorité (P1 à P4) par une fonction pure et
l'affiche sur la fiche. La FEB reste produite pour toute demande (DEB-Q109). Placé après le §7 pour garder valides les
renvois existants.

### 8.1 Constat à l'ouverture (code de `babe385`)

| Point | Aujourd'hui |
| --- | --- |
| Classement | appel séparé au premier message (T3, DEB-Q207), schéma strict `triage_demande` : `categorie` (sept codes et « aucune »), `perimetre` (`oui`, `non`, `incertain`), `justification` ; relu par `Triage.Lire` (valeur inconnue → `null`, sans refus) ; consignes `specifications/triage/consignes-T1.txt` mot pour mot ; trois essais, délai 30 s (K) |
| Nature | repérée par les consignes du dialogue pour adapter les questions (DEB-Q116), jamais stockée ; ni le classement ni la fiche ne distinguent incident et demande |
| Dialogue | réponse stricte `message`, `propositions` (rubrique, valeur, justification), `questions` (rubrique, question), `horsPerimetre` ; l'application choisit la rubrique (DEB-Q100), l'IA rédige la question sous garde-fous (A7, A8) |
| Grille | `specifications/triage/grille-T1.json` : rubriques obligatoires par catégorie (DEB-Q193 d), appliquée au seul classement net (DEB-Q199) |
| Sondes | classement et parcours de T (`Sonde-T.psm1`, hors dépôt, DEB-Q192, DEB-Q193), version K3 (prompt de reprise §2) |
| Quota | Albert : 500 requêtes par 24 heures glissantes ; une passe de classement et une de parcours (≈ 208) par fenêtre |

### 8.2 Principe (DEB-Q280 à DEB-Q283)

- **Nature** : `nature` (`incident`, `demande`) ajoutée au schéma `triage_demande` ; lecture pure, absent ou inconnu →
  `demande` ; portée par le JSON de la fiche avec le classement. Seule une fiche `incident` reçoit une checklist et une
  priorité. Conduite quand l'agent change la catégorie (`Brouillon`, T) : fixée au lot du domaine, par table de vérité.
- **Faits** : checklist par catégorie dans `specifications/triage/checklist-U.json` (code, libellé, valeurs énumérées,
  catégories concernées). Faits de la priorité, communs : `impact` (`personne`, `service`, `tous`), `bloque` (`oui`,
  `non`), `contournement` (`oui`, `non`), `securite` (`oui`, `non`). Faits propres à une catégorie et ordre des faits
  par rapport aux rubriques : proposés en U1 avec le jeu d'essai, mesurés par la sonde de référence.
- **Recueil** : l'application choisit le prochain fait manquant (comme la rubrique, DEB-Q100) ; l'IA rédige la question
  et rend les valeurs relevées dans `faits` ; garde-fous purs ; un appel par tour.
- **Priorité** (DEB-Q281) : fonction pure, totale ; « à qualifier » tant qu'un fait nécessaire manque.


| Impact \ Urgence | Haute | Moyenne | Basse |
| --- | --- | --- | --- |
| Haut (tous) | P1 | P2 | P3 |
| Moyen (un service) | P2 | P3 | P4 |
| Bas (une personne) | P3 | P4 | P4 |

Urgence haute : `securite` = `oui`, ou `bloque` = `oui` et `contournement` = `non` ; moyenne : `bloque` = `oui` et
`contournement` = `oui` ; basse : `bloque` = `non`.

- **Affichage** (DEB-Q283) : badge « Priorité » sur la page Dialogue ; JSON de la fiche ; aucune requête de plus.

### 8.3 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Domaine pur : lecture de `nature`, checklist relue et contrôlée, prochain fait, lecture des `faits`, priorité | tables de vérité (matrice entière, sécurité, faits manquants, valeurs hors énumération) ; attendus par réplique indépendante ; mutations détectées |
| 2 | Sonde de classement (DEB-Q284) : nature juste pour 90 % au moins des passages d'incident ; aucune demande « non incident » qualifiée ; catégorie et périmètre au moins aux seuils de T | sortie de la sonde, code de sortie 0 |
| 3 | Sonde de parcours (DEB-Q284) : priorité exacte pour 90 % au moins des passages d'incident ; aucune sous-estimation d'un P1 ou d'un P2 attendu ; aucun fait inventé ; pas plus de trois tours de plus par parcours qu'à la mesure de référence | sortie de la sonde, code de sortie 0 |
| 4 | Au navigateur (Edge), sur l'IIS local après `Livrer-Executable` : badge sur une fiche d'incident, absent sur une demande ; contrat de la fiche partagé xUnit / Vitest | onglet Réseau : aucune requête de plus, aucun 404 ; console sans erreur |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

### 8.4 Sondes et quota (DEB-Q284)

- Hors dépôt, `C:\Dev\Sondes\Demonstrateur\U\` ; sondes de T reprises (classement, parcours), verdict par seuil et code
  de sortie (DEB-Q192). Données fictives, aucune donnée personnelle réelle.
- Jeu d'essai : environ 20 incidents et 5 demandes ; pour chaque cas, demande initiale, réponses de l'agent par fait et
  par rubrique (sinon « je ne sais pas », DEB-Q179), nature, catégories acceptées, faits et priorité attendus. Proposé par
  l'assistant, étiquettes validées par le développeur AVANT toute mesure ; priorités attendues recalculées par une
  réplique indépendante de la matrice.
- Mesure de référence (U1) sur le HEAD de l'ouverture, consignes actuelles : catégorie, périmètre, tours par parcours ;
  puis consignes candidates (classement avec `nature`, dialogue avec `faits`) mesurées avant tout code.
- Quota : 25 cas × 3 passages = 75 classements ; parcours d'environ 300 tours ; deux fenêtres de 24 heures au moins ;
  `-Apercu` compte les requêtes avant chaque passe.

### 8.5 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| U0 | Documents : ouverture, DEB-Q279 à DEB-Q284, ce §8 ; prompt de reprise, historique | `Appliquer-Lot U0` vert, commité, publié, sauvegardé |
| U1 | Hors dépôt : jeu d'essai étiqueté avec le développeur, sondes adaptées, consignes candidates ; mesure de référence, puis mesure des consignes candidates | sorties des sondes relevées ; consignes retenues ; mesures consignées par un lot de documents (U1b). **Tenu** (§8.6) |
| U1b | Documents : mesures de U1 (§8.6), DEB-Q285 à DEB-Q288 ; prompt de reprise, historique | `Appliquer-Lot U1b` vert, commité, publié, sauvegardé |
| U2 | Domaine : nature, checklist, faits, priorité (purs) ; checklist en données ; tests, mutations | critère 1 ; `Appliquer-Lot U2` vert, couverture 100 / 100, commité. **Tenu** (§8.8) |
| U2b | Documents : mesures de U2 (§8.8), DEB-Q294 (§3.10) ; prompt de reprise, historique | `Appliquer-Lot U2b` vert, commité ; publié par `Publier-Branche -Confirmer` seul (preuve d'OT12, sans DEB-D9) ; sauvegardé |
| U3 | Application, Infrastructure, Web : schémas `triage_demande` et du dialogue, consignes retenues, JSON de la fiche, API ; contrats partagés ; tests, mutations | `Appliquer-Lot U3` vert, couverture 100 / 100, `npm test` vert, commité |
| U3b | U3 corrigé (§8.9) : un test existant du classifieur oublié, tous les fichiers de U3 | `Appliquer-Lot U3b` vert, couverture 100 / 100, commité, publié, sauvegardé ; M41 à M47 détectées. **Tenu** (§8.9) |
| U3c | Documents : mesures de U3b (§8.9) | `Appliquer-Lot U3c` vert, commité, publié, sauvegardé |
| U4 | Front : badge « Priorité » sur la page Dialogue ; tests Vitest, mutations ; livraison | critère 4 ; « LIVRAISON RÉUSSIE ». **Tenu** (§8.10) |
| U4b | Documents : mesures de U4 (§8.10) | `Appliquer-Lot U4b` vert, commité, publié, sauvegardé |
| U4c | Front : badge masqué (DEB-Q298) ; tests, mutations ; documents ; livraison | `Appliquer-Lot U4c` vert, couverture 100 / 100, `npm test` vert, commité, publié, sauvegardé ; « LIVRAISON RÉUSSIE » ; au navigateur : aucun badge « Priorité » sur une fiche d'incident |
| U5 | Sondes finales sur le HEAD livré ; documents : mesures, clôture de U | critères 2, 3 et 5 : U clos. Hors dépôt (12/12) : sonde de parcours U (DEB-Q324), MU10 à MU25 ; classement : **critère 2 tenu** (§8.12) |
| U5b | Hors dépôt : sonde de parcours corrigée (fin au résumé) ; campagne sur `057c59e` | NON CONFORMES : U-I18 (§8.12) |
| U6 | Domaine, Application : garde-fou d'incertitude au tour de la question (DEB-Q323) ; tests | `Lancer-Couverture` 100 / 100, commité (`4bb5536`) ; mesure : U-I18 encore P4 (§8.12) |
| U6b | Garde-fou relu sur tout le dialogue (DEB-Q323) ; tests | `Lancer-Couverture` 100 / 100, tests Release, commité (`c014021`) ; **critère 3 tenu** (§8.12) |
| U6c | Documents : mesures de U5 à U6b (§8.12), DEB-Q321 à DEB-Q324 ; prompt de reprise, historique | `Appliquer-Lot U6c` vert, commité (`7cfd486`) ; critère 5 : Vitest 774, publié, sauvegardé : **U clos**. **Tenu** (§8.12) |
| U6d | Documents : clôture de U et contrôle de clôture de la V3 (§6) ; plan figé ; prompt de reprise, historique | `Appliquer-Lot U6d` vert, commité, publié, sauvegardé |

Découpage révisable à la mesure de U1 (un lot correctif ne corrige que l'écart au critère, règles §2).

### 8.6 Mesures de U1 (05/12/2026)

Session `20261205-183045` : 8 pièces conformes (269 entrées d'archive, aucune valeur masquée) ; HEAD `4b8be4f26864` (U0),
« ÉTAT : conforme » ; `Compter-Tests` (Debug) : 1375, 0 échec. Tout U1 vit hors dépôt, dans `C:\Dev\Sondes\Demonstrateur\U\`
(les sondes chargent `Sonde-T.psm1` et `Sonde-Http.ps1` de `T1\`, version K3, sans les recopier).

**Jeu d'essai** `jeu-essai-U1.json` (format du jeu de T, plus nature, faits et priorité) : 20 incidents et 5 demandes,
données fictives ; les neuf cases impact × urgence couvertes ; P1 3, P2 5, P3 6, P4 4, « à qualifier » 2 (l'agent ignore
un fait : U-I18, U-I19) ; U-I20 donne tous les faits au premier message. Étiquettes validées par le développeur le
05/12/2026 ; priorités recalculées par une réplique indépendante de la matrice (0 écart, contrôle mis en échec une fois sur
une étiquette faussée) ; réponses de l'agent par rubrique (neuf) et par fait.

| Mesure | Rapport (`U\Rapports\`) | Résultat |
| --- | --- | --- |
| Référence, parcours (consignes actuelles, HEAD `4b8be4f`) | `rapport-parcours-20261205-185506.json` | 25 cas complets, **3 à 8 tours** par cas (89 pour les incidents, 29 pour les demandes) ; 93 questions pertinentes sur 93 ; 0 suspect ; classement à chaque tour. Référence des tours du critère 3 |
| Référence, classement (`consignes-T1.txt`) | `rapport-classement-20261205-190852.json` | 75 réponses, 0 erreur ; catégorie 72 / 75 (96 %) : U-I01 lu `reseauTelephonie` aux trois passes ; périmètre « oui » partout |
| Classement U (`consignes-U-classement.txt`) | `rapport-classementU-20261205-193413.json` | **nature « incident » 60 / 60** passes d'incident, **aucune demande qualifiée** ; catégorie 72 / 75, inchangée ; périmètre « oui » partout ; latence médiane 1,4 s, maximum 2,7 s : `CLASSEMENT U CONFORME` |
| Relevé, `avecFaits` (`consignes-U-releve.txt`) | `rapport-releve-20261205-193930.json` | **priorité exacte 60 / 60**, faits justes 213 / 213, **aucune sous-estimation, aucun fait inventé** (U-I18, U-I19 « à qualifier »), relevés identiques aux trois passes : `RELEVÉ CONFORME` |
| Relevé, `sansFaits` (estimation) | idem | faits restant à demander : **2 au plus par cas** (U-I18, U-I19), 1 le plus souvent, 0 pour U-I03, U-I04, U-I06, U-I15, U-I16, U-I20 ; « bloque » lu « non » à tort pour U-I07 et U-I15 (contournement cité, DEB-Q288) |

Sondes de U1 : `Sonde-U.psm1` (pures), `Sonder-ClassementU.ps1`, `Sonder-Releve.ps1`, consignes candidates ; sur le poste :
Pester **82 sur 82** (4.10.1), mutations **MU1 à MU9 détectées, 9 sur 9** ; attendus des tests calculés par une réplique
Python (`verification\replique_u.py`). Chez l'assistant, aucune exécution de PowerShell (installation refusée dans son
environnement). Quota d'Albert : environ 413 requêtes le 05/12/2026 entre 18 h 55 et 19 h 45.

**U1 tenu** : critère 2 (classement) tenu par les consignes candidates ; critère 3 tenu avant tout code pour la priorité,
les sous-estimations et les inventions ; les tours se mesurent au parcours final (U5). Prochain lot : U2 (domaine pur).

### 8.7 Réalisé par U2 (code du Domaine)

| Fichier | Contenu |
| --- | --- |
| `Fiches/Qualification.cs` (nouveau) | énumérations `Nature` (`Demande` vaut zéro), `Fait`, `Impact`, `Urgence`, `Priorite` (`AQualifier` vaut zéro), `FaitsDemandes` (un bit par fait) ; `FaitsIncident` (codes et valeurs des consignes de relevé) ; `Faits` (structure, quatre valeurs facultatives, `EstConnu`, `Fusionner` : DEB-Q291) ; `Qualification` (faits, faits demandés : DEB-Q289) ; `ReleveFaits.Lire` (forme de `consignes-U-releve.txt` : « inconnu », valeur hors énumération ou non textuelle → inconnu, refus seulement pour un JSON invalide ou une racine non objet) ; `Priorites` (`UrgenceDe`, `Calculer` par table 3 × 3, `De(fiche)` : `null` pour une demande) |
| `Fiches/ChecklistIncident.cs` (nouveau) | lecture et contrôle de `checklist-U.json` : les quatre faits une fois chacun ; libellé distinct de ceux des rubriques ; question type valide (`Dialogue.QuestionValide`) et jamais terminée par la question type d'une rubrique (sans quoi `RubriqueQuestionnee` la prendrait pour une rubrique) ; valeurs égales à celles du code, casse ignorée |
| `Fiches/Incidents.cs` (nouveau) | `QualificationInitiale` (incident dans le périmètre seulement), `EstNecessaire`, `ProchainFait` (DEB-Q285, DEB-Q289), `Question`, `Relancer` (fait avant les rubriques, noté demandé : DEB-Q290, DEB-Q293), `AvecReleves` |
| `Fiches/FicheBesoin.cs` | `Qualification` (propriété `init`, `null` pour une demande) ; `Nature` en découle (aucun état incohérent possible) |
| `Fiches/Triage.cs` | `ClassementDemande.Nature` (propriété `init`) ; `nature` lue (« incident », casse ignorée ; tout le reste → `Demande`) |
| `Fiches/ReponseIA.cs` | `Faits` (propriété `init`), lus de l'objet `faits` ; jamais un motif de refus |
| `specifications/triage/checklist-U.json` (nouveau) | libellés et questions types des quatre faits ; embarqué au lot U3 |
| Tests (Domain) | `PrioriteTests` (27 urgences, 108 priorités, matrice), `IncidentsTests` (prochain fait : 16 ensembles de faits demandés × 108 combinaisons ; qualification initiale ; question ; relance ; parcours où l'agent ignore un fait ; catégorie changée), `QualificationTests` (catalogue, fusion, faits demandés, relevé, `faits` de l'IA, nature), `ChecklistIncidentTests` (checklist U, chaque refus), `EssaisIncident` |

Choix de forme : l'état « demande avec des faits » n'est pas représentable (`Nature` se déduit de `Qualification`) ; les
propriétés nouvelles de `FicheBesoin`, `ClassementDemande` et `ReponseIA` sont `init`, hors des constructeurs : aucune
construction des autres couches ne change. Urgence fixée seulement par les faits connus : « personne » avec
contournement et sécurité « non », mais « bloque » inconnu, reste « à qualifier » (personne × moyenne et personne ×
basse donnent P4, mais l'urgence n'est pas devinée, DEB-Q281) ; « bloque » n'est pas demandé quand la sécurité est déjà
« oui » (urgence haute, DEB-Q285 : faits encore nécessaires).

Vérifié chez l'assistant : attendus des tables (urgence, priorité, prochain fait) calculés par une réplique Python hors
dépôt (`verification\replique_u2.py`), formulée autrement que le code (urgence unique sur toutes les complétions des
faits inconnus) ; contrôle de la réplique mis en échec une fois (matrice faussée) ; règles du code transcrites et
comparées à la réplique : 108 / 108 et 1728 / 1728 ; copie d'essai de la checklist égale au fichier versionné ; motifs
des mutations présents une fois chacun. NON vérifié : compilation C# et tests xUnit (aucun SDK .NET chez l'assistant) ;
script de mutations non analysé (aucun PowerShell chez l'assistant). Mutations (script hors dépôt
`C:\Dev\Sondes\Demonstrateur\U\Mutations-U2.ps1`, clone jetable, après le commit de U2) : **M30** matrice faussée,
**M31** sécurité ignorée, **M32** urgence devinée sans la sécurité, **M33** fait demandé redemandé, **M34**
contournement demandé sans « bloque » = oui, **M35** relevé sans effet sur un impact connu, **M36** incident hors
périmètre qualifié, **M37** nature lue à l'envers, **M38** valeur de checklist manquante acceptée, **M39** fait posé sans
être noté demandé, **M40** `faits` de l'IA ignorés. Attendu : 11 sur 11.
Comptes ESTIMÉS (cas de théorie comptés un à un) : Domain 437 + 124 = **561**, total **1499** ; à mesurer par
`Appliquer-Lot U2`.

### 8.8 Mesures de U2 (05/12/2026)

Session `20261205-220828` (`Ouvrir-Session -AvecHarnais`) : 11 pièces conformes (tailles et SHA-256 de `PIECES.txt` ;
278 et 64 entrées d'archive, égales aux totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD `9115dd64653e` (U2),
harnais `6ad2d6d86f6e` (OT12, v1.11.0) ; « ÉTAT : conforme », 0 commit à publier, sauvegarde du jour sur HEAD.

| Mesure | Résultat |
| --- | --- |
| `Compter-Tests` (Debug) | Domain **561**, Application 201, Infrastructure 354, Web 344, Architecture 39 : **1499 MESURÉS**, 0 échec ; estimation de U2 tenue au test près |
| `Lancer-Couverture` (HEAD, sans relève de la base) | lignes 3507/3507, branches 1505/1505 (3284 et 1367 avant U2), « COUVERTURE CONFORME » |
| `Mutations-U2.ps1` (clone jetable de HEAD) | témoin : Domain 561, 0 échec ; échecs par mutation : M30 3, M31 5, M32 2, M33 16, M34 8, M35 2, M36 1, M37 3, M38 2, M39 2, M40 1 ; « MUTATIONS : 11 detectee(s) sur 11 », clone supprimé |
| Harnais | 1162 tests sous Pester 4.10.1 et 3.4.0, sans échec (estimation d'OT12 tenue) |

**Critère 1 tenu.** Prochain lot : U3 (Application, Infrastructure, Web : schémas, consignes retenues, codec, API,
branchement ; §8.5).

### 8.9 Réalisé par U3 (branchement, DEB-Q295 à DEB-Q297)

| Couche | Fichiers |
| --- | --- |
| Données | `specifications/triage/consignes-U-classement.txt`, `consignes-U-releve.txt` (texte des sondes de U1, fins de ligne CRLF) ; embarqués avec `checklist-U.json` (`ExpressionBesoin.Infrastructure.csproj`) ; `consignes-T1.txt` reste pour les sondes de T, plus embarqué |
| Domain | `Incidents.FaitQuestionne`, `Incidents.Composer` (candidate seulement pour le fait annoncé encore prochain, DEB-Q295) ; `ReponseIA.QuestionFait` ; `FaitsIncident.Valeur` (code d'une valeur connue) ; doc de `Triage.Lire` |
| Application | `ContexteTour.Incident` (`ContexteIncident`, `FaitAQuestionner`, propriété `init`) ; `TourPrepare.Checklist` ; `DecisionsFiches` : `PreparerTour` avec checklist, qualification posée avec le classement (premier message, « incertain », rattrapage ; jamais pour « non »), contexte de l'incident, `Composer` (faits fusionnés, ignorés hors périmètre) ; `ServiceFiches` : checklist (`null` : chantier U inactif, constructeurs existants gardés) |
| Infrastructure | `RessourcesTriage` (`NomConsignes` → consignes de U, `NomReleve`, `NomChecklist`) ; `PromptTriage` : `nature` au schéma strict ; `PromptFiche` : `ConsignesIncident`, `SchemaIncident` (`reponse_fiche_incident`), lignes « Fait à demander » et « Fait questionné » du tour ; `AssistantIAAlbert` : agent et schéma d'un incident ; `CodecFiche` : `qualification` (DEB-Q296) |
| Web | `Api/Vues` : `QualificationVue`, `FaitsVue`, `FicheVue.Qualification` en dernier (DEB-Q297) ; `CompositionFiches` : checklist lue et contrôlée au démarrage, donnée au service |
| Front | `core/contrats.ts` : `QualificationVue`, `lireQualification` (champ exigé) ; références `fiche`, `fiche-classee`, `consultation`, `tour` avec `"qualification":null`, `fiche-incident-reference.json` (P2, réplique Python de la matrice) ; `tests/qualification.test.ts` (22 cas) ; `categorie.test.ts` (dernier champ) |
| Tests xUnit | Domain `IncidentsTourTests` (34) ; Application `IncidentTourTests` (18), `ServiceFichesIncidentTests` (4) ; Infrastructure `CodecQualificationTests` (18), `PromptFicheIncidentTests` (6), `RessourcesTriageTests` (+4, empreintes), `AssistantIAAlbertTests` (+2), `ClassifieurDemandeIATests` (schéma avec `nature`) ; Web `FicheVueTests` (+7), `CompositionFichesTests` (+3) |

Vérifié chez l'assistant (réplique de ClientApp, `npm ci`, Node 22 au lieu de 26.13.1) : Vitest **709** sur 709, 20 fichiers
(687 avant) ; `tsc -b` sans erreur ; mutations du front sur copie jetable, **3 sur 3** : **MF100** (`lireQualification` rend
toujours `null`) 20 échecs, **MF101** (priorité lue sans contrôle) 1, **MF102** (fait absent lu comme inconnu) 1. Schéma d'un
incident attendu écrit par une réplique Python indépendante ; textes du prompt comparés littéral à littéral (évaluateur de
chaînes C#) ; empreintes SHA-256 des fichiers embarqués calculées sur leurs octets CRLF. NON vérifié : compilation C# et tests
xUnit (aucun SDK .NET chez l'assistant) ; script `Mutations-U3.ps1` non analysé (aucun PowerShell) ; forme du schéma
`triage_demande` avec `nature` supposée (`nature` après `perimetre`, énumération « incident », « demande ») : à comparer à
`New-CorpsClassementU` de `Sonde-U.psm1` ; fins de ligne des consignes de U1 sur le poste (les pièces jointes étaient en LF ;
la sonde envoyait le texte du fichier tel quel) : à comparer.

Mutations du serveur (script hors dépôt `C:\Dev\Sondes\Demonstrateur\U\Mutations-U3.ps1`, clone jetable, après le commit de
U3) : **M41** qualification jamais posée au classement (Application), **M42** candidate posée pour un autre fait (Domain),
**M43** faits relevés ignorés (Application), **M44** fait questionné absent du tour (Infrastructure), **M45** faits demandés
perdus à la lecture (Infrastructure), **M46** priorité « à qualifier » sous son nom d'énumération (Web), **M47** consignes
d'une demande pour un incident (Infrastructure). Attendu : 7 sur 7. Comptes ESTIMÉS (cas de théorie comptés un à un) :
Domain 595, Application 223, Infrastructure 384, Web 354, Architecture 39, **total 1595** ; à mesurer par `Appliquer-Lot U3`.

Mesures de U3 (06/12/2026, `Appliquer-Lot U3`, compilation Release) : 39 fichiers écrits et relus ; Domain **595**,
Application **223**, Infrastructure **384 dont 1 échec**, Web **354**, Architecture 39 : 1595, estimation tenue au test
près ; arrêt avant la couverture, rien de commité. Échec : `ClassifieurDemandeIATests.Requete_de_la_sonde_et_texte_rendu_tel_quel`
relevait encore les trois propriétés du schéma d'avant U (test existant oublié par l'assistant, `nature` ajoutée au
schéma). Lot **U3b** : test corrigé (`nature` dans la liste, énumération « incident », « demande » relevée), tous les
fichiers de U3 ; comptes inchangés (1595).

Mesures de U3b (06/12/2026) : `Appliquer-Lot U3b` puis `Lancer-Couverture` : 1595 tests, 0 échec ; « COUVERTURE
CONFORME » (100 / 100) ; commité ; `npm test` : **709** sur 709, 20 fichiers ; `Mutations-U3.ps1` (clone jetable) :
« MUTATIONS : 7 detectee(s) sur 7 » (**M41 à M47**) ; publié par `Publier-Branche -Confirmer` seule, **hors de
l'entreprise** : « Publication terminée » (réserve d'OT12 levée, à inscrire au harnais). Contrôles demandés par
l'assistant : `Sonde-U.psm1` : `required` = `categorie`, `perimetre`, `nature`, `justification`, `nature` parmi
« incident », « demande » : schéma de `PromptTriage` conforme à la sonde. Empreintes des consignes de U1 sur le poste :
`BCD5CF97…` et `21446B37…`, soit les fichiers en LF : la sonde de classement envoyait le texte en LF, le site l'envoie en
CRLF (fichier versionné) ; les consignes de relevé sont ramenées à « \n » par `PromptFiche` (texte mesuré, à l'octet).
Conséquence pour U5 : les sondes lisent les copies versionnées (`specifications/triage/`, un seul exemplaire, comme
pour T1) : le texte mesuré est celui du site. **U3 tenu** (branchement ; critère 1 de U inchangé). Prochain lot : U4
(badge « Priorité », livraison, critère 4).

### 8.10 Réalisé par U4 (front : badge « Priorité », DEB-Q283)

Session `20261206-144355` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 287 entrées d'archive, égales aux
totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD `2ef48e0894fe` (U3c), « ÉTAT : conforme », 0 commit à publier,
sauvegarde du jour sur HEAD ; `Compter-Tests` (Debug) : 1595, 0 échec.

| Fichier | Contenu |
| --- | --- |
| `features/dialogue/vue.ts` | `badgePriorite(fiche)` (PURE) : `null` pour une demande (`qualification` nulle), sinon badge de la priorité REÇUE du serveur, jamais recalculée des faits (DEB-Q50) : « Priorité P1 » `danger`, « Priorité P2 » `warning`, « Priorité P3 » `info`, « Priorité P4 » `secondary`, « Priorité à qualifier » `light` ; couleurs prises parmi les badges déjà mesurés par `contrastes.test.ts` (aucune couleur nouvelle) |
| `features/dialogue/PageParties.ts` (coquille) | `pastillesPriorite` : badge bordé, comme celui de la catégorie, aucun pour une demande ; posé par `rendreJauge` après le badge de la catégorie, donc dans les deux maquettes ; `textContent` seul, aucune requête de plus |
| `tests/priorite.test.ts` (nouveau) | 9 cas : les cinq priorités (attendus écrits d'après la décision), fiche d'incident de référence (P2), demandes de référence (fiche, fiche classée, consultation, tour) sans badge, priorité affichée telle quelle quels que soient les faits, cinq badges distincts aux couleurs mesurées |

Code serveur inchangé : comptes xUnit inchangés (1595) ; couverture du serveur inchangée.

Vérifié chez l'assistant (réplique de ClientApp, `npm ci`, Node 22 au lieu de 26.13.1, `engine-strict` levé pour la
réplique seule) : témoin avant le lot, Vitest 709 sur 709 (la mesure de U3b) ; après : **718** sur 718, 21 fichiers ;
`tsc -b` sans erreur ; `vite build` : `PageParties` 12,76 Ko (4,73 Ko gzip), `PageDialogue` 7,52 Ko ; `package.json` et
`package-lock.json` inchangés. Mutations sur copie jetable, **5 sur 5** : **MF103** (aucun badge) 8 échecs, **MF104**
(demande affichée « à qualifier ») 1, **MF105** (P1 de la couleur de P2) 2, **MF106** (« à qualifier » affichée « P4 »)
3, **MF107** (P3 d'une couleur non mesurée) 2. **Banc Chromium** (hors dépôt : `rendreJauge` et `main.scss` du lot
compilés par Vite, fiches de référence, thèmes clair et sombre) : cinq badges attendus sur les fiches d'incident, aucun
sur la demande, console sans erreur. NON vérifié : la page Dialogue au navigateur sous IIS (critère 4, sur le poste).

Critère 4 sur le poste, après le commit, la publication et `Livrer-Executable -Confirmer` (« LIVRAISON RÉUSSIE ») :
Edge, `https://localhost/Demonstrateur/`, dans l'entreprise (tour avec Albert) ; nouvelle fiche dont le premier message
décrit un incident (par exemple : « Depuis ce matin, plus personne du service comptabilité ne peut ouvrir l'application
de paie, on n'a aucun moyen de contourner ») : badge « Priorité » après le classement (« à qualifier » tant qu'un fait
nécessaire manque, puis P1 à P4 au fil des réponses) ; une fiche antérieure à U3 ou une demande : aucun badge ; onglet
Réseau (journal conservé, cache désactivé) : aucune requête de plus qu'avant U4, aucun 404 ; console sans erreur.

Mesures de U4 (06/12/2026) : `Appliquer-Lot U4` puis `Lancer-Couverture` : « COUVERTURE CONFORME », commité (`cffa6ae`) ;
`npm test` : **718** sur 718, 21 fichiers (la mesure de l'assistant) ; publié hors de l'entreprise par `Publier-Branche
-Confirmer` seule (« Publication terminée ») ; `Livrer-Executable -Confirmer` : « LIVRAISON RÉUSSIE », version
`0.1.0+cffa6ae7fb71…` servie (`releases\0.1.0-cffa6ae`). Sauvegarde du HEAD : non relevée dans la sortie transmise, à
constater à l'ouverture de la session suivante (`Etat-Depot`).

| Constat (Edge, `https://localhost/Demonstrateur/`, maquette « Écran partagé », thèmes clair et sombre) | Résultat |
| --- | --- |
| Incident « PC ne s'allume plus », catégorie « Assistance au poste » : « moi seul » (impact une personne), travail bloqué | badge **« Priorité P3 »** à côté de la catégorie, 7/7 rubriques ; P3 = impact bas × urgence haute (matrice DEB-Q281) |
| Second incident, catégorie « Comptes et accès », 0/7 | badge « Priorité P3 » dès les premiers tours |
| Demande créée avant U4 | aucun badge (développeur) |
| Onglet Réseau (journal conservé, cache désactivé, création de fiche et 7 tours) | 19 requêtes, toutes en 200 ou 201 (`fiches` 201) : document, CSS, `main`, icône `data:` en mémoire, `agents`, `PageDialogue`, `PageParties`, `statuts`, `PageMaquettePartagee`, fiche, `categories`, puis un `messages` par tour (5,0 à 11,1 s) ; **aucune requête de plus**, aucun 404 ; console : « Aucun problème » |

**U4 tenu : critère 4 de U tenu** (badge sur une fiche d'incident, absent sur une demande, aucune requête de plus, aucun
404, console sans erreur ; contrat partagé xUnit / Vitest depuis U3). Prochain lot : U5 (sondes finales sur le HEAD
livré : critères 2, 3 et 5 ; clôture de U).

### 8.11 Réalisé par U4c (badge masqué, DEB-Q298)

| Fichier | Contenu |
| --- | --- |
| `features/dialogue/vue.ts` | `PRIORITE_AFFICHEE = false` ; `badgePrioriteAffiche(fiche, affichee = PRIORITE_AFFICHEE)` (pure) : le badge de `badgePriorite` si l'affichage est ouvert, sinon aucun ; `badgePriorite` gardé tel quel |
| `features/dialogue/PageParties.ts` (coquille) | `pastillesPriorite` lit `badgePrioriteAffiche` : aucun badge tant que l'affichage est masqué |
| `tests/priorite.test.ts` | +7 cas : affichage fermé, aucun badge pour les cinq priorités par défaut, badge de `badgePriorite` affichage ouvert, demande sans badge dans les deux cas |

Code serveur et contrat de l'API inchangés (1595 tests xUnit attendus). Vérifié chez l'assistant (réplique, Node 22) :
Vitest **725** sur 725, 21 fichiers ; `tsc -b` sans erreur ; mutations sur copie jetable, **2 sur 2** : **MF108**
(affichage ouvert) 6 échecs, **MF109** (constante ignorée) 5 ; banc Chromium (`rendreJauge` et `main.scss`, fiche
d'incident de référence P2, thèmes clair et sombre) : badges du statut et de la catégorie seuls, console sans erreur.
NON vérifié : Edge sous IIS (sur le poste : fiche d'incident sans badge, onglet Réseau inchangé).

### 8.12 Mesures de U5 à U6b (12/12 au 17/12/2026)

Sondes hors dépôt (`C:\Dev\Sondes\Demonstrateur\U`, lot U5b) : Pester 105 sur 105 (3.4.0 et 4.10.1), 187 sur 187 avec
les tests de U1 ; mutations MU10 à MU25, 16 sur 16, témoin 0 échec. Chaque campagne : 25 cas × 3 passes, base neuve.

| Campagne | HEAD | Base | Rapports (`Rapports\`) | Résultat |
| --- | --- | --- | --- | --- |
| Classement U (critère 2) | `057c59e` | — | `rapport-classementU-20261212-212305` | nature 60 / 60, aucune demande qualifiée, catégorie 72 / 75 : **CONFORME** |
| Parcours U5b | `057c59e` | `sonde-U5b.db` | `parcoursU-20261214-165608`, `-171004`, `-184415`, `-20261215-223619` | 57 / 60 (95 %), 0 faux, **3 inventés (U-I18)** : NON CONFORMES |
| Parcours U6 | `4bb5536` | `sonde-U6.db` | passe 1 interrompue après U-I19 | U-I18 encore P4, 1 inventé |
| Parcours U6b (critère 3) | `c014021` | `sonde-U6b.db` | `parcoursU-20261217-104021`, `-153502`, `-185616` | **60 / 60 (100 %)**, 0 faux, 0 inventé, aucune sous-estimation, aucun tour en plus : **CONFORMES** |

- U-I18 (« Ma messagerie affiche un message d'erreur à chaque démarrage. ») : à la question « Travail bloqué », réponse
  « Je ne sais pas, parfois les courriels arrivent, parfois non. » ; relevé « bloque = non », P4 au lieu de « à
  qualifier » aux trois passes de U5b (fiche `01a27bb1-9620-7c66-8d40-dc83dbed4c94`, 15/12 21:53:08 UTC). Fait inventé
  déduit des compteurs (2 justes, 1 inventé, 0 omis) : le rapport ne nomme pas le fait fautif.
- U6 (garde au tour de la question) : au tour de la sécurité, l'IA relit tout le dialogue et relève de nouveau « bloque =
  non » ; U6b relit toutes les paires question → réponse à chaque tour (DEB-Q323).
- U6b : U-I18 « à qualifier », 5 tours, contournement non demandé, sécurité demandée, aux trois passes ; aucun autre cas
  changé (réplique `U6\verification\replique_u6.py` : 74 réponses de faits du jeu, seules U-I18 et U-I19 incertaines,
  0 écart) ; faits justes 186 (187 en U5b : `bloque` d'U-I16 relevé à une passe sur trois, sans lien avec la garde).
- Faits omis sans effet sur le verdict, inchangés : `securite` pour U-I01, I02, I05, I09, I11 ; `bloque` pour U-I03,
  U-I16 ; `contournement` pour U-I04 (DEB-Q285 : seuls les faits nécessaires sont demandés).
- Tests au HEAD `c014021` : Domain 648, Application 256, Infrastructure 395, Web 391, Architecture 57 (**1747**), 0
  échec ; couverture 3928 / 3928 lignes, 1683 / 1683 branches. Lots appliqués par `git apply` (patchs hors dépôt
  `U6\U6.patch`, `U6b\U6b.patch`), non par `Appliquer-Lot`.
- Incidents de mesure : `HttpRequestException` (`Sonde-Http.ps1:73`) les 14/12 et 16–17/12, précédée de durées en hausse
  et d'un 503 : client VPN resté actif même arrêté, désinstallé le 17/12 ; aucune coupure depuis. `Lancer-TestsUnitaires`
  a d'abord exécuté des binaires Release périmés (Domain 606, Application 249 au lieu de 648, 254) : il ne compile pas.
- Critère 5 (17/12/2026) : `LOT U6c APPLIQUÉ` (3 fichiers relus à l'octet), commit `7cfd486` ; `npm test` **774** sur
  774, 22 fichiers ; `Publier-Branche -Confirmer` : `74dc377..7cfd486` (U6, HY4, U6b, U6c) ; `Sauvegarder-Depots` :
  Demonstrateur à `7cfd4868702b`, `ok`.

**U clos le 17/12/2026**, critères du §8.3 tenus : 1 (U2, §8.8), 2 (classement U, ci-dessus), 3 (U6b, ci-dessus), 4 (U4,
§8.10 ; badge masqué ensuite, DEB-Q298), 5 (ci-dessus). Dernier chantier de la V3 : contrôle de clôture au §6.

## 9. Chantier Y — login Windows du testeur

Ouvert le 06/12/2026 (DEB-Q303 à DEB-Q309), pendant W3c. Objet : chaque fiche garde le login Windows de la personne qui
l'a créée, pour que les testeurs retrouvent leurs essais dans la liste ; le flux métier (agent, service et chef de
service FICTIFS, `X-Agent`) ne change pas. Placé après le §8 pour garder valides les renvois existants.

### 9.1 Constat à l'ouverture (code de W3c)

| Point | Aujourd'hui |
| --- | --- |
| Demandeur | agent choisi dans le référentiel fictif (`ReferentielOrganisationFictif`), reçu par l'en-tête `X-Agent` de `POST api/fiches` (`ServiceFiches.CreerBrouillon(identifiantAgent)`, `DecisionsFiches.CreerBrouillon`), stocké dans l'en-tête (`EnTete.Demandeur`) et la colonne `Demandeur` |
| Identité Windows | Negotiate dans `Program` ; demandée par les pages MVC seules (`RequireAuthorization`), affichée par le layout ; l'API est anonyme (DEB-Q166) : aucune route ne connaît l'utilisateur Windows |
| Tests | `UsineWeb` remplace Negotiate par `SchemaEssai` (utilisateur `ESSAI\agent.essai`, ou aucun) ; `UsineAnonyme`, `UsineNegotiate` (`AuthentificationTests`) |
| Stockage | JSON de la fiche v1 ; SQLite `user_version = 3` (X1) ; résumé de la liste lu des colonnes, sans désérialiser |
| Liste | `grille.ts` pur : six colonnes triables (`COLONNES` : N°, Intitulé, Demandeur, Créée le, Statut, Catégorie), puis Actions ; tri, filtres, état de l'onglet (DEB-Q277) |
| Sondes (hors dépôt) | `Sonde-Http.ps1` (T1) crée les fiches par `POST api/fiches` ; envoi de l'identité à vérifier dans le script (non joint à la session) |

### 9.2 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Serveur (DEB-Q306) : login posé à la création, jamais changé ; JSON `creePar` facultatif ; schéma 4 et migration 3 → 4 ; résumé avec `creePar` en dernier | tables de vérité ; base migrée = base neuve ; fiche antérieure lue sans login ; `liste-reference.json` figé par xUnit et lu par Vitest ; mutations détectées |
| 2 | API (DEB-Q305) : `POST api/fiches` sans identité → 401, rien de créé ; avec identité → `creePar` = login ; autres routes et `api/sante` anonymes ; sondes de T et U adaptées (`-UseDefaultCredentials`) | tests d'intégration (`SchemaEssai`, `UsineAnonyme`) ; mutations ; une création par la sonde adaptée contre `dotnet run` |
| 3 | Front (DEB-Q307) : colonne « Login Windows », tri, filtre ; aucune dépendance | Vitest, attendus par réplique indépendante ; mutations ; banc Chromium ; `package.json` et `package-lock.json` inchangés |
| 4 | Edge sous l'IIS local, après `Livrer-Executable` (copie de `fiches.db` avant) : nouvelle fiche avec le login, fiches antérieures « — » ; tri et filtre ; création sans invite | onglet Réseau : `POST fiches` en 201 (une négociation 401 préalable, si elle se produit, est relevée) ; aucun 404 ; console sans erreur |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

Sur le serveur (DEB-Q309) : vérifié dans le même passage que le critère 4 de W3c (une fiche créée porte le login du
testeur).

### 9.3 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| Y0 | Documents : ouverture, DEB-Q303 à DEB-Q309, ce §9 ; prompt de reprise, historique | `Appliquer-Lot Y0` vert, commité, publié, sauvegardé |
| Y1 | Serveur : en-tête de la fiche, `CreerBrouillon` avec le login, codec JSON, schéma 4 et migration, colonne écrite et relue, résumé, `POST api/fiches` authentifiée ; contrat de la liste (`liste-reference.json`, `lireResumes`) ; tests, mutations ; hors dépôt : sondes adaptées | critères 1 et 2 ; `Appliquer-Lot Y1` vert, couverture 100 / 100, `npm test` vert, commité |
| Y2 | Front : colonne « Login Windows » dans `grille.ts` et `PageListe.ts` ; tests Vitest, mutations, banc Chromium ; livraison sur l'IIS local | critères 3 et 4 ; « LIVRAISON RÉUSSIE » |
| Y3 | Documents : mesures, clôture de Y | critère 5 : Y clos. **Porté par W3f** (DEB-Q319, §9.7) ; nom Y3 non employé |

### 9.4 Risque relevé à l'ouverture

Sous IIS, l'identité vient de l'authentification Windows d'IIS (anonyme et Windows acceptés, DEB-Q167). Une requête
anonyme reçoit un 401 de négociation, que le navigateur rejoue avec l'identité ; un `POST` du front n'a jamais été
authentifié jusqu'ici (les pages, oui, sans invite, W2c). À mesurer au critère 4 ; un écart est l'objet d'un lot
correctif de Y.

### 9.5 Réalisé par Y1 (serveur, DEB-Q305, DEB-Q306)

| Couche | Fichiers |
| --- | --- |
| Domain | `Fiches/FicheBesoin.cs` : `EnTete.CreePar` (propriété `init`, `null` pour une fiche antérieure à Y ; constructions existantes inchangées) ; `Fiches/Fiche.cs` : `LoginCreateur` (PURE : absent ou blanc → `null`, espaces de bord retirés, valeur `DOMAINE\nom` gardée telle quelle) |
| Application | `DecisionsFiches.CreerBrouillon(id, agent, identifiantAgent, login, maintenant)` : login posé dans l'en-tête, sans lien avec l'agent fictif ; `ServiceFiches.CreerBrouillon(identifiantAgent, login, annulation)` ; `ResumeFiche.CreePar` en DERNIER, sans valeur par défaut |
| Infrastructure | `CodecFiche` : `enTete.creePar` facultatif, en dernier de l'en-tête, lu strictement (nul, nombre, objet → panne du stockage) ; `SchemaFiches` : `Version` 4, `ColonneCreePar`, `RemplissageCreePar` (`json_extract(Contenu, '$.enTete.creePar')`), `Migration3Vers4`, `Migration2Vers4`, `Migration1Vers4` (remplacent `Migration2Vers3`, `Migration1Vers3`), `Planifier` : 1, 2, 3 migrés, autre version → arrêt (« schémas 1 à 4 ») ; `Ecriture` (ON CONFLICT compris) et `Liste` avec `CreePar` ; `DepotFichesSqlite` : colonne écrite à chaque enregistrement, relue par `Lister` sans désérialiser |
| Web | `Api/Vues.cs` : `ResumeVue.CreePar` en dernier ; `Api/PointsFiches.cs` : `POST api/fiches` `.RequireAuthorization()`, login lu de `ClaimsPrincipal.Identity.Name`, jamais journalisé ; autres routes inchangées, anonymes ; `FicheVue` (API de la fiche) INCHANGÉE ; `Program.cs` : commentaire |
| Front (contrat) | `core/contrats.ts` : `ResumeVue.creePar` (texte ou `null`, champ EXIGÉ, lu par `lireResumes`) ; `liste-reference.json` : `"creePar":"ESSAI\\camille.martin"` puis `null` ; aucune colonne affichée avant Y2 |
| Tests xUnit | Domain `CreateurTests` (11) ; Application `DecisionsFichesTests` (+3, deux appels existants complétés), `ModelesTests` (+1), `ServiceFichesTests` (appels complétés, login relu) ; Infrastructure `CodecCreateurTests` (8), `SchemaFichesTests` (+2 : plan 3 → 4, migration 3 → 4 ; version, colonnes et messages portés à 4), `DepotFichesSqliteTests` (+1), `Essais` (`BaseTemporaire(3)`, `EcrireCommeAvantY1`) ; Web `PointsCreateurTests` (4 : login consigné et rendu par la liste seule, gardé après un tour, création anonyme 401 sans fiche, autres routes anonymes), `FicheVueTests` (liste de référence) |
| Tests Vitest | `contrats.test.ts` (référence avec `creePar`, +3 refus), `listeVue.test.ts`, `grille.test.ts` (constructeurs d'essai) |

Comptes ESTIMÉS (cas de théorie comptés un à un) : Domain 595 + 11 = **606**, Application 223 + 4 = **227**,
Infrastructure 384 + 11 = **395**, Web 380 + 4 = **384**, Architecture 39 : **total 1651** ; à mesurer par
`Appliquer-Lot Y1`.

Vérifié chez l'assistant : SQL rejoué en sqlite3 (base neuve au schéma 4 ; migrations 1, 2 et 3 → 4 : structure égale à
celle d'une base neuve, login recopié du contenu, NULL sans login ; écriture puis réécriture sans login par l'`ON
CONFLICT` ; plan de la liste par `IX_Fiches_CreeeLe` sans tri), contrôle mis en échec une fois (remplissage retiré) ;
front (réplique, `npm ci`, Node 22 au lieu de 26.13.1) : témoin 725 sur 725, après le lot **728** sur 728, 21 fichiers ;
`tsc -b` sans erreur ; `package.json` et `package-lock.json` inchangés ; mutations du front sur copie jetable, **2 sur 2** :
**MF110** (login jamais lu) 4 échecs, **MF111** (login lu sans contrôle) 3. NON vérifié : compilation C# et tests xUnit
(aucun SDK .NET chez l'assistant) ; script `Mutations-Y1.ps1` ni exécuté ni analysé (aucun PowerShell chez l'assistant).

Mutations du serveur (script hors dépôt `C:\Dev\Sondes\Demonstrateur\Y\Mutations-Y1.ps1`, clone jetable, après le commit) :
**M53** login non normalisé (Application), **M54** espaces de bord gardés (Domain), **M55** `creePar` jamais écrit au JSON
(Infrastructure), **M56** migration 3 → 4 sans remplissage (Infrastructure), **M57** `CreePar` non mis à jour par
`ON CONFLICT` (Infrastructure), **M58** colonne jamais relue par `Lister` (Infrastructure), **M59** `ResumeFiche.De` sans
login (Application), **M60** `ResumeVue.De` sans login (Web), **M61** création sans `RequireAuthorization` (Web). Attendu :
9 sur 9.

Sondes hors dépôt (critère 2, DEB-Q305) : `Sonde-Http.ps1` (T1), non joint à la session, n'est pas livré ; retouche à
faire sur le poste : l'appel qui crée une fiche (`POST …/api/fiches`, `Invoke-RestMethod` ou `Invoke-WebRequest`)
reçoit `-UseDefaultCredentials` ; preuve : une création par la sonde contre `dotnet run` rend 201 et la liste porte le
login du poste. Base de l'IIS local : copie de `fiches.db` avant la livraison de Y2 (schéma 4 refusé par une version
antérieure).

Mesures de Y1 (06/12/2026, `Appliquer-Lot Y1`, puis `Lancer-Couverture`) : tests verts ; « COUVERTURE NON CONFORME :
recul des branches : 99.88 % < base 100.00 % » ; rien de commité. Relevé fusionné des quatre rapports bruts (script hors
dépôt `Relever-Branches-b.ps1`, lecture seule ; la version a, qui ne fusionnait pas, donnait 338 faux positifs) : **1585
branches sur 1586**, une seule ligne partielle, `PointsFiches.cs:66` (3/4) : `utilisateur.Identity?.Name`, cas « sans
identité » jamais parcouru (impossible derrière `RequireAuthorization`). Écart entre 99,94 % (1585/1586) et le 99,88 %
du harnais non expliqué, sans effet sur la ligne visée. Lot **Y1b** : lecture extraite en fonction PURE
`PointsFiches.LoginDe(ClaimsPrincipal)` (nom de l'identité, `null` sans identité ou sans nom), testée par
`PointsCreateurTests` (+3 : sans identité, identité sans nom, nom rendu tel quel) ; tous les fichiers de Y1. Comptes
ESTIMÉS : Web 384 + 3 = **387**, **total 1654** ; Vitest 728 inchangé. Mutations : `Mutations-Y1.ps1` inchangé (M53 à M61,
textes d'origine présents une fois dans Y1b).

Mesures de Y1b (06/12/2026) : `Appliquer-Lot Y1b` puis `Lancer-Couverture` : « COUVERTURE CONFORME », commité (empreinte à
relever à l'ouverture suivante) ; `npm test` : **728** sur 728, 21 fichiers (la mesure de l'assistant) ;
`Mutations-Y1.ps1` (clone jetable) : « MUTATIONS : 9 detectee(s) sur 9 » (**M53 à M61**). Comptes xUnit détaillés non
transmis : 1654 ESTIMÉS, à constater par `Compter-Tests` à l'ouverture suivante.

Sondes (critère 2) : `C:\Dev\Sondes\Demonstrateur\T1\Sonde-Http.ps1` (hors dépôt, chargé par les sondes de T et de U) :
`New-ClientSonde` pose `UseDefaultCredentials` sur le gestionnaire du client SANS proxy (site local) seulement ; le client
qui passe par le proxy vers Albert ne remet jamais l'identité Windows. Les sondes passent par un `HttpClient` .NET, où
`-UseDefaultCredentials` d'`Invoke-RestMethod` ne s'applique pas (retouche décrite d'abord à tort sous cette forme).
Preuve contre `dotnet run` (profil `Localhost`), par les fonctions de la sonde (`New-ClientSonde -ParProxy $false`,
`Invoke-JsonSonde`), sans appel à Albert : `POST api/fiches` crée la fiche, `GET api/fiches` rend son `creePar` égal au
login du poste ; « SONDE ADAPTEE ». Premier essai en échec de connexion (site non lancé), sans lien avec le lot.
**Critères 1 et 2 de Y tenus.** Prochain lot : Y2 (colonne « Login Windows », banc Chromium, livraison sur l'IIS local
avec copie de `fiches.db` avant, critères 3 et 4).

### 9.6 Réalisé par Y2 (front : colonne « Login Windows », DEB-Q307)

Session `20261206-193725` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 297 entrées d'archive, égales aux
totaux de `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ; HEAD `cd9c0ce150d6` (Y1c), « ÉTAT :
conforme », 0 commit à publier, sauvegarde du jour sur HEAD ; `Compter-Tests` (Debug) : Domain 606, Application 227,
Infrastructure 395, Web 387, Architecture 39 : **1654 MESURÉS**, 0 échec (estimation de Y1b tenue).

| Fichier | Contenu |
| --- | --- |
| `features/liste/grille.ts` | colonne `creePar` (« Login Windows ») après Demandeur dans `COLONNES` ; champ texte `creePar` (`ChampTexte`, `Filtres`, `GRILLE_INITIALE`, `FILTRES`) ; `indexer` : clé de tri = login reçu, `null` sans login (toujours en fin, comme tout absent), clé de recherche normalisée une fois ; `appliquer` : « contient » par ET ; `depuisStockage` : login relu, absent d'un état stocké avant Y2 → vide (tri et autres filtres gardés) |
| `features/liste/vue.ts` | `LigneListe.creePar` : valeur complète telle que reçue (`DOMAINE\nom`), « — » pour une fiche antérieure à Y |
| `features/liste/PageListe.ts` (coquille) | cellule du login après Demandeur (`text-nowrap`) ; en-tête, filtre et tri viennent de `COLONNES` et `FILTRES` ; aucune requête de plus |
| `tests/grille.test.ts` | logins dans les résumés d'essai (deux égaux : stabilité ; deux absents) ; +12 cas : texte gardé, tri dans les deux sens, huit filtres (casse, accents, barre du domaine, espaces, absent jamais retenu, ET avec Demandeur), filtre et tri combinés, référence partagée, état stocké avant Y2 ; colonnes, état initial, stockage et valeurs des filtres avec le login |
| `tests/listeVue.test.ts` | référence partagée avec le login ; +3 cas (login complet, accents gardés, « — ») |

Code serveur et contrats inchangés (1654 tests xUnit attendus ; couverture du serveur inchangée).

Vérifié chez l'assistant (réplique de ClientApp sous un dossier `Web` portant `Views`, `npm ci`, Node 22 au lieu de
26.13.1, `engine-strict` levé pour la réplique seule) : témoin avant le lot, Vitest 728 sur 728 (la mesure de Y1b) ;
après : **743** sur 743, 21 fichiers ; `tsc -b` sans erreur ; `vite build` : `PageListe` 13,08 Ko (4,73 Ko gzip ;
12,79 Ko à X2d), `main` 12,45 Ko ; `package.json` et `package-lock.json` inchangés. Ordres et filtres attendus calculés
par une réplique Python hors dépôt (`verification\replique_y2.py` : accents retirés, minuscules, absents en fin, égalités
par rang), jamais recopiés de la sortie du code. Mutations sur copie jetable, **6 sur 6** : **MF112** (login hors du
filtre) 10 échecs, **MF113** (login absent trié comme une chaîne vide) 2, **MF114** (recherche sans normaliser) 5,
**MF115** (login non relu du stockage) 1, **MF116** (colonne absente) 3, **MF117** (fiche antérieure affichée vide) 2.
**Banc Chromium** (hors dépôt : build de Y2 sous `/Demonstrateur/`, API imitée, quatre fiches dont une sans login) :
**12 constats sur 12** : en-tête après Demandeur ; état stocké avant Y2 relu (tri Demandeur gardé) ; login complet et
« — » ; tri croissant puis décroissant au clavier, `aria-sort`, absente en fin ; filtre « ELODIE » → « 1 fiche sur 4 » ;
aucune requête au tri ni au filtre ; F5 garde filtre et tri ; message sans ligne ; « Réinitialiser » vide le champ ; un
`GET api/fiches` par affichage ; console sans erreur. Témoin : le même banc sur le build d'avant Y2 échoue (colonne
introuvable). Erreurs de l'assistant dans le banc, corrigées avant la mesure : ordre attendu du tri Demandeur mal écrit,
agent imité sans `valideur`, premier chargement interrompu compté. NON vérifié : Edge sous IIS, création de fiche
authentifiée (§9.4, sur le poste).

Critère 4 sur le poste, après le commit, la publication, la COPIE de `fiches.db` (migrée au schéma 4, refusé par une
version antérieure : DEB-Q306 ; `app_offline.htm`, comme X2) et `Livrer-Executable -Confirmer` (« LIVRAISON RÉUSSIE ») : Edge,
`https://localhost/Demonstrateur/`, dans l'entreprise ; « Nouvelle fiche » sans invite ; liste : la nouvelle fiche porte
le login du poste, les fiches antérieures « — » (en fin dans les deux sens) ; tri et filtre de la colonne ; onglet Réseau
(journal conservé, cache désactivé) : `POST fiches` en 201 (une négociation 401 préalable, si elle se produit, est
relevée), un `GET api/fiches` par affichage, aucun 404 ; console sans erreur. Mesures consignées par Y3 avec la clôture de
Y (critère 5).

Mesures de Y2 (07/12/2026) : `Appliquer-Lot Y2`, `Lancer-Couverture` : 1654 tests, 0 échec ; 3798/3798 lignes, 1636/1636
branches, « COUVERTURE CONFORME » ; commit `2a1e842` ; `npm test` : **743** sur 743, 21 fichiers (la mesure de
l'assistant) ; `Livrer-Executable -Confirmer` : « LIVRAISON RÉUSSIE », `0.1.0+2a1e842…` servie (`releases\0.1.0-2a1e842`) ;
base de l'IIS local copiée avant (schéma 3, intégrité « ok », 6 fiches ; relue chez l'assistant). Incident d'exploitation :
503 au premier tour, adresse du proxy du SERVEUR posée par erreur dans le fichier des secrets du poste ; sonde hors dépôt
`Albert\Sonder-Albert.ps1` : Albert disponible sous le compte du développeur (189 et 244 ms) ; adresse du poste remise
(relevée par `GetSystemWebProxy`, copiée sans affichage), site redémarré : tours en 200. Base remise à zéro
(`app_offline.htm`, base mise de côté), puis remise à la main pour le critère 4 : 10 fiches, 6 sans login.

| # (§9.2, critère 4, Firefox) | Résultat |
| --- | --- |
| 1 Liste | colonne après Demandeur, « — » sur les 6 fiches antérieures : ok |
| 2 Nouvelle fiche, tour avec Albert | sans invite ; réponse : ok |
| 3 `POST api/fiches` | statut non capturé (journal non conservé) ; tenu par son résultat : fiche créée avec le login, ce que seul un `POST` authentifié réussi produit (DEB-Q305) ; statut et négociation relevés sur le serveur |
| 4 Login | `CCRF\…` complet sur la nouvelle fiche : ok |
| 5 Tri | ▲ puis ▼, « — » en fin dans les deux sens ; cinq logins identiques : ordre stable, aucun changement visible (DEB-Q275, MF83) ; tri sur deux logins distincts : sur le serveur (un seul compte sur le poste) |
| 6, 7 Filtre, F5, « Réinitialiser » | ok |
| 8 Réseau, console | ok, sauf `PUT …/champs/application` en 405 : DEB-A21 |

**Critère 4 de Y tenu sur l'IIS local**, sous les deux réserves des points 3 et 5, levées sur le serveur (DEB-Q309).

### 9.7 Clôture de Y (W3f, 12/12/2026)

| # | Critère (§9.2) | Preuve |
| --- | --- | --- |
| 1 | Serveur : login posé à la création, JSON `creePar`, schéma 4, résumé | Y1b : M53 à M61 9 sur 9, couverture 100 / 100 (§9.5) |
| 2 | API : `POST api/fiches` authentifiée, autres routes anonymes ; sondes adaptées | Y1b ; « SONDE ADAPTEE » contre `dotnet run` (§9.5) |
| 3 | Front : colonne « Login Windows », tri, filtre ; aucune dépendance | Y2 : Vitest 743, MF112 à MF117 6 sur 6, banc Chromium 12 sur 12 (§9.6) |
| 4 | Navigateur : fiche avec le login, « — » pour les antérieures, tri et filtre | IIS local (§9.6) ; réserves des points 3 (`POST` en 201) et 5 (tri sur deux logins) levées sur le serveur par la déclaration du développeur (DEB-Q319) |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; publié, sauvegardé | 1672 MESURÉS à `9980f3cbfdb9` (§3.13) |

**Y clos le 12/12/2026.** Reste à la V3 : U5 (critères 2, 3 et 5 de U, §8.3), puis le contrôle de clôture (§6) ;
chantier Z ouvert par Z0 (DEB-Q315, §10), joué avant U5.

## 10. Chantier Z — temps de réponse de l'IA

Ouvert le 12/12/2026 (DEB-Q315 à DEB-Q318), après la clôture de W et de Y (§3.13, §9.7), avant U5. Objet : chaque
réponse de l'assistant porte, dans sa bulle (la carte de la réponse), le temps mis par l'IA pour répondre au message de
l'agent (Albert avec le profil `Albert`), en direct et au rechargement de la fiche. Placé après le §9 pour garder valides
les renvois existants.

### 10.1 Constat à l'ouverture (code de `e379ed3`)

| Point | Aujourd'hui |
| --- | --- |
| Mesure | `ServiceFiches.EnvoyerMessage` relève `debut` (`TimeProvider`) après la lecture de la fiche et de l'historique, AVANT le classement (premier message, nouveaux essais compris, K) et l'appel de réponse ; `fin` APRÈS la réponse, ou après l'arrêt du triage ; `DecisionsFiches.Echanges` pose `debut` sur l'échange de l'agent et `fin` sur celui de l'application |
| Stockage | table `Echanges` (`Rang`, `Auteur`, `Le` en ticks UTC) : les deux instants de chaque tour sont déjà conservés, fiches antérieures comprises ; rien n'est écrit pour un tour refusé ou en panne (503) |
| Contrats | `EchangeVue(auteur, texte, le)` dans `historique` de la consultation ; `TourVue(message, horsPerimetre, ecartees, fiche)` ; `TourDialogue` sans durée ; front : `lireEchange`, `lireTour` (champs exigés) ; références `consultation-reference.json`, `tour-reference.json` |
| Bulle | `PageParties.rendreConversation` : « Assistant », texte, note hors périmètre, note `noteEcartees` (`small text-body-secondary`) ; `LigneDialogue` construite par `etat.ts` depuis la consultation (rechargement) et depuis le tour (direct) |

### 10.2 Principe (DEB-Q316 à DEB-Q318)

- **Durée d'un tour** : `fin − debut` de la paire (échange de l'agent, échange de l'application qui le suit), en
  millisecondes entières tronquées ; elle couvre tous les appels à l'IA du tour (classement, nouveaux essais, réponse)
  et les décisions pures, négligeables ; un tour arrêté par le triage ne compte que le classement. Une seule fonction
  PURE de l'Application sert au tour joué (`TourDialogue`) et à l'historique (consultation). `null` : échange de
  l'agent ; réponse sans échange de l'agent juste avant ; écart négatif (horloge recalée pendant le tour).
- **Contrat** : `dureeMs` (entier ou `null`) en DERNIER de `EchangeVue` et de `TourVue` ; champ exigé par `lireEchange`
  et `lireTour` ; références partagées mises à jour dans le même lot.
- **Affichage** : « Réponse en 4,2 s » sous la réponse, à la suite des notes existantes, même style ; une décimale,
  virgule française, arrondi au dixième le plus proche ; aucun seuil ; fonction pure `noteDuree` (front), aucune règle
  métier dans le front (DEB-Q50).
- **Inchangés** : schéma SQLite 4, JSON de la fiche v1, requêtes (aucune de plus), appels à Albert et quota.

### 10.3 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Serveur : durée pure ; `TourDialogue`, `EchangeVue`, `TourVue` | tables de vérité (paire, tour arrêté, réponse orpheline, écart négatif, troncature, historique de plusieurs tours, fiche antérieure à Z lue avec ses durées) ; attendus par réplique indépendante ; mutations détectées |
| 2 | Contrat partagé : `dureeMs` en dernier | `consultation-reference.json` et `tour-reference.json` figés par xUnit et lus par Vitest ; `dureeMs` mal formé refusé (Vitest) |
| 3 | Front : note de la bulle | Vitest (`noteDuree` : arrondi, virgule, `null`) ; attendus par réplique ; mutations ; banc Chromium (direct et rechargement) ; `package.json` et `package-lock.json` inchangés |
| 4 | Au navigateur (Edge), sur l'IIS local après `Livrer-Executable`, dans l'entreprise (tours avec Albert) : note sous chaque réponse, durée un peu inférieure à celle de `messages` dans l'onglet Réseau (lecture, écriture et réseau hors mesure) ; mêmes durées après F5 ; fiche antérieure à Z : durées affichées | onglet Réseau : aucune requête de plus, aucun 404 ; console sans erreur |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

Le serveur de développement reçoit Z par les pipelines (DEB-Q310), hors du critère, comme X et U.

### 10.4 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| Z0 | Documents : ouverture, DEB-Q315 à DEB-Q318 tranchées, ce §10 ; prompt de reprise, historique | `Appliquer-Lot Z0` vert, commité, publié, sauvegardé |
| Z1 | Code : fonction pure de la durée, `TourDialogue`, `EchangeVue`, `TourVue`, références partagées ; front : `lireEchange`, `lireTour`, `LigneDialogue`, `noteDuree`, bulle ; tests xUnit et Vitest, mutations, banc Chromium ; livraison sur l'IIS local | critères 1 à 4 ; `Appliquer-Lot Z1` vert, couverture 100 / 100, `npm test` vert, commité, publié, sauvegardé ; M65 à M72 détectées (`Mutations-Z1.ps1`) ; « LIVRAISON RÉUSSIE » ; mesures consignées par Z2 (§10.5) |
| Z2 | Documents : mesures de Z1, clôture de Z | critère 5 : Z clos |

### 10.5 Réalisé par Z1 (code, DEB-Q316 à DEB-Q318)

Session `20261212-160530` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 302 entrées d'archive, égales aux
totaux de `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ; HEAD `c4d081b22579` (Z0) ; « ÉTAT :
1 point(s) d'ATTENTION » : sauvegarde sur `e379ed354ddf`, Z0 non sauvegardé ; `Compter-Tests` (Debug) : **1672
MESURÉS**, 0 échec.

| Couche | Fichiers |
| --- | --- |
| Application | `Fiches/DureesTour.cs` (nouveau, PUR) : `Entre(debut, fin)` (millisecondes tronquées, `null` si négatif), `De(echanges, rang)` (réponse qui suit IMMÉDIATEMENT un échange de l'agent, sinon `null`), `DesEchanges` (une passe) ; `Modeles.cs` : `TourDialogue.DureeMs` en DERNIER, sans valeur par défaut ; `DecisionsFiches` : `ConclureTour` et `Arreter` posent la durée de leurs deux échanges par `DureesTour.De` (`Signaler` la garde) ; `ServiceFiches` inchangé (`debut` déjà lu avant le classement) |
| Web | `Api/Vues.cs` : `EchangeVue.DureeMs` en dernier et `EchangeVue.De(historique)` (durées de l'Application) ; `TourVue.DureeMs` en dernier ; consultation ET export des cas de sonde (`CasVue.Dialogue`, même record : `dureeMs` en plus dans chaque échange du fichier des cas, lu par les sondes qui ne relèvent que `auteur` et `texte`) |
| Front | `core/contrats.ts` : `dureeMs` exigé par `lireEchange` et `lireTour`, entier positif ou nul, ou `null` ; `features/dialogue/etat.ts` : `LigneDialogue.dureeMs` (consultation : du serveur ; tour : `null` pour l'agent, celle du tour pour la réponse) ; `vue.ts` : `noteDuree` (PURE, dixièmes en entiers, moitié vers le haut, virgule) ; `PageParties.ts` (coquille) : note après celle des propositions écartées, même classe `small text-body-secondary mt-1` |
| Références | `consultation-reference.json` (`dureeMs` `null` puis 1000), `tour-reference.json` (4167 : « Réponse en 4,2 s ») ; écrites par une réplique Python hors dépôt (`references_z1.py` : durées recalculées des instants du fichier, le reste gardé à l'octet ; contrôle mis en échec une fois sur une découpe fautive) |
| Tests xUnit | Application `DureesTourTests` (22 : écart tronqué, négatif, décalage horaire ; neuf historiques ; tour conclu, horloge recalée, signalé ; coquille : classement 2,5 s et réponse 1666,7 ms → 4166, arrêt par le triage → 2500, deux tours) ; `TriageTourTests` (attendu de l'arrêt : 3000) ; Web `DureeVueTests` (4 : historique, consultation = export des cas, tour, contrat par l'API : `dureeMs` en dernier, même valeur en direct et relue) ; `FicheVueTests` (références, projections) |
| Tests Vitest | `duree.test.ts` (nouveau, 30 : 17 mises en forme, sans durée, références, ordre des champs, 3 valeurs acceptées, 7 refus) ; `dialogueEtat.test.ts` (+1 : tour sans durée ; lignes avec `dureeMs`) ; `contrats.test.ts`, `dialogueEcran.test.ts` (champ ajouté) |

Comptes ESTIMÉS (cas de théorie comptés un à un) : Domain 606, Application 227 + 22 = **249**, Infrastructure 395, Web
387 + 4 = **391**, Architecture 57 : **total 1698** ; Vitest **774**, 22 fichiers.

Vérifié chez l'assistant : attendus (durées, mises en forme) par une réplique Python hors dépôt (`replique_z1.py` : paires
consécutives, ticks entiers, `divmod`) ; front (réplique de ClientApp, `npm ci`, Node 22 au lieu de 26.13.1,
`engine-strict` levé pour la réplique seule) : témoin 743 sur 743, après le lot **774** sur 774, 22 fichiers ; `tsc -b`
sans erreur ; `vite build` : `PageParties` 13,01 Ko (4,83 Ko gzip ; 12,76 Ko à U4), `main` 12,64 Ko ; `package.json` et
`package-lock.json` inchangés. Mutations du front sur copie jetable (témoin 774 exigé), **7 sur 7** : **MF118** (arrondi
vers le bas) 9 échecs, **MF119** (point décimal) 18, **MF120** (durée négative acceptée) 2, **MF121** (`dureeMs` du tour
jamais lu) 9, **MF122** (réponse en direct sans durée) 1, **MF123** (historique sans durée) 1, **MF124** (champ absent
accepté) 2. **Banc Chromium** (hors dépôt : build de Z1 sous `/Demonstrateur/`, API imitée ; maquettes « Écran
partagé » et « Par étapes ») : **12 constats sur 12** chacune : réponse relue « Réponse en 4,2 s », réponse orpheline
et agent sans note, tour joué : une seule requête (le `POST`), note « Réponse en 2,5 s » (2450 ms) après celle des
propositions écartées, même classe, couleur et taille ; après rechargement, mêmes durées, mêmes requêtes de l'API
qu'avant Z (agents, fiche, catégories) ; aucun 404 ; console sans erreur. Témoin : le même banc sur le build d'avant Z1
échoue (8 sur 12 : aucune note). NON vérifié : compilation C# et tests xUnit (aucun SDK .NET chez l'assistant) ; script
`Mutations-Z1.ps1` ni analysé ni exécuté (aucun PowerShell chez l'assistant).

Mutations du serveur (script hors dépôt `C:\Dev\Sondes\Demonstrateur\Z\Mutations-Z1.ps1`, clone jetable, après le
commit ; témoins Application et Web exigés verts) : **M65** durée arrondie au lieu de tronquée, **M66** écart négatif
rendu, **M67** réponse orpheline mesurée, **M68** tour conclu sans durée, **M69** tour arrêté sans durée, **M72** début
lu après le classement (Application) ; **M70** historique sans durées, **M71** tour rendu sans durée (Web). Attendu :
8 sur 8.

Critère 4 sur le poste, après le commit, la publication et `Livrer-Executable -Confirmer` (« LIVRAISON RÉUSSIE ») : Edge,
`https://localhost/Demonstrateur/`, dans l'entreprise ; une fiche antérieure à Z rouverte : « Réponse en … s » sous
chaque réponse de l'assistant qui suit un message de l'agent ; une nouvelle fiche, trois tours avec Albert : la note
sous chaque réponse, durée un peu inférieure à celle de `messages` dans l'onglet Réseau ; F5 : mêmes durées ; onglet
Réseau (journal conservé, cache désactivé) : aucune requête de plus qu'avant Z, aucun 404 ; console sans erreur.

### 10.6 Mesures de Z1 et clôture de Z (Z2, 12/12/2026)

| Étape | Mesure sur le poste |
| --- | --- |
| `Sauvegarder-Depots` | 4 dépôts `ok` ; Demonstrateur à `d8dad5ba8812` (Z1, déjà commité : voir la dernière ligne) |
| `Appliquer-Lot Z1` (Release) | 21 fichiers écrits et relus ; Domain 606, Application **249**, Infrastructure 395, Web **391**, Architecture 57 : **1698 MESURÉS**, 0 échec (estimation tenue au test près) |
| `Lancer-Couverture` | lignes 3829/3829, branches 1642/1642, « COUVERTURE CONFORME » |
| `npm test` | **774** sur 774, 22 fichiers (la mesure de l'assistant) |
| `Mutations-Z1.ps1` (clone jetable) | témoins Application 249 et Web 391 verts ; M65 6 échecs, M66 4, M67 1, M68 4, M69 2, M72 3, M70 5, M71 3 : « MUTATIONS : 8 detectee(s) sur 8 » |
| Publication, livraison | commit `d8dad5b` publié (`origin/main`) ; `api/sante` : `0.1.0+d8dad5ba8812…`, démarrage 15:25:21 UTC |
| Critère 4 (Edge, IIS local, tours avec Albert) | fiche antérieure à Z avec ses durées ; trois tours, note sous chaque réponse, durée en deçà de celle de `messages` ; mêmes durées après F5 ; aucune requête de plus, aucun 404, console sans erreur : « ok » (développeur), sans valeur relevée |

La séquence de la session a été jouée une seconde fois après le commit et la livraison de Z1 : fichiers récrits
identiques (« nothing to commit »), branche à jour, livraison refusée sans rien faire (HAR-Q40 : `d8dad5b` déjà livré),
conduites attendues.

**Z clos le 12/12/2026**, critères du §10.3 tenus :

| # | Critère | Preuve |
| --- | --- | --- |
| 1 | Serveur : durée pure, `TourDialogue`, `EchangeVue`, `TourVue` | `DureesTourTests`, `DureeVueTests` ; attendus par réplique ; M65 à M72 8 sur 8 |
| 2 | Contrat partagé : `dureeMs` en dernier | références figées par xUnit et lues par Vitest ; refus Vitest ; MF120, MF121, MF124 |
| 3 | Front : note de la bulle | Vitest 774 ; MF118 à MF124 7 sur 7 ; banc Chromium 12 sur 12 (deux maquettes) ; paquets inchangés |
| 4 | Au navigateur, sur l'IIS local | déclaration du développeur (« ok »), ci-dessus |
| 5 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; publié, sauvegardé | `d8dad5b` : 1698 MESURÉS, 100 / 100, 774 ; publié ; sauvegarde sur `d8dad5b` (avant Z2) |

Le serveur de développement recevra Z par les pipelines (DEB-Q310), hors du critère. Reste à la V3 : U5 (critères 2, 3
et 5 de U, §8.3), puis le contrôle de clôture (§6).
