# Prompt de reprise — Demonstrateur

> Mis à jour le 20/12/2026 par le lot GR2 (front du chantier GR). Règles génériques : harnais central,
> `regles\regles-de-travail.md` (v6) ; modèle de projet : `regles\harnais-modele-generique.md` (v2.1) ; front :
> `regles\gabarit-frontend-vite-aspnet.md` ; outillage : `C:\Dev\Harnais\docs\specification-harnais-central.md` (fait foi).
> Historique détaillé : `docs/historique-Demonstrateur.md` (non envoyé par défaut). Documents hors dépôt dont dépend ce
> prompt (DEB-D2, tenu par le développeur, joint aux sessions qui en ont besoin) : cahier des charges
> `Expression_de_besoin_demonstrateur_IA_SICCRF.docx` (cadrage, novembre 2026) ; sonde K4 et son rapport
> (`C:\Dev\Sondes\Demonstrateur\K4\`, plan-v4 §3.2) ; sonde HP0 et ses rapports (`…\HP0\`, plan-v4 §7.3) ; sonde GR0 (`…\GR0\`, plan-v4 §9.3). Le modèle `FEB.docx` est versionné depuis I2, nettoyé (DEB-Q9, DEB-Q33).

## ▶ ÉTAT AU 20/12/2026 (V4 OUVERTE ; GR : FRONT LIVRÉ PAR GR2) — À LIRE D'ABORD

Ce bloc décrit l'état APRÈS le commit du lot qui l'écrit (GR2) : la session qui le reçoit trouve GR2 à HEAD.

**Où on en est** : V1 à V3 closes ; V4 ouverte (`specifications/plan-v4.md` v4.13) ; K, HP, TC clos. **GR** (DEB-Q358,
DEB-Q360 à DEB-Q368 ; plan-v4 §9) : critères 1 à 3 tenus (GR1 `0af35e6` : 2068 tests MESURÉS, M117 à M128 12 sur 12,
§9.8) ; GR2 : panneau « Graphiques » de la page Liste, Vitest 980 (mesuré chez l'assistant), MF159 à MF185 27 sur 27,
banc 8 sur 8 (§9.9).
**Prochaine action** : sorties de GR2 (ligne enchaînée, `npm test`, `Livrer-Executable`), puis GR3 : sonde GR0 rejouée
(« CONFORME »), Edge, comptes de couverture (critère 6), clôture de GR, contrôle de clôture de la V4 (plan-v4 §6).
**Ouverture de la session suivante** (site arrêté), SANS `-AvecHarnais` :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Ouvrir-Session -BrancheAttendue main
    # attendu : « SESSION PRÉPARÉE : 8 pièce(s) dans C:\Dev\Sessions\Demonstrateur\<horodatage> » ; joindre ces 8
    # pièces ; donner ce compte.

**Décisions récentes** : DEB-Q360 à DEB-Q368 (GR, plan-v4 §4) ; DEB-Q358 (GR dans la V4) ; DEB-Q351 à DEB-Q357, DEB-Q359 (TC) ; DEB-Q341 à DEB-Q350 (HP, K6b) ;
DEB-Q325 à DEB-Q340 (V4, K) ; harnais : HAR-Q47.
**Anomalies ouvertes** : reliquat DEB-A7, DEB-A13, DEB-A15, DEB-A27. Hygiène : DEB-HY3 (§6).
**Questions ouvertes** : DEB-Q312 ; DEB-Q128 ; DEB-Q109, DEB-Q111.

## §0. Protocole (propre au projet)

| Emplacement | Valeur |
| --- | --- |
| Racine | `C:\Dev\Demonstrateur` ; solution `ExpressionBesoin/ExpressionBesoin.slnx` |
| Configuration | `harnais.config.psd1` (dépôt « Demonstrateur », type `Projet`, `HarnaisMinimal` 1.10.0, section `Livraison` depuis W2) ; `Session.Documents` : ce prompt et plan-v4 (DEB-Q325 ; plans V1 à V3 figés, lus dans l'archive) |
| Projets de tests | `ExpressionBesoin/tests/ExpressionBesoin.{Domain,Application,Infrastructure,Web,Architecture}.Tests` (tous dans `Lot.TestsUnitaires`) |
| Couverture | `ExpressionBesoin/coverage-baseline.json` (100 / 100 depuis `a73cb7e`), `coverage-dette.txt` (vide) ; mesurés : Domain, Application, Infrastructure, Web |
| Outils | SDK 10.0.404 bloqué par `global.json` à la racine (`rollForward: disable`, DEB-Q47, DEB-A2 ; version : DEB-Q313) ; garde `VerifierSdk` ; .NET 11 installé, non utilisé ; dotnet-coverage 18.12.0, ReportGenerator 5.6.0 |
| Paquets | `nuget.config` : nuget.org seul (DEB-Q11) ; versions centralisées (`Directory.Packages.props`) |
| Tests du front | `ExpressionBesoin/src/ExpressionBesoin.Web/ClientApp/tests` (Vitest 5, 25 fichiers) ; contrats `tests/contrats/*-reference.json` |
| Front | Node.js 26.13.1 LTS au poste (DEB-D7 ; 24 accepté, DEB-Q314) ; `node_modules` versionné (DEB-D6), Windows x64 ; `npm ci` seulement s'il manque |
| Données | fictives ; SQLite hors dépôt, `Fiches:Base` par environnement (DEB-Q54, DEB-Q55) : poste `C:\Dev\Demonstrateur-data\fiches.db` ; IIS local (W) `C:\Dev\Demonstrateur-data-iis\fiches.db` par variable du pool (DEB-Q261) ; serveurs `D:\Donnees\…` (à confirmer) ; variable `Fiches__Base` prioritaire |
| Dépôt distant | `https://github.com/falyanak/Demonstrateur.git`, **public**, `main` ; publication par le développeur (`Publier-Branche -Confirmer`, seule depuis OT12, harnais v1.11.0, HAR-Q47 ; en cas d'échec, la ligne de DEB-D9, §3) |
| Identifiants | `DEB-D…`, `DEB-A…`, `DEB-Q…`, `DEB-HY…` ; pris : DEB-D1 à DEB-D9, DEB-Q1 à DEB-Q368, DEB-A1 à DEB-A27 (ouvertes : A7, A13, A15, A27), DEB-HY1 à DEB-HY3 ; mutations M1 à M128, MF1 à MF185 (MF159 à MF185 : GR2), MU1 à MU25 (sondes de U), MH1 à MH16 (sondes HP0, HP0b), MG1 à MG18 (sonde GR0) ; M95 à M105 (HP2), M106 à M116 (TC1), M117 à M128 (GR1) ; lettres prises : P, B, I, F, L, A, S, R, HY, E, T, G ; V3 : W (W0 à W3s, W3f), X (X0 à X2d, X2b), U (U0 à U6d ; U5, U5b hors dépôt), Y (Y0 à Y2 ; Y3 porté par W3f), Z (Z0 à Z2), HY4 ; K (K0 à K3b en V2 ; repris en V4 : K4 à K7, clos) ; HP (HP0 à HP3, clos ; DEB-Q341 ; ≠ cas « HP-01 » de la V2) ; TC (TC0 à TC3, TC1b, TC1c ; clos ; DEB-Q352) ; GR (GR0 à GR2 ; DEB-Q358) ; K6b hors documents (DEB-Q346) ; écartées : N, C, D, M, V, Q, J, O, H ; « A9 » évité (DEB-Q163) ; détail des lots : historique |

Ligne enchaînée du projet (zip portant `DEPOT.txt` = « Demonstrateur ») ; couverture mesurée avant le commit (DEB-Q125 ;
site arrêté) ; un lot de documents seuls peut s'en passer :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Appliquer-Lot NOM; if ($?) { Lancer-Couverture; if ($?) { git add -A; git commit -m "NOM : …" } }

Livraison sur l'IIS local (W2, DEB-Q264 ; HEAD publié ; aperçu, puis la même ligne suivie de `-Confirmer`) ; preuve :
`https://localhost/Demonstrateur/api/sante`, journal `C:\inetpub\Demonstrateur\livraisons.json` ; essai du retour arrière
(W2b, DEB-Q269) : la même ligne suivie de `-EssaiRetourArriere`, puis de `-EssaiRetourArriere -Confirmer` :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Livrer-Executable

Lancer le site : `npm run dev` dans `ClientApp` (Vite, 5173) ET profil `Localhost` (`http://localhost:5080`) ; ouvrir
5080 ; contrôle : `GET api/sante`. Pour une sonde (API seule, Release, sans Vite ; arrêt par Ctrl+C) :

    Set-Location C:\Dev\Demonstrateur\ExpressionBesoin\src\ExpressionBesoin.Web; dotnet run -c Release --launch-profile Localhost
 IA : `IA:Profil` (A6) ; clé dans la variable nommée par le profil (`ALBERT_API_KEY`,
`ANTHROPIC_API_KEY`), jamais dans un fichier ; autre profil : `$env:IA__Profil = 'Scenarise'` avant `dotnet run`.
L'arrêter avant `Ouvrir-Session`, `Appliquer-Lot` ou `Compter-Tests` (MSB3027). Pages sous authentification Windows
(E5) : Edge sans invite ; Firefox demande le compte (DEB-A13). Jamais de variable MACHINE `Reseau__Proxy__…` sur le
poste : elle arrêterait le profil `Localhost` (DEB-Q251, DEB-Q261). Tests du front :

    Set-Location C:\Dev\Demonstrateur\ExpressionBesoin\src\ExpressionBesoin.Web\ClientApp; npm test

## §1. Objectif et état

Démonstrateur d'un assistant conversationnel qui aide un agent à rédiger la fiche d'expression de besoin d'une
demande adressée au service informatique (DEB-Q89), au clavier ou dictée (S1) ; décision du chef de service simulée ;
fiche validée produite en .docx au modèle FEB ; liste des fiches et de leur statut. Plans : V1
`specifications/plan-demonstrateur.md` (v1.35, figé) ; V2 `specifications/plan-v2.md` (v2.40, figé) ; V3
`specifications/plan-v3.md` (v3.52, figé) ; V4 `specifications/plan-v4.md` (v4.14, GR2).

| Chantier | Lots | État |
| --- | --- | --- |
| V1 : P, B, I, F, HY, L, A, S, R | P0a à R1b | **V1 close** (C5, R1b `5d21418`) ; plan v1 §7, historique |
| V2 : E, A (repris), T, K, G | E1 à E8b, A8 à A8d, T0 à T5b, K0 à K3b, G0 à G2b | **V2 close** le 04/12/2026 (contrôle de clôture, HEAD `0013f458b8ff`) ; plan-v2 §2 à §9 |
| V3 : W, X, Y, Z, U | W0 à W3f, X0 à X2b, Y0 à Y2, Z0 à Z2, U0 à U6d | **V3 close** le 17/12/2026 (contrôle de clôture, HEAD `7cfd486`, 1747 tests) ; plan-v3 §2 à §10 |
| K repris — quota et saturation d'Albert (V4) | K4 à K7 | **clos le 18/12/2026** (DEB-Q325 à DEB-Q340) ; K5 à K5c (serveur), K6 (front, `ea26cc3`), K6b (`3df719c`), K7 (documents) ; 1949 tests, Vitest 836, 100 / 100 ; plan-v4 §3.8 |
| HP — tours hors périmètre répétés (V4) | HP0 à HP3 | **clos le 19/12/2026** (DEB-Q341 à DEB-Q345, DEB-Q350) ; seuil 2 ; HP2 et HP2b (`18e87d4`) ; 2016 tests, 100 / 100, mutations 11 sur 11, navigateur ; plan-v4 §7.8 |
| TC — temps cumulé dans la liste (V4) | TC0 à TC3 | **clos le 19/12/2026** (DEB-Q352 à DEB-Q357, DEB-Q359) ; TC1 `7a58a59` (serveur), TC2 `792c83f` (front) ; 2041 tests, Vitest 902, 100 / 100, sonde 0 écart ; plan-v4 §8.10 |
| GR — graphiques de la liste (V4, dernier) | GR0 à GR2… | **ouvert le 19/12/2026** (DEB-Q358, DEB-Q360 à DEB-Q368) ; GR0 `ec54227` ; GR1 `0af35e6` (serveur, 2068 tests) ; GR2 (front) ; plan-v4 §9 |

Dernière mesure (session du 19/12/2026, HEAD `0af35e6`) : Domain 702, Application 316, Infrastructure 560, Web 433,
Architecture 57, **total 2068**, 0 échec ; couverture conforme au commit (comptes : GR3) ; Vitest **902** au poste (980
attendus après GR2).

## §2. Points ouverts

1. `DureesTour` (pure, Z) sert au tour, à l'historique et, depuis TC1, au temps cumulé de la liste (`TempsCumule`).
2. Sondes, jeu d'essai et rapports HORS DÉPÔT : `C:\Dev\Sondes\Demonstrateur\` (W2, U, T1, G2, K4, K5, HP0, TC0, GR0, `Cas\` ;
   détail : historique ; T1 cite à tort « DEB-Q238, DEB-Q239 », lire DEB-Q249, DEB-Q250) ; à rejouer à tout changement
   des consignes ou de la grille (`specifications/triage/`). Quota d'Albert : 500 requêtes par 24 heures
   glissantes (`Sonder-Classement.ps1 -Apercu`) ; une passe de classement et une de parcours (≈ 208) par fenêtre.
   Sauvegarde : `C:\Dev\Sauvegardes` encore « provisoire ».
3. Profil Claude essayé quand la clé et l'accord arrivent (DEB-Q107, DEB-Q129) ; DEB-Q128 à confirmer.
4. Harnais central : réserve d'OT12 levée le 06/12/2026 (publication par `Publier-Branche -Confirmer` seule), à
   inscrire par un lot du harnais ; OT2 (`TestsFront`, Vitest à la main en attendant) ; HAR-A7, HAR-A8 ; HAR-Q48 (« plus
   tard », détail : historique). Leçons (a) à (j) et (m) versées par OT14 ; restent à verser par un lot du harnais : (k) `Publier-Branche` dans
   l'entreprise : sans proxy, `github.com` non résolu (code 128), dépannage `git push origin main` (W3g) ; (l)
   `Livrer-Executable` : après la bascule de `current`, IIS garde la configuration de l'ANCIENNE cible ; relue en datant
   le `web.config` de la version précédente (W3g, plan-v3 §3.12) ; (n) Windows PowerShell 5.1 : corps d'un 503
   d'`Invoke-WebRequest` ABSENT de `ErrorDetails` (sonde HP0, 6 corps perdus) ; relu sur le flux de la réponse (HP0b) :
   l'annexe des règles dit le contraire, à corriger ; (o) banc : Chromium met en file deux GET identiques tant que les
   en-têtes du premier manquent, une API imitée envoie ses en-têtes d'abord pour tester l'ordre des réponses (GR2).

## §3. Décisions ACTÉES — ne pas rouvrir

Détail, date et justification : plan v1 §8 (DEB-Q1 à DEB-Q142), plan-v2 §4 (DEB-Q143 à DEB-Q255), plan-v3 §4.

| N° | Décision |
| --- | --- |
| DEB-Q360 à DEB-Q368 | (19/12/2026 ; plan-v4 §4, §9) GR : terminée = `Validee` ou `Refusee` ; brouillons = `Brouillon` ; toutes les fiches, filtres ignorés ; temps moyen de l'assistant des validées mesurées (moitié vers le haut, `null` sinon) ; repli PUR sur `Lister` ; `GET api/fiches/statistiques` (statuts, catégories avec libellé du serveur) ; tableaux HTML et barres CSS sans dépendance ; panneau repliable relu à chaque ouverture ; budget : liste + max(5 ms ; 20 %). |
| DEB-Q358, DEB-Q359 | (19/12/2026 ; plan-v4 §4) Chantier **GR** ajouté à la V4 après TC, dernier. Temps cumulé : une règle d'arrondi avec la bulle (`core/duree.ts`), « 1 min 00 s » dès 59 950 ms, « — » sans temps ; seuil en chiffres ASCII. |
| DEB-Q351 à DEB-Q357 | (19/12/2026 ; plan-v4 §4, §8) TC : somme des durées des bulles, `null` sans durée ; repli PUR `TempsCumule` ; `tempsCumuleMs` en dernier du résumé ; filtre « au moins N s » ; budget liste + max(5 ms ; 20 %). |
| DEB-Q346 à DEB-Q350 | (18/12/2026 ; plan-v4 §3.9, §4) K6b inscrit : DEB-Q347 délai de `/v1/limits` = délai du profil ; DEB-Q348 échec relu après 10 s ; DEB-Q349 corps illisible journalisé (statut, longueur) ; DEB-Q350 seuil = plus petit N qu'aucun légitime n'atteint (révise DEB-Q344) : 2. |
| DEB-Q341 à DEB-Q345 | (18/12/2026 ; plan-v4 §4, §7) Chantier HP : lettre HP ; tour hors périmètre marqué par `Dialogue.HorsPerimetre` en tête du message ENREGISTRÉ (aucun schéma changé) ; disjoncteur PUR (réponse fixe sans Albert si la suite finale de H atteint le seuil ou suit une réponse fixe ; le message après une réponse fixe toujours lu) ; seuil MESURÉ (rapports de U, sonde HP0) ; texte fixe du Domaine. |
| DEB-Q325 à DEB-Q340 | (17 et 18/12/2026 ; plan-v4 §4, §3) V4 et chantier K : échec d'appel à Albert classé par une fonction PURE (quota minute ou jour, saturé, réseau, autre) dans `GestionnaireLimiteDebit` ; 503 `{ code, message, delaiSecondes, remiseAZero }` à code par classe, brouillon intact ; reste du JOUR par `GET api/quota` (`/v1/limits` non compté, 1 par 60 s), alerte sous 10 %, échec → « indisponible » ; une session par dépôt (DEB-Q339) ; contournement d'Albert dans les secrets du poste hors de l'entreprise (DEB-Q340). |
| DEB-Q298 à DEB-Q324 (V3, extraits) | (plan-v3 §4) Badge « Priorité » masqué, priorité calculée (Q298) ; W et Y clos sur le serveur (Q319) ; `Hebergement:FichierSecrets` exception `masquage` commentée (Q320) ; parcours U : fait faux non conforme, 2 passes par 24 h, plafond référence + 3 (Q321, Q322, Q324) ; réponse incertaine → fait INCONNU (Q323). |
| DEB-Q310 à DEB-Q318 | (07 au 12/12/2026 ; plan-v3 §4, §10) Serveur de développement déployé par pipelines Azure DevOps (`ExpressionBesoin/pipelines/`, remote `azure`) conduits par le développeur, aucune valeur du serveur versionnée, base par `Fiches:Base` de `appsettings.Development.json` ; SDK 10.0.404 au poste, `rollForward: disable` ; Node 24 ou 26 ; chantier Z : durée d'un tour = `fin − debut` des échanges stockés, PURE, `dureeMs` en dernier de `EchangeVue`, `TourVue` (révisent DEB-Q256, DEB-Q47, DEB-D7). |
| DEB-Q295 à DEB-Q297 | (06/12/2026 ; plan-v3 §4, §8.9) Tour d'un incident : faits annoncés à l'IA, schéma `reponse_fiche_incident`, prompt d'une demande inchangé ; `qualification` facultative au JSON de la fiche, en dernier de `FicheVue` (`null` pour une demande). |
| DEB-Q303 à DEB-Q309 | (06/12/2026 ; plan-v3 §4, §9) Chantier Y : login Windows du CRÉATEUR lu par `POST api/fiches` seule authentifiée, `creePar` (JSON, schéma 4, dernier du résumé), colonne « Login Windows », jamais journalisé ; Serilog au reliquat. |
| DEB-Q299 à DEB-Q302 | (06/12/2026 ; plan-v3 §4, §3.11) Proxy et clé d'Albert d'un serveur dans un FICHIER DES SECRETS hors dépôt, hors des versions et de toute arborescence servie (`Hebergement:FichierSecrets`) ; variables prioritaires. |
| DEB-Q294 | (05/12/2026 ; plan-v3 §3.10) Adresse du proxy des serveurs : `http://`, nom DNS complet, port, donnée par l'exploitation. |
| DEB-D9 | (05/12/2026) Push de dépannage après `Publier-Branche -Confirmer` tant qu'OT12 n'était pas livré ; caduque depuis OT12 (U2b publié par `Publier-Branche -Confirmer` seule) ; ligne exacte : historique. |
| DEB-Q285 à DEB-Q293 | Chantier U, mesures de U1 et domaine (plan-v3 §4, §8.6, §8.7) : faits relevés dans tous les messages, demandés une fois, seuls les nécessaires ; « à qualifier » sans réponse ; prochaine question choisie par le Domaine. |
| DEB-Q279 à DEB-Q284 | Chantier U (plan-v3 §4, §8) : `nature` (`incident`, `demande`) par le classifieur ; priorité P1 à P4 PURE (impact × urgence), jamais proposée par l'IA ; faits d'une checklist en données (`checklist-U.json`), relevés par l'IA sous garde-fous ; critère par sondes. |
| DEB-Q272 à DEB-Q278 | Chantier X (plan-v3 §4, §7) : tri et filtre PURS du tableau actuel, sans dépendance (AG Grid écarté sur mesure, révise DEB-Q200) ; `classement` en dernier du résumé, schéma SQLite 3 ; tri d'une colonne, absents en fin ; filtres sans casse ni accents ; `grille.ts` pur ; état gardé pour l'onglet (`sessionStorage`), « Réinitialiser » ; défilement horizontal accepté. |
| DEB-Q256 à DEB-Q270 | V3 (plan-v3 §4) : liste fermée W, grille, qualification d'incident ; W prouvé sur l'IIS local (sous-application HTTPS, pool dédié, variables du POOL) puis sur le serveur ; paquet `win-x64` sans ReadyToRun (DEB-Q265) ; livraison par `Livrer-Executable` ; IIS préparé une fois par un administrateur (DEB-Q266) ; détail : plan-v3 §4. |
| DEB-Q238 à DEB-Q255 | Chantier G et fin de la V2 : proxy SORTANT par environnement (`Reseau:Proxy` : `Systeme` au poste, `Explicite` + `Pool` aux serveurs, `Aucun`), lecture pure STRICTE (DEB-Q251), arrêt au démarrage si fautif, aucun mot de passe en fichier ; adresse des serveurs en variable `Reseau__Proxy__Adresse`, jamais versionnée (DEB-Q245) ; `Development` = serveur (DEB-Q248) ; un seul `SocketsHttpHandler` (connexion 10 s) ; optimisations HTTP écartées sur mesure (G2) ; V2 finie à la clôture de G (DEB-Q255). |
| DEB-Q224 à DEB-Q237, DEB-Q249, DEB-Q250 | Chantier K : panne ou lenteur du classement jamais à l'insu de l'agent ; phrase fixe en tête du tour, classement retenté (trois essais, comptés dans l'historique), délai 30 s ; quota de production au reliquat. |
| DEB-Q187 à DEB-Q223 | Chantier T : sept catégories ; périmètre oui / non / incertain (question fixe) ; grille d'obligatoires en données (`specifications/triage/`) ; classement par appel séparé, mode dégradé = dix rubriques ; catégorie changeable en `Brouillon`, badge ; critère par sondes. |
| DEB-Q138 à DEB-Q177 | Chantiers E, A repris : barre, jauge et zone de message visibles, seul `<main>` défile ; maquettes ; ménage et dépôt de cas réservés au poste ; identité Windows sur les pages MVC seules ; thème RGAA, contrastes mesurés ; garde-fous déterministes (A8, A8c). |
| DEB-D1, DEB-D2, DEB-Q1 à DEB-Q11 | Dépôt public `Demonstrateur`, préfixe `DEB` ; aucun document interne versionné sauf le modèle FEB nettoyé ; arbitrages d'ouverture ; nuget.org seul. |
| DEB-D3, DEB-D4 | Chaque réponse finit par la commande `Ouvrir-Session` et le compte de pièces ; chaque version a un point final, idées nouvelles en évolutions ouvertes par le développeur seul. |
| DEB-D5, DEB-D8, DEB-Q2, DEB-Q64, DEB-Q83 à DEB-Q88, DEB-Q105 à DEB-Q108, DEB-Q115, DEB-Q126 à DEB-Q129 | IA : MAF sur `IChatClient` compatible OpenAI derrière `IAssistantIA`, réponse structurée relue par `ReponseIA.Lire` ; Albert, `json_schema` strict ; profils nommés `IA:Profil` / `IA:Profils` ; un nouvel essai sur 429 ; Claude plus tard. |
| DEB-D6, DEB-D7, DEB-Q38 à DEB-Q47, DEB-Q58 | Versions : dernière stable, LTS, épinglées ; `node_modules` versionné ; Bootstrap seul ; 404/409/422/503, `X-Agent`, contrat partagé xUnit / Vitest ; `net10.0`, xUnit 4.0.3. |
| DEB-Q12 à DEB-Q37 | Domaine, cas d'usage, SQLite sans EF (JSON par codes, ticks UTC, `STRICT`), .docx sans SDK OpenXML, octets stables. |
| DEB-Q48 à DEB-Q82 | Pages Dialogue et Liste (réducteurs et vues purs, coquilles sans `innerHTML`, aucune règle métier dans le front) ; données par environnement ; cycle de vie en table métier. |
| DEB-Q89 à DEB-Q137 | Objet : toute demande au service informatique ; question déterministe, contextualisée par l'IA sous garde-fous ; `gemma-4-31b-it` ; réponse vide redemandée une fois ; dictée (WAV du navigateur, Whisper, texte au curseur) ; recette R1. |

**Architecture** : clean architecture (Domain, Application sans E/S, Infrastructure, Web), dépendances vérifiées sur
les `.csproj` par `ExpressionBesoin.Architecture.Tests` ; cas d'usage lire → décider (pur) → écrire ; `Resultat<T>`
pour les refus métier ; IA (comprendre, reformuler, proposer) séparée de l'automatisation déterministe. Tests lancés
par l'exécutable (xUnit 4, MTP v2), jamais par `dotnet test`.

## §4. Cartographie (HEAD fait foi)

```
harnais.config.psd1  README.md  .gitignore  .gitattributes  global.json (SDK 10.0.404)
docs/            prompt-reprise-Demonstrateur.md  historique-Demonstrateur.md  exploitation-fichier-secrets.md (W3e)
specifications/  plan-demonstrateur.md (V1)  recette-R1.md  plan-v2.md (V2)  plan-v3.md (V3)  plan-v4.md (V4, K4)  triage/ (consignes-T1, consignes-U-classement, consignes-U-releve, grille-T1, checklist-U)
ExpressionBesoin/
  ExpressionBesoin.slnx  nuget.config  Directory.Build.props (garde VerifierSdk)  Directory.Packages.props
  .config/dotnet-tools.json  coverage-baseline.json  coverage-dette.txt
  src/ExpressionBesoin.Domain/          Resultat, ListeImmuable ; Fiches/ Catalogue, FicheBesoin, Fiche, Completude, Triage,
                                        GrilleObligatoires, Dialogue, Cycle, Numerotation, ReponseIA, ContenuDocument, Transitions,
                                        Qualification, ChecklistIncident, Incidents (U2), ToursHorsPerimetre (HP2)
  src/ExpressionBesoin.Application/     Fiches/ Ports, Modeles, DecisionsFiches, TempsCumule, StatistiquesListe (pures), ServiceFiches (coquille), Menage, Cas ;
                                        Dictee/ ITranscripteur, DecisionsDictee, ServiceDictee
  src/ExpressionBesoin.Infrastructure/  Fiches/ CodecFiche, SchemaFiches, DepotFichesSqlite, RessourcesTriage ; Sqlite/ ;
                                        Organisation/ ; Documents/ (FEB) ; IA/ (assistant, classifieur, transcripteur, purs et
                                        coquilles ; K5 : DureeGo, EnTetesQuota, LimiteDebit, PanneAlbert, LimitesAlbert,
                                        QuotaAlbert) ; Reseau/ ReglageProxy, Contournement, ProxyExplicite, TransportHttp (G1)
  src/ExpressionBesoin.Web/             Program.cs (composition ; page d'erreur : DEB-A16) ; Sante/ ; Hebergement/ (Composition*, dont CompositionQuota,
                                        EnvironnementExtensions, DepotCas) ; Api/ (PointsQuota, MessagesPanne : K5) ; Vite/ ; Controllers/ ; Views/ ;
                                        appsettings.json, appsettings.{Localhost,Development,Staging,Production}.json ; .csproj
                                        (NpmInstall, ViteBuild, IncludeViteDist, ViteClean)
  src/ExpressionBesoin.Web/ClientApp/   Vite + TypeScript ; src/core, src/features/{liste,dialogue}, styles ; tests/ ; node_modules/
  tests/  ExpressionBesoin.{Domain,Application,Infrastructure,Web,Architecture}.Tests
```

## §5. Contrats

| Contrat | Forme | Figé par |
| --- | --- | --- |
| `GET api/sante` | `{ "etat": "ok", "version", "demarrage" (ISO 8601), "dureeSecondes" (entier ≥ 0) }`, exactement, dans cet ordre ; preuve de chaque livraison (W) | `SanteContratTests`, `DiagnosticSanteTests` |
| Réponse de l'IA | plan v1 §2 (`questions` depuis A7) ; tolérances DEB-Q19 ; refus `reponseIA.{jsonInvalide,formeInvalide}` | `ReponseIATests` |
| Refus du Domaine | `fiche.nonModifiable`, `proposition.absente`, `cycle.transitionInterdite`, `soumission.*`, `decision.commentaireObligatoire`, `numerotation.*` | tests de B1 |
| Stockage | JSON v1 (DEB-Q28, `classement` puis `qualification` facultatifs, DEB-Q296) ; SQLite `user_version = 4` (Y1), tables `Fiches` (colonnes `Categorie`, `CategorieNette` depuis X1, `CreePar` depuis Y1 ; `enTete.creePar` facultatif au JSON), `Echanges`, `Transitions` ; migrations 1, 2, 3 → 4 | `CodecFicheTests`, `CodecQualificationTests`, `DepotFichesSqliteTests`, `SchemaFichesTests` |
| API des fiches | plan v1 §5 ; 404 / 409 / 422 ; panne 503 `{ code, message, delaiSecondes, remiseAZero }`, code `panne.technique`, `panne.quota`, `panne.saturation` ou `panne.reseau` (K5) ; `X-Agent` ; ménage, cas, dépôt de cas réservés au poste (`menage.indisponible`, `cas.depotIndisponible`) ; `PUT …/categorie`, `GET api/categories` | `PointsFichesTests`, `ParcoursFicheTests`, `StatutHttpTests`, `PointsMenageTests`, `PointsDepotCasTests`, `PointsCategorieTests` |
| `GET api/fiches/statistiques` | `{ total, brouillons, terminees, parStatut [{ statut, nombre }] ×5, parCategorie [{ categorie, libelle, nombre }] ×7 + sans classement, tempsMoyenValideesMs, valideesMesurees }` (GR1, DEB-Q361) | `StatistiquesListeTests`, `FicheVueTests`, `graphiques.test.ts`, `statistiques-reference.json` |
| `GET api/quota` | `{ etat, requetes, tokens, alerte }`, `etat` `ok` / `indisponible` / `sansQuota`, axe `{ limite, reste }` (K5) | `PointsQuotaTests`, `quota.test.ts`, `quota-reference.json`, `panne-quota-reference.json` |
| JSON de l'API | `Web/Api/Vues.cs`, camelCase ; fiche : `id, numero, statut, enTete, rubriques, obligatoires, remplies, complete, modifiable, prochaineRubrique, confirmeeLe, decisions, classement, qualification` (U3) ; `cycle` en dernier de la consultation ; échange : `auteur, texte, le, dureeMs` ; tour : `message, horsPerimetre, ecartees, fiche, dureeMs` (Z1) ; résumé de la liste : `id, numero, intitule, demandeur, statut, creeeLe, confirmeeLe, classement, creePar` (Y1) | `FicheVueTests`, `DureeVueTests`, `contrats.test.ts`, `duree.test.ts`, `qualification.test.ts`, `liste-reference.json` |
| Pages | `GET /` (liste), `GET /Home/Dialogue/{id}` ; identité Windows exigée, `Home/Error` et API anonymes ; thème posé dans le `<head>` | `PointsFichesTests`, `AuthentificationTests`, `ThemeTests`, `themeInitial.test.ts` |
| Message d'un tour | message de l'IA sans ses « ? », puis « Libellé : » et la question (candidate sous garde-fous ou question type) ou relance fixe ; phrase `Triage.ClassementManquant` en tête si le classement a manqué ; hors périmètre : marque `Dialogue.HorsPerimetre` en tête (HP2) ; réponse fixe `ToursHorsPerimetre.ReponseFixe` après deux tours hors périmètre de suite | `DialogueTests`, `DecisionsFichesTests` |
| IA réelle | `POST {Point}/chat/completions`, `json_schema` strict (`reponse_fiche`, `reponse_fiche_incident` depuis U3, `triage_demande` avec `nature`) ; transport unique, proxy par environnement (G1) | `PromptFicheTests`, `AssistantIAAlbertTests`, `CompositionIATests`, `CompositionReseauTests`, `ConfigurationEnvironnementsTests` |
| Dictée | `POST api/dictee`, WAV canonique (16 kHz, mono, ≤ 4 000 044 octets) → `{ texte }` ; refus `dictee.*` (422), panne 503 | `DecisionsDicteeTests`, `PointsDicteeTests`, `wav.test.ts` |
| Document .docx | modèle FEB embarqué ; DEB-Q35 à DEB-Q37 (octets stables) | `GabaritFebTests`, `GenerateurDocumentFebTests` |

## §6. Reliquat, hygiène, leçons

Anomalies ouvertes : DEB-A7 (dictée au milieu d'une
phrase ; DEB-Q135) ; DEB-A13 (Firefox sans authentification Windows automatique vers `localhost` ; DEB-Q168) ;
DEB-A15 (premier message « incertain » sans catégorie ; DEB-Q246) ; DEB-A27 (503 sur 8,7 % des tours des sondes
HP0 et HP0b, cause à lire au journal ; plus tard, 19/12/2026 ; plan-v4 §5). Closes : historique ; A25, A26 par K6b.
**Hygiène** : DEB-HY3 (« plus tard ») : l'hôte de test écrit 5 erreurs voulues au journal Application du poste
(fournisseur `EventLog`) ; correction envisagée : le retirer dans `UsineWeb`. **Pour W3** : clés Data
Protection en mémoire seulement sous l'identité du pool (avertissement au démarrage, sans effet tant qu'aucun jeton
anti-falsification ni cookie d'authentification n'existe) ; adresse et clé jamais écrites dans un document (DEB-Q245, DEB-Q299).
**Évolutions** (hors de la liste de la V4 ; incidents et demandes séparés dans les graphiques, DEB-Q363 ; chantier seulement par décision du développeur) : temps d'Albert SEUL par appel (option a de DEB-Q316, colonne au schéma) ; statistique de l'échange (tours, temps cumulé, médiane, min, max, tours hors périmètre ; tokens si `usage` est stocké) ; deux catégories par demande (union des grilles) ;
déploiement (synthèse n° 2, hors W par DEB-Q263) : `modulepreload` des imports du manifeste, cache immuable de
`dist/assets`, compression ; relance groupée (DEB-Q111) ; ponctuation d'une dictée au curseur (DEB-A7) ; courriel au
chef de service, habilitations, instruction XA / SICCRF, rapprochement de demandes, tableau de bord (hors du périmètre de GR), synthèse CODIR /
COPIL, export PDF ; renommage d'`AssistantIAAlbert`, adaptateur natif Claude (DEB-Q106) ; version optimiste des fiches
(DEB-Q26), journal Serilog (DEB-Q73, DEB-Q303) ; secrets en base chiffrés par AES (place de la clé AES) (DEB-Q300) ; commentaires de la sonde K3 (DEB-Q247) ; marge du délai de classement (25,4 s
pour 30 s) ; quota d'Albert en production (DEB-Q230) ; priorité d'un incident dans la grille
des demandes (colonne, schéma 4) et dans le .docx FEB (DEB-Q283). Toute idée nouvelle s'ajoute ici.

## §7. Prochaine session

Acquis : V3 close ; V4 ouverte, K, HP et TC clos ; GR : GR0 à GR2 (plan-v4 §9.8, §9.9). Plan : mesures de GR2 ; GR3
(clôture) ; contrôle de clôture de la V4 (plan-v4 §6).
Pièces : celles d'`Ouvrir-Session` (8), avec leur compte, et les sorties de GR2 (ligne enchaînée, `npm test`,
`Livrer-Executable`).
Leçons : un script de sonde téléchargé se lance après `Unblock-File` (HP2) ; `dotnet` choisit son SDK d'après le `global.json` du dossier COURANT ; le `TargetPath` d'un projet de tests est
une `.dll`, lancée par `dotnet <dll>` ; `Appliquer-Lot` compile en Release ; un script de plusieurs lignes se livre en
fichier `.ps1` ; `Lancer-TestsUnitaires` ne compile pas (`dotnet build -c Release` avant) ; aucun VPN au poste pendant
une sonde ni une vérification au navigateur (le proxy de l'entreprise s'impose) ; aucun 429 provoqué sur le quota partagé d'Albert (pannes prouvées au banc et par faux transport).
