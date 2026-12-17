# Prompt de reprise — Demonstrateur

> Mis à jour le 17/12/2026 par le lot U6c (mesures de U5 à U6b, DEB-Q321 à DEB-Q324). Règles génériques : harnais central,
> `regles\regles-de-travail.md` (v5) ; modèle de projet : `regles\harnais-modele-generique.md` (v2) ; front :
> `regles\gabarit-frontend-vite-aspnet.md` ; outillage : `C:\Dev\Harnais\docs\specification-harnais-central.md` (fait foi).
> Historique détaillé : `docs/historique-Demonstrateur.md` (non envoyé par défaut). Documents hors dépôt dont dépend ce
> prompt (DEB-D2, tenu par le développeur, joint aux sessions qui en ont besoin) : cahier des charges
> `Expression_de_besoin_demonstrateur_IA_SICCRF.docx` (document de cadrage, novembre 2026) ; pour W2, la spécification
> du harnais central ci-dessus (DEB-Q264). Le modèle `FEB.docx` est versionné depuis I2, nettoyé (DEB-Q9, DEB-Q33).

## ▶ ÉTAT AU 17/12/2026 (V3 : W, X, Y, Z clos ; U : reste le critère 5) — À LIRE D'ABORD

Ce bloc décrit l'état APRÈS le commit du lot qui l'écrit (U6c) : la session qui le reçoit trouve U6c à HEAD.

**Où on en est** : V1 et V2 closes ; **V3** (`specifications/plan-v3.md`) : liste fermée W, X, U, Y, Z (DEB-Q256, DEB-Q257 ;
Y par DEB-Q304, Z par DEB-Q315). **X clos** (05/12). **W clos** le 12/12 (plan-v3 §3.13) et **Y clos** le 12/12 (§9.7) : site publié
sur le serveur de développement par les pipelines, fonctionnel, fiches créées avec le login du testeur, sur la
DÉCLARATION du développeur (DEB-Q319) ; non mesurés : URL du fichier des secrets et de la base en 404 ou 403, `PUT` sans
405, version servie (sonde hors dépôt `W3\Controler-Serveur-W3f.ps1`, lecture seule, recommandée). **U** (§8) : U1 à U4c
tenus ; critères 2 et 3 tenus (U6b, DEB-Q323, §8.12) ; reste le critère 5. **Z clos** le 12/12 (§10.6). Sécurité (HY4, DEB-Q320) : `Verifier-Securite` conforme attendu, exception `masquage` du chemin des secrets ; aucun secret dans l'historique. Pipelines (DEB-Q310) : `ExpressionBesoin/pipelines/`, W3i à W3s ;
`docs/deploiement-serveur-Demonstrateur.md` ; `docs/exploitation-fichier-secrets.md`.
**Prochaine action** : critère 5 de U : `npm test`, `Publier-Branche -Confirmer`, `Sauvegarder-Depots` : **U clos** ;
puis contrôle de clôture de la V3 (plan-v3 §6) ; comptes à l'ouverture (1747 attendus ; Vitest 774).
**Ouverture de la session suivante** (site `dotnet run` arrêté : il verrouille les DLL de `bin\Debug`), SANS
`-AvecHarnais` ; un écart d'une commande du harnais reste un lot du harnais :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Ouvrir-Session -BrancheAttendue main
    # attendu : « SESSION PRÉPARÉE : 8 pièce(s) dans C:\Dev\Sessions\Demonstrateur\<horodatage> » ; joindre ces
    # 8 pièces et donner ce compte.

**Décisions récentes** : DEB-Q321 à DEB-Q324 (U5, U6) ; DEB-Q320 (exception de sécurité) ; DEB-Q315 à DEB-Q318 (Z) ; DEB-Q319 (clôture de W et Y) ; DEB-Q310 à DEB-Q314 (pipelines, base, SDK, Node) ; DEB-Q303 à
DEB-Q309 (Y) ; DEB-Q299 à DEB-Q302 (secrets) ; DEB-Q295 à DEB-Q298 (U3, badge masqué) ; harnais : HAR-Q47.
**Anomalies ouvertes** : reliquat DEB-A7, DEB-A13, DEB-A15 (DEB-A23, DEB-A24 closes par W3f). Hygiène : DEB-HY3 (§6).
**Questions ouvertes** : DEB-Q312 (version d'Azure DevOps Server) ; DEB-Q128 ; DEB-Q109,
DEB-Q111 (reliquat).

## §0. Protocole (propre au projet)

| Emplacement | Valeur |
| --- | --- |
| Racine | `C:\Dev\Demonstrateur` ; solution `ExpressionBesoin/ExpressionBesoin.slnx` |
| Configuration | `harnais.config.psd1` (dépôt « Demonstrateur », type `Projet`, `HarnaisMinimal` 1.10.0, section `Livraison` depuis W2) ; `Session.Documents` : ce prompt et plan-v3 (DEB-Q260 ; plans V1 et V2 figés, lus dans l'archive) |
| Projets de tests | `ExpressionBesoin/tests/ExpressionBesoin.{Domain,Application,Infrastructure,Web,Architecture}.Tests` (tous dans `Lot.TestsUnitaires`) |
| Couverture | `ExpressionBesoin/coverage-baseline.json` (100 / 100 depuis `a73cb7e`), `coverage-dette.txt` (vide) ; mesurés : Domain, Application, Infrastructure, Web |
| Outils | SDK 10.0.404 bloqué par `global.json` à la racine (`rollForward: disable`, DEB-Q47, DEB-A2 ; version : DEB-Q313) ; garde `VerifierSdk` ; .NET 11 installé, non utilisé ; dotnet-coverage 18.12.0, ReportGenerator 5.6.0 |
| Paquets | `nuget.config` : nuget.org seul (DEB-Q11) ; versions centralisées (`Directory.Packages.props`) |
| Tests du front | `ExpressionBesoin/src/ExpressionBesoin.Web/ClientApp/tests` (Vitest 5, 22 fichiers) ; contrats `tests/contrats/*-reference.json` |
| Front | Node.js 26.13.1 LTS au poste (DEB-D7 ; 24 accepté, DEB-Q314) ; `node_modules` versionné (DEB-D6), Windows x64 ; `npm ci` seulement s'il manque |
| Données | fictives ; SQLite hors dépôt, `Fiches:Base` par environnement (DEB-Q54, DEB-Q55) : poste `C:\Dev\Demonstrateur-data\fiches.db` ; IIS local (W) `C:\Dev\Demonstrateur-data-iis\fiches.db` par variable du pool (DEB-Q261) ; serveurs `D:\Donnees\…` (à confirmer) ; variable `Fiches__Base` prioritaire |
| Dépôt distant | `https://github.com/falyanak/Demonstrateur.git`, **public**, `main` ; publication par le développeur (`Publier-Branche -Confirmer`, seule depuis OT12, harnais v1.11.0, HAR-Q47 ; en cas d'échec, la ligne de DEB-D9, §3) |
| Identifiants | `DEB-D…`, `DEB-A…`, `DEB-Q…`, `DEB-HY…` ; pris : DEB-D1 à DEB-D9, DEB-Q1 à DEB-Q324, DEB-A1 à DEB-A24 (ouvertes : A7, A13, A15), DEB-HY1 à DEB-HY3 ; mutations M1 à M72, MF1 à MF124, MU1 à MU25 (sondes de U) ; lettres prises : P, B, I, F, L, A, S, R, HY, E, T, K, G, W (W0, W1, W1b, W1c, W1d, W2, W2b, W2c, W2d, W2e, W3 non commité, W3b, W3d, W3e, W3c, W3g, W3h, W3i, W3j, W3k, W3l, W3m, W3n, W3o, W3p, W3q, W3r, W3s, W3f ; clos), X (X0, X1, X1b, X2, X2b, X2c, X2d ; clos), U (U0, U1, U1b, U2, U2b, U3 non commité, U3b, U3c, U4, U4b, U4c, U5 et U5b hors dépôt, U6, U6b, U6c ; ouvert), Y (Y0, Y1 non commité, Y1b, Y1c, Y2 ; Y3 porté par W3f ; clos), Z (Z0, Z1, Z2 ; clos), HY4 (sécurité) ; écartées : N, C, D, M, V, Q, J, O, H ; « A9 » évité (DEB-Q163) ; détail des lots : historique |

Ligne enchaînée du projet (zip portant `DEPOT.txt` = « Demonstrateur ») ; couverture mesurée avant le commit (DEB-Q125 ;
site arrêté) ; un lot de documents seuls peut s'en passer :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Appliquer-Lot NOM; if ($?) { Lancer-Couverture; if ($?) { git add -A; git commit -m "NOM : …" } }

Livraison sur l'IIS local (W2, DEB-Q264 ; HEAD publié ; aperçu, puis la même ligne suivie de `-Confirmer`) ; preuve :
`https://localhost/Demonstrateur/api/sante`, journal `C:\inetpub\Demonstrateur\livraisons.json` ; essai du retour arrière
(W2b, DEB-Q269) : la même ligne suivie de `-EssaiRetourArriere`, puis de `-EssaiRetourArriere -Confirmer` :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Livrer-Executable

Lancer le site : `npm run dev` dans `ClientApp` (Vite, 5173) ET profil `Localhost` (`http://localhost:5080`) ; ouvrir
5080 ; contrôle : `GET api/sante`. IA : `IA:Profil` (A6) ; clé dans la variable nommée par le profil (`ALBERT_API_KEY`,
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
`specifications/plan-v3.md` (DEB-Q256 et suivantes).

| Chantier | Lots | État |
| --- | --- | --- |
| V1 : P, B, I, F, HY, L, A, S, R | P0a à R1b | **V1 close** (C5, R1b `5d21418`) ; plan v1 §7, historique |
| V2 : E, A (repris), T, K, G | E1 à E8b, A8 à A8d, T0 à T5b, K0 à K3b, G0 à G2b | **V2 close** le 04/12/2026 (contrôle de clôture, HEAD `0013f458b8ff`) ; plan-v2 §2 à §9 |
| W — mise en service sur IIS (V3) | W0 à W3s, W3f | IIS local clos le 05/12 ; fichier des secrets (W3 à W3e), chemin du serveur (W3c), WebDAV retiré (W3g), pipelines (W3i à W3s) ; **W clos** sur le serveur le 12/12 (W3f, DEB-Q319) ; plan-v3 §3 |
| X — grille des demandes (V3) | X0 à X2d, X2b | ouvert le 05/12/2026 (DEB-Q272 à DEB-Q275) : tri et filtre purs, colonne Catégorie (schéma 3) ; X0 (`9836f0c`, documents) ; X1 (code, 2 échecs, non commité) ; X1b (`485639f`) : critère 1 tenu ; X2 (`98285ba`) livré : DEB-A18, DEB-A19 ; X2c (`6cafb53`) ; X2d (`937e079`, DEB-Q277) ; X2b : **X clos** (05/12/2026) ; plan-v3 §7 |
| U — qualification d'incident (V3) | U0 à U4c | ouvert le 05/12/2026 (DEB-Q279 à DEB-Q298) : U1 tenu (§8.6) ; U2 : critère 1 (§8.8) ; U3b tenu (§8.9) ; U4 : critère 4 (§8.10) ; U4c : badge masqué (§8.11) ; reste U5 ; critère plan-v3 §8.3 |
| Z — temps de réponse de l'IA (V3) | Z0 à Z2 | Z1 (`d8dad5b`) : durée pure, `dureeMs`, note de la bulle ; **Z clos** le 12/12/2026 ; plan-v3 §10 |
| Y — login Windows du testeur (V3) | Y0 à Y2, W3f | Y1b (`POST api/fiches` authentifiée, schéma 4) ; Y2 (`2a1e842`, colonne « Login Windows ») ; **Y clos** le 12/12 (W3f, DEB-Q319) ; plan-v3 §9 |

Dernière mesure (`Appliquer-Lot Z1`, HEAD `d8dad5b`) : Domain 606, Application 249, Infrastructure 395, Web 391,
Architecture 57, **total 1698**, 0 échec ; couverture 3829/3829, 1642/1642 ; Vitest **774** ; détail : plan-v3 §10.6.

## §2. Points ouverts

1. Chantier Z clos (plan-v3 §10.6) : `DureesTour` (pure, Application) sert au tour et à l'historique ; l'export des cas
   de sonde porte aussi `dureeMs` (même `EchangeVue`) ; serveur de développement : par les pipelines (DEB-Q310).
2. Sondes, jeu d'essai et rapports HORS DÉPÔT : `C:\Dev\Sondes\Demonstrateur\` (W2 : `Preparer-IIS-Administrateur.ps1`,
   `Preparer-IIS-Developpeur.ps1`, `commande-administrateur.txt` ; U : jeu d'essai, sondes de classement et de relevé,
   consignes candidates, rapports, `LISEZMOI-U.md`, chargent les modules de T1 ; T1 version K3, `LISEZMOI-T1.md`, ses
   commentaires citent à tort « DEB-Q238, DEB-Q239 », lire DEB-Q249, DEB-Q250 ; G2 ; `Cas\`) ; à rejouer à tout
   changement des consignes ou de la grille (`specifications/triage/`). Quota d'Albert : 500 requêtes par 24 heures
   glissantes (`Sonder-Classement.ps1 -Apercu`) ; une passe de classement et une de parcours (≈ 208) par fenêtre.
   Sauvegarde : `C:\Dev\Sauvegardes` encore « provisoire ».
3. Profil Claude essayé quand la clé et l'accord arrivent (DEB-Q107, DEB-Q129) ; DEB-Q128 à confirmer.
4. Harnais central : OT12 et OT12b commités (v1.11.0, HAR-Q47) ; réserve levée le 06/12/2026 (U3b publié hors de
   l'entreprise par `Publier-Branche -Confirmer` seule), à inscrire par un lot du harnais. OT2 (`TestsFront` : Vitest lancé à la main en attendant) ; HAR-A7, HAR-A8 ; **HAR-Q48** (proposée
   le 06/12/2026, « plus tard ») : `-AvecHarnais` n'ajouterait plus que `Lancer-TestsOutils` (Pester 4), Pester 3 réservé
   à `Appliquer-Lot` des lots du harnais (les deux suites déjà passées à l'application du HEAD chargé). Leçons à verser
   par un lot du harnais : (a) gabarit front (dossiers en point de `node_modules`, versions alignées sur DEB-D7) ; (b)
   `Invoke-RestMethod` de 5.1 et tableaux JSON ; (c) dossier de données `C:\Dev\<Depot>-data` (DEB-Q57) ; (d)
   `global.json` à la racine (DEB-A2) ; (e) couverture dans `Appliquer-Lot` (DEB-Q125) ; (f) identifiants cités avec
   un libellé parlant ; (g) variables d'un site IIS posées au niveau du pool (DEB-Q261) ; (h) `powershell.exe -Command
   "…"` : la console appelante remplace `$_` avant l'appel (guillemets simples) ; (i) un identifiant cité par un script
   hors dépôt est inscrit dans un document versionné du même lot (DEB-Q270) ; (j) un comportement de navigation du front
   se vérifie au banc Chromium avant livraison (X2, X2c, X2d) ; (k) `Publier-Branche` dans l'entreprise : sans proxy,
   `github.com` non résolu (code 128) ; dépannage `git push origin main` (W3g) ; (l) `Livrer-Executable` : après la
   bascule de `current`, IIS garde la configuration de l'ANCIENNE cible ; relue en datant le `web.config` de la version
   précédente (W3g, plan-v3 §3.12) ; (m) Windows PowerShell 5.1 : corps d'une réponse en erreur dans `ErrorDetails`.

## §3. Décisions ACTÉES — ne pas rouvrir

Détail, date et justification : plan v1 §8 (DEB-Q1 à DEB-Q142), plan-v2 §4 (DEB-Q143 à DEB-Q255), plan-v3 §4.

| N° | Décision |
| --- | --- |
| DEB-Q323 | (16/12/2026 ; plan-v3 §8.12) Réponse incertaine à la question d'un fait : fait INCONNU pour tout le dialogue ; garde PURE relue à chaque tour, avant la fusion. |
| DEB-Q321, DEB-Q322, DEB-Q324 | (12/12/2026 ; plan-v3 §4) Parcours U : fait faux ou inventé non conforme ; 2 passes par 24 h ; plafond = référence + 3. |
| DEB-Q320 | (16/12/2026 ; plan-v3 §4) `Hebergement:FichierSecrets` est un chemin : exception `masquage` commentée dans `securite-exceptions.txt` (racine de lot) ; clé et adresse absentes de l'historique, rien à changer. |
| DEB-Q315 à DEB-Q318 | (12/12/2026, « recommandations ok » ; plan-v3 §4, §10) Chantier Z (révise DEB-Q256) : durée = `fin − debut` des échanges stockés, PURE, aucun schéma changé ; `dureeMs` en dernier de `EchangeVue`, `TourVue` ; « Réponse en 4,2 s » dans la bulle. |
| DEB-Q319 | (12/12/2026, déclaration du développeur ; plan-v3 §3.13, §9.7) W et Y clos sur le serveur sans sortie relevée ; DEB-A23, DEB-A24 closes ; URL des secrets et de la base, `PUT`, version servie non mesurés (sonde recommandée). |
| DEB-Q314 | (08/12/2026, « C ») Node 24 ou 26 acceptés (`engines`, `build.yml`) ; poste en 26, agent en 24 ; révise DEB-D7 (exigence). |
| DEB-Q313 | (08/12/2026, réponse du développeur : il ne touche pas à l'agent) SDK du projet = 10.0.404, celui de l'agent de build, sur le poste aussi ; `rollForward: disable` maintenu. Révise DEB-Q47 sur la version seule. |
| DEB-Q310, DEB-Q311 | (07/12/2026, W3j ; plan-v3 §4) Déploiement sur le serveur de développement par pipelines Azure DevOps (`ExpressionBesoin/pipelines/`), conduits par le développeur (serveur, proxy) ; remote `azure` ; aucune valeur du serveur versionnée ; couverture au poste ; révise DEB-Q309 (moyen) et DEB-Q300. Base du serveur : `Fiches:Base` dans `appsettings.Development.json` (révise DEB-Q248, chemin seul). |
| DEB-Q298 | (06/12/2026 ; plan-v3 §8.11) Badge « Priorité » masqué (`PRIORITE_AFFICHEE = false`) ; priorité calculée, stockée, rendue par l'API. |
| DEB-Q295 à DEB-Q297 | (06/12/2026 ; plan-v3 §4, §8.9) Tour d'un incident : faits annoncés à l'IA, schéma `reponse_fiche_incident`, prompt d'une demande inchangé ; `qualification` facultative au JSON de la fiche, en dernier de `FicheVue` (`null` pour une demande). |
| DEB-Q303 à DEB-Q309 | (06/12/2026 ; plan-v3 §4, §9) Serilog au reliquat ; chantier Y dans la V3 (révise DEB-Q256) : login Windows du CRÉATEUR, lu par `POST api/fiches` seule authentifiée (révise DEB-Q166 sur cette route ; sondes en `-UseDefaultCredentials`), JSON `creePar`, schéma 4, `creePar` en dernier du résumé, colonne « Login Windows » ; flux fictif, API de la fiche et .docx inchangés ; login jamais journalisé ; Y avant UN déploiement de W3c et Y, puis U5. |
| DEB-Q301, DEB-Q302 | (06/12/2026, réponses du développeur ; plan-v3 §4, §3.11) Fichier des secrets du serveur de développement : `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\secrets\secrets.json`, dans `appsettings.Development.json` ; dossier hors de toute arborescence servie par IIS ; preuve : URL du fichier non servie (404 ou 403). |
| DEB-Q299, DEB-Q300 | (06/12/2026 ; plan-v3 §4, §3.11) Adresse du proxy et clé d'Albert d'un serveur dans un FICHIER DES SECRETS hors dépôt et hors des versions, dossier à part des administrateurs, chemin par `Hebergement:FichierSecrets` ; variables prioritaires ; jamais dans un `appsettings` versionné (dépôt public). W3 avant U5 ; pipeline Azure DevOps et secrets chiffrés en base : évolutions. |
| DEB-Q294 | (05/12/2026 ; plan-v3 §3.10) Adresse du proxy des serveurs : `http://`, nom DNS complet, port, donnée par l'exploitation. |
| DEB-D9 | (05/12/2026) Push de dépannage après `Publier-Branche -Confirmer` tant qu'OT12 n'était pas livré ; caduque depuis OT12 (U2b publié par `Publier-Branche -Confirmer` seule) ; ligne exacte : historique. |
| DEB-Q285 à DEB-Q293 | Chantier U, mesures de U1 et domaine (plan-v3 §4, §8.6, §8.7) : faits relevés dans tous les messages, demandés une fois, seuls les nécessaires ; « à qualifier » sans réponse ; prochaine question choisie par le Domaine. |
| DEB-Q279 à DEB-Q284 | Chantier U (plan-v3 §4, §8) : lettre U ; `nature` (`incident`, `demande`) rendue par le classifieur, schéma strict, inconnue → `demande` (révise DEB-Q116 : nature stockée) ; priorité P1 à P4 PURE, matrice impact × urgence, sécurité → urgence haute, fait manquant → « à qualifier », jamais proposée par l'IA ; faits d'une checklist par catégorie en données (`specifications/triage/checklist-U.json`), choisis par l'application, rédigés et relevés par l'IA sous garde-fous, un appel par tour ; JSON de la fiche et badge sur la page Dialogue (grille et .docx au reliquat) ; critère par sondes (≈ 20 incidents, 5 demandes, trois passages ; aucune sous-estimation d'un P1 ou d'un P2), mesure de référence avant tout code. |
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
specifications/  plan-demonstrateur.md (V1, figé)  recette-R1.md  plan-v2.md (V2, figé)  plan-v3.md (V3, W0)  triage/ (consignes-T1, consignes-U-classement, consignes-U-releve, grille-T1, checklist-U)
ExpressionBesoin/
  ExpressionBesoin.slnx  nuget.config  Directory.Build.props (garde VerifierSdk)  Directory.Packages.props
  .config/dotnet-tools.json  coverage-baseline.json  coverage-dette.txt
  src/ExpressionBesoin.Domain/          Resultat, ListeImmuable ; Fiches/ Catalogue, FicheBesoin, Fiche, Completude, Triage,
                                        GrilleObligatoires, Dialogue, Cycle, Numerotation, ReponseIA, ContenuDocument, Transitions,
                                        Qualification, ChecklistIncident, Incidents (U2)
  src/ExpressionBesoin.Application/     Fiches/ Ports, Modeles, DecisionsFiches (pures), ServiceFiches (coquille), Menage, Cas ;
                                        Dictee/ ITranscripteur, DecisionsDictee, ServiceDictee
  src/ExpressionBesoin.Infrastructure/  Fiches/ CodecFiche, SchemaFiches, DepotFichesSqlite, RessourcesTriage ; Sqlite/ ;
                                        Organisation/ ; Documents/ (FEB) ; IA/ (assistant, classifieur, transcripteur, purs et
                                        coquilles) ; Reseau/ ReglageProxy, Contournement, ProxyExplicite, TransportHttp (G1)
  src/ExpressionBesoin.Web/             Program.cs (composition ; page d'erreur : DEB-A16) ; Sante/ ; Hebergement/ (Composition*,
                                        EnvironnementExtensions, DepotCas) ; Api/ ; Vite/ ; Controllers/ ; Views/ ;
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
| API des fiches | plan v1 §5 ; 404 / 409 / 422, panne 503 `panne.technique` ; `X-Agent` ; ménage, cas, dépôt de cas réservés au poste (`menage.indisponible`, `cas.depotIndisponible`) ; `PUT …/categorie`, `GET api/categories` | `PointsFichesTests`, `ParcoursFicheTests`, `StatutHttpTests`, `PointsMenageTests`, `PointsDepotCasTests`, `PointsCategorieTests` |
| JSON de l'API | `Web/Api/Vues.cs`, camelCase ; fiche : `id, numero, statut, enTete, rubriques, obligatoires, remplies, complete, modifiable, prochaineRubrique, confirmeeLe, decisions, classement, qualification` (U3) ; `cycle` en dernier de la consultation ; échange : `auteur, texte, le, dureeMs` ; tour : `message, horsPerimetre, ecartees, fiche, dureeMs` (Z1) ; résumé de la liste : `id, numero, intitule, demandeur, statut, creeeLe, confirmeeLe, classement, creePar` (Y1) | `FicheVueTests`, `DureeVueTests`, `contrats.test.ts`, `duree.test.ts`, `qualification.test.ts`, `liste-reference.json` |
| Pages | `GET /` (liste), `GET /Home/Dialogue/{id}` ; identité Windows exigée, `Home/Error` et API anonymes ; thème posé dans le `<head>` | `PointsFichesTests`, `AuthentificationTests`, `ThemeTests`, `themeInitial.test.ts` |
| Message d'un tour | message de l'IA sans ses « ? », puis « Libellé : » et la question (candidate sous garde-fous ou question type) ou relance fixe ; phrase `Triage.ClassementManquant` en tête si le classement a manqué | `DialogueTests`, `DecisionsFichesTests` |
| IA réelle | `POST {Point}/chat/completions`, `json_schema` strict (`reponse_fiche`, `reponse_fiche_incident` depuis U3, `triage_demande` avec `nature`) ; transport unique, proxy par environnement (G1) | `PromptFicheTests`, `AssistantIAAlbertTests`, `CompositionIATests`, `CompositionReseauTests`, `ConfigurationEnvironnementsTests` |
| Dictée | `POST api/dictee`, WAV canonique (16 kHz, mono, ≤ 4 000 044 octets) → `{ texte }` ; refus `dictee.*` (422), panne 503 | `DecisionsDicteeTests`, `PointsDicteeTests`, `wav.test.ts` |
| Document .docx | modèle FEB embarqué ; DEB-Q35 à DEB-Q37 (octets stables) | `GabaritFebTests`, `GenerateurDocumentFebTests` |

## §6. Reliquat, hygiène, leçons

Anomalies ouvertes : DEB-A7 (dictée au milieu d'une
phrase ; DEB-Q135) ; DEB-A13 (Firefox sans authentification Windows automatique vers `localhost` ; DEB-Q168) ;
DEB-A15 (premier message « incertain » sans catégorie ; DEB-Q246). Closes : historique.
**Hygiène** : DEB-HY3 (05/12/2026, « plus tard ») : l'hôte de test garde le fournisseur `EventLog` d'ASP.NET Core ;
chaque exécution des tests écrit 5 erreurs voulues (pannes d'essai) dans le journal Application du poste, mêlées à
celles du site sous IIS ; correction envisagée : retirer ce fournisseur dans `UsineWeb`. **Pour W3** : clés Data
Protection en mémoire seulement sous l'identité du pool (avertissement au démarrage, sans effet tant qu'aucun jeton
anti-falsification ni cookie d'authentification n'existe) ; adresse et clé jamais écrites dans un document (DEB-Q245, DEB-Q299).
**Évolutions hors V3** (V4 seulement par décision du développeur) : deux catégories par demande (union des grilles) ;
déploiement (synthèse n° 2, hors W par DEB-Q263) : `modulepreload` des imports du manifeste, cache immuable de
`dist/assets`, compression ; relance groupée (DEB-Q111) ; ponctuation d'une dictée au curseur (DEB-A7) ; courriel au
chef de service, habilitations, instruction XA / SICCRF, rapprochement de demandes, tableau de bord, synthèse CODIR /
COPIL, export PDF ; renommage d'`AssistantIAAlbert`, adaptateur natif Claude (DEB-Q106) ; version optimiste des fiches
(DEB-Q26), journal Serilog (DEB-Q73, DEB-Q303) ; secrets en base chiffrés par AES (place de la clé AES) (DEB-Q300) ; commentaires de la sonde K3 (DEB-Q247) ; marge du délai de classement (25,4 s
pour 30 s) ; quota d'Albert en production (DEB-Q230) ; priorité d'un incident dans la grille
des demandes (colonne, schéma 4) et dans le .docx FEB (DEB-Q283). Toute idée nouvelle s'ajoute ici.

## §7. Prochaine session

Acquis : V1 et V2 closes ; V3 : **W**, **X**, **Y**, **Z clos** (plan-v3 §3.13, §7.8, §9.7) ; U1 à U4c tenus (plan-v3 §8.6 à
§8.11). Plan ordonné : critère 5 de U ; contrôle de clôture
de la V3. Pièces : celles d'`Ouvrir-Session` (8), avec leur compte.
Leçons : `dotnet` choisit son SDK d'après le `global.json` du dossier COURANT (un script hors dépôt se place à la racine
du dépôt ou du clone) ; le `TargetPath` d'un projet de tests est une `.dll`, lancée par `dotnet <dll>` ; `Appliquer-Lot`
compile en Release : un diagnostic relance la `.dll` Release ; un script de plusieurs lignes se livre en fichier `.ps1` ; `Lancer-TestsUnitaires` ne compile
pas (`dotnet build -c Release` avant) ; aucun VPN au poste pendant une sonde (U5b, U6).
