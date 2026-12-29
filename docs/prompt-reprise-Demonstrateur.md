# Prompt de reprise — Demonstrateur

> Mis à jour le 29/12/2026 par le lot HY12. Règles génériques : harnais central,
> `regles\regles-de-travail.md` (v6) ; modèle de projet : `regles\harnais-modele-generique.md` (v2.1) ; front :
> `regles\gabarit-frontend-vite-aspnet.md` ; outillage : `C:\Dev\Harnais\docs\specification-harnais-central.md` (fait foi).
> Historique détaillé : `docs/historique-Demonstrateur.md` (non envoyé par défaut). Documents hors dépôt dont dépend ce
> prompt (DEB-D2, tenu par le développeur, joint aux sessions qui en ont besoin) : cahier des charges
> `Expression_de_besoin_demonstrateur_IA_SICCRF.docx` (cadrage, novembre 2026) ; sonde K4 et son rapport
> (`C:\Dev\Sondes\Demonstrateur\K4\`, plan-v4 §3.2) ; sonde HP0 et ses rapports (`…\HP0\`, plan-v4 §7.3) ; sonde GR0 (`…\GR0\`, plan-v4 §9.3) ; sondes PJ0 et de lecture, corpus fictifs (`…\PJ0\`, `…\PJ2\Lecture\`, `…\PJ2d\Lecture\`, `…\AC3\Lecture\`, plan-v5 §3.4, §3.7) ; `decision-modele-ia.md` (projet Claude, fait foi sur le modèle d'IA). Le modèle `FEB.docx` est versionné depuis I2, nettoyé (DEB-Q9, DEB-Q33).

## ▶ ÉTAT AU 29/12/2026 (V6 OUVERTE, CE ET AC CLOS) — À LIRE D'ABORD

Ce bloc décrit l'état APRÈS le commit du lot qui l'écrit (HY12) : la session qui le reçoit trouve HY12 à HEAD.

**Où on en est** : V1 à V5 closes. **V6 ouverte** (`specifications/plan-v6.md`) : CE (concurrence des écritures, **clos**), JL (journal,
longueurs ; JL1 fait), AC (accès à l'API, **clos** ; §5.5), RF (reprise des fiches du serveur, publiées le 11/12/2026 ; préparé par RF1, §6.5). IIS local : `605a3cb`
(HY10) servie (28/12), base au schéma 5 ; HY11 et HY12 à livrer. Réserve d'AC (DEB-Q445) : fiche d'un AUTRE compte en lecture seule, à voir dans Edge.
**Prochaine action** : sondes de classement et de parcours sur gpt-oss (DEB-Q450 ; en cours ; 10 requêtes / min, sondes MS1) ; sonde de lecture des documents à rejouer (prompt changé par AC3), adaptée dans `…\AC3\Lecture\` (témoin : `…\PJ2d\Lecture\rapports\`), DÈS QUE `gemma-4-31b-it` RÉPOND (28/12 : HTTP 500 en 60 s ; ligne `openweight-medium` de `albert.status.etalab.gouv.fr`) ; fermer DEB-T001 sur GitHub. Serveur accessible : sonde RF0 (`specifications/sondes/RF0/`, plan-v6 §6.2, §6.4), puis **JL2** (longueurs). Rien de la V6 livré
sur le serveur avant RF (migration sans retour ; `AllowedHosts` au fichier des secrets AVANT, sinon 400). Réflexes de concurrence : plan-v6 §3.5.
**Ouverture de la session suivante** (site arrêté), SANS `-AvecHarnais` :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Ouvrir-Session -BrancheAttendue main
    # attendu : « SESSION PRÉPARÉE : 9 pièce(s) dans C:\Dev\Sessions\Demonstrateur\<horodatage> », INVENTAIRE.txt
    # compris ; joindre ces 9 pièces ; donner ce compte.

**Décisions récentes** : DEB-Q420 à DEB-Q440 et DEB-Q442 à DEB-Q448 (V6), DEB-Q441 (tickets), DEB-Q449 (HY10), DEB-Q450 (modèle de secours), DEB-Q451 (HY11), DEB-Q452 (HY12).
**Anomalies ouvertes** : DEB-A34, DEB-A39 (V6, plan-v6 §7.2) ; reliquat DEB-A7, DEB-A13, DEB-A15, DEB-A27, DEB-A29.
**Questions ouvertes** : DEB-Q453 (colonne « Modèle » de la liste, historique) ; DEB-Q128 ; DEB-Q109, DEB-Q111.

## §0. Protocole (propre au projet)

| Emplacement | Valeur |
| --- | --- |
| Racine | `C:\Dev\Demonstrateur` ; solution `ExpressionBesoin/ExpressionBesoin.slnx` |
| Configuration | `harnais.config.psd1` (dépôt « Demonstrateur », type `Projet`, `HarnaisMinimal` 1.14.0, sections `Livraison`, `Tickets`) ; `Session.Documents` : ce prompt et plan-v6 (DEB-Q420 ; plans V1 à V5 figés, lus dans l'archive) |
| Projets de tests | `ExpressionBesoin/tests/ExpressionBesoin.{Domain,Application,Infrastructure,Web,Architecture}.Tests` (tous dans `Lot.TestsUnitaires`) |
| Couverture | `ExpressionBesoin/coverage-baseline.json` (100 / 100 depuis `a73cb7e`), `coverage-dette.txt` (vide) ; mesurés : Domain, Application, Infrastructure, Web |
| Outils | SDK 10.0.404 bloqué par `global.json` à la racine (`rollForward: disable`, DEB-Q47, DEB-A2 ; version : DEB-Q313) ; garde `VerifierSdk` ; dotnet-coverage 18.12.0, ReportGenerator 5.6.0 |
| Paquets | `nuget.config` : nuget.org seul (DEB-Q11) ; versions centralisées (`Directory.Packages.props`) |
| Tests du front | `ExpressionBesoin/src/ExpressionBesoin.Web/ClientApp/tests` (Vitest 5, 29 fichiers) ; contrats `tests/contrats/*-reference.json` |
| Front | Node.js 26.13.1 LTS au poste (DEB-D7 ; 24 accepté, DEB-Q314) ; `node_modules` versionné (DEB-D6), Windows x64 ; `npm ci` seulement s'il manque |
| Données | fictives ; SQLite hors dépôt, `Fiches:Base` par environnement (DEB-Q54, DEB-Q55) : poste `C:\Dev\Demonstrateur-data\fiches.db` ; IIS local (W) `C:\Dev\Demonstrateur-data-iis\fiches.db` par variable du pool (DEB-Q261) ; serveurs `D:\Donnees\…` (à confirmer) ; variable `Fiches__Base` prioritaire |
| Dépôt distant | `https://github.com/falyanak/Demonstrateur.git`, **public**, `main` ; publication par le développeur (`Publier-Branche -Confirmer`, seule depuis OT12, harnais v1.11.0, HAR-Q47 ; en cas d'échec : règles §3) |
| Identifiants | `DEB-D…`, `DEB-A…`, `DEB-Q…`, `DEB-HY…` ; pris : DEB-D1 à DEB-D9, DEB-Q1 à DEB-Q453, DEB-A1 à DEB-A42, DEB-HY1 à DEB-HY3, DEB-T001 ; mutations M1 à M314, MF1 à MF249, MU1 à MU25 (sondes de U), MH1 à MH16 (sondes HP0, HP0b), MG1 à MG18 (sonde GR0), MP1 à MP10 (sonde PJ0), MP11 à MP29 (sonde de lecture), MP30 à MP38 (sondes MS1) ; lettres prises : P, B, I, F, L, A, S, R, HY, E, T, G ; V3 : W, X, U, Y, Z, HY4 à HY12 ; K (V2, V4) ; HP (≠ cas « HP-01 » de la V2) ; TC ; GR ; V5 : PJ ; V6 : CE, JL, AC, RF (DEB-Q420) ; K6b hors documents (DEB-Q346) ; écartées : N, C, D, M, V, Q, J, O, H ; « A9 » évité (DEB-Q163) ; détail des lots : historique |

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
L'arrêter (IIS : jamais ; démarré pour livrer) avant `Ouvrir-Session`, `Appliquer-Lot` ou `Compter-Tests` (MSB3027). Pages sous authentification Windows
(E5) : Edge sans invite ; Firefox demande le compte (DEB-A13). Jamais de variable MACHINE `Reseau__Proxy__…` sur le
poste : elle arrêterait le profil `Localhost` (DEB-Q251, DEB-Q261). Tests du front :

    Set-Location C:\Dev\Demonstrateur\ExpressionBesoin\src\ExpressionBesoin.Web\ClientApp; npm test

## §1. Objectif et état

Démonstrateur d'un assistant conversationnel qui aide un agent à rédiger la fiche d'expression de besoin d'une
demande adressée au service informatique (DEB-Q89), au clavier ou dictée (S1) ; décision du chef de service simulée ;
fiche validée produite en .docx au modèle FEB ; liste des fiches et de leur statut. Plans : V1
`specifications/plan-demonstrateur.md` (v1.35, figé) ; V2 `specifications/plan-v2.md` (v2.40, figé) ; V3
`specifications/plan-v3.md` (v3.52, figé) ; V4 `specifications/plan-v4.md` (v4.16, figé) ; V5
`specifications/plan-v5.md` (v5.9, figé) ; V6 `specifications/plan-v6.md` (en cours).

| Chantier | Lots | État |
| --- | --- | --- |
| V1 : P, B, I, F, HY, L, A, S, R | P0a à R1b | **V1 close** (C5, R1b `5d21418`) ; plan v1 §7, historique |
| V2 : E, A (repris), T, K, G | E1 à E8b, A8 à A8d, T0 à T5b, K0 à K3b, G0 à G2b | **V2 close** le 04/12/2026 ; plan-v2 §2 à §9 |
| V3 : W, X, Y, Z, U | W0 à W3f, X0 à X2b, Y0 à Y2, Z0 à Z2, U0 à U6d | **V3 close** le 17/12/2026 ; plan-v3 §2 à §10 |
| V4 : K (repris), HP, TC, GR | K4 à K7, HP0 à HP3, TC0 à TC3, GR0 à GR4 | **V4 close** le 20/12/2026 ; plan-v4 §2, §6 |
| V5 : PJ | PJ0 à PJ4b | **V5 close** le 22/12/2026 ; documents joints à l'ouverture d'une fiche ; plan-v5 §3, §6 |
| V6 : CE, JL, AC, RF | CE0 à CE3, JL1, AC1 à AC4, RF1, RF1b | **ouverte** le 23/12/2026 ; CE et AC clos le 25/12/2026 ; plan-v6 §2 |

Dernière mesure (29/12/2026, HEAD `1a505f8`) : Domain 723, Application 529, Infrastructure 671, Web 620, Architecture 57,
**total 2600**, 0 échec ; couverture 100 / 100 ; Vitest 1108 (28/12). HY12, ESTIMÉ : Infrastructure 672, total 2601, Vitest 1111.

## §2. Points ouverts

1. `DureesTour` (pure, Z) sert au tour, à l'historique et, depuis TC1, au temps cumulé de la liste (`TempsCumule`).
2. Sondes et rapports HORS DÉPÔT : `C:\Dev\Sondes\Demonstrateur\` (détail : historique) ; à rejouer à tout changement
   des consignes ou de la grille (`specifications/triage/`) ; depuis AC1, identité à CHAQUE requête. Quota d'Albert : 500 requêtes par 24 heures glissantes ;
   une passe de classement et une de parcours (≈ 208) par fenêtre.
   Sauvegarde encore « provisoire ».
3. Profil Claude essayé quand la clé et l'accord arrivent (DEB-Q107, DEB-Q129) ; DEB-Q128 à confirmer.
4. Harnais central : réserve d'OT12 levée le 06/12/2026, à inscrire par un lot du harnais ; OT2 (`TestsFront`). Leçons versées aux règles, sauf (l), à verser par un lot du harnais : `Livrer-Executable`,
   IIS garde la configuration de l'ancienne cible après la bascule de `current` (W3g, plan-v3 §3.12).

## §3. Décisions ACTÉES — ne pas rouvrir

Détail, date et justification : plan v1 §8 (DEB-Q1 à DEB-Q142), plan-v2 §4 (DEB-Q143 à DEB-Q255), plan-v3 §4.

| N° | Décision |
| --- | --- |
| DEB-Q441 | (25/12/2026, HY7) Tickets GitHub publics : un seul, DEB-T001 (DEB-HY3) ; la V6 reste suivie par plan-v6. |
| DEB-Q449 | (28/12/2026, HY10) Albert joint mais en panne (500, 502, 504, 503 sans signe de saturation) → `panne.fournisseur`, jamais réessayé. |
| DEB-Q450 | (28/12/2026) `gpt-oss-120b` : modèle de SECOURS, seulement APRÈS DEB-A42 corrigée (HY11) et sondes de classement et de parcours conformes ; Gemma reste la référence (DEB-Q104). |
| DEB-Q451 | (28/12/2026, HY11) Résumé demandé mais non proposé par l'IA : composé par une fonction PURE des seules valeurs retenues ; aucune → invitation à accepter. |
| DEB-Q452 | (HY12) Nom EXACT du modèle affiché devant le quota, jamais l'alias. |
| DEB-Q420 à DEB-Q440, DEB-Q442 à DEB-Q448 | (23 et 25/12/2026 ; plan-v6 §7.1) V6 : CE, JL, AC, RF ; base du serveur gardée et migrée (Q422) ; version de fiche, conflit rejoué ou 409 selon l'action (Q423, Q424) ; créateur seul à modifier et décider, les autres lisent (Q425, Q435) ; longueurs après RF0 (Q426) ; journal sans contenu, `ResumeCorps` (Q430) ; origine des écritures (Q433) ; débit par personne PUR, 6 tours / min et 60 / 24 h (Q436, Q437) ; nom de fichier jamais envoyé à l'IA (Q438) ; HSTS hors de l'application (Q439) ; `AllowedHosts` strict, nom du serveur au fichier des secrets (Q440, Q444) ; CSP constante, script du thème par empreinte, élargie à Vite au poste (Q442, Q443) ; AC clos avec réserve (Q445) ; release : site hors ligne plutôt que version et base dépareillées (Q447), `download: build` gardé (Q448). |
| DEB-Q369 à DEB-Q419 | (20 au 22/12/2026 ; plan-v5 §4, §3 ; Q419 : HY6, historique) V5, PJ : document = SOURCE lue une fois par l'IA, jamais dans l'historique ; avant le premier message ; txt, md, docx reconnus par les premiers octets ; PDF refusé (Q390) ; limites strictes (section `Documents`) ; dépassement → refus avec le compte, jamais de troncature ; fichier et texte jamais conservés, métadonnées au JSON ; aucune valeur inventée ; 413, 415, 422 ; cadre préfixé ligne à ligne, aussi devant le classifieur (Q408, Q409) ; front : envoi en deux temps (Q405 à Q414, Q418) ; modèle FEB sans sous-titre (Q415), barre « Expression Besoin Informatique » (Q417). |
| DEB-Q325 à DEB-Q368 | (17 au 20/12/2026 ; plan-v4 §4) V4. K : échec d'appel à Albert classé par une fonction PURE dans `GestionnaireLimiteDebit`, 503 `{ code, message, delaiSecondes, remiseAZero }` à code par classe, reste du JOUR par `GET api/quota` (alerte sous 10 %). HP : marque `Dialogue.HorsPerimetre` dans le message enregistré, disjoncteur PUR, seuil 2 mesuré. TC : somme des durées des bulles, `tempsCumuleMs` en dernier du résumé, filtre « au moins N s ». GR : terminée = `Validee` ou `Refusee`, statistiques sans dépendance (§5). |
| DEB-Q298 à DEB-Q324 (V3, extraits) | (plan-v3 §4) Badge « Priorité » masqué, priorité calculée (Q298) ; `Hebergement:FichierSecrets` exception `masquage` commentée (Q320) ; parcours U : fait faux non conforme, 2 passes par 24 h, plafond référence + 3 (Q321, Q322, Q324) ; réponse incertaine → fait INCONNU (Q323). |
| DEB-Q310 à DEB-Q318 | (07 au 12/12/2026 ; plan-v3 §4, §10) Serveur de développement déployé par pipelines Azure DevOps (`ExpressionBesoin/pipelines/`, remote `azure`) conduits par le développeur, aucune valeur du serveur versionnée, base par `Fiches:Base` de `appsettings.Development.json` ; SDK 10.0.404 au poste, `rollForward: disable` ; Node 24 ou 26 ; chantier Z : durée d'un tour = `fin − debut` des échanges stockés, PURE, `dureeMs` en dernier de `EchangeVue`, `TourVue` (révisent DEB-Q256, DEB-Q47, DEB-D7). |
| DEB-Q279 à DEB-Q309 (V3, U, Y, secrets) | (05 et 06/12/2026 ; plan-v3 §4, §8, §9, §3.10, §3.11) U : `nature` par le classifieur, priorité P1 à P4 PURE, faits d'une checklist en données relevés sous garde-fous, demandés une fois ; schéma `reponse_fiche_incident`, `qualification` facultative au JSON et en dernier de `FicheVue`. Y : login du CRÉATEUR lu par `POST api/fiches` authentifiée, `creePar`, jamais journalisé. Proxy (`http://`, nom DNS, port) et clé d'Albert d'un serveur dans un FICHIER DES SECRETS hors dépôt (`Hebergement:FichierSecrets`), variables prioritaires. |
| DEB-Q272 à DEB-Q278 | Chantier X (plan-v3 §4, §7) : tri et filtre PURS du tableau, sans dépendance (AG Grid écarté sur mesure) ; état gardé pour l'onglet (`sessionStorage`). |
| DEB-Q256 à DEB-Q270 | V3 (plan-v3 §4) : W prouvé sur l'IIS local (sous-application HTTPS, pool dédié, variables du POOL) puis sur le serveur ; paquet `win-x64` sans ReadyToRun (DEB-Q265) ; livraison par `Livrer-Executable` ; IIS préparé une fois par un administrateur (DEB-Q266). |
| DEB-Q238 à DEB-Q255 | Chantier G et fin de la V2 : proxy SORTANT par environnement (`Reseau:Proxy` : `Systeme` au poste, `Explicite` + `Pool` aux serveurs, `Aucun`), lecture pure STRICTE (DEB-Q251), arrêt au démarrage si fautif, aucun mot de passe en fichier ; adresse des serveurs en variable `Reseau__Proxy__Adresse`, jamais versionnée (DEB-Q245) ; `Development` = serveur (DEB-Q248) ; un seul `SocketsHttpHandler` (connexion 10 s). |
| DEB-Q224 à DEB-Q237, DEB-Q249, DEB-Q250 | Chantier K : panne ou lenteur du classement jamais à l'insu de l'agent ; phrase fixe en tête du tour, classement retenté (trois essais), délai 30 s. |
| DEB-Q187 à DEB-Q223 | Chantier T : sept catégories ; périmètre oui / non / incertain (question fixe) ; grille d'obligatoires en données (`specifications/triage/`) ; classement par appel séparé, mode dégradé = dix rubriques ; catégorie changeable en `Brouillon`, badge ; critère par sondes. |
| DEB-Q138 à DEB-Q177 | Chantiers E, A repris : barre, jauge et zone de message visibles, seul `<main>` défile ; maquettes ; ménage et dépôt de cas réservés au poste ; identité Windows (pages, puis API : AC1) ; thème RGAA, contrastes mesurés ; garde-fous déterministes (A8, A8c). |
| DEB-D1, DEB-D2, DEB-Q1 à DEB-Q11 | (DEB-D9 caduque depuis OT12 : historique) Dépôt public `Demonstrateur`, préfixe `DEB` ; aucun document interne versionné sauf le modèle FEB nettoyé ; arbitrages d'ouverture ; nuget.org seul. |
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
                 securite-exceptions.txt (exceptions de Verifier-Securite ; HY4, DEB-Q320)
docs/            prompt-reprise-Demonstrateur.md  historique-Demonstrateur.md  exploitation-fichier-secrets.md (W3e)
                 deploiement-serveur-Demonstrateur.md  exemple-pipelines-Demonstrateur.md (W3)  Benchmark des modèles d'IA d'Albert
specifications/  plan-demonstrateur.md (V1)  recette-R1.md  plan-v2.md (V2)  plan-v3.md (V3)  plan-v4.md (V4, K4)  plan-v5.md (V5, PJ0)  plan-v6.md (V6, CE0)  tickets.psd1 (HY7)  triage/ (consignes-T1, consignes-U-classement, consignes-U-releve, grille-T1, checklist-U)  sondes/RF0/ (AC1), RF1/ (banc de la release)
ExpressionBesoin/
  ExpressionBesoin.slnx  nuget.config  Directory.Build.props (garde VerifierSdk)  Directory.Packages.props
  .config/dotnet-tools.json  coverage-baseline.json  coverage-dette.txt  pipelines/ (Azure DevOps, W3)
  src/ExpressionBesoin.Domain/          Resultat, ListeImmuable ; Fiches/ Catalogue, FicheBesoin, Fiche, Completude, Triage,
                                        GrilleObligatoires, Dialogue, Cycle, Numerotation, ReponseIA, ContenuDocument, Transitions,
                                        Qualification, ChecklistIncident, Incidents (U2), ToursHorsPerimetre (HP2)
  src/ExpressionBesoin.Application/     Fiches/ Ports, Modeles, DecisionsFiches, TempsCumule, StatistiquesListe (pures), ServiceFiches (coquille), Menage, Cas ;
                                        Acces/ DecisionsDebit (AC3) ; Dictee/ ITranscripteur, DecisionsDictee, ServiceDictee ; Documents/ (PJ1b) LimitesDocuments,
                                        DecisionsDocuments, EncadrementDocuments (pures), LectureDocuments, IExtracteurTexte ; PJ2 : ServiceFiches.JoindreDocuments
  src/ExpressionBesoin.Infrastructure/  Fiches/ CodecFiche, SchemaFiches, DepotFichesSqlite, RessourcesTriage ; Sqlite/ ;
                                        Organisation/ ; Documents/ (FEB ; PJ1b : ExtracteurDocx, ExtracteurTexte) ; IA/ (assistant, classifieur, transcripteur, purs et
                                        coquilles ; K5 : DureeGo, EnTetesQuota, LimiteDebit, PanneAlbert, LimitesAlbert,
                                        QuotaAlbert) ; Acces/ CompteurDebit (AC3) ; Reseau/ ReglageProxy, Contournement, ProxyExplicite, TransportHttp (G1)
  src/ExpressionBesoin.Web/             Program.cs (composition ; page d'erreur : DEB-A16) ; Sante/ ; Hebergement/ (Composition*, dont CompositionQuota, CompositionDocuments, CompositionHotes ; EnTetesSecurite (AC3b),
                                        EnvironnementExtensions, DepotCas) ; Api/ (PointsQuota, MessagesPanne : K5 ; EnvoiDocuments : PJ2) ; Vite/ ; Controllers/ ; Views/ ;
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
| Stockage | JSON v1 (DEB-Q28, `classement` puis `qualification` facultatifs, DEB-Q296) ; SQLite `user_version = 5` (CE1, colonne `Version`), tables `Fiches` (colonnes `Categorie`, `CategorieNette` depuis X1, `CreePar` depuis Y1 ; `enTete.creePar` facultatif au JSON), `Echanges`, `Transitions` ; migrations 1 à 4 → 5 | `CodecFicheTests`, `CodecQualificationTests`, `DepotFichesSqliteTests`, `SchemaFichesTests` |
| API des fiches | plan v1 §5 ; 404 / 409 / 422 ; panne 503 `{ code, message, delaiSecondes, remiseAZero }`, code `panne.technique`, `panne.quota`, `panne.saturation`, `panne.reseau` (K5) ou `panne.fournisseur` (HY10) ; `X-Agent` ; ménage, cas, dépôt de cas réservés au poste (`menage.indisponible`, `cas.depotIndisponible`) ; 401 sans identité, 403 `origine.refusee` (AC1) ; 429 `debit.depasse`, `Retry-After` (AC3) ; hôte étranger 400, CSP et `nosniff` partout (AC3b) ; `PUT …/categorie`, `GET api/categories` | `PointsFichesTests`, `ParcoursFicheTests`, `StatutHttpTests`, `PointsMenageTests`, `PointsDepotCasTests`, `PointsCategorieTests`, `AccesApiTests`, `DebitApiTests`, `EnTetesSecuriteTests`, `CompositionHotesTests` |
| `GET api/fiches/statistiques` | `{ total, brouillons, terminees, parStatut [{ statut, nombre }] ×5, parCategorie [{ categorie, libelle, nombre }] ×7 + sans classement, tempsMoyenValideesMs, valideesMesurees }` (GR1, DEB-Q361) | `StatistiquesListeTests`, `FicheVueTests`, `graphiques.test.ts`, `statistiques-reference.json` |
| `GET api/quota` | `{ etat, requetes, tokens, alerte, modele }`, `etat` `ok` / `indisponible` / `sansQuota`, axe `{ limite, reste }` (K5) ; `modele` nul en IA scénarisée (HY12) | `PointsQuotaTests`, `quota.test.ts`, `quota-reference.json`, `panne-quota-reference.json` |
| JSON de l'API | `Web/Api/Vues.cs`, camelCase ; fiche : `id, numero, statut, enTete, rubriques, obligatoires, remplies, complete, modifiable, prochaineRubrique, confirmeeLe, decisions, classement, qualification` (U3) ; `version` en dernier de la fiche (CE1), exigée au retour pour soumettre, décider, reprendre : 422 `version.absente`, 409 `fiche.modifiee` (CE2) ; `cycle` en dernier de la consultation ; échange : `auteur, texte, le, dureeMs` ; tour : `message, horsPerimetre, ecartees, fiche, dureeMs` (Z1) ; résumé de la liste : `id, numero, intitule, demandeur, statut, creeeLe, confirmeeLe, classement, creePar` (Y1) | `FicheVueTests`, `DureeVueTests`, `contrats.test.ts`, `duree.test.ts`, `qualification.test.ts`, `liste-reference.json` |
| Pages | `GET /` (liste), `GET /Home/Dialogue/{id}` ; identité Windows exigée, comme sur toute l'API (AC1) ; `Home/Error` et `api/sante` anonymes ; thème posé dans le `<head>` | `PointsFichesTests`, `AuthentificationTests`, `ThemeTests`, `themeInitial.test.ts` |
| Message d'un tour | message de l'IA sans ses « ? », puis « Libellé : » et la question (candidate sous garde-fous ou question type) ou relance fixe ; phrase `Triage.ClassementManquant` en tête si le classement a manqué ; hors périmètre : marque `Dialogue.HorsPerimetre` en tête (HP2) ; réponse fixe `ToursHorsPerimetre.ReponseFixe` après deux tours hors périmètre de suite ; résumé oublié par l'IA : proposé par l'application, ou `Dialogue.InvitationAccepter` (HY11) | `DialogueTests`, `DecisionsFichesTests`, `BoucleResumeTests` |
| IA réelle | `POST {Point}/chat/completions`, `json_schema` strict (`reponse_fiche`, `reponse_fiche_incident` depuis U3, `triage_demande` avec `nature`) ; transport unique, proxy par environnement (G1) | `PromptFicheTests`, `AssistantIAAlbertTests`, `CompositionIATests`, `CompositionReseauTests`, `ConfigurationEnvironnementsTests` |
| Dictée | `POST api/dictee`, WAV canonique (16 kHz, mono, ≤ 4 000 044 octets) → `{ texte }` ; refus `dictee.*` (422), panne 503 | `DecisionsDicteeTests`, `PointsDicteeTests`, `wav.test.ts` |
| Document .docx | modèle FEB embarqué (DEB-Q415) ; DEB-Q35 à DEB-Q37 (octets stables) | `GabaritFebTests`, `GenerateurDocumentFebTests` |
| Documents joints (PJ1b, PJ2) | section `Documents` (DEB-Q378, sans PDF) ; refus `document.*`, nom du fichier en tête ; `documents.*` au démarrage ; `POST api/fiches/{id}/documents` (multipart, authentifié) → `TourVue` ; 413 `envoiTropLourd`, 415 `formatNonReconnu`, 422 ; `GET api/documents/limites` ; `documents` en dernier de `FicheVue` (`nom, format, octets, caracteres`) | `DecisionsDocumentsTests`, `LectureDocumentsTests`, `ServiceFichesDocumentsTests`, `CodecDocumentsTests`, `PointsDocumentsTests`, `documents.test.ts`, `documentsJoints.test.ts`, `fiche-documents-reference.json`, `mention-documents-reference.json`, `limites-documents-reference.json` |

## §6. Reliquat, hygiène, leçons

Anomalies ouvertes : DEB-A7 (dictée au milieu d'une
phrase) ; DEB-A13 (Firefox sans authentification Windows automatique) ;
DEB-A15 (premier message « incertain » sans catégorie ; DEB-Q246) ; DEB-A27 (503 sur 8,7 % des tours des sondes
HP0 et HP0b, cause à lire au journal ; piste : délais dépassés, DEB-A40 ; plan-v4 §5) ; DEB-A29 (fait « sécurité » relevé « non » sans mention ; plan-v5 §5). Closes : historique (DEB-A40 à DEB-A42, HY9 à HY11).
**Hygiène** : **pour W3** : clés Data
Protection en mémoire seulement sous l'identité du pool (sans effet tant qu'aucun jeton
ni cookie n'existe) ; adresse et clé jamais écrites dans un document (DEB-Q245, DEB-Q299).
**Évolutions** (hors de la liste de la V6 ; reliquat de l'analyse du 23/12/2026 : plan-v6 §8 ; quota de requêtes par testeur et par jour, identité `creePar` (DEB-Q378) ; maquette « document et fiche côte à côte » (DEB-Q376) ; PDF à couche texte (DEB-Q390 ; dernière version de PdfPig PUBLIÉE sur nuget.org à relever) et OCR des PDF scannés (`lightonocr-3-4b`, DEB-Q382) ; incidents et demandes séparés dans les graphiques, DEB-Q363 ; chantier seulement par décision du développeur) : validation du modèle de secours (DEB-Q450) ; temps d'Albert SEUL par appel (option a de DEB-Q316, colonne au schéma) ; statistique de l'échange (tours, temps cumulé, médiane, min, max, tours hors périmètre ; tokens si `usage` est stocké) ; deux catégories par demande (union des grilles) ;
déploiement (synthèse n° 2, hors W par DEB-Q263) : `modulepreload` des imports du manifeste, cache immuable de
`dist/assets`, compression ; relance groupée (DEB-Q111) ; ponctuation d'une dictée au curseur (DEB-A7) ; courriel au
chef de service, habilitations, instruction XA / SICCRF, rapprochement de demandes, tableau de bord (hors du périmètre de GR), synthèse CODIR /
COPIL, export PDF ; renommage d'`AssistantIAAlbert`, adaptateur natif Claude (DEB-Q106) ; journal
Serilog (DEB-Q73, DEB-Q303) ; secrets en base chiffrés par AES (place de la clé AES) (DEB-Q300) ; commentaires de la sonde K3 (DEB-Q247) ; marge du délai de classement (25,4 s
pour 30 s) ; quota d'Albert en production (DEB-Q230) ; priorité d'un incident dans la grille
des demandes (colonne, schéma 4) et dans le .docx FEB (DEB-Q283). Toute idée nouvelle s'ajoute ici.

## §7. Prochaine session

Pièces : bloc ÉTAT ; le rapport de la sonde de lecture ; serveur accessible, le rapport de la sonde RF0 (jamais la base).
Leçons : un script de sonde téléchargé se lance après `Unblock-File` (HP2) ; `dotnet` choisit son SDK d'après le `global.json` du dossier COURANT ; le `TargetPath` d'un projet de tests est
une `.dll`, lancée par `dotnet <dll>` ; `Appliquer-Lot` compile en Release ; un script de plusieurs lignes se livre en
fichier `.ps1` ; `Lancer-TestsUnitaires` ne compile pas (`dotnet build -c Release` avant) ; aucun VPN au poste pendant
une sonde ni une vérification au navigateur (le proxy de l'entreprise s'impose) ; aucun 429 provoqué sur le quota partagé d'Albert (pannes prouvées au banc et par faux transport) ;
`Livrer-Executable` refuse un HEAD déjà livré (HAR-Q40) : lire `api/sante` avant de la demander (GR3).
