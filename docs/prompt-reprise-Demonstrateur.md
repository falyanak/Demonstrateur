# Prompt de reprise — Demonstrateur

> Mis à jour le 29/11/2026 par le lot T3 (V2 : chantier T, Infrastructure et Web du triage ; DEB-Q207 à DEB-Q214). Règles génériques : harnais central,
> `regles\regles-de-travail.md` (v5) ; modèle de projet : `regles\harnais-modele-generique.md` (v2) ; front :
> `regles\gabarit-frontend-vite-aspnet.md` ; outillage : `C:\Dev\Harnais\docs\specification-harnais-central.md` (fait foi).
> Historique détaillé : `docs/historique-Demonstrateur.md` (non envoyé par défaut). Documents hors dépôt dont dépend ce
> prompt (DEB-D2, tenu par le développeur, joint aux sessions qui en ont besoin) : cahier des charges
> `Expression_de_besoin_demonstrateur_IA_SICCRF.docx` (document de cadrage, novembre 2026). Le modèle `FEB.docx` est
> versionné depuis I2, nettoyé de ses métadonnées (DEB-Q9, DEB-Q33).

## ▶ ÉTAT AU 29/11/2026 (V1 close ; V2 : chantier E clos ; chantier T, T3 livré) — À LIRE D'ABORD

**Où on en est** : **V1 close** (C5 du 28/11/2026, `5d21418` ; plan v1.35 figé, DEB-Q140). V2 : plan
`specifications/plan-v2.md`. **Chantier E clos le 29/11/2026** (E1 à E8, A8, A8c ; E8 `63e23c3`). Cas de sonde dans
`C:\Dev\Sondes\Demonstrateur\Cas\` (export du 29/11/2026 : 19 cas ; dépôts d'E8). Synthèses n° 1 et n° 2 hors dépôt.
**Chantier T** (triage, plan-v2 §6) : T0 (`4d1a9b2`) ; **T1 atteint** (sondes hors dépôt : catégorie 84 / 84, 0 refus ni
acceptation à tort ; référence des parcours 45 / 67, `rapport-parcours-20261129-200946.json`) ; T1d (`db30ae2`) ;
**T2 atteint** (`30fffd6`, **1123 MESURÉS**, publié, sauvegardé) ; **T3 livré** (Infrastructure et Web, plan-v2 §6.7 ;
forme : DEB-Q207 à DEB-Q214) : 1181 tests ESTIMÉS (Infrastructure 288, Web 267), Vitest 550 (réplique).
**Prochaine action** : appliquer **T3** (ligne enchaînée, couverture) ; puis critère de T3 : sonde de classement, et
sonde de parcours avec `-Reference` sur une base de sonde neuve (`LISEZMOI-T1.md` §2, §3) ; publier, sauvegarder ;
nouvelle session ; **T4** (front : badge, choix de la catégorie).
**Ouverture de la session suivante** (site arrêté : il verrouille les DLL de `bin\Debug`) :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Ouvrir-Session -BrancheAttendue main
    # attendu : « SESSION PRÉPARÉE : 9 pièce(s) dans C:\Dev\Sessions\Demonstrateur\<horodatage> » ; joindre toutes
    # les pièces et donner leur compte.

**Décisions récentes** : DEB-Q143 à DEB-Q214 (plan-v2 §4). **Anomalies ouvertes** : DEB-A7 (V2, DEB-Q135) ; DEB-A10,
DEB-A12 (V2, chantier T) ; DEB-A13 (Firefox, sans correction : DEB-Q168).
**Questions ouvertes** : DEB-Q128 (appliquée, à confirmer), DEB-Q109 à DEB-Q111 (V2).

## §0. Protocole (propre au projet)

| Emplacement | Valeur |
| --- | --- |
| Racine | `C:\Dev\Demonstrateur` ; solution `ExpressionBesoin/ExpressionBesoin.slnx` |
| Configuration | `harnais.config.psd1` (dépôt « Demonstrateur », type `Projet` depuis P0, `HarnaisMinimal` 1.9.0) |
| Projets de tests | `ExpressionBesoin/tests/ExpressionBesoin.{Domain,Application,Infrastructure,Web,Architecture}.Tests` (tous dans `Lot.TestsUnitaires`) |
| Couverture | `ExpressionBesoin/coverage-baseline.json` (100 / 100 depuis `a73cb7e`), `ExpressionBesoin/coverage-dette.txt` (vide) ; projets mesurés : Domain.Tests, Application.Tests, Infrastructure.Tests, Web.Tests ; assemblies attendues : Domain, Application, Infrastructure, Web |
| Outils | SDK 10.0.403, bloqué par `global.json` (`rollForward: disable`, DEB-Q47), à la RACINE du dépôt depuis HY3 (DEB-A2) ; garde `VerifierSdk` (`Directory.Build.props`, `SdkAttendu`) ; .NET 11 installé, non utilisé ; `.config/dotnet-tools.json` : dotnet-coverage 18.12.0, ReportGenerator 5.6.0 (HY1) |
| Paquets | `nuget.config` du projet : nuget.org seul (DEB-Q11) ; versions centralisées dans `Directory.Packages.props` |
| Tests du front | `ExpressionBesoin/src/ExpressionBesoin.Web/ClientApp/tests` (Vitest 5, 17 fichiers depuis E3) ; contrats partagés `tests/contrats/{fiche,consultation,tour,liste,dictee,menage,depot-cas}-reference.json` |
| Front | Node.js 26.13.1 LTS et son npm (DEB-D7) ; `node_modules` versionné (DEB-D6), Windows x64 ; `npm ci` seulement s'il manque ; versions exactes (`.npmrc`) |
| Données | fictives, jamais réelles ; base SQLite hors dépôt, `Fiches:Base` par environnement (DEB-Q54, DEB-Q55) : poste `C:\Dev\Demonstrateur-data\fiches.db` (`appsettings.Localhost.json`) ; serveurs `appsettings.{Staging,Production}.json` (`D:\Donnees\Demonstrateur-data[-staging]`, à confirmer) ; variable `Fiches__Base` prioritaire ; rien dans `appsettings.json` |
| Dépôt distant | `https://github.com/falyanak/Demonstrateur.git`, **public**, branche `main` ; publication par le développeur seul (`Publier-Branche -Confirmer`, Git Credential Manager) |
| Identifiants | `DEB-D…`, `DEB-A…`, `DEB-Q…`, `DEB-HY…` ; pris : DEB-D1 à DEB-D8, DEB-Q1 à DEB-Q214, DEB-A1 à DEB-A6 (closes), DEB-A7 (ouverte, V2), DEB-A8 (close par E1c), DEB-A9 (close par A8), DEB-A10 (ouverte, V2), DEB-A11 (close par A8c), DEB-A12 (ouverte, V2), DEB-A13 (ouverte, Firefox), DEB-HY1, DEB-HY2 (closes) ; mutations M1 à M10, MF1 à MF67 (front) ; lettres de chantier prises : P, B, I, F, L, A, S, R, HY, E, T (V2 : T0, T1, T1b, T1c, T1d, T2, T3 ; E1 à E6, E6b, E6c, E6d, E3, E3b, E3c, E3d, E3e, E7, E8, E8b ; A8, A8c, A8d reprennent le chantier A ; « A9 » évité, homonyme de DEB-A9, DEB-Q163) ; « N » écarté (Helpdesk N1) |

Ligne enchaînée du projet (zip portant `DEPOT.txt` = « Demonstrateur ») ; couverture mesurée avant le commit (DEB-Q125 ;
site arrêté) ; un lot de documents seuls peut s'en passer :

    Set-Location C:\Dev\Demonstrateur; . C:\Dev\Harnais\outillage\Charger-Harnais.ps1; Appliquer-Lot NOM; if ($?) { Lancer-Couverture; if ($?) { git add -A; git commit -m "NOM : …" } }

Lancer le site : `npm run dev` dans `ClientApp` (Vite, 5173) ET profil `Localhost` de `launchSettings.json`
(`http://localhost:5080`) ; ouvrir 5080 ; contrôle : `GET api/sante`. IA : profil `IA:Profil` (A6) ; clé dans la
variable nommée par le profil (`ALBERT_API_KEY`, `ANTHROPIC_API_KEY`), jamais dans un fichier ; autre profil sans
toucher aux fichiers : `$env:IA__Profil = 'Scenarise'` (ou `Claude`) dans la console, avant `dotnet run`. L'arrêter
avant `Ouvrir-Session`, `Appliquer-Lot` ou `Compter-Tests` : il verrouille les DLL de `bin\Debug` (MSB3027). Pages
sous authentification Windows (E5) : Edge l'envoie sans invite ; Firefox demande le compte tant que `localhost` n'est
pas déclaré (`about:config` : `network.automatic-ntlm-auth.trusted-uris`, `network.negotiate-auth.trusted-uris`,
réglage non éprouvé ; DEB-A13). Tests du front :

    Set-Location C:\Dev\Demonstrateur\ExpressionBesoin\src\ExpressionBesoin.Web\ClientApp; npm test

## §1. Objectif et état

Démonstrateur d'un assistant conversationnel qui aide un agent à rédiger la fiche d'expression de besoin d'une
demande adressée au service informatique (DEB-Q89), au clavier ou dictée (S1) ; décision du chef de service simulée ;
fiche validée produite en .docx au modèle FEB ; page de liste des fiches et de leur statut. Plan, périmètre et critère
de fin de la V1 : `specifications/plan-demonstrateur.md` (v1.35, figé à la clôture de la V1) ; V2 :
`specifications/plan-v2.md` (créé par E1, DEB-Q140 ; chantiers, critères et décisions DEB-Q143 et suivantes).

| Chantier | Lots | État |
| --- | --- | --- |
| P — socle | P0a, P0, P0b | clos le 20/11/2026 : P0a (`56388a3`), P0 (`78ff21b`, base `a73cb7e`), P0b |
| B — métier (Domain, Application) | B1, B1b, B2, B2b | clos le 20/11/2026 : B1 (`3ee722c`), B1b (`17f3a8d`), B2 (`9007adf`), B2b |
| I — infrastructure | I1 (SQLite), I2 (.docx) | clos le 21/11/2026 : I1 (`f42de12`), I1b ; I2 relivré en I2a (`e28a964`), I2b |
| F — front | F1, F1b, F1c, F2, F2c, F3, F3b | clos le 21/11/2026 : F1 (`bfaaf97`), F2 (`ba3aafd`), F3 (`ce06fe6`) ; `TestsFront` attendu d'OT2 |
| Hygiène | HY1, HY1b, HY2, HY3 | clos le 21/11/2026 : HY1 (`d307a91`), HY2 (`9b21bdb`), HY3 (`fcdb37a`) |
| L — cycle de vie | L1, L1b, L2, L2b | clos le 21/11/2026 : L1 (`b275507`), L2 (`ec192e6`) |
| A — IA réelle | A1 à A7 (A7 relivré en A7a à A7c), A6, A6b ; A8 (V2) | clos le 22/11/2026 : Albert API (DEB-Q83), A7a (`868f549`), A6 (`3b81591`) ; repris en V2 : A8 (`1116342`, DEB-A9), A8c (`882cb76`, DEB-A11) atteints ; A8d (documents) |
| S — saisie vocale | S1, S1b | clos le 23/11/2026 : S1 (`e19ad55`), S1b (`390922e`) |
| R — recette | R1, R1b | clos le 28/11/2026 : R1 (`892e27e`), recette conforme ; R1b (`5d21418`) ; **V1 close** (C5) |
| E — ergonomie et démonstration (V2) | E1 à E8, E3 à E3e, E8b | clos le 29/11/2026 (ouvert le 28/11/2026, DEB-Q149) : E1 (`38b0805`), E2 (`da22b23`), E4 (`2f75f7d`), E5 (`5b57111`), E6 (`3043f78`), E6c (`eeca802`), E6d (`ed55bfb`), E3 (`86a6e21`, avec E3d `e1c3da1`, E3e `0688bd9`), E7 (`4c230b9`), E8 (`63e23c3`) ; E8b (documents) |
| T — triage de la demande (V2) | T0 à T1d, T2 à T4 | ouvert le 29/11/2026 (DEB-Q187) : T0 (`4d1a9b2`) ; T1 atteint (sondes hors dépôt, T1b, T1c) ; T1d (`db30ae2`) ; T2 (`30fffd6`) atteint ; T3 livré ; T4 à suivre (plan-v2 §6.4) |

Dernière mesure (`Compter-Tests` de l'ouverture du 29/11/2026, HEAD `30fffd6`, 0 échec) : Domain 425, Application 178,
Infrastructure 250, Web 247, Architecture 23, **total 1123** ; Vitest **550**, 17 fichiers ; cliquet 100 / 100.

## §2. Points ouverts

1. Chantier T (plan-v2 §6.4) : T3 livré, son critère se juge par les deux sondes ; T4 (front : badge, choix ; références `fiche-classee`, `categories`). Sondes,
   jeu d'essai (39 demandes, 12 parcours) et rapports HORS DÉPÔT : `C:\Dev\Sondes\Demonstrateur\T1\` (LISEZMOI-T1.md) ;
   grille et consignes mesurées dans le dépôt : `specifications/triage/`.
   Sauvegarde : `C:\Dev\Sauvegardes` encore « provisoire » ; dossier définitif à fixer côté harnais.
2. E3 (ménage) supprime aussi les fiches de la recette R1 (EB-2026-0020, EB-2026-0021) ; leurs résultats restent à
   l'historique. Synthèse n° 1 (DEB-Q177) : document claude.ai hors dépôt, non nécessaire aux sessions.
3. Profil Claude essayé quand la clé et l'accord arrivent (DEB-Q107, DEB-Q129) ; DEB-Q128 à confirmer.
4. Chemins des serveurs (DEB-Q55) à confirmer avec l'exploitation avant toute publication IIS (V2, DEB-Q56) ; un
   changement = deux fichiers et `ConfigurationEnvironnementsTests`. Sous IIS, l'authentification Windows se règle dans
   IIS (DEB-Q167).
5. Harnais central : OT2 (`TestsFront` : Vitest lancé à la main en attendant) ; HAR-A8 (`Publier-Branche` sans
   `credential.helper`) ; leçons à verser par un lot du harnais : (a) gabarit front, ignorer les dossiers en point de
   `node_modules`, et versions du gabarit (Node 22, TypeScript 5.9) à aligner sur DEB-D7 ; (b) `Invoke-RestMethod` de
   5.1 rend un tableau JSON comme UN objet ; (c) dossier de données `C:\Dev\<Depot>-data`, chemin par environnement
   (DEB-Q57) ; (d) `global.json` à la RACINE du dépôt (DEB-A2) ; (e) couverture mesurée par `Appliquer-Lot` ou par la
   ligne enchaînée de la trame (DEB-Q125).

## §3. Décisions ACTÉES — ne pas rouvrir

Détail, date et justification de chaque numéro : plan §8. Résumé par thème :

| N° | Décision |
| --- | --- |
| DEB-Q187 à DEB-Q214 | Chantier T, triage de la demande (plan-v2 §6) : sept catégories, liste fermée ; « dans le périmètre » à trois issues, « incertain » → question fixe générale, « non » seul refuse ; rubriques obligatoires selon une grille en données (`specifications/triage/`), contrôlée au démarrage ; classement par appel séparé au premier message, consignes mesurées mot pour mot ; catégorie champ de la fiche, changeable par l'agent ; mode dégradé = dix rubriques ; qualification d'incident hors de T ; critère mesuré par sondes automatisées ; lots T2, T3, T4 (29/11/2026). DEB-Q200 : AG Grid, évolution après T. DEB-Q201 à DEB-Q206 (forme de T2) : classement `init` de la fiche, net ou non ; grille en paramètre, anciennes signatures en mode dégradé ; classifieur avant l'IA principale, « non » et « incertain » sans elle ; réponse à la question fixe lue dans l'historique ; panne du classifieur rattrapée par `ServiceFiches` ; grille contrôlée (retire seulement). DEB-Q207 à DEB-Q214 (forme de T3) : requête de la sonde ; `IChatClient` direct, chaîne HTTP commune, 20 s, panne journalisée ; scénarisé = développement ; consignes et grille embarquées par lien, empreintes figées ; `classement` en dernier (stockage par code, API avec libellé) ; projections selon la grille ; `PUT …/categorie`, `GET api/categories`. |
| DEB-Q177 | Pause de synthèse à la fin d'un chantier, sujet choisi par le développeur, sans lot ; document hors dépôt, références traduites en phrases (29/11/2026). |
| DEB-Q169 à DEB-Q176 | V2, thème RGAA (E6 à E6c) : thème posé avant le premier affichage (script du `<head>`, règle de `choisirTheme`) ; bascule au libellé du thème proposé ; choix mémorisé, sinon système ; contrastes RGAA mesurés sur le CSS compilé (texte 4,5:1, composants 3:1, boutons désactivés compris) ; barre sur `--barre-fond` (#0a58ca) (28/11/2026). |
| DEB-Q168 | DEB-A13 sans changement de code ; Edge navigateur de démonstration ; réglage de Firefox noté au §0 ; sous IIS, nom du serveur déclaré aux navigateurs par stratégie (reliquat, avec DEB-Q167) (28/11/2026). |
| DEB-Q165 à DEB-Q167 | V2, après la sonde Negotiate (plan-v2 §4) : E5 découpé en E5 (barre en trois zones, utilisateur Windows) et E6 (thème RGAA) ; identité demandée par les pages MVC seules (`RequireAuthorization()`, `Home/Error` anonyme), API et `api/sante` anonymes, nom lu par le layout ; sous IIS, authentification Windows réglée dans IIS (28/11/2026). |
| DEB-Q160 à DEB-Q164 | V2, chantier A repris (plan-v2 §4) : garde-fous déterministes plutôt que consignes ; réponse de l'agent proposée pour la rubrique questionnée restée vide (A8) ; première demande d'une ligne, 100 caractères au plus, proposée comme intitulé si l'IA n'en propose pas (A8c, lot nommé pour éviter l'homonyme DEB-A9) ; DEB-A10 (vélo) et DEB-A12 (question superflue) au chantier « catégorie de la demande », par son jeu d'essai (28/11/2026). |
| DEB-Q143 à DEB-Q159 | V2, chantier E (plan-v2 §4) : barre, jauge et zone de message toujours visibles, seul `<main>` défile (E1 à E1f) ; focus après un tour, alerte au bas de la page (E4) ; barre en trois zones, utilisateur Windows affiché (E5) ; maquettes choisies dans l'en-tête, maquette 2 par étapes, règle d'écran pure (E2) ; ménage réservé au poste (E3) (28/11/2026). |
| DEB-Q138 à DEB-Q142 | Recette avant toute évolution, résultats versés par R1b ; V2 ouverte après C5 (décision du développeur) : E1 d'abord (jauge et zone de message toujours visibles, front seul), puis catégorie de la demande avec qualification d'incident (critère avant le code, sonde avant le lot) ; `plan-v2.md` séparé, plan de la V1 figé ; un chantier à la fois, DEB-A7 au reliquat (28/11/2026). |
| DEB-D1, DEB-D2, DEB-Q1 à DEB-Q9, DEB-Q11 | Dépôt `Demonstrateur` (racine `C:\Dev\Demonstrateur`, solution `ExpressionBesoin/`, préfixe `DEB`), public : aucun document interne versionné, sauf le modèle FEB nettoyé ; arbitrages d'ouverture (rubriques obligatoires, confirmation, simulation des trois décisions, agent fictif, pas de SSE, poste local) ; nuget.org seul. |
| DEB-D3, DEB-D4 | Chaque réponse finit par la commande `Ouvrir-Session` et le compte de pièces ; V1 terminée à R1, périmètre gelé, idées nouvelles en évolutions ouvertes par le développeur seul. |
| DEB-D5, DEB-D8, DEB-Q2, DEB-Q64, DEB-Q83 à DEB-Q88, DEB-Q105 à DEB-Q108, DEB-Q115, DEB-Q126 à DEB-Q129 | IA : Microsoft Agent Framework sur un `IChatClient` compatible OpenAI derrière `IAssistantIA`, réponse structurée relue par `ReponseIA.Lire` ; Albert API, `json_schema` strict (IA scénarisée : repli hors réseau, limites connues) ; profils nommés `IA:Profil` / `IA:Profils` (catalogue dans `appsettings.json` seul), arrêt au démarrage si incomplet ; proxy, 60 s, un nouvel essai sur 429 ; Claude par la couche compatible OpenAI, sans température, 4096 jetons, essayé plus tard. |
| DEB-D6, DEB-D7, DEB-Q38 à DEB-Q47, DEB-Q58 | Versions : dernière stable (DEB-D6 révise DEB-Q10), LTS des environnements, épinglées ; `node_modules` versionné ; Bootstrap seul ; 404/409/422/503, `X-Agent`, contrat partagé xUnit / Vitest ; `net10.0`, xUnit 4.0.3, SDK bloqué sur 10.0.403, `global.json` à la racine. |
| DEB-Q12 à DEB-Q37 | Domaine (origines, ordre, fusion, Brouillon seul modifiable, soumission, décisions, lecture de l'IA) ; cas d'usage (historique à part, tour atomique, année à Paris, auteur = valideur) ; SQLite sans EF (JSON par codes, ticks UTC, `STRICT`) ; .docx sans SDK OpenXML, placement par libellé, octets stables. |
| DEB-Q48 à DEB-Q63, DEB-Q79 à DEB-Q82 | Pages Dialogue et Liste : réducteur et vues purs, coquilles sans `innerHTML` (seules les `Page*.ts` hors couverture), aucune règle métier dans le front, « Enregistrer » explicite, « Ouvrir » / « Télécharger », panneau « Cycle de vie » relu après chaque transition. |
| DEB-Q54 à DEB-Q57 | Données : `Fiches:Base` par environnement, rien dans `appsettings.json` ; serveur hors dossier publié, volume local ; IIS hors V1. |
| DEB-Q65 à DEB-Q78 | Cycle de vie : table `Transitions` métier dans la transaction de la fiche, aucun texte libre, `Transitions.Entre` pur, migration 1 → 2, champ `cycle` ; Serilog en V2. |
| DEB-Q89 à DEB-Q104, DEB-Q112 à DEB-Q114, DEB-Q116 à DEB-Q125 | Objet : toute demande au service informatique ; question DÉTERMINISTE (rubrique choisie par l'application), contextualisée par l'IA avec garde-fous purs, sinon question type ; `gemma-4-31b-it` figé ; réponse vide redemandée une fois puis 503 ; corps nettoyé ; couverture mesurée avant le commit. |
| DEB-Q130 à DEB-Q137 | Dictée : WAV canonique produit par le navigateur, `POST api/dictee`, Whisper du profil, texte inséré au curseur, jamais envoyé de lui-même ; DEB-A7 en V2 ; recette : invention jugée sur la fiche finale, réponses de l'agent écrites dans la fiche. |

**Architecture** : clean architecture du modèle générique (Domain, Application sans E/S, Infrastructure, Web), règles
de dépendance vérifiées sur les `.csproj` par `ExpressionBesoin.Architecture.Tests` ; cas d'usage lire → décider
(pur, horloge en paramètre) → écrire ; `Resultat<T>` pour les refus métier ; ce qui relève de l'IA (comprendre,
reformuler, proposer) est séparé de l'automatisation déterministe (rubriques, fusion, complétude, statuts,
numérotation, document) : plan §2. Tests lancés par l'exécutable (xUnit 4, MTP v2), jamais par `dotnet test`.

## §4. Cartographie (HEAD fait foi)

```
harnais.config.psd1  README.md  .gitignore  .gitattributes  global.json (SDK 10.0.403, à la racine depuis HY3)
docs/            prompt-reprise-Demonstrateur.md  historique-Demonstrateur.md
specifications/  plan-demonstrateur.md (V1, figé)  recette-R1.md (R1)  plan-v2.md (V2, E1)
ExpressionBesoin/
  ExpressionBesoin.slnx  nuget.config  Directory.Build.props (garde VerifierSdk)  Directory.Packages.props
  .config/dotnet-tools.json  coverage-baseline.json  coverage-dette.txt
  src/ExpressionBesoin.Domain/          Resultat.cs, ListeImmuable.cs ; Fiches/ Catalogue (question type), FicheBesoin,
                                        Fiche, Completude, Triage (catégories, classement), GrilleObligatoires (T2), Dialogue (Relance, Composer, SansQuestion, RubriqueQuestionnee,
                                        ReponseALaQuestion, IntituleDeLaDemande),
                                        Cycle, Numerotation, ReponseIA, ContenuDocument, Transitions
  src/ExpressionBesoin.Application/     ResultatOuvert.cs ; Fiches/ Ports (dont IClassifieurDemande, T2), Modeles, DecisionsFiches (pures), ServiceFiches
                                        (coquille), Menage (DecisionsMenage pur, ServiceMenage : ménage et
                                        export, E3, E3b), Cas (DecisionsCas pur, E3b) ; Dictee/ ITranscripteur, DecisionsDictee (pures), ServiceDictee
  src/ExpressionBesoin.Infrastructure/  Fiches/ CodecFiche (pur, JSON v1), SchemaFiches (schéma 2, Planifier pur),
                                        DepotFichesSqlite, RessourcesTriage (T3 : consignes et grille par lien) ; Sqlite/ ; Organisation/ ReferentielOrganisationFictif ;
                                        Documents/ PlanFeb, GabaritFeb, MetadonneesFeb (purs), GenerateurDocumentFeb, FEB.docx ;
                                        IA/ ScenarioDialogue (pur), AssistantIAScenarise, PromptFiche, LimiteDebit,
                                        CorpsRequete (purs), GestionnaireLimiteDebit, GestionnaireCorpsRequete, OptionsIA,
                                        AssistantIAAlbert, TranscripteurWhisper, ReponseTranscription (pure) ;
                                        T3 : ClientCompatibleOpenAI, PromptTriage (pur), ClassifieurDemandeIA, ClassifieurDemandeScenarise
  src/ExpressionBesoin.Web/             Program.cs (Negotiate, pages sous `RequireAuthorization()`, E5) ; Sante/ ; Hebergement/ EnvironnementExtensions, CompositionFiches,
                                        CompositionIA ; Api/ ContratJson, Vues, StatutHttp (purs), PointsFiches ; Vite/
                                        ViteTags (pur), LecteurManifeste, ViteScriptsTagHelper ; Controllers/HomeController ;
                                        Views/ ; appsettings.json (catalogue `IA:Profils`), appsettings.{Localhost,Staging,
                                        Production}.json ; .csproj (cibles NpmInstall, ViteBuild, IncludeViteDist, ViteClean)
  src/ExpressionBesoin.Web/ClientApp/   package.json, lock, .npmrc, tsconfig*.json, vite.config.ts, vitest.config.ts ;
                                        src/main.ts (coquille) ; src/core/ Url, contrats, api, agentCourant, aiguillage,
                                        chemins, dates, statuts, theme (E6), wav (purs), micro (coquille) ; src/features/liste/ vue,
                                        menage (purs, E3), PageListe ; src/features/dialogue/ etat, vue, dictee, maquettes (purs),
                                        PageDialogue, PageParties, PageMaquettePartagee, PageMaquetteEtapes (coquilles,
                                        E2) ; src/styles/main.scss (en-tête collant, colonne Dialogue collante sur gris
                                        clair, jauge compacte) ; tests/ (Vitest, 17 fichiers ; contrastes mesurés sur le CSS compilé, E6) et
                                        tests/contrats/*-reference.json ; node_modules/ (DEB-D6)
  tests/  Directory.Build.props ; ExpressionBesoin.{Domain,Application,Infrastructure,Web,Architecture}.Tests
          (table de vérité des fonctions pures, intégration au schéma de production, UsineWeb et son schéma
          d'authentification d'essai, Negotiate retiré du serveur de test (E5), réplique Python des octets)
```

## §5. Contrats

| Contrat | Forme | Figé par |
| --- | --- | --- |
| `GET api/sante` | `{ "etat": "ok", "version", "demarrage" (ISO 8601), "dureeSecondes" (entier ≥ 0) }`, exactement, dans cet ordre | `SanteContratTests`, `DiagnosticSanteTests` |
| Réponse de l'IA | plan §2 (`questions` depuis A7, jamais un refus) ; tolérances DEB-Q19 ; codes de `Catalogue.cs` ; refus `reponseIA.jsonInvalide`, `reponseIA.formeInvalide` | `ReponseIATests` |
| Refus du Domaine | `fiche.nonModifiable`, `proposition.absente`, `cycle.transitionInterdite`, `soumission.{confirmationAbsente,incomplete,propositionsEnAttente}`, `decision.commentaireObligatoire`, `numerotation.{annee,illisible,anneeAnterieure,epuisee}` | tests de B1 |
| Stockage | JSON v1 (DEB-Q28) ; SQLite `user_version = 2`, tables `Fiches`, `Echanges`, `Transitions` (CHECK : six transitions) | `CodecFicheTests`, `DepotFichesSqliteTests`, `SchemaFichesTests` |
| API des fiches | plan §5 ; refus `fiche.introuvable`, `agent.inconnu`, `rubrique.inconnue`, `message.vide`, `document.nonValidee`, `decision.inconnue` ; 404 / 409 / 422, panne 503 `panne.technique` ; en-tête `X-Agent` ; `DELETE api/fiches` → `{ supprimees }` (E3) et `GET api/fiches/cas` → fichier `cas-sonde-AAAAMMJJ.json` (`{ version: 1, cas }`, fiches validées, E3b), refus `menage.indisponible` (422) hors `Demonstration:Menage` ; `POST api/fiches/cas/depot` → `{ cas, fichier }`, fichier horodaté dans `Demonstration:DossierCas` (E8), refus `cas.depotIndisponible` (422) ; `PUT api/fiches/{id}/categorie { categorie }` → fiche, refus `categorie.inconnue` ; `GET api/categories` → `[{ code, libelle }]` (T3) | `PointsFichesTests`, `ParcoursFicheTests`, `StatutHttpTests`, `PointsMenageTests`, `PointsDepotCasTests`, `PointsCategorieTests` |
| Cycle de vie | `Transitions.Entre`, `EtapeDe` ; `cycle` = `[{ etape, avant, apres, acteur, le }]` en dernier champ de la consultation, lu strictement par le front | `TransitionsTests`, `SchemaFichesTests`, `ParcoursFicheTests`, `contrats.test.ts` |
| JSON de l'API | `Web/Api/Vues.cs`, camelCase, énumérations par leur nom, encodeur relâché ; fiche : `id, numero, statut, enTete, rubriques, obligatoires, remplies, complete, modifiable, prochaineRubrique, confirmeeLe, decisions, classement` (T3 : compteurs selon la grille ; `{ categorie, libelle, nette }` ou null) | `FicheVueTests` (octets des `*-reference.json`), `contrats.test.ts` |
| Pages | `GET /` (« Nouvelle fiche » et liste, `data-page="liste"`) ; `GET /Home/Dialogue/{id}` → `data-page="dialogue" data-fiche data-dictee`, 404 sans Guid non vide ; identité Windows exigée (401 sans identité), `Home/Error` et API anonymes ; barre en trois zones, nom encodé dans `#utilisateur-courant` (E5) ; script `#theme-initial` dans le `<head>`, bascule `#theme-bascule` avant l'utilisateur, deux libellés selon le thème (E6b), clé `expressionBesoin.theme` (E6) | `PointsFichesTests`, `AuthentificationTests`, `ThemeTests`, `themeInitial.test.ts` |
| Message d'un tour | message de l'IA sans ses phrases en « ? », puis « Libellé : » et la candidate de l'IA si elle passe les garde-fous (DEB-Q119), sinon la question type ; ou relance fixe (DEB-Q102) ; hors périmètre sans relance ; c'est lui qui est enregistré | `DialogueTests`, `DecisionsFichesTests` |
| IA réelle | profil `IA:Profils:{IA:Profil}` ; `POST {Point}/chat/completions`, `json_schema` strict `reponse_fiche` ; température et plafond de jetons seulement s'ils sont configurés ; consignes fixes, empreinte figée ; messages `role` + `content` en chaîne ; 429 : DEB-Q87 ; réponse vide : DEB-Q112 | `PromptFicheTests`, `AssistantIAAlbertTests`, `CorpsRequeteTests`, `CompositionIATests`, `ConfigurationEnvironnementsTests` |
| Dictée | `POST api/dictee`, WAV canonique (PCM 16 bits, mono, 16 kHz, 4 000 044 octets au plus) → `{ texte }` ; refus `dictee.{indisponible,tropLongue,formatInvalide,vide,silence}` (422), panne 503 | `DecisionsDicteeTests`, `PointsDicteeTests`, `wav.test.ts`, `dictee.test.ts` |
| Document .docx | modèle FEB embarqué (empreinte figée) ; placement DEB-Q35 ; contenu DEB-Q36 ; octets stables DEB-Q37 | `ContenuDocumentTests`, `GabaritFebTests`, `GenerateurDocumentFebTests` |

## §6. Reliquat, hygiène, leçons

Anomalies : DEB-A7 ouverte, V2 (dictée au milieu d'une phrase : majuscule et point final de Whisper, mot court perdu ;
DEB-Q135, DEB-Q141) ; DEB-A9 (question reposée en boucle, l'IA rangeant la réponse dans une autre rubrique) close
par A8 (DEB-Q160) ; DEB-A11 (gemma ne propose pas l'intitulé d'une demande claire, l'application le demande) close
par A8c (DEB-Q162) ; DEB-A12 ouverte (réponse qui renseigne aussi une autre rubrique, rangée par l'IA dans la seule
rubrique questionnée : question superflue ensuite ; DEB-Q164 : chantier « catégorie de la demande ») ; DEB-A13 ouverte (Firefox ne fait pas l'authentification Windows
automatique vers `localhost`, adresse non déclarée : fenêtre de connexion, 401 si elle est annulée ; Edge sans invite ;
DEB-Q168 : sans correction) ; DEB-A10 ouverte (« prêt d'un vélo 2.0 » accepté comme demande de matériel ; DEB-Q161 : chantier
« catégorie de la demande », pistes plan-v2 §5) ; DEB-A8 (sélecteur d'agent hors de la barre en petit
écran) corrigée par E1c (DEB-Q151) ; DEB-A1 à DEB-A6 closes (DEB-A6 par la recette du 28/11/2026) : historique.
**Évolutions V2** (DEB-D4 ; chantier E puis « catégorie de la demande » décidés, DEB-Q139, DEB-Q149) : maquettes
(E2) et ménage (E3) ; qualification d'incident (DEB-Q110, séparée du chantier T par DEB-Q188) ; liste des fiches en
AG Grid, tri et filtre par colonne (DEB-Q200, chantier après T) ; deux catégories par demande (union des grilles) ;
déploiement (synthèse n° 2, hors dépôt) : `modulepreload` des imports du manifeste dans `ViteTags`, cache immuable de
`dist/assets`, compression, `appsettings.Localhost.json` hors du paquet publié, profil de simulation `Staging` ; relance groupée (DEB-Q111) ; ponctuation d'une dictée au curseur (DEB-A7) ; courriel
au chef de service, habilitations, instruction XA / SICCRF, rapprochement de demandes, tableau de bord, synthèse
CODIR / COPIL, export PDF ; livraison IIS (authentification Windows réglée dans IIS, DEB-Q167) et dictée sur un serveur (HTTPS) ; renommage d'`AssistantIAAlbert`, adaptateur
natif Claude (DEB-Q106) ; version optimiste des fiches (DEB-Q26), journal Serilog (DEB-Q73). Toute idée nouvelle
s'ajoute ici.

## §7. Prochaine session

Acquis : V1 close (C5) ; chantier E clos ; chantier T : T1 et T2 atteints, T3 livré (DEB-Q207 à DEB-Q214). Audit
honnête : T3 écrit sans compilateur C# chez l'assistant (syntaxe par tree-sitter, références JSON par réplique Python,
Vitest sur une réplique, ni typage ni exécution C#) : la compilation et les tests du poste tranchent ; mutations de T2
et T3 non jouées ; requête réelle du classifieur jugée par la sonde de parcours. Plan ordonné : T3 ; sondes ; publier,
sauvegarder ; T4. Pièces : celles
d'`Ouvrir-Session` (9), avec leur compte.
