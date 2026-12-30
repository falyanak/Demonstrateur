# Historique — Demonstrateur

## 20/11/2026 — P0a : amorçage du dépôt (type Documents)

- Contenu : `harnais.config.psd1` (type `Documents`, `HarnaisMinimal` 1.9.0), `.gitignore`, `.gitattributes`,
  `README.md`, `docs/prompt-reprise-Demonstrateur.md`, `docs/historique-Demonstrateur.md`,
  `specifications/plan-demonstrateur.md` (plan v1.0). Aucun code.
- Décisions : arbitrages DEB-Q1 à DEB-Q8 (« recommandations ok », 20/11/2026) ; DEB-D1 (dépôt `Demonstrateur`,
  racine `C:\Dev\Demonstrateur`, solution `ExpressionBesoin/`) ; DEB-D2 (dépôt public : documents internes hors
  dépôt). Questions ouvertes : DEB-Q9, DEB-Q10.
- Préalable côté harnais central : lot OT11 (inscription de `Demonstrateur` au registre de sauvegarde).
- Vérifié par l'assistant : rejeu sur une copie du harnais à HEAD `e80a113` (PowerShell 7.4.6 Linux) :
  `Appliquer-Lot OT11` (1010 tests verts sous Pester 4.10.1 et 3.4.0), `Amorcer-Depot P0a` (« inscrit au registre »),
  `Sauvegarder-Depots`, `Publier-Branche -Confirmer` vers un dépôt nu, `Ouvrir-Session` (8 pièces, état conforme) ;
  octets, BOM et fins de ligne relevés par Python. NON vérifié : Windows PowerShell 5.1, chemins
  Windows réels, publication sur GitHub.

## 20/11/2026 — P0a validé ; HAR-A8 relevée côté harnais

- Poste : OT11 appliqué au harnais (1010 tests verts sous Pester 4.10.1, commit `e834341`) ; `Amorcer-Depot P0a`
  (HEAD `56388a3`, « inscrit au registre ») ; `Sauvegarder-Depots` (Harnais, IAssistMe, Demonstrateur).
- Publication : premier essai, proxy du poste injoignable vers github.com (passager) ; second essai, échec
  d'identification (`/dev/tty` : aucun `credential.helper`, git lancé sans terminal par `Publier-Branche`). Après
  activation de Git Credential Manager, branche `main` publiée.
- `Ouvrir-Session` (`20261120-214128`) : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 8 entrées au total
  de `MASQUAGE.txt`, commit `56388a358996`), « ÉTAT : conforme », commits à publier 0. Critère de fin de P0a atteint.
- HAR-A8 (harnais) : `Publier-Branche` ne peut pas répondre à une demande d'identifiant ; correction recommandée plus
  tard (`GIT_TERMINAL_PROMPT=0`, absence de `credential.helper` signalée dans l'aperçu) ; à inscrire par un lot du
  harnais.

## 20/11/2026 — P0 : socle .NET 10, passage au type Projet

- Arbitrages DEB-Q11 (nuget.org seul, `nuget.config` du projet) et DEB-Q12 (`Microsoft.Data.Sqlite` sans Entity
  Framework), « recommandation ok ». Contrôles du poste : SDK 10.0.403, nuget.org joignable (200).
- Contenu : `harnais.config.psd1` type `Projet` (sections `Lot`, `Couverture`, vérification `Compter-Tests`) ;
  `ExpressionBesoin/` : `global.json`, `Directory.Build.props`, `Directory.Packages.props` (xunit.v3 3.2.2,
  xunit.runner.visualstudio 3.1.5, Microsoft.NET.Test.Sdk 18.10.1, Microsoft.AspNetCore.Mvc.Testing 10.0.12),
  `nuget.config`, `.slnx`, outils de couverture épinglés (versions de la démonstration du harnais), base 0 / 0, dette
  vide ; Domain (`Resultat<T>`), Application et Infrastructure vides, Web (`api/sante`, `Localhost`, `HomeController`,
  layout provisoire) ; tests Domain (25), Web (30 dont 4 d'intégration), Architecture (20) : 75 ESTIMÉS.
- Choix : xUnit v3 et non v4 (migration de tous les projets ensemble, après essai) ; tous les projets de tests dans
  `Lot.TestsUnitaires` (les règles d'architecture contrôlées à chaque lot) ; `UsineWeb` fixe l'environnement
  `Production` ; `api/sante` lit la version informative (`0.1.0+<commit>` sur le poste).
- Vérifié chez l'assistant (SDK .NET 10.0.115 d'Ubuntu, NuGet inaccessible) : compilation Release des quatre projets
  de src, 0 avertissement ; site lancé, `api/sante` conforme au contrat (quatre champs, ordre, durée croissante),
  `/` et `/Home/Error` à 200, route inconnue à 404 ; tests compilés et exécutés sur une réplique locale de l'API
  xUnit : 71 verts (Domain 25, Architecture 20, Web 26 hors `SanteContratTests`) ; sept mutations sur copie jetable,
  chacune détectée (1 à 6 échecs) ; octets, BOM et fins de ligne relevés par Python.
- NON vérifié : restauration NuGet et compilation des projets de tests contre le vrai xUnit, `SanteContratTests`
  (`WebApplicationFactory`), Windows, SDK 10.0.403, couverture.

## 20/11/2026 — P0 validé ; P0b : mesures inscrites, chantier P clos

- Poste : `Appliquer-Lot P0` (« type Documents → Projet », 42 fichiers, compilation Release, Domain 25, Web 30,
  Architecture 20, 0 échec), commit `78ff21b` ; `Compter-Tests -Compiler` : 75 tests dans 3 projets, 0 échec ;
  `Lancer-Couverture -UpdateBaseline` : outils restaurés, lignes 64/64 et branches 16/16 (100 %), « COUVERTURE
  CONFORME », base relevée et commitée (`a73cb7e`). Les 75 ESTIMÉS au lot P0 sont confirmés par la mesure.
- Points non vérifiables chez l'assistant et tranchés par le poste : restauration NuGet, compilation des projets de
  tests avec xunit.v3 3.2.2, xunit.runner.visualstudio 3.1.5 et Microsoft.NET.Test.Sdk 18.10.1 ensemble,
  `SanteContratTests` (version informative `0.1.0+<commit>`).
- P0b : prompt de reprise (ÉTAT, §0, §1, §7) et historique. Documents seuls. Chantier P clos ; prochain : B1.

## 20/11/2026 — P0c : commande d'ouverture à chaque réponse, point de terminaison de la V1

- Demande du développeur : donner à chaque réponse la commande d'ouverture de la prochaine session (DEB-D3) ; fixer
  un point de terminaison même pour une première version simplifiée (DEB-D4 : lot R1, critère du plan §1, périmètre
  gelé, évolutions V2 listées au prompt §6).
- P0c : plan v1.2 (§1, §7, §8), prompt de reprise (ÉTAT, §0, §3, §6, §7), historique. Documents seuls.

## 20/11/2026 — B1 : Domaine de la fiche

- Session ouverte sur `8b64c420dc0c` : 8 pièces reçues, tailles et SHA-256 conformes à `PIECES.txt`, archive à 46
  entrées comme l'annonce `MASQUAGE.txt`.
- Plan de B1 présenté avant rédaction ; arbitrages DEB-Q13 à DEB-Q20 : « recommandations ok ». Écarts au plan v1.2
  tracés en v1.3 : origine `ProposeeIA` retirée (DEB-Q13) ; `Cycle.Appliquer(fiche, evenement, maintenant)` remplacé par
  une fonction par transition (`Soumettre`, `Decider`, `Reprendre`), sans hiérarchie d'événements (un record abstrait
  laisse des membres non couverts, règles annexe « Couverture ») ; maquette du §6 corrigée (10 obligatoires).
- Question du développeur sur le chatbot et la technologie du dialogue : recommandation inscrite pour DEB-Q2 (plan §8),
  décision attendue avant A1.
- B1 : `ListeImmuable<T>` (égalité structurelle, pour que les records se comparent champ par champ) ; `Fiches/` :
  `Catalogue`, types de la fiche, `Fiche`, `Completude`, `Dialogue`, `Cycle`, `Numerotation`, `ReponseIA` ; 164 tests
  ESTIMÉS (Domain 25 → 189). Vérifié chez l'assistant : syntaxe C# (tree-sitter, contrôle d'abord mis en échec sur un
  fichier fautif), attendus recalculés par une réplique Python. Non vérifié : compilation, tests, couverture,
  mutations (poste).

## 20/11/2026 — B1 validé, B1b : comptes mesurés, technologie de l'IA

- `Appliquer-Lot B1` : 20 fichiers écrits et relus, compilation Release, 239 tests (Domain 189, Web 30,
  Architecture 20), 0 échec ; commit `3ee722c`. Les 239 ESTIMÉS au lot B1 sont confirmés par la mesure.
- Mutations sur copies jetables (DEB-Q20) : M1 (saisie manuelle écrasée par la proposition) → 16 échecs ; M2
  (numérotation décalée d'un rang) → 4 échecs ; 2 sur 2 détectées.
- `Lancer-Couverture -UpdateBaseline` : lignes 410/410, branches 156/156 (100 %), « COUVERTURE CONFORME », base
  inchangée (déjà à 100 / 100), rien à commiter. Critère de fin de B1 atteint.
- Le développeur retient Microsoft Agent Framework (1.0 GA, avril 2026) ; cadrage proposé (MAF sur `IChatClient`, usage
  limité à l'adaptateur) : « cadrage ok » → DEB-D5. DEB-Q2 ne porte plus que sur le fournisseur.
- B1b : plan v1.4 (§8), prompt de reprise (ÉTAT, §0, §1, §2, §3, §7), historique. Documents seuls.

## 20/11/2026 — B2 : Application (cas d'usage, ports, doublures)

- Session ouverte sur `17f3a8d1a6d2` : 8 pièces reçues, tailles et SHA-256 conformes à `PIECES.txt`, archive à 63
  entrées comme l'annonce `MASQUAGE.txt` (0 fichier masqué). Critère de fin de B1b constaté au journal (0 commit à
  publier, sauvegarde à HEAD).
- Plan de B2 présenté avant rédaction, critère de fin énoncé ; arbitrages DEB-Q21 à DEB-Q27 : « recommandations ok »
  (plan v1.5, §8).
- B2 : `ExpressionBesoin.Application` (ports `IDepotFiches`, `IAssistantIA`, `IGenerateurDocument`,
  `IReferentielOrganisation` ; modèles `Agent`, `Echange`, `ResumeFiche`, `ContexteTour`, `TourDialogue`… ; décisions
  pures `DecisionsFiches` ; coquille `ServiceFiches` ; aide `ResultatOuvert`) ; projet
  `ExpressionBesoin.Application.Tests` (doublures en mémoire, attente différée en option pour exercer les deux issues
  de chaque `await` ; parcours du critère de la V1 joué deux fois) ; configuration du harnais (projet de tests,
  assembly attendue) et solution. 65 tests ESTIMÉS (total 239 → 304). Vérifié chez l'assistant : syntaxe C#
  (tree-sitter, contrôle d'abord mis en échec sur un fichier fautif), attendus recalculés par une réplique Python
  (numérotation selon le fuseau, rubriques manquantes, prochaine rubrique, 19 écritures du parcours). Non vérifié :
  compilation, tests, couverture (branches des machines asynchrones notamment), mutations M3 et M4 (poste).

## 20/11/2026 — B2 validé, B2b : comptes et mesures

- Session ouverte sur `9007adf87501` (B2 commité) : 8 pièces reçues, tailles et SHA-256 conformes à `PIECES.txt`,
  archive à 74 entrées comme l'annonce `MASQUAGE.txt` (0 fichier masqué). Journal : arbre propre, 1 commit à publier,
  sauvegarde à `17f3a8d`.
- `Compter-Tests -Compiler` (journal de session) : 304 tests (Domain 189, Application 65, Web 30, Architecture 20),
  0 échec. Les 304 ESTIMÉS au lot B2 sont confirmés par la mesure.
- `Lancer-Couverture -UpdateBaseline` : Domain, Application, Web ; lignes 580/580, branches 202/202 (100 %),
  « COUVERTURE CONFORME », base inchangée (déjà à 100 / 100), rien à commiter.
- Mutations sur clone jetable dans `%TEMP%` (DEB-Q20), `DecisionsFiches.cs` : la commande M3/M4 du compte rendu de B2
  n'étant pas disponible dans la session, deux mutations équivalentes, nommées M5 et M6 pour éviter l'homonymie :
  M5 (année du numéro lue en UTC, fuseau ignoré, DEB-Q24) → 2 échecs ; M6 (propositions gardées hors périmètre,
  DEB-Q23) → 1 échec ; 2 sur 2 détectées. Critère de fin de B2 atteint ; chantier B clos.
- B2b : prompt de reprise (ÉTAT, §1, §7), historique. Documents seuls.

## 20/11/2026 — I1 : Infrastructure SQLite et référentiel fictif

- Session ouverte sur `e66d24892f2e` (B2b commité) : 8 pièces reçues, tailles et SHA-256 conformes à `PIECES.txt`,
  archive à 74 entrées comme l'annonce `MASQUAGE.txt` (0 fichier masqué). Critère de fin de B2b constaté au journal
  (0 commit à publier, sauvegarde à HEAD).
- Plan d'I1 présenté avant rédaction, critère de fin énoncé ; arbitrages DEB-Q28 à DEB-Q32 : « recommandations ok »
  (plan v1.6, §8).
- I1 : `ExpressionBesoin.Infrastructure` (`CodecFiche` pur : JSON écrit et lu à la main, sans réflexion ;
  `SchemaFiches` : schéma et requêtes, `DoitCreer` pur ; `ConnexionsSqlite` : clés étrangères, guillemets doubles
  refusés par `sqlite3_db_config` ; `DepotFichesSqlite` : coquille, tour atomique en une transaction `BEGIN IMMEDIATE`,
  appels synchrones rendus en `ValueTask` terminée ; `ReferentielOrganisationFictif` : 4 agents, 2 bureaux) ; paquet
  `Microsoft.Data.Sqlite` 10.0.11 ; projet `ExpressionBesoin.Infrastructure.Tests` (fichier temporaire au schéma de
  production ; JSON de référence figé à l'octet ; plans de requête vérifiés sans tri) ; configuration du harnais (projet
  de tests, assembly attendue) et solution. 48 tests ESTIMÉS (total 304 → 352).
- Vérifié chez l'assistant : syntaxe C# (tree-sitter, contrôle d'abord mis en échec sur un fichier fautif) ; schéma et
  requêtes rejoués dans sqlite3 3.53 (contraintes, ordre de la liste, MAX ordinal, rang suivant, plans d'exécution) ;
  JSON de référence, ticks et octets du BLOB recalculés par une réplique Python. Non vérifié : compilation, tests,
  couverture, appel natif `sqlite3_db_config` de SQLitePCLRaw, échappement exact de `Utf8JsonWriter` (poste).
- Mutations prévues (DEB-Q20), sur clone jetable, après le commit d'I1 : M7 (liste triée du plus ancien au plus récent)
  et M8 (guillemets doubles de nouveau lus comme des chaînes), un échec attendu chacune. Commande, depuis une console
  Windows PowerShell :

      Set-Location C:\Dev\Demonstrateur; & { $ErrorActionPreference = 'Stop'; $copie = Join-Path $env:TEMP ('deb-mut-I1-' + [guid]::NewGuid().ToString('N')); git clone -q C:\Dev\Demonstrateur $copie; if ($LASTEXITCODE) { throw 'clonage' }; $projet = Join-Path $copie 'ExpressionBesoin\tests\ExpressionBesoin.Infrastructure.Tests\ExpressionBesoin.Infrastructure.Tests.csproj'; $mutations = @(@{ Nom = 'M7'; Fichier = 'ExpressionBesoin\src\ExpressionBesoin.Infrastructure\Fiches\SchemaFiches.cs'; Avant = 'ORDER BY CreeeLe DESC, rowid DESC'; Apres = 'ORDER BY CreeeLe ASC, rowid ASC' }, @{ Nom = 'M8'; Fichier = 'ExpressionBesoin\src\ExpressionBesoin.Infrastructure\Sqlite\ConnexionsSqlite.cs'; Avant = 'DqsDml, 0, out _'; Apres = 'DqsDml, 1, out _' }); foreach ($m in $mutations) { $chemin = Join-Path $copie $m.Fichier; $texte = [IO.File]::ReadAllText($chemin); if (-not $texte.Contains($m.Avant)) { throw ($m.Nom + ' : motif absent') }; [IO.File]::WriteAllText($chemin, $texte.Replace($m.Avant, $m.Apres)); dotnet build $projet -c Debug -v q -nologo | Out-Null; if ($LASTEXITCODE) { throw ($m.Nom + ' : compilation') }; $dll = (dotnet msbuild $projet -getProperty:TargetPath -p:Configuration=Debug | Out-String).Trim(); $sortie = & ([IO.Path]::ChangeExtension($dll, '.exe')) | Out-String -Width 200; $code = $LASTEXITCODE; $total = ($sortie -split "`r?`n") | Where-Object { $_ -match 'Total:' } | Select-Object -Last 1; Write-Host ($m.Nom + ' : code ' + $code + ' ;' + $total); git -C $copie checkout -q -- $m.Fichier }; Remove-Item -Recurse -Force $copie }

  Attendu : `M7 : code 1 ; … Failed: 1 …` puis `M8 : code 1 ; … Failed: 1 …`.

## 20/11/2026 — I1 validé, I1b : comptes et mesures

- `Appliquer-Lot I1` : 18 fichiers écrits et relus, compilation Release, 352 tests (Domain 189, Application 65,
  Infrastructure 48, Web 30, Architecture 20), 0 échec ; « LOT I1 APPLIQUÉ » ; commit `f42de12`. Les 48 tests ESTIMÉS
  au lot I1 sont confirmés par la mesure ; les points non vérifiés chez l'assistant (compilation, appel natif
  `sqlite3_db_config`, JSON de `Utf8JsonWriter` à l'octet) sont levés par ces tests verts.
- Mutations sur clone jetable dans `%TEMP%` (DEB-Q20), par la commande de l'entrée I1 : M7 → 1 échec ; M8 → 1 échec ;
  2 sur 2 détectées.
- `Lancer-Couverture -UpdateBaseline` : Domain, Application, Infrastructure, Web ; lignes 918/918, branches 266/266
  (100 %), « COUVERTURE CONFORME », base inchangée, rien à commiter. Critère de fin d'I1 atteint.
- `Ouvrir-Session` (20261120-234006) : 352 tests (Debug), 2 points d'ATTENTION attendus avant clôture (1 commit à
  publier, sauvegarde à `e66d248`), levés par I1b.
- I1b : prompt de reprise (ÉTAT, §0, §1, §2, §3, §4, §5, §7), historique. Documents seuls.

## 20/11/2026 — I2 : document .docx au modèle FEB

- Session ouverte sur `d70cc7ff17d9` (I1b commité) : 8 pièces reçues, tailles et SHA-256 conformes à `PIECES.txt`,
  archive à 86 entrées comme l'annonce `MASQUAGE.txt` (0 fichier masqué). Critère de fin d'I1b constaté au journal
  (0 commit à publier, sauvegarde à HEAD).
- DEB-Q9 : « ok ». Le modèle `FEB.docx` reçu (272 056 octets) n'a ni signet ni contrôle de contenu ; son corps ne porte
  aucune donnée, mais ses MÉTADONNÉES en portaient : nom réel du dernier modificateur (`core.xml`), chemin d'un `.dotx`
  dans le profil Windows d'un autre agent (`settings.xml.rels`), titre et modèle d'origine. Gabarit versionné nettoyé de
  ces seules parties (270 277 octets, SHA-256 `9A754375…D87B77B4`), corps identique à l'octet. Arbitrages DEB-Q33 à
  DEB-Q37 proposés et appliqués (plan v1.7, §8), à confirmer.
- I2 : Domaine `ContenuDocument` (contenu pur : dates dans le fuseau, culture invariante, dernière décision) ; port
  `IGenerateurDocument` qui reçoit ce contenu ; `ServiceFiches.Telecharger` le construit avec son fuseau ; Infrastructure
  `Documents/` : `PlanFeb` (marqueurs et remplacements, purs), `GabaritFeb` (vérification, remplissage, sérialisation,
  purs), `MetadonneesFeb` (core.xml, pur), `GenerateurDocumentFeb` (adaptateur : gabarit décompressé et vérifié une
  fois ; parties recopiées dans l'ordre, horodatage fixe, image stockée sans recompression) ; `FEB.docx` en ressource
  embarquée ; `*.docx binary` dans `.gitattributes`. 80 tests ESTIMÉS (total 352 → 432 : Domain +18, Application +1,
  Infrastructure +61). Test faible, nommé comme tel : `Outil_exemplaire_pour_Word_…` (n'écrit que si `DEB_I2_SORTIE` est
  posée).
- Vérifié chez l'assistant : syntaxe C# (tree-sitter, contrôle d'abord mis en échec sur un fichier fautif) ; nettoyage du
  gabarit déterministe, recherche des métadonnées personnelles vide sur le gabarit nettoyé et positive (7) sur
  l'original ; placement rejoué par une réplique Python (55 paragraphes, 26 modifiés), document d'essai ouvert et rendu
  par LibreOffice (libellés en gras, retours à la ligne, emoji, case ☒, ligne du chef) ; attendus des tests recalculés
  par cette réplique. Non vérifié : compilation, tests, couverture, sérialisation exacte de `XmlWriter` et de
  `ZipArchive` (méthode « stockée » pour `NoCompression`), ouverture dans Word (poste).
- Mutations prévues (DEB-Q20), sur clone jetable, après le commit d'I2 : M9 (`ContenuDocument` lit la PREMIÈRE décision)
  → 1 échec attendu (Domain) ; M10 (`GabaritFeb` écrit la valeur À LA PLACE du libellé) → 5 échecs ESTIMÉS
  (Infrastructure). Commande, depuis une console Windows PowerShell :

      Set-Location C:\Dev\Demonstrateur; & { $ErrorActionPreference = 'Stop'; $copie = Join-Path $env:TEMP ('deb-mut-I2-' + [guid]::NewGuid().ToString('N')); git clone -q C:\Dev\Demonstrateur $copie; if ($LASTEXITCODE) { throw 'clonage' }; $mutations = @(@{ Nom = 'M9'; Projet = 'ExpressionBesoin\tests\ExpressionBesoin.Domain.Tests\ExpressionBesoin.Domain.Tests.csproj'; Fichier = 'ExpressionBesoin\src\ExpressionBesoin.Domain\Fiches\ContenuDocument.cs'; Avant = 'fiche.Decisions[^1]'; Apres = 'fiche.Decisions[0]' }, @{ Nom = 'M10'; Projet = 'ExpressionBesoin\tests\ExpressionBesoin.Infrastructure.Tests\ExpressionBesoin.Infrastructure.Tests.csproj'; Fichier = 'ExpressionBesoin\src\ExpressionBesoin.Infrastructure\Documents\GabaritFeb.cs'; Avant = 'remplacement.Marqueur.Forme == Forme.Libelle ? 1 : 0'; Apres = '0' }); foreach ($m in $mutations) { $projet = Join-Path $copie $m.Projet; $chemin = Join-Path $copie $m.Fichier; $texte = [IO.File]::ReadAllText($chemin); if (-not $texte.Contains($m.Avant)) { throw ($m.Nom + ' : motif absent') }; [IO.File]::WriteAllText($chemin, $texte.Replace($m.Avant, $m.Apres)); dotnet build $projet -c Debug -v q -nologo | Out-Null; if ($LASTEXITCODE) { throw ($m.Nom + ' : compilation') }; $dll = (dotnet msbuild $projet -getProperty:TargetPath -p:Configuration=Debug | Out-String).Trim(); $sortie = & ([IO.Path]::ChangeExtension($dll, '.exe')) | Out-String -Width 200; $code = $LASTEXITCODE; $total = ($sortie -split "`r?`n") | Where-Object { $_ -match 'Total:' } | Select-Object -Last 1; Write-Host ($m.Nom + ' : code ' + $code + ' ;' + $total); git -C $copie checkout -q -- $m.Fichier }; Remove-Item -Recurse -Force $copie }

  Attendu : `M9 : code 1 ; … Failed: 1 …` puis `M10 : code 1 ; … Failed: 5 …` (5 estimé ; au moins 1).
- Exemplaire pour Word (critère de fin d'I2), après le commit : la commande lance les tests de l'Infrastructure avec
  `DEB_I2_SORTIE` posée, puis ouvre le fichier écrit (fiche fictive EB-2026-0007 validée) :

      Set-Location C:\Dev\Demonstrateur; & { $ErrorActionPreference = 'Stop'; $projet = 'C:\Dev\Demonstrateur\ExpressionBesoin\tests\ExpressionBesoin.Infrastructure.Tests\ExpressionBesoin.Infrastructure.Tests.csproj'; dotnet build $projet -c Debug -v q -nologo | Out-Null; if ($LASTEXITCODE) { throw 'compilation' }; $dll = (dotnet msbuild $projet -getProperty:TargetPath -p:Configuration=Debug | Out-String).Trim(); $fichier = Join-Path $env:TEMP 'EB-2026-0007.docx'; $env:DEB_I2_SORTIE = $fichier; try { & ([IO.Path]::ChangeExtension($dll, '.exe')) | Out-Null; if ($LASTEXITCODE) { throw 'tests en échec' } } finally { Remove-Item Env:DEB_I2_SORTIE }; Invoke-Item $fichier }

  Attendu : Word s'ouvre sans message de réparation, en-tête DGCCRF et logo du modèle, rubriques renseignées, case ☒,
  « Validée » dans la ligne « Chef de service ».
- 21/11/2026 : `Appliquer-Lot I2` : 21 fichiers écrits, compilation Release, 432 tests (Domain 207, Application 66,
  Infrastructure 109, Web 30, Architecture 20) — les comptes ESTIMÉS sont confirmés — dont 1 échec :
  `GabaritFebTests.Octets_echappe_les_caracteres_speciaux_du_texte` ; pas de commit (ligne enchaînée). Cause retenue
  (hypothèse, message d'échec non relevé) : `Assert.DoesNotContain(string, string)` de xUnit compare selon la culture ;
  sous ICU, « \u0001 » est ignorable et se trouve dans tout texte. Défaut du test, pas du code. Lot I2a : I2 complet,
  ce test en comparaison ordinale et sans exigence sur « > » (XML n'impose que « & » et « < »). Leçon générique à verser
  aux règles par un lot du harnais : assertion sur une sous-chaîne → `StringComparison.Ordinal`.

## 21/11/2026 — I2a validé, I2b : clôture du chantier I

- `Appliquer-Lot I2a` (après remise de l'arbre à HEAD, fichiers d'I2 seuls) : 21 fichiers, compilation Release,
  432 tests MESURÉS (Domain 207, Application 66, Infrastructure 109, Web 30, Architecture 20), 0 échec ; commit
  `e28a964`. L'hypothèse d'I2 (comparaison selon la culture) n'est pas démentie : le seul test retouché passe.
- Mutations sur clone jetable : M9 → `Failed: 1` (Domain, attendu 1) ; M10 → `Failed: 5` (Infrastructure, estimé 5).
- `Lancer-Couverture -UpdateBaseline` : lignes 1181/1181, branches 356/356 = 100 %, base inchangée (déjà à 100 %),
  « COUVERTURE CONFORME ».
- Exemplaire EB-2026-0007 (commande de l'entrée I2) : ouvert dans Word sans réparation, conforme au modèle FEB (en-tête,
  logo, case ☒, « Validée » dans la ligne du chef), déclaration du développeur du 21/11/2026.
- DEB-Q33 à DEB-Q37 : « recommandations ok » (21/11/2026) ; plan v1.8. Chantier I clos. I2b : documents seuls.

## 21/11/2026 — F1 : socle du front, composition, API, IA scénarisée

- Ouverture : pièces contrôlées (8, tailles et SHA-256 conformes à `PIECES.txt` ; archive 98 entrées, commit
  `4c6c984e`, aucun masquage). DEB-Q10 tranchée par le développeur à l'inverse de la recommandation : `node_modules`
  versionné (DEB-D6). Principe des versions demandé par le développeur (DEB-D7) : Node.js 26.13 LTS et dernières
  versions stables. DEB-Q38 à DEB-Q44 : « recommandations ok » (21/11/2026). Plan v1.9 (F1 socle, F2 Dialogue, F3 Liste ;
  route `reprendre` ajoutée au §5 : le cas d'usage existait depuis B2, la route manquait au plan).
- Mesures de l'assistant (Windows x64 simulé par `npm ci --os=win32 --cpu=x64`) : `node_modules` de 103 Mo, 2 233
  fichiers, 63 paquets installés ; plus gros fichier 23 Mo (binaire Rolldown) ; 5 dossiers `bin` (dont `vite`, `typescript`)
  ignorés par `[Bb]in/` sans ré-autorisation. npm 10.9 (Node 22) plante sur Vitest 4.1 (`edgesOut`) : sans objet avec
  Node 26 (npm 11.20). Clone Windows (`core.autocrlf=true`) sans `-text` : 1 836 fichiers sur 2 233 réécrits en CRLF ;
  avec : 0. Hypothèse retirée : un « diff fantôme » après `npm ci` (mesuré : aucun, avec ou sans l'attribut).
- Contenu : `ClientApp/` (package.json et lock aux versions de DEB-D7, `.npmrc`, configurations TypeScript 7, Vite 8.3,
  Vitest 5 ; `core/` pur : Url, contrats, client d'API, agent courant, aiguillage ; page accueil ; tests Vitest et JSON de
  référence partagé) ; Web : `<vite-scripts />` (`ViteTags` pur, `LecteurManifeste` en cache sur la date,
  `ViteScriptsTagHelper`), routes des fiches (`PointsFiches`, `Vues`, `StatutHttp`, `ContratJson`), composition
  (`CompositionFiches` : base `Fiches:Base`, schéma et gabarit vérifiés au démarrage, `Guid.CreateVersion7`, fuseau
  Europe/Paris), cibles MSBuild (`NpmInstall` = `npm ci`, `ViteBuild` incrémental, `IncludeViteDist`, `ViteClean`) ;
  Infrastructure : `ScenarioDialogue` (pur) et `AssistantIAScenarise` ; `.gitignore`, `.gitattributes`.
- Vérifié par l'assistant : sous Node 26.13.1, `tsc -b` et `vite build` sans avertissement, 58 tests Vitest, couverture du
  front 100 % (lignes 74/74, branches 57/57) ; mutations MF1 à MF8 (Url ×2, aiguillage, agent courant, contrat ×2, client
  ×2) : chacune fait échouer au moins un test (1 à 3). C# : 24 fichiers sans erreur de syntaxe (tree-sitter, contrôle qui
  échoue sur un cas fautif) ; attendus de `ScenarioDialogueTests` recalculés par une réplique Python ; JSON de référence
  produit par une réplique Python (3 267 octets). Non vérifié : compilation C#, tests .NET (93 ajoutés, ESTIMÉS : 26
  Infrastructure, 67 Web), couverture .NET, cibles MSBuild sous Windows (SDK .NET et nuget.org refusés par la politique
  réseau de l'assistant).

## 21/11/2026 — F1 commité, F1b : caches de node_modules ignorés

- `Appliquer-Lot F1` puis commit par la ligne enchaînée : `bfaaf97` (2 312 fichiers ; 2 257 sous `node_modules` = 2 233
  installés + 24 raccourcis Windows de `.bin`, 8 commandes × `.cmd`, `.ps1`, sans extension). Sortie d'`Appliquer-Lot` non
  transmise : comptes mesurés attendus de `Compter-Tests` à la session suivante.
- `Ouvrir-Session` : « SESSION NON PRÉPARÉE », 13 fichiers non suivis, tous sous `node_modules/.vitest-cache/` (cache de
  Vitest 5, écrit par `npm test`). Défaut de F1 : le `.gitignore` n'avait été essayé que sur un `node_modules` fraîchement
  installé, sans y lancer les outils (Vitest n'écrit pas ce cache chez l'assistant).
- F1b : `**/ClientApp/node_modules/.*/` ignoré, `.bin` ré-autorisé. Contrôle sur les noms relevés au poste : ancien
  `.gitignore` → 5 fichiers de cache visibles (`.vitest-cache`, `.vite-temp`, `.cache`), nouveau → 0 ; `.bin` et les `bin`
  de paquets toujours suivis. Leçon pour le harnais (gabarit F3) : ignorer les dossiers en point de `node_modules`, pas une
  liste de caches.

## 21/11/2026 — F1 vérifié et clos, F1c : comptes et clôture

- Ouverture : pièces contrôlées (8, tailles et SHA-256 conformes à `PIECES.txt` ; archive 141 entrées, commit
  `fe31e69de65e`, aucun masquage) ; arbre propre, F1b commité.
- Comptes MESURÉS (`Compter-Tests`, Debug) : Domain 207, Application 66, Infrastructure 135, Web 97, Architecture 20,
  total 525, 0 échec ; égaux aux estimations de F1 (26 Infrastructure et 67 Web ajoutés).
- `npm test` sur le poste (Vitest 5.1.1) : 4 fichiers, 58 tests verts (contrats 23, api 11, agentCourant 13, Url 11) ;
  `git status --short` vide ensuite : F1b tient.
- Parcours sur 5080 (`dotnet run --launch-profile Localhost`) : `api/sante` « ok », version
  `0.1.0+fe31e69de65eaadacaaf703e17530ed8800cfff2` ; fiche créée pour `camille.martin` (Bureau 1A, valideur Dominique
  Bernard), `Brouillon`, 0/10, prochaine `application` ; un tour scénarisé : question sur l'application, proposition en
  attente sur `intitule` (la demande initiale, DEB-Q41), `horsPerimetre` faux, aucun écart. L'attendu annoncé par
  l'assistant (« proposition sur la rubrique questionnée ») était inexact pour le premier tour : retiré.
- `api/agents` affiché « agents : 1 » : défaut de la commande de l'assistant, pas de l'API. Sous Windows PowerShell 5.1,
  `Invoke-RestMethod` rend un tableau JSON comme UN objet, que `@(…)` emballe (annexe des règles, piège de
  `ConvertFrom-Json`). Recompté par la commande jointe à F1c. Leçon versée au §2 du prompt pour le harnais.
- Critère de fin de F1 atteint : objectif atteint, on arrête F1. F1c : documents seulement.

## 21/11/2026 — HY1 : versions NuGet, outils dotnet et SDK (DEB-HY1)

- Ouverture : pièces contrôlées (8, tailles et SHA-256 conformes à `PIECES.txt` ; archive 141 entrées, commit
  `3e4555112f69`, aucun masquage) ; F1c commité ; 525 tests mesurés (`Compter-Tests`), 0 échec. Journal : 1 commit à
  publier, 1 commit non sauvegardé (publication et sauvegarde demandées au développeur).
- Versions relevées sur nuget.org le 21/11/2026 : `xunit.v3` 4.0.3 (09/11), `xunit.runner.visualstudio` 4.0.1 (09/10),
  `Microsoft.NET.Test.Sdk` 18.12.0 (11/11), `Microsoft.AspNetCore.Mvc.Testing` et `Microsoft.Data.Sqlite` 11.0.0 et
  10.0.15 (10/11), dotnet-coverage 18.12.0 (06/10), ReportGenerator 5.6.0 (10/11) ; .NET 10.0.15 (correctif de sécurité
  du 10/11, SDK 10.0.404 et 10.0.115). Sqlite 10.0.15 dépend de SQLitePCLRaw 2.1.13 (appel direct de
  `sqlite3_db_config` inchangé). Surface xUnit des tests : `[Fact]`, `[Theory]`, `TestContext.Current` seulement.
- DEB-Q45, DEB-Q46 : « recommandations ok » ; DEB-Q47 tranchée par le développeur contre la recommandation (SDK
  10.0.404 minimum) : `global.json` bloqué sur 10.0.403, `rollForward: disable`, pour la conformité CI/CD ; .NET 11
  installé sur le poste. Plan v1.10.
- HY1 : `Directory.Packages.props`, `.config/dotnet-tools.json`, `global.json`, plan, prompt, historique. Vérifié par
  l'assistant : JSON et XML bien formés, fins de ligne CRLF conservées, aucun BOM ajouté. Non vérifié : restauration,
  compilation, tests .NET, couverture, format de sortie de xUnit 4 lu par le harnais (SDK .NET et nuget.org refusés au
  shell de l'assistant) : le poste tranche.

## 21/11/2026 — HY1 vérifié et clos, HY1b : clôture et questions de F2

- Ouverture : pièces contrôlées (8, tailles et SHA-256 conformes à `PIECES.txt` ; archive 141 entrées, commit
  `d307a911a46b`, aucun masquage) ; arbre propre, 0 commit à publier, sauvegarde du jour au même HEAD.
- Critère de fin de HY1 atteint : HY1 commité par la ligne enchaînée (donc `Appliquer-Lot HY1` vert : compilation,
  tests, couverture au cliquet 100 / 100) ; `Compter-Tests` (Debug) relit la sortie de xUnit 4 : Domain 207, Application
  66, Infrastructure 135, Web 97, Architecture 20, total 525, 0 échec. Versions à HEAD : `global.json` 10.0.403
  (`rollForward: disable`), `xunit.v3` 4.0.3, runner 4.0.1, Test.Sdk 18.12.0, Mvc.Testing et Sqlite 10.0.15,
  dotnet-coverage 18.12.0, ReportGenerator 5.6.0. Objectif atteint, on arrête HY1.
- Ouverture de F2 : questions DEB-Q48 à DEB-Q53 posées avec recommandations (plan v1.11, questions ouvertes) ; critère de
  fin de F2 précisé (prompt, bloc ÉTAT). HY1b : documents seulement.

## 21/11/2026 — F2 : page Dialogue (DEB-Q48 à DEB-Q53)

- Arbitrages : DEB-Q48 à DEB-Q53 « recommandations ok » ; plan v1.12. F2 bâti après la sortie d'`Appliquer-Lot HY1b`.
- DEB-A1 (anomalie du code de F1, relevée en préparant F2) : `client.fiche(id)` lisait `GET api/fiches/{id}` comme une
  fiche, alors que la route rend `{ fiche, historique }` (DEB-Q21) ; son test donnait une fiche comme réponse du serveur,
  l'écart passait. Inutilisée jusque-là, la méthode est remplacée par `consulter` (lecture `lireConsultation`), avec un
  test de non-régression (une fiche seule est refusée). Close par F2.
- Web : action `Home/Dialogue/{id}` (Guid non vide, sinon 404) et vue `Dialogue.cshtml` ; bouton « Nouvelle fiche » de
  l'accueil. Tests : références `consultation-reference.json` et `tour-reference.json` à l'octet (`FicheVueTests`, 2),
  page Dialogue rendue (1), trois adresses en 404 (théorie, 3) ; total Web estimé 103, solution 531.
- Front : client complet de l'API (routes du §5, corps JSON, `urlDocument`), `erreurException` (réseau, contrat),
  `chemins.ts`, contexte injecté aux pages (`ContextePage` : client, agent courant, navigation) ;
  `features/dialogue/etat.ts` (réducteur pur : une requête à la fois, brouillons gardés et nettoyés, confirmation et
  commentaire remis à zéro au changement de statut) et `vue.ts` (pur : blocs, badges, progression, actions, « Enregistrer
  ») ; `PageDialogue.ts` coquille (une frappe ne reconstruit pas la page) ; exclusion de couverture du front réduite à
  `src/features/**/Page*.ts`. Aucune dépendance ajoutée, `node_modules` inchangé.
- Vérifié chez l'assistant sur une réplique de ClientApp (Node 22, `npm ci` du lock, moteur hors `engines`) : `tsc -b`
  sans erreur ; Vitest 165 tests verts (58 → 165 : contrats 41, api 30, dialogueEtat 21, dialogueVue 49, agentCourant
  13, Url 11) ; couverture du front 153/153 lignes, 123/123 branches ; `vite build` réussi. Mutations sur copie jetable,
  chacune détectée : MF9 (soumission sans confirmation, 1 échec), MF10 (« Proposée » malgré une valeur, 1), MF11
  (brouillon enregistré gardé, 2), MF12 (confirmation gardée au changement de statut, 1), MF13 (commentaire de décision
  omis, 1), MF14 (`horsPerimetre` non vérifié, 1), MF15 (lien du .docx masqué pendant une attente, 1). Références JSON
  produites par réplique Python, compactes, sans BOM.
- Non vérifié chez l'assistant : compilation C#, tests .NET, octets émis par `System.Text.Json` (« », `\n`), rendu
  Razor, parcours dans un navigateur réel : le poste tranche.

## 21/11/2026 — HY2 : dossier de données par environnement (DEB-Q54 à DEB-Q57)

- Ouverture de session : 8 pièces reçues, tailles et SHA-256 conformes à `PIECES.txt`, archive de 150 entrées au commit
  `ba3aafd` ; F2 appliqué et commité (`Compter-Tests` : 531, 0 échec) ; `npm test` et parcours du navigateur de F2 non
  encore transmis.
- Demande du développeur : données par défaut dans `C:\Dev\<nomApplication>-data` sur le poste, dans un dossier du
  serveur à la publication IIS ; puis « il faut simplement pouvoir fixer les chemins du dossier de données pour chaque
  environnement : localhost, staging, production ». Questions DEB-Q54 à DEB-Q57 : « recommandations ok », DEB-Q55
  précisée ainsi (un fichier `appsettings.{environnement}.json` par environnement, au lieu de la seule variable
  d'environnement recommandée) ; plan v1.13.
- Web : `appsettings.Localhost.json` → `C:\Dev\Demonstrateur-data\fiches.db` (révise DEB-Q31) ;
  `appsettings.Staging.json` et `appsettings.Production.json` ajoutés (`D:\Donnees\Demonstrateur-data-staging`,
  `D:\Donnees\Demonstrateur-data`, à confirmer avec l'exploitation) ; message d'arrêt de `CompositionFiches.CheminBase`
  généralisé (fichier de l'environnement ou variable `Fiches__Base`). Aucun changement de comportement : le code lisait
  déjà `Fiches:Base` de la configuration.
- Tests : `ConfigurationEnvironnementsTests` (théorie des trois environnements, chemin exact et absolu ; `appsettings.json`
  sans chemin), 4 tests ; message de `CompositionFichesTests` mis à jour ; total estimé 535. Les tests d'intégration
  restent en `Production` : la source en mémoire de `UsineWeb`, ajoutée en dernier, remplace le chemin du fichier
  (`null` compris pour `UsineSansBase`).
- Vérifié chez l'assistant : valeurs des trois fichiers par une réplique Python, qui échoue sur une copie mutée (chemin
  Staging égal à celui de Production, 1 échec) ; message attendu égal au message émis (réplique) ; octets (CRLF, sans
  BOM, comme les fichiers d'origine). Non vérifié : compilation C#, tests .NET, démarrage du site.

## 21/11/2026 — HY2 et F2 prouvés et clos ; DEB-A2 relevée ; F2c : racine de lot et documents

- Ouverture (20261121-161757) : 8 pièces conformes à `PIECES.txt` ; archive de 153 entrées au commit `9b21bdb` ;
  `Compter-Tests` (Debug) : Domain 207, Application 66, Infrastructure 135, Web 107, Architecture 20, total 535, 0 échec,
  égal à l'estimation de HY2 ; 1 commit à publier, 1 non sauvegardé.
- Preuves du poste : `npm test` 165 tests verts (6 fichiers) ; site au profil `Localhost` : `fiches.db` créé dans
  `C:\Dev\Demonstrateur-data`, `api/sante` « ok », version `0.1.0+9b21bdb…` ; parcours de la page Dialogue joué
  (validation, compléments, refus), page rendue sur 5080 (capture). Publication `ba3aafd..9b21bdb`, sauvegarde des trois
  dépôts « ok ». Objectif atteint, on arrête HY2 et F2.
- Ouverture suivante (20261121-163017) : état conforme, archive de 153 entrées au même commit ; `Compter-Tests` en échec
  de compilation (MSB3027/MSB3021) : DLL de `bin\Debug` verrouillées par le site encore lancé (processus
  `ExpressionBesoin.Web`) et par Visual Studio. Pas une régression ; le site s'arrête avant toute commande qui compile.
- DEB-A2 relevée dans ce journal : les erreurs citent `sdk\11.0.100`, malgré `global.json` (10.0.403,
  `rollForward: disable`, DEB-Q47). Mesure du développeur : `dotnet --version` rend 11.0.100 dans
  `C:\Dev\Demonstrateur` et 10.0.403 dans `ExpressionBesoin` ; SDK installés : 10.0.403 et 11.0.100. Cause : `dotnet`
  cherche `global.json` depuis le dossier courant. Les comptes mesurés depuis HY1 viennent donc du SDK 11 (cible
  `net10.0` inchangée). DEB-Q58 : correction maintenant, avant F3.
- F2c : `global.json` ajouté à `Lot.Racines` (`harnais.config.psd1`), condition de HY3 (`Appliquer-Lot` contrôle les
  chemins avec la configuration chargée avant l'écriture) ; prompt (bloc ÉTAT, comptes mesurés, DEB-A2, DEB-Q58, leçon
  (d) pour le harnais), plan v1.14 (lot HY3, DEB-Q58). Vérifié chez l'assistant : octets (CRLF, BOM du seul `.psd1`
  conservé), taille du prompt sous 30 720 octets. Non vérifié : chargement de la configuration par le harnais.
- Premier envoi sous le nom F2b : 4 fichiers écrits, tests en échec (Web : 1 sur 107,
  `ConfigurationEnvironnementsTests`, cas `Localhost`), commit retenu par `if ($?)`. Cause mesurée (`git diff`) :
  `appsettings.Localhost.json` retouché à la main hors lot (`C:\DEV\demonstrateur-data`, casse changée) ; le garde-fou
  de HY2 a mordu. Arbre remis à HEAD (`git checkout`), contenu relivré sous le nom F2c (règles §3). `global.json` copié
  à la main dans le dossier du profil Windows : sans effet sur `C:\Dev` (recherche depuis le dossier courant), retiré.

## 21/11/2026 — F2c commité ; HY3 : global.json à la racine du dépôt (DEB-A2, DEB-Q58)

- F2c : `git checkout -- .` (arbre remis à HEAD), puis `Appliquer-Lot F2c` : « configuration portée par le lot, valide »,
  4 fichiers écrits, aucune vérification (lot hors solution) ; commit `50ccdb4`, 4 fichiers dont `harnais.config.psd1`.
  Constat : `Appliquer-Lot` valide les chemins d'après la configuration portée par le lot ; le découpage F2c puis HY3
  n'était pas nécessaire (sans dommage). Objectif de F2c atteint.
- HY3 : `global.json` déplacé à la racine du dépôt (octets inchangés : 10.0.403, `rollForward: disable`), ancien retiré
  par `SUPPRESSIONS.txt` ; `.slnx` relié à `../global.json` ; `Directory.Build.props` : `SdkAttendu` et cible
  `VerifierSdk` (`BeforeTargets="BeforeBuild"`, erreur `DEB0001` si `NETCoreSdkVersion` diffère) ; `SolutionTests.Racine`
  rendu `internal`, partagé avec `SdkTests` (3 tests : `global.json` à la racine et bloquant, aucun dans la solution,
  version égale à la garde). Total estimé 538 (Architecture 23).
- Vérifié chez l'assistant : réplique Python des trois tests sur les fichiers du lot (verte), puis sur trois copies
  mutées, chacune en échec : `SdkAttendu` 10.0.404, `global.json` laissé dans la solution, `rollForward` `latestFeature` ;
  XML et JSON bien formés ; octets (CRLF, BOM du seul fichier qui en portait). Non vérifié : compilation C#, tests .NET,
  évaluation de la garde par MSBuild (le poste tranche : `dotnet --version` à la racine, build forcé en échec).

## 21/11/2026 — HY3 vérifié et clos ; F3 : page Liste (DEB-Q59 à DEB-Q63)

- Ouverture (20261121-164746) : 8 pièces conformes à `PIECES.txt` (tailles et SHA-256) ; archive de 154 entrées au
  commit `fcdb37a` (HY3 commité), conforme à `MASQUAGE.txt` ; état conforme, 0 commit à publier, sauvegarde du jour.
  `Compter-Tests` (Debug) : Domain 207, Application 66, Infrastructure 135, Web 107, Architecture 23, total 538,
  0 échec, égal à l'estimation de HY3.
- Preuves du poste pour HY3 : `dotnet --version` rend 10.0.403 à la racine du dépôt ;
  `dotnet build … -p:SdkAttendu=0.0.0` échoue par `DEB0001` (« SDK 10.0.403 utilisé, 0.0.0 attendu »), code 1. DEB-A2
  close. Objectif de HY3 atteint, on arrête.
- DEB-Q59 à DEB-Q63 posées puis tranchées (« recommandations ok ») : liste à l'accueil ; action « Ouvrir » (« Reprendre »
  désignait déjà la transition `ACompleter → Brouillon`) ; découpage pur / coquille ; date à Paris ; toutes les fiches.
- F3 : `contrats.ts` (`ResumeVue`, `lireResumes`), `api.ts` (`lister`), `aiguillage.ts` (`adresse` du contexte, pour
  les liens), `core/statuts.ts` (badge du statut, déplacé de `features/dialogue/vue.ts`, qui le réexporte),
  `features/liste/vue.ts` (pur : `dateCourte`, `lignes`), `PageListe.ts` (coquille : tableau en `textContent`, dernière
  demande seule affichée, rechargement sur `pageshow` persistant, « Nouvelle fiche » reprise de l'accueil), `main.ts`,
  `Views/Home/Index.cshtml` (`data-page="liste"`, zone `#liste`) ; `features/accueil/PageAccueil.ts` retiré
  (`SUPPRESSIONS.txt`). Tests : `listeVue.test.ts`, `contrats.test.ts` et `api.test.ts` complétés ;
  `liste-reference.json` figé par `FicheVueTests` (nouveau test, Web 108) ; `PointsFichesTests` : page d'accueil en
  `data-page="liste"`. Les manifestes d'essai de `ViteTagsTests` citent encore `PageAccueil.ts` : données de test,
  sans lien avec un fichier réel, laissées.
- Vérifié chez l'assistant (réplique du ClientApp, `npm ci` sur le lock du dépôt) : `tsc -b`, `vite build`, Vitest
  200 tests verts (165 + 35), couverture du front 100 % (167/167 lignes, 131/131 branches, coquilles exclues) ; une
  branche inatteignable de `dateCourte` retirée plutôt qu'exclue ; dates attendues recalculées par Python
  (`zoneinfo`) ; mutations MF16 (Télécharger hors validée), MF17 (fuseau ignoré), MF18 (numéro absent), MF19 (route
  de la liste), MF20 (statut non vérifié), MF21 (libellé du badge) : chacune fait échouer 1 à 4 tests. Octets : CRLF
  sans BOM comme les originaux, référence JSON compacte sans fin de ligne. Non vérifié : compilation C# et tests .NET
  (`FicheVueTests` tranche la réplique Python de la sérialisation), coquille `PageListe.ts` dans un navigateur.

## 21/11/2026 — F3 vérifié et clos ; F3b : DEB-Q2 et DEB-Q64

- Ouvertures (20261121-170915, 171214, 172639) : 8 pièces conformes à `PIECES.txt` à chaque fois (tailles et
  SHA-256) ; archives de 158 entrées au commit `ce06fe6` (F3 commité), conformes à `MASQUAGE.txt` ; 1 commit à publier
  et 1 commit non sauvegardé signalés. `Compter-Tests` (Debug) : Domain 207, Application 66, Infrastructure 135,
  Web 108, Architecture 23, total 539, 0 échec, égal à l'estimation de F3.
- Preuves du poste pour F3 : `npm test` 200/200 (7 fichiers, Vitest 5.1.1) ; capture de la liste (EB-2026-0004 à
  0007 : Validée avec « Télécharger », Refusée sans ; plus récente en tête ; date du 21/11/2026) ; statuts
  intermédiaires (Brouillon, Soumise, À compléter, reprise) déclarés conformes par le développeur. Objectif de F3
  atteint, chantier F clos.
- Un « recommandations ok » reçu à l'ouverture, sans question posée dans la session : non appliqué, question renvoyée au
  développeur (DEB-Q2 ou questions d'une conversation antérieure non versionnées ?) ; puis « recommandations ok » sur
  les deux points posés : DEB-Q2 tranchée (Albert API si accès, sinon Mistral ; accès à confirmer à l'ouverture d'A1),
  DEB-Q64 (observation du parcours : demandes d'assistance validées, limite de l'IA scénarisée, détection reportée au
  critère d'A1, aucune correction).
- F3b : documents seuls (plan v1.16, prompt de reprise, historique). Vérifié chez l'assistant : octets (CRLF sans BOM
  comme les originaux), taille du prompt < 30 720 octets. Rien à compiler.

## 21/11/2026 — Chantier L ouvert ; L1 livré (cycle de vie, serveur)

- Ouverture (20261121-173256) : 8 pièces conformes à `PIECES.txt` (tailles et SHA-256), archive de 158 entrées au
  commit `9397dbe`, conforme à `MASQUAGE.txt` ; 2 commits à publier et 2 non sauvegardés signalés ; `Compter-Tests` :
  539, 0 échec.
- Demande du développeur : suivre les états d'une demande. Proposition d'un journal Serilog (DEB-Q65 à DEB-Q72,
  « recommandations ok »), puis alternative du développeur : une table des changements d'états. Recommandation retenue
  (« accord ») : table métier `Transitions` (DEB-Q73 à DEB-Q78), Serilog en évolution V2 ; DEB-Q67 à DEB-Q72 sans objet.
  Chantier L ouvert avant A1 (DEB-Q65), en deux lots : L1 serveur, L2 front.
- L1 : `Transitions` du Domaine (`Entre`, `EtapeDe`, record `Transition`, énumération `Etape`) ; port `IDepotFiches` :
  `LireTransitions`, `Enregistrer(fiche, échanges, transition?, …)` ; `FicheConsultee.Transitions` ; `ServiceFiches` :
  une lecture d'horloge par cas d'usage qui date fiche et transition ; `SchemaFiches` : schéma 2 (`TablesSchema1`
  inchangé, `TableTransitions`, `Creation`, `Migration1Vers2`, `Planifier` pur remplace `DoitCreer`) ;
  `DepotFichesSqlite` : migration, lecture et ajout dans la transaction de la fiche ; `ConsultationVue.Cycle`
  (`TransitionVue`), référence `consultation-reference.json` étendue en fin de document.
- Défaut trouvé AVANT livraison par la réplique sqlite3 : la contrainte écrite `Avant = 0 AND …` admettait une création
  suivie de n'importe quel statut (avec `Avant` NULL, la comparaison vaut NULL et un CHECK à NULL est satisfait : 10
  paires admises au lieu de 6) ; corrigée par `IS` ; le test `La_contrainte_du_schema_admet_exactement_les_paires_du_Domaine`
  compare la contrainte au Domaine sur les 30 paires.
- Vérifié chez l'assistant : SQL extrait du source et rejoué (création, migration 1 → 2 avec structure identique à une
  base neuve, 6 paires sur 30, rangs, plans de requête par clé primaire sans tri, cascade) ; tables du schéma 1
  identiques au texte d'I1 ; octets des BLOB et ticks recalculés en Python ; Vitest 200/200 et `tsc -b` sur une
  réplique (`npm ci`, Node 22 au lieu de 26) avec la référence étendue ; syntaxe C# par tree-sitter (0 erreur sur les
  fichiers du lot, contrôle éprouvé sur un cas fautif) ; équilibre des accolades ; CRLF sans BOM comme les originaux.
  Non vérifié : compilation C#, tests .NET (comptes ESTIMÉS : 568), couverture, mutations C# (aucun SDK).

## 21/11/2026 — L1 vérifié et clos ; L1b : comptes mesurés

- Ouverture (20261121-175422) : 8 pièces conformes à `PIECES.txt` (tailles et SHA-256), archive de 160 entrées au
  commit `b275507` (L1 commité), conforme à `MASQUAGE.txt` ; 3 commits à publier et 3 non sauvegardés signalés.
  `Compter-Tests` (Debug) : Domain 229, Application 66, Infrastructure 142, Web 108, Architecture 23, total 568,
  0 échec, égal à l'estimation de L1.
- Preuve du parcours : script hors dépôt `Jouer-ParcoursL1.ps1` (livré dans la session, par l'API, site au profil
  `Localhost`, `api/sante` version `0.1.0+b275507…`) : parcours A (création, soumission, compléments, reprise,
  nouvelle soumission, validation) : six transitions dans l'ordre, demandeur « Camille Martin » pour création,
  soumissions et reprise, valideur « Dominique Bernard » pour les décisions, chaque `avant` égal à l'`apres` précédent ;
  parcours B : création, soumission, « Refus ». Base du poste (schéma 1 depuis I1) servie après démarrage : migration
  au schéma 2 faite (un échec arrête le démarrage, DEB-Q76).
- Non reçu : la sortie d'`Appliquer-Lot L1` ; la couverture conforme se déduit du commit par la ligne enchaînée
  (`Appliquer-Lot` lève sur un cliquet non conforme). Objectif de L1 atteint.
- L1b : documents seuls (prompt de reprise, historique). Vérifié chez l'assistant : octets (CRLF sans BOM comme les
  originaux), taille du prompt < 30 720 octets. Rien à compiler.

## 21/11/2026 — L2 livré (cycle de vie, front)

- Ouverture (20261121-180238) : 8 pièces conformes à `PIECES.txt` (tailles et SHA-256), archive de 160 entrées au
  commit `641bf30` (L1b commité), conforme à `MASQUAGE.txt` ; 4 commits à publier et 4 non sauvegardés signalés ;
  `Compter-Tests` : 568, 0 échec.
- Constat : `lireConsultation` ignorait le champ `cycle` livré par L1 ; soumission, décision et reprise ne renvoient
  qu'une fiche, sans cycle. Questions DEB-Q79 à DEB-Q82 posées avec recommandation, « recommandations ok ».
- L2 : `core/contrats.ts` (`Etape`, `TransitionVue`, `cycle` exigé) ; `core/dates.ts` (`dateCourte` et `FUSEAU`
  déplacés de `features/liste/vue.ts`, qui les réexporte ; `dateHeure`) ; `features/dialogue/etat.ts` (`cycle` dans
  l'état, événements `relue` et `nonRelue`, `apresTransition` pur) ; `features/dialogue/vue.ts` (`lignesCycle`,
  `libelleEtape`, `CYCLE_VIDE`) ; `PageDialogue.ts` (`transitionner` : relecture après les trois transitions ; panneau
  sous le circuit, `textContent`). Tests : `dates.test.ts` (nouveau, tests de `dateCourte` déplacés de
  `listeVue.test.ts`), `contrats`, `dialogueEtat`, `dialogueVue`, `listeVue`. Contrat serveur et fichiers .NET inchangés.
- Vérifié chez l'assistant (réplique de ClientApp, `npm ci` aux versions exactes, Node 22 au lieu de 26) : `tsc -b`,
  `vite build`, Vitest 249/249 (200 avant), couverture du front 100 % (181/181 lignes, 145/145 branches) ; attendus de
  date et heure recalculés en Python (zoneinfo, passages à l'heure d'été et d'hiver compris) ; mutations MF22 à MF30
  sur une copie jetable : 9 détectées sur 9 (1 à 2 échecs chacune) ; aucun `innerHTML` ; CRLF sans BOM comme les
  originaux. Non vérifié : la coquille au navigateur (parcours de L1 à jouer au poste), Node 26.

## 21/11/2026 — L2 vérifié et clos ; chantier L clos ; L2b : comptes mesurés

- `Appliquer-Lot L2` : 14 fichiers écrits et relus à l'octet près, compilation Release, 568 tests .NET, 0 échec ;
  commit `ec192e6` par la ligne enchaînée (cliquet de couverture conforme). `npm test` : 8 fichiers, 249 tests, 0 échec,
  égal à l'estimation.
- Navigateur (capture du développeur) : panneau « Cycle de vie » d'une fiche : Création (— → Brouillon), Soumission,
  Demande de compléments, Reprise, Soumission, Refus ; demandeur « Louis Petit », valideur « Dominique Bernard » ;
  heures de Paris de 19:39 à 19:45. Étape « Validation » non vue (parcours terminé par un refus) : couverte par Vitest,
  à voir en R1. Objectif de L2 atteint ; chantier L clos.
- L2b : documents seuls (prompt de reprise, historique). Vérifié chez l'assistant : octets (CRLF sans BOM comme les
  originaux), taille du prompt < 30 720 octets. Rien à compiler.

## 21/11/2026 — Chantier A ouvert ; accès à Albert API sondé ; A1 livré (IA réelle)

- Ouverture (20261121-195412) : 8 pièces conformes à `PIECES.txt` (tailles et SHA-256), archive de 162 entrées au
  commit `f44ece5`, conforme à `MASQUAGE.txt` ; 0 commit à publier. `Compter-Tests` en échec à l'ouverture (MSB3027 :
  DLL de `bin\Debug` verrouillées par le site et Visual Studio, cas prévu au §0 du prompt), puis relancé site arrêté :
  568, 0 échec.
- DEB-Q83 : accès à Albert API confirmé par le développeur ; adresse, clé (`ALBERT_API_KEY`), proxy et quotas relevés
  dans CSAgent (cité par FlowPortal). Sonde hors dépôt `Sonder-Albert.ps1` (lecture seule, livrée hors zip) jouée au
  poste le 21/11/2026 à 20:06 : `GET /models` en 103 ms ; schéma strict respecté 4 fois sur 4 ; `openweight-medium`
  0,8 s et 1,6 s sans invention ; `openweight-large` 35,4 s et sept rubriques tirées d'une phrase. DEB-Q84 à DEB-Q88
  posées avec recommandation, « recommandations ok ».
- A1 : paquets `Microsoft.Agents.AI` 1.28.0 et `Microsoft.Extensions.AI.OpenAI` 10.11.1 (retenue en retrait de la 11.0.1,
  série de MAF) ; Infrastructure `IA/` : `PromptFiche` et `LimiteDebit` (purs), `GestionnaireLimiteDebit` (un seul
  nouvel essai sur 429 par minute), `OptionsIA`, `AssistantIAAlbert` (`ChatClientAgent` sans outils ni session, client
  OpenAI sur `HttpClient`, proxy du système, 60 s) ; Web : `CompositionIA` (choix par `IA:Fournisseur`, arrêt au
  démarrage si incomplet), `CompositionFiches` (IA choisie et vérifiée au démarrage), `appsettings.{Localhost,Staging,
  Production}.json` (section `IA`). Tests : `PromptFicheTests`, `LimiteDebitTests`, `GestionnaireLimiteDebitTests`,
  `AssistantIAAlbertTests` (bout en bout sur `FauxFournisseurIA`), `CompositionIATests`, `ConfigurationEnvironnementsTests`
  étendu ; `UsineWeb` fixe l'IA scénarisée et une clé vide (la clé du poste n'entre jamais dans un test). Comptes
  ESTIMÉS : Infrastructure 142 → 190, Web 108 → 133, total 641.
- Vérifié chez l'assistant : syntaxe C# (tree-sitter) des 15 fichiers C# ; attendus du prompt et du schéma recalculés par
  une réplique Python (éprouvée sur un attendu faussé) ; API publiques relues dans les sources de Microsoft.Extensions.AI
  10.11.1 (clé `strict`, instructions en message système), OpenAI 2.15.0 et System.ClientModel 1.16.0, et dans la
  documentation de MAF (1.13, dépôt source inaccessible) ; JSON des `appsettings` ; octets (CRLF sans BOM comme les
  originaux) ; taille du prompt < 30 720 octets. Non vérifié : compilation, restauration NuGet, tests, couverture,
  mutations du back-end, IA réelle : `Appliquer-Lot A1` et le critère au poste tranchent.

## 21/11/2026 — A1 appliqué ; périmètre élargi au service informatique (DEB-Q89, DEB-Q90) ; A2 livré

- `Appliquer-Lot A1` : 23 fichiers écrits et relus à l'octet près, compilation Release, 641 tests .NET, 0 échec
  (Infrastructure 190, Web 133 : égal à l'estimation) ; commit `27ec900` par la ligne enchaînée (cliquet de couverture
  conforme). Clé `ALBERT_API_KEY` posée en variable utilisateur par saisie masquée.
- Navigateur (capture du développeur), IA réelle : « demande de prêt d'un ordinateur portable » signalée hors périmètre,
  mais avec une question sur l'application (réponse contradictoire, écart signalé sous le nom provisoire DEB-A3, non
  numéroté) ; « assistance utilisateur » hors périmètre, orientée vers le support. Rien proposé à droite (DEB-Q23).
- Le développeur précise l'objet : tout besoin que le service informatique peut traiter (assistance utilisateur,
  exploitation des serveurs, réseau, applications, développement applicatif) ; l'IA doit repérer dans la demande le
  service, la tâche ou la prestation. DEB-Q89 et DEB-Q90 posées, « recommandations ok » ; DEB-A3 sans objet.
- A2 : `PromptFiche` (objet, services du service informatique, règle 3 : prestation nommée au premier message sans
  devenir une valeur ; règle 5 : élément concerné dans `application` ; règle 9 : hors périmètre = demande non
  informatique, sans question) ; `ScenarioDialogue` (liste de mots, `EstHorsPerimetre`, `SansAccents`,
  `MessageHorsPerimetre` retirés ; question de la rubrique `application` élargie) ; `PageDialogue.ts` (libellé « Demande
  hors du périmètre du service informatique. ») ; tests : `PromptFicheTests`, `ScenarioDialogueTests` (11 cas retirés,
  5 ajoutés), `PointsFichesTests` (une panne traitée comme toute demande). Comptes ESTIMÉS : Infrastructure 190 → 184,
  total 635 ; Vitest inchangé (249).
- Vérifié chez l'assistant : syntaxe C# (tree-sitter) ; attendus des consignes recalculés depuis les fragments du code
  (réplique Python) ; octets (CRLF sans BOM) ; taille du prompt < 30 720 octets. Non vérifié : compilation, tests,
  couverture, `tsc` et `vite build` (un libellé changé dans une coquille), réponses de l'IA réelle.

## 21/11/2026 — A2 appliqué ; anomalie DEB-A3 ; A3 livré (questionnement de l'IA réelle)

- `Appliquer-Lot A2` : 9 fichiers écrits et relus à l'octet près, compilation Release, 635 tests .NET, 0 échec
  (Infrastructure 184 : égal à l'estimation) ; commit `4afcbfe` par la ligne enchaînée.
- Navigateur, IA réelle, fiche EB-2026-0012 (« mon smartphone est en panne », exportée par `GET api/fiches/{id}`) :
  devenue une fiche (DEB-Q89), prestation nommée au premier message (« Je comprends une demande d'assistance
  utilisateur : panne de smartphone. », mais sans question), valeurs tirées des mots de l'agent, soumise et validée.
  Écart : après « pouvoir appeler mes collègues », l'IA a reposé la question des bénéfices en la reformulant.
- DEB-A3 : le dernier message à l'IA annonçait « Dernière question posée sur : X », X déduit comme la première rubrique
  obligatoire vide et sans proposition ; juste pour l'IA scénarisée (elle propose toujours pour la rubrique
  questionnée), faux dès que l'IA réelle n'a rien proposé pour la rubrique questionnée (ici, vraisemblablement, le
  processus métier) : la « suivante » désignait alors une rubrique à laquelle l'agent venait de répondre. L'export ne
  donne que l'état final : cause établie par le code et compatible avec l'historique, non observée tour par tour.
  « Maintenant » (accord du développeur).
- A3 : `PromptFiche.AQuestionner` (pur : obligatoires vides et sans proposition, ordre de questionnement) remplace
  `Questionnement` ; le dernier message porte « Rubriques à questionner, dans l'ordre : … » ; règles 3 (prestation
  nommée, puis question), 4 (réponse brève proposée telle quelle, précision manquante dans `pointsAClarifier`), 6
  (première rubrique de la liste non encore répondue ; jamais de question reposée), 10 (liste vide). Tests :
  `PromptFicheTests` (non-régression DEB-A3 sur le cas observé ; `AQuestionner`). Comptes ESTIMÉS : Infrastructure
  184 → 185, total 636.
- Vérifié chez l'assistant : syntaxe C# (tree-sitter) ; attendus recalculés par réplique Python ; octets ; prompt
  < 30 720 octets. Non vérifié : compilation, tests, réponses de l'IA réelle.

## 21/11/2026 — A3 appliqué, publié, sauvegardé ; anomalie DEB-A4 ; A4 livré (consignes par rubrique)

- `Appliquer-Lot A3` appliqué et commité (HEAD `e84710c`) ; `Compter-Tests` à l'ouverture : 636 tests, 0 échec
  (Infrastructure 185 : égal à l'estimation). Session contrôlée : 8 pièces conformes à `PIECES.txt`, archive de 174
  entrées, commit `e84710c`. Publié (`f44ece5..e84710c`) et sauvegardé (`Sauvegarder-Depots`, 3 dépôts) par le
  développeur.
- Navigateur, IA réelle, fiche `01a1ffc7-…` (« mon pc ne s'allume plus », exportée par `GET api/fiches/{id}`) :
  tour 1, prestation nommée, mais la panne n'est proposée pour aucune rubrique (question sur le modèle du PC) ; tour 2,
  après « dell x25 », question incohérente « Quel est votre poste de travail ? » ; tour 3, après « je ne comprends pas
  la question », exemple portant des faits inventés (« depuis ce matin, après une mise à jour logicielle ») ; tour 4,
  après la description de la panne, « Quelles difficultés rencontrez-vous… ? », vécue comme « quel est le problème ? »
  une seconde fois.
- DEB-A4 : les consignes ne donnaient que « code : libellé » ; le modèle forgeait ses questions sur le libellé seul ; la
  règle 5 ne faisait proposer que l'intitulé et l'application au premier message ; pour une panne, situation actuelle
  et difficultés se recouvrent si « difficultés » n'est pas défini comme les conséquences sur le travail. L'export ne
  donne pas les propositions de chaque tour : lecture du tour 2 probable, non certaine.
- DEB-Q91 (maintenant), DEB-Q92 (rôles et questions types dans `PromptFiche`, pas dans le Domaine), DEB-Q93 (V1 : dix
  rubriques obligatoires pour une panne aussi), DEB-Q94 (prompt d'abord, modèle inchangé) : « recommandations ok ».
- A4 : `PromptFiche.Guide` (pur : rôle et question type de chaque rubrique, rubrique inconnue → exception) ; liste des
  rubriques des consignes « code : libellé (obligatoire) — rôle. Question type : « … » » ; règles 3 (puis règles 5 et
  6), 5 (toute rubrique renseignée par la demande ; panne → `situationActuelle`), 6 (question type adaptée ; jamais une
  information déjà donnée), 11 (reformulation sans fait inventé). Tests : `PromptFicheTests` (attendus des consignes ;
  non-régression DEB-A4 ; guide complet ; rubrique inconnue). Comptes ESTIMÉS : Infrastructure 185 → 188, total 639.
  Prompt de reprise condensé (≤ 30 720 octets).
- Vérifié chez l'assistant : syntaxe C# (tree-sitter), équilibre des accolades ; consignes reconstruites depuis les
  fragments du code par une réplique Python, 20 assertions des tests rejouées, contrôle éprouvé sur une mutation
  (2 échecs) ; octets (CRLF sans BOM). Non vérifié : compilation, tests, couverture, réponses de l'IA réelle.

## 21/11/2026 — Choix du modèle par mesure (sondes) ; A5 et A6 planifiés ; A4b (clôture)

- A4 appliqué au poste (question type visible au navigateur) ; commit et comptes à confirmer par `Ouvrir-Session`
  (estimés : 639 tests, Infrastructure 188).
- Développeur : « le modèle n'est pas assez évolué ». Sondes hors dépôt (PowerShell, clé jamais affichée), même
  deuxième tour de « mon pc ne s'allume plus », consignes d'A4 :
  - `Sonder-Tour2` : gpt-oss (`openweight-large`) rend `content: null` 3 fois sur 3 (~103 jetons générés, `stop`) ;
  - `Sonder-Variantes` : vide dès qu'une réponse de l'assistant est dans l'historique avec un format imposé (schéma,
    `json_object`, raisonnement `low`) ; contrat respecté sans historique (23 à 31 s) ou sans format (20 s) ;
    quotas : 10 requêtes et 128 000 jetons par minute ;
  - `Sonder-Variantes2` : sans historique, raisonnement `low` : 5,6 à 7,9 s, mais sept rubriques remplies d'une seule
    phrase (invention) ; `openweight-medium` sans historique invente aussi, avec historique il est juste ;
  - `Sonder-Consignes` : consignes resserrées sans effet (12 essais) ; tour 2 juste 6/6 ; tour 1 : propositions justes,
    question sur la rubrique tout juste proposée 6/6 ;
  - `Sonder-Tour1` : une précision au premier message sans effet (6/6) ;
  - `Sonder-Modeles` (42 réponses) : question juste au premier tour mistral-small 1/10, gemma-4-31b 4/10,
    deepseek-v4-flash 10/10 (27,3 s en moyenne, raisonnement explicite qui retire les rubriques proposées) ;
    catalogue d'Albert : mistral-small retiré le 01/12/2026.
- DEB-Q95 à DEB-Q99 (mesures), DEB-Q100 (« option a » : question déterministe), DEB-Q101 à DEB-Q104 (« recommandations
  ok »), DEB-D8 (bascule de fournisseur par configuration, demande du développeur), DEB-Q105 à DEB-Q107 posées.
  Leçon : la mécanique de questionnement relève du déterministe ; mesurer un modèle sur la requête exacte de
  l'adaptateur, cas du critère compris, avant tout lot.
- A4b : documents seuls (plan 1.23, historique, prompt de reprise), appliqué seulement si A4 est commité.

## 21/11/2026 — A5 : question déterministe (DEB-Q100 à DEB-Q104)

- Ouverture : 8 pièces reçues, empreintes conformes à `PIECES.txt` ; archive de 174 entrées (= `MASQUAGE.txt`, rien
  masqué), commit `345a707` = HEAD. A4 commité : `Compter-Tests` 639 (Domain 229, Application 66, Infrastructure 188,
  Web 133, Architecture 23), conforme à l'estimation ; 2 commits à publier, sauvegarde provisoire.
- Domaine : `DefinitionRubrique.QuestionType` (textes d'A4, repris à l'identique ; `null` pour le résumé et les points
  à clarifier) ; `Dialogue.Relance` (question type de la prochaine rubrique, `RelanceResume`, `RelanceFin`, DEB-Q102),
  `Dialogue.SansQuestion` (garde-fou DEB-Q103 : phrases dont la ponctuation finale contient « ? », fermants compris ;
  « 2.0 » ne coupe pas ; un saut de ligne finit une phrase), `Dialogue.Composer` (message sans questions + relance
  calculée APRÈS la fusion ; hors périmètre sans relance ; repli DEB-Q108 posée), `Dialogue.RubriqueQuestionnee`
  (rubrique dont la question type termine le dernier message de l'application).
- Application : `ConclureTour` compose le message ; c'est lui qui est enregistré et rendu (l'IA voit dans l'historique
  la question réellement posée). Contrat de l'API, front, base, .docx inchangés.
- Infrastructure : consignes sans question (règle 6 : « Ne pose aucune question… » ; règle 10 : résumé quand la
  rubrique questionnée est resume ; règle 11 : expliquer sans question) ; `Guide` réduit au rôle ; dernier message :
  « Rubrique questionnée : » lue dans l'historique (exacte même après une saisie manuelle entre deux tours, leçon de
  DEB-A3), à défaut la prochaine rubrique ; `AQuestionner` retiré. IA scénarisée sans question
  (`MessageIntitule`, `MessageReprise`, `MessageRien`) ; `Question`, `Suivante`, `MessageFin` retirés.
- Web : `IA:Modele = gemma-4-31b-it` dans Localhost, Staging, Production (DEB-Q104).
- Tests : `DialogueTests` (nouveau : relances, composition, rubrique questionnée, 20 cas du garde-fou), `CatalogueTests`
  (questions types), `DecisionsFichesTests` (question de l'IA sur la rubrique tout juste proposée remplacée),
  `ServiceFichesTests`, `PromptFicheTests`, `ScenarioDialogueTests`, `PointsFichesTests`,
  `ConfigurationEnvironnementsTests`. Comptes ESTIMÉS : Domain 281, Application 67, Infrastructure 189, Web 133,
  Architecture 23, total 693.
- Vérifié chez l'assistant : syntaxe C# (tree-sitter, contrôle éprouvé sur un fichier cassé) ; garde-fou rejoué par une
  réplique Python (attendus des 20 cas) ; consignes reconstruites depuis les fragments du code, 25 assertions rejouées,
  contre-épreuve sur une assertion faussée (1 échec) ; dernier message du tour et rubrique questionnée rejoués ;
  octets (CRLF sans BOM) ; prompt de reprise ≤ 30 720 octets. Non vérifié : compilation, tests, couverture (branches du
  garde-fou visées par les cas), mutations, réponses de gemma.

## 21-22/11/2026 — A5 appliqué ; anomalie DEB-A5 ; finalité helpdesk ; A5b

- A5 appliqué et commité (`bf75669`, ligne enchaînée) ; au navigateur, 1er tour conforme (message sans question, question
  type de l'application) ; 2e tour : « La réponse de l'IA n'est pas un JSON valide : The input does not contain any JSON
  tokens » (422), deux fois, sur deux fiches : DEB-A5 (contenu vide rendu par Albert, lu comme un refus).
- Sondes hors dépôt, requête de l'adaptateur reconstituée depuis `GET api/fiches/{id}` : `Sonder-A5` (texte, historique
  à plat, sans format : 0 vide sur 15 ; sans format, JSON entouré d'une clôture, que `ReponseIA.Lire` tolère) ;
  `Sonder-A5b` (contenus en tableau de parties, tous ou assistant seul : 0 vide sur 20). Réponses de gemma justes :
  « difficultés » proposée avec les mots de l'agent, aucune question, aucune invention (« J'ai complété… » au lieu de
  « je propose » : noté pour R1). `Relais-A5` (relais local) : aucune requête capturée, site non branché sur lui ; puis
  503 au 2e tour. Conclusion : la requête réelle diffère des requêtes reconstituées.
- Développeur : prompt « agent de qualification IT (Helpdesk N1) » (finalité du POC) ; DEB-Q109 à DEB-Q111 posées.
- FlowPortal (`artydev/FlowPortal`) délègue à CSAgent ; `CSAgent/Core/Llm/LlmClient.cs` : `HttpClient` brut, corps
  `model`, `temperature`, `messages`, sans `response_format`, messages NETTOYÉS avant envoi (clés permises, aucune
  valeur nulle, `tool_calls` vide retiré, `content` en chaîne) parce que vLLM derrière Albert plante sur des champs
  renvoyés par le serveur ou nuls. DEB-Q112 à DEB-Q115 : « recommandations ok ».
- A5b : `CorpsRequete` (pur : `Nettoyer`, `ContenuVide`, `Diagnostic`), `GestionnaireCorpsRequete` (maillon en tête,
  avant celui du 429), `AssistantIAAlbert` (journal, au plus 2 appels si la réponse est vide, puis exception),
  `CompositionIA.Creer(configuration, journal)`. Tests : `CorpsRequeteTests` (29), `GestionnaireCorpsRequeteTests` (1),
  `AssistantIAAlbertTests` (+3 : messages envoyés `role`/`content` en chaîne, réponse vide redemandée et journalisée,
  deux vides → panne). Comptes ESTIMÉS : Infrastructure 222, total 726.
- Vérifié chez l'assistant : syntaxe C# (tree-sitter) ; attendus du nettoyage recalculés par une réplique Python ;
  octets (CRLF sans BOM) ; prompt ≤ 30 720 octets. Non vérifié : compilation (dont la référence transitive à
  `Microsoft.Extensions.Logging.Abstractions` dans l'Infrastructure), tests, couverture, effet sur Albert.

## 22/11/2026 — A5b appliqué ; DEB-A5 corrigée ; DEB-Q116 ; clôture A5c

- A5b appliqué et commité (`c30a13b`). Site lancé par `dotnet run`, sortie enregistrée (`site-A5b.txt`) : 7 tours de
  dialogue en 200 (2,2 à 2,8 s ; deux à 19,7 et 20,4 s, non expliqués : attente du 429 ou lenteur d'Albert, noté pour
  R1), aucune ligne « Réponse vide de l'IA (DEB-A5) » : DEB-A5 corrigée par le nettoyage du corps (DEB-Q113), sans
  nouvel essai. Cause précise non capturée (champ du message produit par le client OpenAI .NET, probable).
- Constat du développeur : « pas de blocage, c'est mieux, mais les questions posées indiquent qu'il n'y a pas de réelle
  compréhension » : questions types fixes, sans égard au contexte (panne de PC : résultat recherché, critères de
  réussite, bénéfices attendus évidents ou déjà dits). DEB-Q116 posée (recommandation : question contextualisée).
- A5c : clôture de session (documents seuls) ; plan v1.26.

## 22/11/2026 — Session : pièces contrôlées ; méta-prompt ; A5d

- Pièces d'`Ouvrir-Session` : 8 sur 8, tailles et SHA-256 conformes à `PIECES.txt`, archive de 180 entrées, commit
  `01bba27`. `Compter-Tests` : Domain 281, Application 67, Infrastructure 222, Web 133, Architecture 23, total 726,
  0 échec (comptes estimés d'A5b confirmés).
- Demande du développeur : un méta-prompt qui reprenne les informations à recueillir pour la FEB par un dialogue
  intelligent. Lue comme l'option 1 de DEB-Q116, confirmée. Point de conception : l'IA répond AVANT la fusion, elle ne
  peut pas savoir quelle rubrique sera questionnée (une question sur une rubrique qu'elle propose referait DEB-A4) :
  questions candidates sur les trois premières rubriques à questionner (DEB-Q117). Le repérage de la rubrique
  questionnée par la fin du message ne tient plus avec un texte libre : libellé en tête (DEB-Q118).
- DEB-Q116 « option 1 », DEB-Q117 à DEB-Q120 « recommandations ok ».
- Livrés hors dépôt avec A5d : `consignes-A7.txt` (méta-prompt : nature de la demande, guide des rubriques selon la
  nature, règles 1 à 11 reprises, règles 12 à 17 des questions, schéma avec `questions`) et `Sonder-Question.ps1`
  (quatre parcours scriptés, fusion, rubrique choisie après la fusion, garde-fous, CSV à juger).
- Vérifié chez l'assistant : garde-fou et retrait des questions sur une réplique Python, cas fautifs compris ;
  équilibre des délimiteurs du script ; octets (UTF-8 avec BOM, CRLF) ; prompt ≤ 30 720 octets. Non vérifié :
  analyse syntaxique PowerShell (aucun PowerShell disponible dans cette session), appel réel à Albert.

## 22/11/2026 — Sonde A7 jugée ; DEB-Q121, DEB-Q122 ; lot A7

- Pièces d'`Ouvrir-Session` : 8 sur 8, tailles et SHA-256 conformes à `PIECES.txt`, archive de 180 entrées, commit
  `63b414f` ; `Compter-Tests` : 726, 0 échec. Sorties de la sonde reçues : `sonde-A7.csv` (jugé), `sonde-A7-brut.txt`.
- Dépouillement (réplique Python des garde-fous, éprouvée sur des cas fautifs) : 30 tours, 26 à questionner, 26
  candidates présentes et acceptées (100 %) ; 4 tours au résumé ; 5,3 s par tour en moyenne, 8,7 s au plus. Pertinence
  jugée 18/26 ; les 8 lignes « Invention = o » étaient exactement les 8 lignes « Pertinente = n », sans fait inventé
  dans les propositions ni les messages relus : DEB-Q121 (« o » = question inadaptée), seuil atteint. Les 8 écarts
  portent sur des rubriques sans objet pour une panne : DEB-Q93, correction en V2 (DEB-Q90, DEB-Q110).
- Constats de la sonde : message qui annonce la suite (« définir une date limite » quand l'application relance sur le
  résumé) → DEB-Q122 ; candidate rédigée pour `resume` (contraire à la règle 12) et pour `echeance` (absente de la
  liste) : jamais posées, tests ajoutés.
- Lot A7 : `ReponseIA` lit `questions` (`QuestionCandidate` ; absent ou mal formé jamais un refus, élément fautif
  ignoré, première question d'une rubrique gardée) ; `Dialogue.AQuestionner`, `QuestionValide` (DEB-Q119),
  `Question` (libellé, « : », candidate ou question type, DEB-Q118), `Relance` et `Composer` reçoivent les candidates,
  `RubriqueQuestionnee` reconnaît le libellé en tête de la dernière ligne (question type seule toujours reconnue) ;
  `ContexteTour.AQuestionner` ; `PromptFiche` : consignes = `consignes-A7.txt` plus la phrase de DEB-Q122 (règle 6),
  guide des rubriques selon la nature, ligne « Rubriques à questionner », schéma avec `questions` (celui de la sonde).
  IA scénarisée inchangée (aucune candidate : question type, libellé en tête). Contrat de l'API, front, base, .docx
  inchangés.
- Vérifié chez l'assistant : consignes rejouées depuis les littéraux C# égales au texte sondé plus DEB-Q122 (le même
  contrôle échoue sur la version d'A5) ; empreinte SHA-256 et longueur (9 667 octets) calculées sur ce texte ; schéma
  du test égal à celui de `Sonder-Question.ps1` ; assertions des consignes rejouées sur le texte ; table de vérité des
  garde-fous recalculée par réplique, six mutations détectées ; équilibre des délimiteurs ; octets (CRLF, sans BOM) ;
  prompt de reprise ≤ 30 720 octets. Comptes ESTIMÉS : 768 (Domain 319, Application 68, Infrastructure 225, Web 133,
  Architecture 23). Non vérifié : compilation C#, exécution des tests et couverture (aucun SDK .NET ici) ; réponse
  réelle d'Albert avec le schéma.
- `Appliquer-Lot A7` : 16 fichiers écrits, compilation Release en échec, pas de commit (ligne enchaînée) :
  `Dialogue.cs(60,43)` CS0315, `ListeImmuable<Rubrique>` : `ListeImmuable<T>` exige `T : IEquatable<T>`, qu'une
  énumération n'implémente pas. Les projets suivants n'ont pas été compilés. Lot A7a (après remise de l'arbre à HEAD,
  fichiers d'A7 seuls) : A7 complet, `Dialogue.AQuestionner` rend un `ImmutableArray<Rubrique>` (comme
  `Catalogue.OrdreQuestionnement`) ; `Assert.Empty` sur ce tableau remplacé par `IsEmpty` (surcharge incertaine).
  Relecture sémantique des autres fichiers (contraintes génériques, surcharges, nullabilité), toujours sans compilateur :
  les paquets .NET sont inaccessibles depuis l'environnement de l'assistant. Leçon du projet : un type générique de
  l'application porte ses contraintes ; les relire avant de l'instancier sur un nouveau type.

## 22/11/2026 — A7a appliqué ; couverture ; DEB-A6 ; DEB-Q123 à DEB-Q125 ; A7b

- `Appliquer-Lot A7a` (après remise de l'arbre à HEAD) : 16 fichiers, compilation Release, 768 tests MESURÉS (Domain 319,
  Application 68, Infrastructure 225, Web 133, Architecture 23), 0 échec ; commit `868f549`. Les comptes ESTIMÉS sont
  confirmés.
- Au navigateur, juste après : 1er tour conforme (prestation nommée, symptôme dans la situation actuelle, « Difficultés
  rencontrées : Quelles difficultés rencontrez-vous actuellement à cause de ce virus ? ») ; 2e tour en 503 « Service
  momentanément indisponible ; réessayer. », deux fois, deux fiches, scénario du virus, site lancé hors journal :
  anomalie DEB-A6. Site relancé par `dotnet run … | Tee-Object` : deux parcours complets sans panne (`site-A7a.log` :
  9 tours, 3,8 à 10,3 s ; `site-A7a-virus.log` : scénario du virus, 10 tours, 2,4 à 8,2 s, compléments, reprise,
  validation, `EB-2026-0014.docx`), aucune ligne « Panne » ni « Réponse vide ». IA jugée cohérente par le développeur.
- `Lancer-Couverture` : lignes 2302/2302, branches 869/871 (99,77 %), NON CONFORME. Classes d'A7 à 100 % ; branches
  manquantes, relevées sur les pages du rapport : `SchemaFiches.Planifier` (5/6 : `switch` sur un `long`, sortie par
  défaut de la table de saut inatteignable après le contrôle d'intervalle, alors que 0, 1, 2, 3 et −1 sont testés) ;
  `CorpsRequete.Message` (9/10 : `tool_calls` non tableau jamais essayé). Antérieures à A7 (A5b, L1) : la couverture
  n'avait plus été mesurée sur le poste depuis HY1, `Appliquer-Lot` ne la mesure pas.
- DEB-Q123, DEB-Q124 « recommandations ok » ; DEB-Q125 posée (couverture dans la ligne enchaînée du projet).
- Lot A7b : `Planifier` en suite de `if` (même comportement, six branches toutes parcourues par les tests existants) ;
  `CorpsRequeteTests.Nettoyer_outils_non_tableau_recopies` (objet, texte ; attendus recalculés par une réplique Python,
  qui retire bien un tableau vide). Comptes ESTIMÉS : Infrastructure 227, total 770. Non vérifié : compilation, tests,
  couverture (aucun SDK .NET chez l'assistant).

## 22/11/2026 — A7b validé ; critère d'A7 atteint ; A7c (clôture)

- `Appliquer-Lot A7b; if ($?) { Lancer-Couverture; if ($?) { … commit } }` : 5 fichiers, compilation Release, 770 tests
  MESURÉS (Domain 319, Application 68, Infrastructure 227, Web 133, Architecture 23), 0 échec ; couverture lignes
  2307/2307, branches 871/871 = 100 %, « COUVERTURE CONFORME », base inchangée ; commit `79f5eb8`. Comptes ESTIMÉS
  confirmés ; le diagnostic des deux branches (table de saut inatteignable, `tool_calls` non tableau) est confirmé.
- Critère d'A7 atteint : A7a et A7b verts et commités, couverture 100 / 100, IA cohérente au navigateur sur des
  parcours complets (DEB-Q123). Objectif atteint, on arrête : reste A6 au chantier A.
- DEB-Q125 « ok » : la ligne enchaînée du projet mesure la couverture avant le commit (prompt §0) ; leçon (e) pour le
  harnais central (prompt §2, point 5).
- A7c : documents seuls (prompt, plan v1.30, historique).

## 22/11/2026 — Ouverture d'A6 ; DEB-Q105 à DEB-Q108, DEB-Q126 à DEB-Q129 ; lot A6

- Session ouverte sur `fc15530` (A7c) : 8 pièces reçues, tailles et SHA-256 conformes à `PIECES.txt`, archive de
  180 entrées comme `MASQUAGE.txt`, aucune valeur masquée ; 770 tests mesurés par `Compter-Tests`, 0 échec.
- Couche compatible OpenAI d'Anthropic vérifiée sur sa documentation : `json_schema` strict seul accepté ; température
  inférieure à 1 refusée (400) par Claude 4.7 et suivants : `AssistantIAAlbert.Temperature = 0.1f`, fixé en dur, aurait
  rendu chaque tour en 503 ; pas de valeur par défaut documentée pour le plafond de jetons. Schéma de `PromptFiche` dans
  les limites des sorties structurées.
- DEB-Q105 à DEB-Q108, DEB-Q126, DEB-Q127 « recommandations ok » ; DEB-Q115 sans objet ; DEB-Q129 : le développeur
  poursuit avec gemma, l'accès à Claude viendra plus tard ; DEB-Q128 posée par le lot.
- Lot A6 : `CompositionIA.Lire` pur sur une fonction de lecture de clé (profil, catalogue, variable de la clé,
  température et plafond facultatifs), `OptionsIA.Temperature` et `JetonsMax`, `AssistantIAAlbert.OptionsTour(options)` ;
  catalogue Albert, Claude, Scénarisé dans `appsettings.json`, `IA:Profil = Albert` par environnement ; usine de test à
  profils propres (variable `DEB_CLE_IA_ESSAI`). Messages d'erreur recalculés par une réplique Python (32 cas, 0 écart ;
  un attendu faussé est détecté). Comptes ESTIMÉS : Infrastructure 228, Web 161, total 799. Non vérifié : compilation,
  tests, couverture (aucun SDK .NET chez l'assistant), nom JSON du plafond (`max_completion_tokens` attendu, `max_tokens`
  toléré par le test).

## 22/11/2026 — A6 validé ; critère d'A6 atteint ; chantier A clos ; A6b (clôture)

- `Appliquer-Lot A6; if ($?) { Lancer-Couverture; if ($?) { … commit } }` : 15 fichiers, compilation Release, 799 tests
  MESURÉS (Domain 319, Application 68, Infrastructure 228, Web 161, Architecture 23), 0 échec ; couverture lignes
  2354/2354, branches 899/899 = 100 %, « COUVERTURE CONFORME » ; commit `3b81591`. Comptes ESTIMÉS confirmés.
- Critère d'A6 au navigateur, même parcours (création, dialogue, 10 propositions acceptées, soumission, décision) sur
  deux profils choisis par `IA__Profil` seul : `Albert` (`site-A6-albert.log` : 7 tours, 3,1 à 7,5 s) et `Scenarise`
  (`site-A6-scenarise.log` : 10 tours, moins de 40 ms) ; statuts 200 et 201 seulement, aucune ligne d'avertissement,
  ni « Panne » ni « Réponse vide » (DEB-A6 toujours en observation). Objectif atteint, on arrête : chantier A clos.
- Restent : DEB-Q128 à confirmer ; essai du profil Claude à l'arrivée de la clé (DEB-Q129).
- A6b : documents seuls (prompt, historique).

## 22/11/2026 — Bilan avant R1 ; dictée : sonde, DEB-Q130 à DEB-Q134 ; lot S1

- Session ouverte sur `93bac51a9704` (A6b commité) : 8 pièces reçues, tailles et SHA-256 conformes à `PIECES.txt`,
  archive à 180 entrées comme l'annonce `MASQUAGE.txt` (0 fichier masqué) ; état conforme, 0 commit à publier,
  sauvegarde à HEAD (dossier marqué « provisoire ») ; 799 tests MESURÉS par `Compter-Tests`, 0 échec.
- Bilan : chantiers techniques clos, V1 non atteinte (R1 à jouer) ; publication et sauvegarde déjà faites.
- Demande du développeur : dictée (« speech to text ») pour simplifier la saisie, en s'inspirant de FlowPortal
  (`ui/voice.js` : `MediaRecorder`, webm/opus) et de CSAgent (`AudioTools.cs` : ffmpeg, WAV mono 16 kHz,
  `POST /audio/transcriptions`, `openai/whisper-large-v3`). DEB-Q130 à DEB-Q133 posées, « recommandations ok ».
- Sonde hors dépôt `Sonder-Dictee.ps1` (lecture seule ; voix « Microsoft Hortense Desktop », WAV 16 kHz mono 16 bits) :
  11 modèles, 1 de transcription (`whisper-large-v3`, alias `openai/whisper-large-v3`, `openweight-audio`) ; texte
  court 7,4 s → 311 ms, mots retrouvés 16/18 ; texte long 43,9 s → 481 ms, 116/121. Les 7 écarts sont des graphies
  équivalentes (« plateformes », « 400 », « 12 ») : DEB-Q134 posée (89 % sous le seuil de 90 % de DEB-Q130).
- Lot S1 (chantier S, saisie vocale) : Application `Dictee/` (`ITranscripteur`, `DecisionsDictee` pures : WAV
  canonique, 4 000 044 octets au plus, refus `dictee.*` ; `ServiceDictee`) ; Infrastructure `TranscripteurWhisper`
  (formulaire de CSAgent, maillon 429, sans ffmpeg) et `ReponseTranscription` (pure) ; `OptionsIA.ModeleTranscription`
  ; Web : `ModeleTranscription` lu par `CompositionIA` (Albert : `whisper-large-v3`), `ServiceDictee` composé et vérifié
  au démarrage, route `POST api/dictee` (`LireCorps` borné), `DicteeVue`, `data-dictee` de la page Dialogue ; front :
  `core/wav.ts` (pur : mélange mono, WAV), `core/micro.ts` (coquille, hors couverture par nom), `features/dialogue/
  dictee.ts` (pur : insertion au curseur, erreurs du micro), réducteur (`dictee`, quatre événements), `boutonDictee`,
  boutons « 🎙 Dicter » de la page ; contrat `dictee-reference.json` figé à l'octet par xUnit, lu par Vitest.
- Vérifié chez l'assistant : réplique du front (Node 22 au lieu de 26, `engine-strict` levé) : `tsc -b` (faute
  volontaire détectée), Vitest 313/313 (249 + 64, 10 fichiers), couverture du front 100 % (290/290 instructions,
  204/204 branches ; une branche morte de `encoderWav` retirée), `vite build` ; mutations MF31 à MF38, 8 détectées sur
  8 ; syntaxe C# des 20 fichiers par tree-sitter (faute volontaire détectée) ; table de vérité de l'en-tête et octets
  WAV attendus recalculés par une réplique Python. Non vérifié : compilation C#, tests xUnit, couverture .NET (branches
  des `await` notamment), micro au navigateur. Comptes ESTIMÉS : Application 106, Infrastructure 247, Web 184, total 879.

## 23/11/2026 — S1 validé ; critère de S1 atteint ; chantier S clos ; S1b (clôture)

- Ligne enchaînée `S1` appliquée et commitée (`e19ad55`, non publié). `Lancer-Couverture` : lignes 2519/2519, branches
  991/991 = 100 %, « COUVERTURE CONFORME ». `Compter-Tests` : 879 MESURÉS (Domain 319, Application 106, Infrastructure
  247, Web 184, Architecture 23), 0 échec : comptes ESTIMÉS confirmés. `npm test` : 313 tests, 10 fichiers, verts. Les
  branches des `await` des nouvelles coquilles n'ont pas fait reculer la couverture. DEB-Q134 acceptée de fait.
- Critère de S1, profil `Albert` (`site-S1-albert.log`) : `api/sante` « ok », `data-dictee="oui"`, corps non WAV → 422 ;
  18 dictées (17 en 200, transcription en 0,24 à 0,65 s jusqu'à 33 s d'audio, 1,7 s pour environ 118 s ; une en 422 :
  essai sans parole), message dicté relu puis envoyé (tours de l'IA en 4,1 à 7,2 s) ; aucune ligne « Panne » ni
  « Réponse vide » (DEB-A6 non réapparue). Rubrique (`site-S1-albert-rubrique.log`) : dictée en 200 puis
  `PUT …/champs/exempleRepresentatif` en 200. Profil `Scenarise` : `data-dictee="non"`, `api/dictee` → 422.
- Observation du développeur, étape « insertion au curseur » : « Le copieur Bureau 1A. est en panne. » pour « du bureau
  1A » dicté après « copieur » : insertion et espaces justes, texte de Whisper ponctué comme une phrase, « du » perdu.
  Anomalie DEB-A7, DEB-Q135 posée (recommandation : V2). Objectif atteint, on arrête : chantier S clos.
- `Remove-Item Env:IA__Profil` en échec dans une autre console que celle du site : sans effet (variable propre à la
  console où elle a été posée).
- S1b : documents seuls (prompt, plan v1.33, historique).

## 23/11/2026 — Session : pièces contrôlées ; DEB-Q135 à DEB-Q137 ; lot R1 (fiche de recette)

- Session contrôlée : 8 pièces conformes à `PIECES.txt` (tailles et SHA-256), archive de 196 entrées (= Totaux de
  `MASQUAGE.txt`, aucun fichier masqué), commit `390922e` (S1b) ; `Compter-Tests` : 879, 0 échec. Points d'attention
  attendus : 2 commits à publier, non sauvegardés (S1, S1b), publiés et sauvegardés au terme de R1.
- Plan de la fiche de recette soumis, « recommandations ok » : DEB-Q135 (DEB-A7 en V2, aucun lot S1c), DEB-Q136
  (critère « sans information inventée » jugé sur la fiche finale), DEB-Q137 (réponses de l'agent écrites dans la fiche).
- R1 (documents seuls) : `specifications/recette-R1.md` (préalables, réponses de l'agent, scénario A nominal avec
  premier message dicté, grille des inventions, scénario B retour pour complément et six transitions, clôture) ; plan
  v1.34 ; prompt. Libellés de la fiche relevés dans le code à HEAD (`Catalogue`, `ReferentielOrganisationFictif`,
  `statuts.ts`, `vue.ts`, `PageDialogue.ts`) ; motifs du journal (`Panne pendant`, `DEB-A5`) relevés dans
  `PointsFiches.cs` et `CorpsRequete.cs`. Vérifié chez l'assistant : octets (UTF-8 sans BOM, CRLF seuls), taille du
  prompt (< 30 720). Non vérifié : le parcours lui-même (navigateur, micro, IA réelle, Word), objet de la recette.

## 28/11/2026 — Session : pièces contrôlées ; recette R1 jouée ; DEB-A6 close ; DEB-Q138 à DEB-Q142 ; lot R1b

- Session `20261128-160840` contrôlée : 8 pièces conformes à `PIECES.txt` (tailles et SHA-256), archive de 197 entrées
  (= Totaux de `MASQUAGE.txt`, aucun fichier masqué ni exclu), commit `892e27e` (R1) ; `Compter-Tests` : 879, 0 échec.
  `git log` du développeur : `892e27e` = `origin/main` (S1, S1b, R1 publiés avant R1b, hors ordre de la fiche, sans
  conséquence). Point d'attention : sauvegarde du 23/11/2026 (HEAD `93bac51a9704`), 3 commits non sauvegardés, dossier
  `C:\Dev\Sauvegardes` encore « provisoire ».
- Point avant un chantier d'évolutions : critère de la V1 non encore prouvé (recette sans résultats, R1b absent,
  sauvegarde en retard) ; DEB-Q138 à DEB-Q141 posées ; fiche de recette redonnée au développeur.
- Recette R1 jouée sur le poste (profil `Albert`, `gemma-4-31b-it`, site journalisé dans `site-R1.log`), rapportée par
  le développeur : scénario A (Camille Martin, **EB-2026-0020**) conforme à toutes les étapes A1 à A12, premier message
  dicté sans aucun mot corrigé à la main ; scénario B (Louis Petit, **EB-2026-0021**) conforme à toutes les étapes B1 à
  B12 (refus sans commentaire, même numéro à la nouvelle soumission, six transitions) ; grille « sans information
  inventée » (DEB-Q136) : OK pour les deux fiches, aucun fait ajouté. C2 (`Select-String` des motifs `Panne pendant`,
  `DEB-A5`) : aucune ligne : **DEB-A6 close** (DEB-Q124).
- Observation du développeur à la recette : la jauge et la zone de message disparaissent quand on saisit une rubrique
  du bas de la fiche. Relevé à HEAD : zone de message sous le fil de la colonne Dialogue (`col-lg-5`, fil en `60vh`),
  jauge en tête de la colonne Fiche, les deux défilent avec la page. Pas un écart au critère : DEB-Q142 posée
  (évolution, premier lot de la V2).
- « recommandations ok » : DEB-Q138 à DEB-Q142 (plan §8) ; ouverture de la V2 décidée par le développeur, après C5
  (DEB-D4) : lot E1 d'abord, puis le chantier « catégorie de la demande ».
- R1b (documents seuls) : historique, plan v1.35, prompt condensé (décisions anciennes regroupées, renvoi au plan §8).
  Vérifié chez l'assistant : octets (UTF-8 sans BOM, CRLF seuls), taille du prompt (< 30 720). Non vérifié : rien
  d'autre à vérifier, aucun code modifié depuis S1 (879 mesurés, couverture 100 / 100).

## 28/11/2026 — Session : pièces contrôlées ; V1 close (C5) ; V2 ouverte, DEB-Q143 à DEB-Q149 ; lot E1

- Session `20261128-175101` contrôlée : 8 pièces conformes à `PIECES.txt` (tailles et SHA-256), archive de 197 entrées
  (= Totaux de `MASQUAGE.txt`, aucun fichier masqué ni exclu), commit `5d21418` (R1b) ; `Etat-Depot` conforme : arbre
  propre, 0 commit à publier, sauvegarde du jour sur HEAD `5d21418634c4` ; `Compter-Tests` : 879, 0 échec. **Contrôle
  C5 tenu : V1 close**, plan v1.35 figé (DEB-Q140).
- Demande du développeur (V2) : garder la présentation actuelle (maquette 1 : dialogue à gauche, fiche à droite, bas de
  page) et en proposer une seconde par étapes (écran 1 dialogue, écran 2 fiche après l'étape résumé, bas de page sur
  l'écran 2), choisie pour les démonstrations parmi d'autres à venir ; supprimer toutes les fiches depuis l'accueil
  (ménage du démonstrateur). Relevé à HEAD : `fiche.prochaineRubrique` (calculé par `Dialogue.ProchaineRubrique`) est
  nul exactement quand la relance devient la relance de fin : règle de bascule sans règle métier dans le front ;
  `etat.ts` et `vue.ts` indépendants de la disposition, seule `PageDialogue.ts` place les parties ; aucune route ni
  méthode de dépôt pour supprimer.
- Plan soumis, « recommandations ok » : DEB-Q143 à DEB-Q149 (`specifications/plan-v2.md` §4) ; chantier E « ergonomie
  et démonstration » : E1 (DEB-Q142), E2 (maquettes), E3 (ménage).
- E1 (front seul, documents) : `main.scss` (en-tête de la fiche collant ; grand écran : colonne Dialogue collante, hauteur
  bornée par la fenêtre, fil en flex ; petit écran : bandeau de saisie fixe, place réservée, marges de défilement),
  `PageDialogue.ts` (classes `dialogue-page`, `dialogue-colonne`, `dialogue-saisie`, `fiche-entete` ; aucune décision) ;
  `specifications/plan-v2.md` créé ; `harnais.config.psd1` : plan-v2 ajouté à `Session.Documents` (9 pièces) ; prompt.
  Vérifié chez l'assistant : `tsc -b`, Vitest 313 sur 313, `vite build` sur une réplique de ClientApp (dépendances du
  lock, Node 22 au lieu de 26) ; contrôle de rendu par Chrome sans affichage (page compilée, API simulée par
  `consultation-reference.json` en Brouillon, historique allongé ; 1400 × 860 et 390 × 780) : après un clic dans
  « Points restant à clarifier », la zone, la jauge et la zone de message sont dans la fenêtre, la zone n'est ni sous
  l'en-tête ni sous le bandeau, la fin de la fiche n'est pas masquée en bas de page ; le même contrôle ÉCHOUE sur le
  build de HEAD (jauge et zone de message hors de la fenêtre) ; marge haute portée de 5,5 à 6,5 rem après la capture du
  petit écran (en-tête sur trois lignes). Octets : UTF-8, CRLF seuls, BOM conservé sur `harnais.config.psd1`. Non
  vérifié : Chrome et Edge du poste avec la vraie barre de navigation, `Appliquer-Lot` (aucun C# modifié).

## 28/11/2026 — E1 appliqué ; DEB-Q150 ; DEB-A8 ; lot E1b

- E1 appliqué par la ligne enchaînée : 6 fichiers écrits et relus, 879 tests, 0 échec ; couverture 2519/2519, 991/991,
  conforme ; commit `3f4e3e2` ; `npm test` : 313 sur 313. Critère au navigateur (capture du développeur, grand écran,
  fiche en Brouillon, « Points restant à clarifier » en bas de fiche) : jauge et zone de message visibles. Demande du
  développeur : la barre d'application doit rester visible elle aussi (DEB-Q150, lot correctif E1b).
- E1b (front seul, documents) : `_Layout.cshtml` (barre `sticky-top barre-app`), `main.ts` (`suivreHauteurBarre` :
  hauteur réelle de la barre en variable CSS `--hauteur-barre`, `ResizeObserver`), `main.scss` (en-tête de la fiche,
  colonne Dialogue et marge de défilement haute placés sous la barre ; décalage fixe de 5rem retiré) ; plan-v2 v2.1 ;
  prompt. Vérifié chez l'assistant : `tsc -b`, Vitest 313, `vite build` ; contrôle de rendu étendu (classe de la barre lue
  dans `_Layout.cshtml` ; titre de la barre visible ; rubrique et en-tête de la fiche jamais sous la barre) : ÉCHEC sur
  le build d'E1 (barre hors de la fenêtre, grand et petit écran), CONFORME avec E1b. Non vérifié : navigateurs du poste,
  `Appliquer-Lot` (aucun C#).
- DEB-A8 (préexistante, vue sur la capture du petit écran d'E1b) : à 390 px, le sélecteur d'agent déborde à droite de
  la barre ; signalée, non corrigée ; maintenant ou plus tard ? (recommandation : plus tard, la démonstration se joue
  sur le poste).

## 28/11/2026 — E1b appliqué ; DEB-Q151 ; lot E1c ; DEB-A8 close

- E1b appliqué : 6 fichiers, 879 tests, 0 échec ; couverture 2519/2519, 991/991 ; commit `8574729` ; `npm test` 313.
  Au navigateur (Firefox du poste) : vue fiche jugée bonne par le développeur (barre, jauge et zone de message visibles).
  Demande : la barre ne doit pas avoir d'ascenseur sur sa droite (capture de l'accueil : ascenseur de la fenêtre sur
  toute la hauteur) ; la capture de la page Dialogue montre aussi la page décalée de quelques pixels vers la gauche
  (défilement horizontal de la fenêtre), non reproduit dans Chrome à 1900 px, cause non identifiée (Firefox
  indisponible chez l'assistant).
- DEB-Q151 (demande du développeur) : la fenêtre ne défile plus, seul `<main>` défile ; tout débordement horizontal
  reste dans `<main>`, la barre ne bouge plus. Conséquence : DEB-A8 corrigée dans le même lot (sinon le sélecteur
  débordant devenait inaccessible en petit écran).
- E1c (front seul, documents) : `_Layout.cshtml` (`corps-app` sur `<body>`, barre sans `sticky-top` ni marge, `<main>`
  `pt-3 zone-app`), `main.scss` (corps en colonne de hauteur `100dvh` sans défilement, `<main>` seul défilant, barre qui
  passe à la ligne ; en-tête de la fiche à `top: 0` et marges de défilement sur `<main>`), commentaire de `main.ts` ;
  plan-v2 v2.2 ; prompt. Vérifié chez l'assistant : `tsc -b`, Vitest 313, `vite build` ; contrôle de défilement
  (fenêtre immobile, `<main>` défilant, aucun débordement de la fenêtre) : ÉCHEC sur E1b (fenêtre défilante ; 111 px de
  débordement horizontal à 390 px, DEB-A8), CONFORME avec E1c à 1900 × 1000 et 390 × 780 ; contrôle de rendu d'E1
  conforme avec E1c ; accueil (liste longue) : fenêtre immobile, `<main>` défile, barre sur deux lignes à 390 px, le
  tableau plus large que l'écran défile dans `<main>`. Non vérifié : Firefox et Edge du poste, `Appliquer-Lot`.

## 28/11/2026 — E1c jugé au navigateur ; DEB-Q152 ; lot E1d

- E1c : « tout est ok » au navigateur (développeur), sauf le petit écran ; sortie d'`Appliquer-Lot E1c` non reçue (la
  ligne d'E1d vérifie le commit d'E1c avant d'appliquer). Captures du développeur (Firefox, fenêtre étroite) : une
  rubrique visible au-dessus de l'en-tête collant « Nouvelle fiche » ; bandeau de saisie fixé en bas de la fenêtre.
- Mesuré chez l'assistant (Chrome, build d'E1c) : l'en-tête collant reste à 16 px sous le bord haut de `<main>`, grand et
  petit écran : l'espacement `pt-3` de `<main>`, zone qui défile, est respecté par `position: sticky` ; les rubriques
  défilent dans cette bande. Le grand écran avait le même écart, non remarqué.
- DEB-Q152 (demande du développeur) : en petit écran, la zone de message est contiguë au fil, au-dessus de la fiche ;
  révise DEB-Q142 pour le petit écran.
- E1d (front seul, documents) : `_Layout.cshtml` (`<main>` sans `pt-3`), `main.scss` (espacement haut en `::before` de
  `<main>` ; bandeau fixe, réserve et marge basse du petit écran retirés), commentaire de `PageDialogue.ts` ; plan-v2
  v2.3 ; prompt. Vérifié chez l'assistant : `tsc -b`, Vitest 313, `vite build` ; contrôle de l'en-tête (écart au bord
  haut de `<main>` ; en petit écran, zone de message en flux, ordre fil, zone de message, fiche) : ÉCHEC sur E1c (16 px,
  bandeau fixe), CONFORME avec E1d à 1400 × 860 et 390 × 780 ; défilement conforme ; contrôle de rendu d'E1 conforme en
  grand écran, en petit écran la zone de message n'est plus à l'écran en bas de la fiche, comme le veut DEB-Q152. Non
  vérifié : Firefox et Edge du poste, `Appliquer-Lot`.

## 28/11/2026 — critère d'E1d tenu ; DEB-Q153 ; lot E1e

- E1d (`c5c25b8`) : appliqué et commité ; publié (`origin/main` sur `c5c25b8`) ; `Sauvegarder-Depots` : Demonstrateur
  sur `c5c25b8e46a0`, verdict ok ; `npm test` : 10 fichiers, 313 tests, 0 échec ; au navigateur (développeur) : « tout
  est conforme » : affichage, défilement de l'accueil, fiche en grand et petit écran. Critère d'E1d tenu.
- DEB-Q153 (demande du développeur) : distinguer les deux zones de la page Dialogue par la couleur de fond, sans
  contraste violent.
- E1e (front seul, documents) : `main.scss` (`$zone-dialogue-fond: tint-color($primary, 92%)`, soit `#ecf3ff`, sur
  `.dialogue-colonne`, avec marges internes verticales et coins arrondis ; `.dialogue-ia` passe de `--bs-tertiary-bg`
  à `--bs-body-bg`) ; plan-v2 v2.4 ; prompt. Vérifié chez l'assistant : `tsc -b`, Vitest 313, `vite build` ; contrôle
  de rendu (fond calculé de la colonne et de la bulle de l'assistant, captures à 1400 × 860 et 390 × 780) : ÉCHEC sur
  E1d (colonne transparente, bulle `#f8f9fa`), CONFORME avec E1e (colonne `#ecf3ff`, bulle blanche, fiche blanche).
  Non vérifié : Firefox et Edge du poste, `Appliquer-Lot`.

## 28/11/2026 — E1e appliqué ; DEB-Q154 ; lot E1f

- E1e (`e6b2061`) : `Appliquer-Lot E1e` vert (4 fichiers, 879 tests), couverture conforme 2519/2519, 991/991,
  commité ; `npm test` : 313, 0 échec ; au navigateur (développeur) : « tout est ok », mais un gris clair préféré au
  bleu pâle.
- DEB-Q154 (demande du développeur) : fond de la colonne Dialogue en gris clair ; révise DEB-Q153 pour la teinte seule.
- E1f (front seul, documents) : `main.scss` (`$zone-dialogue-fond: $gray-200`, soit `#e9ecef` ; commentaires) ;
  plan-v2 v2.5 ; prompt. Vérifié chez l'assistant : `tsc -b`, Vitest 313, `vite build` ; contrôle de rendu (fond calculé
  de la colonne, 1400 × 860 et 390 × 780) : `#ecf3ff` sur E1e (écart au gris voulu), CONFORME avec E1f (`#e9ecef`,
  bulle de l'assistant blanche). Non vérifié : Firefox et Edge du poste, `Appliquer-Lot`.

## 28/11/2026 — E1 atteint ; lot E2 (maquettes sélectionnables)

- E1f (`38b0805`) : `Appliquer-Lot E1f` vert (879 tests), couverture conforme, commité ; `npm test` 313 ; jugé bon au
  navigateur par le développeur (« c'est bon, on poursuit ») : **E1 atteint** (E1 à E1f).
- E2 (DEB-Q143 à DEB-Q147, front et layout) : `maquettes.ts` (registre pur : écran partagé, par étapes ;
  `choisirMaquette`, `maquetteDe`, stockage tolérant sous `expressionBesoin.maquette`) ; `etat.ts` (champ `ecran`,
  événement `ecran`, règle pure `ecranPour` appliquée par `consultation` et `tour`) ; `vue.ts`
  (`dernierMessageAssistant`) ; `PageParties.ts` (parties extraites de `PageDialogue.ts`, « atelier » de la page) ;
  `PageMaquettePartagee.ts`, `PageMaquetteEtapes.ts` (dispositions chargées à la demande) ; `PageDialogue.ts` (cycle de
  vie, maquette par le contexte, changement à chaud) ; `aiguillage.ts` (`maquette()`, `surMaquette`) ; `main.ts`
  (sélecteur « Maquette ») ; `_Layout.cshtml` (sélecteur à côté de l'agent) ; `main.scss` (largeur du mode par étapes,
  jauge compacte qui passe à la ligne, fond blanc de la jauge sur la colonne grise, fil plus haut en petit écran) ;
  `PointsFichesTests` (sélecteur présent) ; tests Vitest `maquettes.test.ts`, `dialogueEcran.test.ts` (43 tests).
- Vérifié chez l'assistant : `tsc -b`, Vitest 356 (12 fichiers), couverture du front 100 % (lignes, branches,
  fonctions), `vite build` (`PageMaquettePartagee`, `PageMaquetteEtapes`, `PageParties` en fichiers séparés) ; mutations
  MF39 à MF47 (règle d'écran `&&`, statut ignoré, écran non appliqué au tour ou à l'ouverture, événement `ecran` sans
  effet, mémorisation ignorée, code inconnu sans repli, bandeau sur le premier message, règle appliquée après une
  autre action) : 9 détectées sur 9 ; parcours Chrome sans affichage, 13 contrôles sur 13, dont le DOM de la
  maquette 1 identique à celui d'E1f (même consultation simulée) ; deux défauts vus sur les captures et corrigés avant
  livraison : fond de la jauge invisible sur la colonne grise, jauge écrasée en petit écran. Fiche de recette R1 :
  inchangée (maquette 1 par défaut, DOM identique). Non vérifié : compilation .NET, `Appliquer-Lot`, Firefox du poste,
  IA réelle et dictée.

## 28/11/2026 — E2 atteint ; DEB-Q155 à DEB-Q159 ; lot E4

- E2 (`da22b23`) : `Appliquer-Lot E2` vert (17 fichiers, 879 tests), couverture conforme, commité ; `npm test` : 12
  fichiers, 356 ; critère tenu au navigateur (réponse du développeur). **E2 atteint.**
- Remarques du développeur : focus de la zone de message après la réponse (DEB-Q155) ; alerte « commentaire
  obligatoire » invisible quand on agit en bas de la fiche (capture ; DEB-Q156) ; thème clair / sombre selon le RGAA
  (DEB-Q157) ; barre en trois zones (DEB-Q158) ; utilisateur Windows connecté (DEB-Q159). Questions posées et
  tranchées : zone visée = l'alerte ; identité par Negotiate ; thème initial = celui du système ; E2 tenu.
- E4 (front seul, documents) : `etat.ts` (`focusApres` pur, événement `fermerErreur`), `PageDialogue.ts` (focus de la
  zone après un tour, alerte en dernier avec bouton de fermeture « Fermer le message d'erreur »), `PageParties.ts`
  (identifiant `zone-message`, tour signalé comme envoi de message), `main.scss` (`.alerte-page` collée au bas de la zone
  qui défile) ; `tests/dialogueFocus.test.ts` (7 tests) ; plan-v2 v2.7 (E4, E5 et son critère, DEB-Q155 à DEB-Q159) ;
  prompt. Vérifié chez l'assistant : `tsc -b`, Vitest 363 (13 fichiers), couverture du front 100 %, `vite build` ;
  mutations MF48 (refus d'un envoi sans focus), MF49 (focus après tout refus), MF50 (alerte jamais fermée) : 3
  détectées ; contrôle Chrome, grand et petit écran : 10 sur 10 avec E4, 4 sur 10 avec E2 (focus, alerte en bas, bouton
  de fermeture). Non vérifié : `Appliquer-Lot`, Firefox du poste, lecteur d'écran.

## 28/11/2026 — E4 appliqué ; DEB-A9, DEB-A10 ; DEB-Q160, DEB-Q161 ; lot A8

- E4 : `Appliquer-Lot E4` vert (8 fichiers, 879 tests) ; première mesure de couverture en échec (MSB3027 : site et
  Visual Studio verrouillaient les DLL de `bin\Debug`), commit retenu par la ligne enchaînée ; `Lancer-Couverture`
  relancé : conforme (2519/2519, 991/991) ; `npm test` : 13 fichiers, 363. Commit à faire avant A8.
- Constat du développeur au navigateur (gemma) : « l'ascenseur est en panne » refusé à juste titre ; « demande prêt
  d'un vélo 2.0 » accepté comme demande de matériel (DEB-A10) ; à « Résultat recherché », les réponses « du temps de
  transport gagné », « gagner du temps » (deux fois) rangées par l'IA dans « Bénéfices attendus », la même question
  reposée à chaque tour (DEB-A9). Cause relevée dans le code : `Dialogue.ProchaineRubrique` reprend la première rubrique
  obligatoire vide et sans proposition ; la rubrique questionnée restait vide.
- DEB-Q160 (« recommandations ok ») : A8 maintenant ; DEB-Q161 : DEB-A10 au chantier « catégorie de la demande ».
  Question du développeur (l'IA peut-elle ne pas se tromper sans liste exhaustive des services ?) : réponse en quatre
  leviers, versée au plan-v2 §5 ; l'issue « incertain » retenue a priori.
- A8 (Domaine, Application, tests, documents) : `Dialogue.ReponseALaQuestion` et `JustificationReponse` ;
  `DecisionsFiches.ConclureTour` (seconde fusion) et `DecisionsFiches.Questionnee` ; tests
  `ReponseALaQuestionTests` (10, Domaine) et `BoucleQuestionTests` (7, Application) ; plan-v2 v2.8 (A8, DEB-Q160,
  DEB-Q161, §5) ; prompt. Vérifié chez l'assistant : relecture seulement (aucun SDK .NET) ; tests existants passés en
  revue (aucun historique portant une question de l'application, sauf `PointsFichesTests`, où la rubrique questionnée
  est saisie entre deux tours : sans effet). Non vérifié : compilation, tests, couverture, mutations, gemma.

## 28/11/2026 — E4 et A8 commités ; A8 atteint ; DEB-A11 ; lot A8c

- E4 commité (`2f75f7d`, couverture conforme) ; alerte jugée bonne au navigateur ; focus à confirmer.
- A8 (`1116342`) : `Appliquer-Lot A8` vert, 896 tests (Domain 329, Application 113), couverture 2537/2537, 1007/1007,
  commité ; au navigateur : « pas de questions répétées ». **A8 atteint**, DEB-A9 close.
- Constat (gemma) : « je demande un prêt d'un vélo 2.0 » cette fois refusé (jugement variable d'un essai à l'autre,
  DEB-A10) ; « je souhaite obtenir un prêt d'un disque dur » : l'application demande l'intitulé (DEB-A11 : gemma n'a
  proposé que l'application). DEB-Q162, DEB-Q163 : « recommandations ok ».
- A8c (Domaine, Application, tests, documents) : `Dialogue.IntituleDeLaDemande`, `LongueurMaxIntitule`,
  `JustificationIntitule` ; `DecisionsFiches.ConclureTour` (troisième fusion) et `DecisionsFiches.PremierMessage` ;
  tests `IntituleDeLaDemandeTests` (11) et `PremierTourTests` (5) ; `DecisionsFichesTests` : deux tests (A5, A7) sur une
  première demande de deux lignes (`PrepareRecit`), intention gardée ; plan-v2 v2.9 ; prompt. Vérifié chez l'assistant :
  relecture seulement. Non vérifié : compilation, tests, couverture, gemma.

## 28/11/2026 — A8c atteint ; E4 atteint ; DEB-A12 ; DEB-Q164 ; lot A8d

- A8c (`882cb76`) : appliqué, couverture conforme (ligne enchaînée), commité, publié, sauvegardé ; `Ouvrir-Session` :
  état conforme, 9 pièces contrôlées (tailles, SHA-256, archive de 209 entrées, commit) ; `Compter-Tests` : 912, 0 échec
  (Domain 340, Application 118, Infrastructure 247, Web 184, Architecture 23), égal à l'estimation d'A8c.
- Critère d'A8c au navigateur (gemma) : « je souhaite obtenir un prêt d'un disque dur » → intitulé « Prêt d'un disque
  dur » proposé (par gemma elle-même, justification de l'IA), première question « Situation actuelle ». Critère tenu :
  **A8c atteint**, DEB-A11 close. Les branches du garde-fou (demande courte reprise quand l'IA omet l'intitulé, demande
  sur plusieurs lignes) ne sont pas observables à la demande : prouvées par leur table de vérité. Un premier essai avec
  une demande de 131 caractères (hors du garde-fou, 100 au plus) : gemma a aussi proposé l'intitulé ; aucune question
  reposée sur tout le parcours (A8 tient).
- E4 : focus de la zone de message après la réponse de l'assistant confirmé par le développeur ; **E4 atteint**.
- Remarque du développeur sur ce parcours : « sécuriser la sauvegarde des dossiers » aurait pu servir aux bénéfices ;
  l'IA ne l'a proposé que pour la rubrique questionnée, puis l'application a posé la question des « Bénéfices
  attendus » : DEB-A12. DEB-Q164 (« recommandation ok ») : chantier « catégorie de la demande », cas au jeu d'essai de
  sa sonde.
- A8d (documents seuls) : plan-v2 v2.10 (états, DEB-Q164, §5 point 4), prompt, cette entrée. Vérifié chez
  l'assistant : remplacements contrôlés un par un (occurrence unique), fins de ligne CRLF et absence de BOM conservées,
  taille du prompt. Non vérifié : `Appliquer-Lot`.

## 28/11/2026 — A8d appliqué ; sonde Negotiate conforme ; DEB-Q165 à DEB-Q167 ; lot E5

- Ouverture (20261128-215045) : 9 pièces conformes, archive de 209 entrées à `d2ef4f1` (A8d commité, publié,
  sauvegardé) ; `Compter-Tests` en échec (MSB3027 : DLL de `bin\Debug` verrouillées par le site, PID 11440, et Visual
  Studio, cas prévu au §0 du prompt). Relancée site arrêté (20261128-215258) : 9 pièces conformes, 912 tests, 0 échec
  (Domain 340, Application 118, Infrastructure 247, Web 184, Architecture 23).
- Sonde hors dépôt `Sonder-Negotiate.ps1` (`C:\Dev\Sondes\Demonstrateur\Negotiate`, mini-site Kestrel, port 5090,
  environnement `Localhost` ; nom jamais écrit au journal, seulement son égalité avec l'identité Windows) jouée le
  28/11/2026 à 21:58 : SDK 10.0.403 ; paquet `Microsoft.AspNetCore.Authentication.Negotiate` 10.0.15, dernière 10.0.x
  sur nuget.org ; C1 `/anonyme` 200 ; C2 `/qui` sans identité 401, défi « Negotiate » ; C3 avec identité 200, nom égal à
  l'identité Windows (domaine CCRF), type NTLM ; C4 point sans défi « (anonyme) » ; C5 `/page` 200 ; N1 Edge : nom sans
  invite, `fetch` authentifié ; N2 : Chrome absent du poste. **Sonde conforme.**
- DEB-Q165 à DEB-Q167 (« recommandations ok ») : E5 découpé (E5 barre et utilisateur Windows, E6 thème RGAA) ; identité
  demandée par les pages MVC seules, API et `api/sante` anonymes, nom lu par le layout ; IIS : authentification réglée
  dans IIS, au reliquat.
- Lot E5 (serveur, layout, styles, tests, documents) : paquet Negotiate 10.0.15 (`Directory.Packages.props`, projet
  Web) ; `Program` : `AddAuthentication(Negotiate).AddNegotiate()`, `UseAuthentication`, `UseAuthorization`, route des
  contrôleurs sous `RequireAuthorization()` ; `HomeController.Error` en `[AllowAnonymous]` ; `_Layout.cshtml` : barre en
  trois zones (`barre-zone-titre`, `barre-zone-centre`, `barre-zone-droite`), `#utilisateur-courant` (nom encodé, info-
  bulle) absent sans identité ; `main.scss` : grille en grand écran (`xl`), zones à la ligne en dessous, nom tronqué à
  18rem. Tests : `UsineWeb` remplace Negotiate (il exige `IConnectionItemsFeature`, absent du serveur de test, et traite
  chaque requête) par `SchemaEssai` (`SchemasSansNegotiate`) ; usines `UsineAnonyme`, `UsineNomBalise`, `UsineNegotiate` ;
  `AuthentificationTests` (10 cas : ordre des zones et nom encodé sur deux pages, 401 sans identité sur deux pages, API
  anonyme sur trois routes, page d'erreur anonyme sans nom, nom porteur de balises encodé, Negotiate schéma par défaut de
  la composition). 922 tests ESTIMÉS. Plan-v2 v2.11, prompt. Vérifié chez l'assistant : `main.scss` compilé (Sass
  1.108.2, Bootstrap 5.3.9 ; seules les règles de la barre s'ajoutent), fins de ligne et BOM, équilibre des accolades.
  Non vérifié : compilation C#, tests, couverture, rendu au navigateur.

## 28/11/2026 — E5 atteint ; DEB-A13 ; DEB-Q168 ; lot E5b

- E5 (`5b57111`) : `Appliquer-Lot E5` vert, 11 fichiers écrits et relus, 922 tests, 0 échec (Domain 340, Application
  118, Infrastructure 247, Web 194, Architecture 23), égal à l'estimation ; `Lancer-Couverture` conforme, lignes
  2551/2551, branches 1023/1023 ; commité ; `npm test` : 363 sur 363, 13 fichiers. Le remplacement de Negotiate par le
  schéma d'essai sous le serveur de test tient (`AuthentificationTests` verts).
- Critère au navigateur (développeur) : « affichage correct dans les modes » (grand et petit écran, barre en trois zones) ;
  Edge : nom affiché avec l'authentification Windows, sans invite ; `api/sante` et `api/fiches` 200 sans identité
  (`Invoke-WebRequest` sans identifiants). **E5 atteint.**
- Constat du développeur : Firefox ne reconnaît pas `localhost` comme domaine approuvé (pas d'authentification Windows
  automatique) : DEB-A13. DEB-Q168 POSÉE (recommandation : aucun changement de code, Edge navigateur de démonstration,
  réglage de Firefox au §0 du prompt, non éprouvé).
- E5b (documents seuls) : prompt, plan-v2 v2.12, cette entrée. Vérifié chez l'assistant : remplacements contrôlés un par
  un (occurrence unique), fins de ligne CRLF et absence de BOM conservées, taille du prompt. Non vérifié : `Appliquer-Lot`.

## 28/11/2026 — DEB-Q168 tranchée ; E6 ouvert (DEB-Q169 à DEB-Q172) ; lot E6

- DEB-Q168 : « recommandation ok » (DEB-A13 sans changement de code, Edge navigateur de démonstration).
- Ouverture d'E6 : relevé des sources à `5b57111` ; `main.ts` chargé en module différé (thème posé trop tard) ; fond de
  la colonne Dialogue en constante Sass (`$gray-200`) ; bordure d'origine des champs à 1,3:1 et anneau de focus pâle.
  DEB-Q169 à DEB-Q172 posées avec recommandation, « recommandations ok ». La sortie d'`Appliquer-Lot E5b` n'était pas
  reçue : E6 est bâti sur les documents d'E5b et sa commande refuse de s'appliquer si E5b n'est pas le dernier commit.
- Mesure (DEB-Q171) sur la réplique : en plus des deux limites prévues, le texte des boutons à contour est sous 4,5:1 en
  thème sombre (environ 3,4:1) et, en clair, sur la barre et la colonne Dialogue (« 🎙 Dicter » environ 3,95:1, « Aller à
  la fiche » environ 3,8:1, dès avant E6) ; `.text-danger` en sombre environ 3,5:1 : couleur d'emphase de Bootstrap
  (DEB-Q172, réalisé).
- Lot E6 (front, layout, tests, documents) : `core/theme.ts` (pur : `choisirTheme`, `attributBootstrap`, `basculer`,
  `bascule`, lecture et écriture tolérantes) ; `main.ts` : `monterTheme` (coquille) ; `_Layout.cshtml` : script
  `theme-initial` dans le `<head>`, bascule `theme-bascule` dans la zone droite ; `main.scss` : `$input-border-color` et
  `$form-check-input-border` sur `--bordure-champ`, `--contour-focus`, `:focus-visible`, boutons à contour en emphase
  (sombre, barre, colonne Dialogue), `.text-danger` en sombre, colonne Dialogue sur `--bs-secondary-bg`. Tests Vitest :
  `theme.test.ts`, `themeInitial.test.ts` (script du layout exécuté sur la table de vérité de `choisirTheme`),
  `contrastes.test.ts` (65 cas, CSS compilé) ; xUnit : `ThemeTests` (2). 924 tests ESTIMÉS (Web 196). Plan-v2 v2.13,
  prompt.
- Vérifié chez l'assistant, sur une réplique de `ClientApp` (`npm ci`, Node 22.23) : `tsc -b` sans erreur, Vitest 464 sur
  464 (16 fichiers), `vite build` ; mutations, chacune prise en défaut : `main.scss` d'E5 (27 échecs de
  `contrastes.test.ts`), contour du focus clair en `$blue-200` (3 échecs), script du layout qui ignore le stockage (3
  échecs de `themeInitial.test.ts`) ; fins de ligne et BOM. Non vérifié : compilation C#, `ThemeTests`, couverture,
  rendu au navigateur.

## 28/11/2026 — E5b et E6 appliqués ; écarts au critère d'E6 ; DEB-Q173, DEB-Q174 ; lot E6b

- E5b (`e032a56`) : 3 documents écrits et relus, commité. E6 (`2de5cdf`, garde « E5b dernier commit » passée) : 11
  fichiers, 924 tests, 0 échec (Web 196), égal à l'estimation ; couverture 2551/2551, 1023/1023 ; `npm test` : 464 sur
  464, 16 fichiers, égal à la mesure de la réplique.
- Critère d'E6 au navigateur (Edge, capture, thème sombre, fiche `Validée`) : deux écarts. « Le libellé ne bascule pas
  clair / sombre » (DEB-Q170 appliquée : intitulé fixe, état par `aria-pressed`, invisible à l'écran) ; « les couleurs des
  libellés des boutons ne sont pas lisibles » : boutons désactivés à 65 % d'opacité (environ 3,6:1 pour « Enregistrer »
  en sombre, 2,6:1 pour « Soumettre » désactivé en clair), cas que la mesure d'E6 ne couvrait pas (le RGAA exempte les
  composants inactifs). DEB-Q173, DEB-Q174 : « recommandations ok, utilise des contrastes RGAA ». Restent à confirmer au
  critère d'E6 : premier affichage sans éclair, mémorisation, focus clavier.
- Lot E6b (front, layout, tests, documents) : bascule à deux libellés (`bascule-vers-sombre`, `bascule-vers-clair`,
  affichés selon `data-bs-theme` par `main.scss`), `aria-pressed` et `bascule()` retirés (`theme.ts`, `main.ts`,
  `theme.test.ts`) ; `.btn:disabled` : opacité 1, texte `--bs-secondary-color` (5,8:1 à 7,3:1 sur les trois fonds, deux
  thèmes), fond transparent, bordure en tirets ; `contrastes.test.ts` : bouton désactivé sur les trois fonds, libellés
  de la bascule, témoin de l'opacité d'origine ; `ThemeTests` : deux libellés dans le bouton, aucun `aria-pressed`.
  Plan-v2 v2.14, prompt.
- Vérifié chez l'assistant (réplique de `ClientApp`) : `tsc -b` sans erreur, Vitest 471 sur 471, `vite build` ;
  mutations prises en défaut : opacité des boutons désactivés remise à 0,65 (6 échecs), libellé « Thème clair » jamais
  affiché en sombre (1 échec). Non vérifié : compilation C#, `ThemeTests`, couverture, rendu au navigateur.

## 28/11/2026 — E6b appliqué ; critère d'E6 confirmé ; DEB-Q175, DEB-Q176 ; lot E6c

- E6b (`3043f78`) : 10 fichiers, 924 tests, 0 échec ; couverture 2551/2551, 1023/1023 ; `npm test` : 471 sur 471, égal
  à la réplique. Captures (Edge, clair et sombre, fiche `Validée`) : bascule « Thème clair » en sombre, libellés des
  boutons désactivés lisibles.
- Développeur : « confirmation ok » (critère d'E6 : premier affichage au thème du système sans éclair, choix mémorisé,
  focus clavier visible). Constats : « en clair, le bord des boutons est peu lisible » (tirets à `--bs-border-color`,
  1,3:1) : DEB-Q175 ; « les contrastes de couleur ne sont pas très esthétiques […] utilise une couleur de fond pour la
  barre d'application » : DEB-Q176.
- Lot E6c (styles, layout, tests, documents) : `--barre-fond` (`$blue-600`, #0a58ca, deux thèmes) ; `.barre-app` : texte
  blanc, `--bs-secondary-color`, `--bordure-champ` en blanc à 85 %, `--contour-focus` blanc ; classes `bg-body-tertiary`
  et `border-bottom` retirées de la barre ; bascule en `btn-outline-light` ; boutons à contour de la barre retirés de la
  règle d'emphase ; `.btn:disabled` : bordure `--bordure-champ`, pleine. `contrastes.test.ts` : la barre mesurée avec ses
  propres variables (texte 6,4:1, libellés et désactivé 5,1:1, bascule, focus, listes), bordure des désactivés sur la
  page et la colonne Dialogue, témoin du focus bleu sur la barre ; `ThemeTests` : classe de la bascule et de la barre.
  Plan-v2 v2.15, prompt.
- Vérifié chez l'assistant (réplique de `ClientApp`) : `tsc -b`, Vitest 464 sur 464, `vite build` ; mutations prises en
  défaut : focus de la barre non redéfini (2 échecs), barre en `$blue-300` (6), bordure des désactivés d'E6b (5), texte
  secondaire de la barre non redéfini (4). Non vérifié : compilation C#, `ThemeTests`, couverture, rendu au navigateur.

## 29/11/2026 — E6c appliqué ; synthèse technique n° 1 ; DEB-Q177 ; lot E3

- E6c (`eeca802`) : appliqué, commité, publié, sauvegardé (journal de session du 28/11/2026 23 h 08 : 0 commit à publier,
  sauvegarde sur HEAD). `Compter-Tests` : 924, 0 échec. `Lancer-Couverture` du 29/11/2026 : 2551/2551, 1023/1023,
  conforme. `npm test` : 464 sur 464, 16 fichiers, égal à la réplique. Critère d'E6c au navigateur (barre colorée,
  focus dans la barre, bordure des boutons désactivés, deux thèmes) : constat du développeur attendu.
- Pause de synthèse (demande du développeur : « ménager de temps à autre une pause dans les chantiers pour que me
  fasse une synthèse technique », sans chantier) : DEB-Q177. Première synthèse : méta-prompt intégral (consignes fixes reconstituées depuis
  `PromptFiche.cs` et `Catalogue.cs`, 9 667 octets, empreinte égale à celle de `PromptFicheTests`), architecture d'un
  tour, origine de chaque règle racontée en phrases, chatbots sur d'autres thèmes, composant chatbot (recommandation :
  pas avant un deuxième chatbot réel). Document hors dépôt : « Synthèse technique n° 1 — le dialogue de l'IA et le
  chatbot générique » (document claude.ai du développeur).
- Lot E3 (serveur, front, tests, documents), d'après DEB-Q148 et plan-v2 §3.4 : port `IDepotFiches.ToutSupprimer`
  (transitions et échanges, puis fiches, en une transaction ; nombre de fiches rendu) ; `DecisionsMenage.Verifier` (pur)
  et `ServiceMenage` (coquille) dans `Application/Fiches/Menage.cs`, à part de `ServiceFiches` (constructeur et tests
  inchangés, comme `ServiceDictee`) ; `DELETE api/fiches` → `{ supprimees }`, refus `menage.indisponible` (422) ;
  `Demonstration:Menage` (`CompositionFiches.CleMenage`, `MenagePermis` pur : « true » seulement, casse ignorée, jamais
  d'arrêt au démarrage) dans `appsettings.Localhost.json` seul ; accueil : `ModeleAccueil`, zone `#menage` rendue
  seulement si permis. Front : `lireMenage`, `client.toutSupprimer()`, `features/liste/menage.ts` (pur : état
  repos → confirmation → envoi, événement hors étape sans effet, messages au singulier et au pluriel, modèle
  d'affichage, focus sur « Annuler » à l'ouverture de la confirmation), coquille `PageListe.ts` (liste rechargée après la
  suppression, avis en `role="status"`). Contrat `menage-reference.json` figé à l'octet par xUnit et lu par Vitest.
- Tests ajoutés : Application `ServiceMenageTests` (6), Infrastructure `DepotFichesSqliteTests` (3, plus l'annulation),
  Web `PointsMenageTests` (5), `CompositionFichesTests` (9 cas), `ConfigurationEnvironnementsTests` (4 cas) : 951 ESTIMÉS
  (924 + 27). Vitest `menage.test.ts` : 46, total 510.
- Vérifié chez l'assistant (réplique de `ClientApp`, Node 22) : `tsc -b`, Vitest 510 sur 510, couverture du front
  100 %, `vite build` ; mutations prises en défaut, une chacune : demande acceptée sans fiche (MF51), annulation pendant
  l'envoi (MF52), bouton actif sur une liste vide (MF53), nombre négatif accepté par le contrat (MF54), focus de la
  confirmation sur le premier bouton (MF55), méthode `POST` au lieu de `DELETE` (MF56). SQL rejoué dans sqlite3 sur les
  tables de production : 2 fiches supprimées, trois tables vides, numéro réattribuable ; base au schéma 1 : échec à la
  première instruction. Non vérifié : compilation C#, tests xUnit, couverture C#, rendu au navigateur.

## 29/11/2026 — E3 appliqué ; E6c atteint ; DEB-Q178 à DEB-Q181 ; lot E6d

- E3 (`86a6e21`) : 26 fichiers, **951 tests MESURÉS**, 0 échec (Application 124, Infrastructure 250, Web 214), égal à
  l'estimation ; couverture 2595/2595, 1033/1033, conforme ; `npm test` : 510 sur 510, 17 fichiers, égal à la réplique.
  Critère d'E3 au navigateur : pas encore joué (question DEB-Q179 d'abord).
- Critère d'E6c confirmé par le développeur dans Edge, deux thèmes : « ok pour le constat dans edge avec les 2 thèmes et
  la définition des écrans ». **E6c atteint.** Demande à ce critère (capture en petit écran, zone droite poussée à
  droite) : aligner à gauche la bascule du thème et l'utilisateur : DEB-Q178, lot E6d.
- Question du développeur : conserver les demandes finalisées avant le ménage, pour les rejouer dans une sonde comme cas
  de tests. DEB-Q179 (contenu d'un cas, rejeu en jouant l'agent), DEB-Q180 (export à la demande, lot E3b), DEB-Q181
  (rangement hors dépôt) : POSÉES, avec recommandations. Mesure immédiate sans code : copie de la base, site arrêté,
  avant de jouer le critère d'E3.
- Lot E6d (`main.scss`, documents) : `margin-left: auto` retiré de `.barre-zone-droite` (petit et moyen écran : zone
  alignée à gauche quand elle passe à la ligne) ; grand écran inchangé (`justify-self: end` dans la grille).
- Vérifié chez l'assistant (réplique) : Vitest 510 sur 510 (dont `contrastes.test.ts`, qui compile `main.scss`),
  `vite build` ; règle compilée relue (`.barre-zone-droite{min-width:0}`, `justify-self:end` au-delà de `xl`). Non
  vérifié : rendu au navigateur.

## 29/11/2026 — E6d appliqué et atteint ; DEB-Q179 à DEB-Q182 ; lot E3b

- E6d (`ed55bfb`) : 4 fichiers, 951 tests, 0 échec ; couverture 2595/2595, 1033/1033 ; `npm test` : 510. Capture en petit
  écran : bascule et utilisateur au bord gauche. **E6d atteint.** Demande à ce critère : « harmoniser l'espace entre les
  3 lignes, c'est un détail à l'occasion » (ligne de la maquette séparée de celle de l'agent par 1rem, `gap-3` de la zone
  centrale ; 0,25rem ailleurs) : DEB-Q182.
- DEB-Q179 précisée par le développeur : « ce que j'appelle un cas, c'est un dialogue qui a abouti à une fiche
  d'expression de besoins complète et téléchargeable » : fiches validées seules. DEB-Q179 à DEB-Q181 : « recommandations
  ok ».
- Lot E3b (Application, Web, front, tests, documents) : `Application/Fiches/Cas.cs` (`ReponseAgent`, `CasSonde`,
  `DecisionsCas` pur : `EstUnCas`, `Construire` en un parcours, réponses rangées par `Dialogue.RubriqueQuestionnee` du
  message qui précède) ; `ServiceMenage.ExporterCas` (même garde que le ménage ; liste, puis lecture et dialogue des
  seules fiches validées ; fiche effacée entre-temps ignorée ; rien n'est écrit) ; `GET api/fiches/cas` →
  `ExportCasVue` (`{ version: 1, cas }`, JSON indenté, `NomFichier` pur, jour à Paris) ; lien « Exporter les cas de
  sonde » (`client.urlCas()`) dans la zone du ménage ; rappel ajouté à `questionMenage` ; barre : `column-gap-3 row-gap-1`.
- Tests ajoutés : Application `CasTests` (12), Web `PointsMenageTests` (7) : 970 ESTIMÉS (Application 136, Web 221) ;
  Vitest : 511 (`urlCas`).
- Vérifié chez l'assistant (réplique) : `tsc -b`, Vitest 511 sur 511, `vite build` ; dates du nom de fichier recalculées
  par Python (zoneinfo). Non vérifié : compilation C#, tests xUnit, couverture C#, rendu au navigateur, fichier
  téléchargé.

## 29/11/2026 — E3b appliqué, couverture non conforme ; ménage et export des cas ; lot E3c

- E3b : 15 fichiers, **970 tests MESURÉS**, 0 échec (Application 136, Web 221), égal à l'estimation ; `npm test` : 511.
  `Lancer-Couverture` : lignes 2667/2669, branches 1055/1055, **non conforme** : `ExpressionBesoin.Web.Api.ReponseAgentVue`
  à 0 % (hors dette). Commit retenu par la ligne enchaînée (`if ($?)`). Cause : le parcours de `PointsMenageTests` ne
  donnait qu'un message à l'agent, donc aucune réponse à projeter (la lambda de `CasVue.De` et le constructeur de
  `ReponseAgentVue` jamais exécutés) ; la réplique de l'assistant ne mesure pas la couverture C#. Leçon : un test
  d'intégration d'une projection doit en exercer chaque collection non vide.
- Développeur : ménage joué (« j'ai effacé toutes les fiches ») ; base précédente gardée en sauvegarde ; export des cas
  fait depuis Visual Studio 2026, la base ciblée par `appsettings` (E3b appliqué, non commité) : `cas-sonde-20261129.json`,
  **19 cas** (EB-2026-0001, 0002, 0004 à 0006, 0008, 0012 à 0023, 0025). Relu par l'assistant : 4 fiches sans dialogue
  (0004, 0005, 0006, 0008, remplies à la main) ; 3 dialogues antérieurs aux questions à libellé (0001, 0002, 0012 : toutes
  les réponses sans rubrique) ; **12 cas rejouables** (0013 à 0023, 0025 : chaque réponse rangée sous sa rubrique) ; 0015
  joué avec l'IA scénarisée ; 0019 commence par une demande hors périmètre (salle de réunion), la vraie demande est la
  première réponse ; réponses aux demandes de compléments du chef de service, sans rubrique (0014, 0017, 0018, 0019, 0021).
- Lot E3c (remplace E3b, règles §3) : contenu d'E3b, `PointsMenageTests` avec une réponse de l'agent (une réponse
  projetée, ses deux propriétés, son texte). Application après la mise de côté d'E3b non commité (`git stash`).

## 29/11/2026 — E6d publié ; E3c en échec de compilation ; lot E3d

- `Publier-Branche -Confirmer` : `eeca802..ed55bfb` publié (E3, E6d). `Sauvegarder-Depots` : Demonstrateur sur `ed55bfb`,
  « arbre non propre, seuls les commits sont sauvegardés » (E3b non commité).
- E3b mis de côté (`git stash`, 13 fichiers modifiés, 2 nouveaux ; aucun `appsettings` modifié dans l'arbre). E3c :
  15 fichiers écrits, **compilation en échec** : CS0128, `reponse` déjà déclarée dans
  `Permis_export_des_seules_fiches_validees_en_fichier_json_indente_date_a_Paris` (la réponse HTTP s'appelait déjà
  ainsi), puis CS1061 en cascade. Rien n'est commité. Cause : un nom ajouté sans le chercher dans le fichier (règles §4,
  « chercher son nom dans tout le fichier ») ; C# non compilé chez l'assistant.
- Lot E3d (remplace E3c) : réponse HTTP `export`, réponse projetée `projetee`, texte `TexteReponse` ; le reste
  identique à E3c. Application après la mise de côté d'E3c.


## 29/11/2026 — E3d appliqué, publié et sauvegardé ; E3 atteint ; DEB-Q183, DEB-Q184 ; lot E3e

- Session ouverte sur `e1c3da1` (9 pièces conformes, archive de 223 entrées) : E3d appliqué et commité par la ligne
  enchaînée (couverture mesurée avant le commit, 100 / 100), **970 tests MESURÉS** (Domain 340, Application 136,
  Infrastructure 250, Web 221, Architecture 23), 0 commit à publier, sauvegarde sur `e1c3da1`. `npm test` : **511**,
  17 fichiers. `git stash list` vide : mises de côté d'E3b et d'E3c abandonnées. **Critère d'E3d tenu.**
- Numérotation au navigateur après le ménage : EB-2026-0001 puis EB-2026-0002, toutes deux validées. **Critère d'E3
  tenu.** Pendant l'essai, bouton « Dicter » absent : le site avait été lancé par l'assistant avec
  `IA__Profil = Scenarise`, profil sans modèle de transcription (DEB-Q132) ; comportement voulu, erreur de consigne de
  l'assistant, pas une anomalie.
- Observation du développeur (profil `Albert`) : le résumé de EB-2026-0001 copié comme demande initiale de
  EB-2026-0002 a rempli 8 rubriques obligatoires sur 10 au premier tour, seuls les critères de réussite demandés
  ensuite ; versée au plan-v2 §5 (jeu d'essai du chantier « catégorie de la demande »).
- DEB-Q183 (« recommandation ok ») : export des cas offert seulement avec au moins une fiche validée dans la liste ;
  lot E3e, front seul : `casExportables`, `vueCas` (purs, `menage.ts`), coquille `PageListe.ts` (lien, ou bouton inactif
  au même libellé). Vitest sur la réplique : **520** (511 + 9), `tsc -b` et `vite build` sans erreur ; mutations MF57
  (toutes les fiches comptées : 2 échecs), MF58 (`cas >= 0` : 1 échec), MF59 (liste non chargée tenue pour active :
  1 échec). Non vérifié chez l'assistant : rendu au navigateur, compilation C# (aucun C# touché).
- DEB-Q184 POSÉE : jauge violette (lot E7 recommandé, après E3e) ; contrastes calculés, à mesurer par Vitest.

## 29/11/2026 — E3e appliqué ; DEB-Q184 tranchée ; DEB-Q185 ; lot E7

- `Appliquer-Lot E3e` : 6 fichiers, **970 tests MESURÉS**, 0 échec ; `Lancer-Couverture` : lignes 2669/2669, branches
  1055/1055, conforme ; commit `0688bd9`. `npm test` : **520**, 17 fichiers. Au navigateur : lien actif avec les deux
  fiches validées, fichier de 21 Ko déposé par le développeur dans `C:\Dev\Sondes\Demonstrateur\Cas\` (Edge l'a nommé
  `cas-sonde-20261129 (2).json`, le nom du jour existant déjà). État inactif (aucune fiche validée) non vu au
  navigateur : couvert par les tables de vérité.
- DEB-Q184 « recommandation ok » : lot E7. Erreur de l'assistant relevée en le bâtissant : #a370f7 annoncé pour
  `$purple-300` est `$indigo-300` ; valeur réelle lue dans le Sass compilé, #a98eda, plus contrastée (4,13:1 sur
  #343a40). E7 : `main.scss` (variable `--jauge-remplissage`, règle `.progress`), `contrastes.test.ts` (remplissage sur
  ses deux pistes, deux thèmes). Réplique : Vitest **524** (520 + 4), `tsc -b`, `vite build` (règle du projet après
  celle de Bootstrap dans le CSS produit) ; mutations MF60 (violet plein en sombre : 2 échecs), MF61 (`$purple-200` en
  clair : 2 échecs), MF62 (règle `.progress` retirée : 4 échecs). Un témoin qui recopiait une couleur en dur a été
  retiré avant livraison (principe du fichier : aucune couleur recopiée). Non vérifié : rendu au navigateur.
- DEB-Q185 POSÉE : dépôt des cas horodatés dans leur dossier par le serveur (lot E8 recommandé, après E7).

## 29/11/2026 — E7 appliqué et atteint ; DEB-Q185, DEB-Q186 ; lot E8

- `Appliquer-Lot E7` : 5 fichiers, **970 tests MESURÉS**, 0 échec. `Lancer-Couverture` dans la ligne enchaînée : build
  en échec (MSB3027, DLL de `bin\Debug` verrouillées par le site resté lancé, `ExpressionBesoin.Web (6352)`, et Visual
  Studio) ; la ligne a retenu le commit. Développeur : `Lancer-Couverture` relancé seul, **conforme** (2669/2669,
  1055/1055), puis `git add -A; git commit` à la main : `4c230b9`. Commit hors de la ligne enchaînée (règles §3), fait
  après une mesure conforme du même arbre : sans effet sur le contenu ; rappel : site arrêté avant la ligne enchaînée.
  `npm test` : **524**, 17 fichiers. Au navigateur : jauge violette visible dans les deux thèmes. **E7 atteint.**
- DEB-Q185 « recommandation ok » (option 1, lot E8). DEB-Q186 : écrivain dans le Web plutôt que derrière un port de
  l'Application (le contenu est la projection JSON du Web) ; à confirmer par le développeur.
- Lot E8 : serveur (`DepotCas`, `CompositionFiches.DossierCas` et `CleDossierCas`, `ExportCasVue.NomFichierHorodate`,
  `DepotCasVue`, route `POST api/fiches/cas/depot`, `ModeleAccueil(Menage, Depot)`, `data-depot` de l'accueil,
  `appsettings.Localhost.json`), tests xUnit (`DepotCasTests`, `PointsDepotCasTests`, `CompositionFichesTests`,
  `ConfigurationEnvironnementsTests`, `UsineDepotCas`, `PointsMenageTests` : zone avec `data-depot`, `Valider` partagé),
  front (`lireDepotCas`, `deposerCas`, `depotOffert`, `vueCas` étendu, `messageDepot`, `PageListe.ts`), contrat
  `depot-cas-reference.json`. Attendus des noms horodatés calculés par réplique Python (zoneinfo), passages d'heure
  compris. Réplique : Vitest **550** (524 + 26), `tsc -b`, `vite build` ; mutations MF63 (singulier : 1 échec), MF64
  (`depotOffert` tolérant : 3 échecs), MF65 (bouton actif pendant le dépôt : 1 échec), MF66 (nom de fichier vide
  accepté : 1 échec), MF67 (mauvaise route : 1 échec). C# NON compilé chez l'assistant (aucun SDK) : 26 tests xUnit
  ajoutés, **996 ESTIMÉS** ; équilibre des accolades vérifié (écart d'une accolade de `PointsMenageTests.cs` déjà
  présent dans l'original, chaîne interpolée).

## 29/11/2026 — E8 appliqué et atteint ; DEB-Q186 confirmée ; chantier E clos ; lot E8b

- `Ouvrir-Session` (dossier `20261129-160126`) : HEAD `63e23c3` (E8), arbre propre, 0 commit à publier, sauvegarde sur
  HEAD ; 9 pièces conformes à `PIECES.txt` (tailles et SHA-256), archive de 227 entrées conforme à `MASQUAGE.txt`.
  `Compter-Tests -Compiler` : **996 MESURÉS** (Domain 340, Application 136, Infrastructure 250, Web 247, Architecture
  23), 0 échec : égal à l'estimation d'E8. Couverture : conforme par la ligne enchaînée (commit fait), comptes non relevés.
- `npm test` : **550**, 17 fichiers. Au navigateur, profil `Localhost` : deux dépôts, `cas-sonde-20261129-155523.json`
  et `…-155643.json`, même contenu (SHA-256 identique, base inchangée entre les deux), 2 cas (EB-2026-0001, EB-2026-0002) ;
  le premier fichier intact. Message de la page non rapporté explicitement. **E8 atteint ; chantier E clos.**
- Question du développeur : « ne vaut-il pas mieux définir le chemin des fichiers de sonde dans appsettings ? » ; c'est
  le cas depuis E8 : `Demonstration:DossierCas` dans `appsettings.Localhost.json` seul, aucun chemin en dur, variable
  `Demonstration__DossierCas` prioritaire ; absent ailleurs (DEB-Q55). DEB-Q186 : « recommandation ok ».
- Lot E8b (documents seuls) : plan-v2 v2.24 (E8 atteint, chantier E clos, DEB-Q186 confirmée), prompt de reprise
  (bloc ÉTAT, §0, §1, §2, §7), cette entrée.

## 29/11/2026 — E8b appliqué ; synthèse n° 2 ; ouverture du chantier T ; lot T0

- `Appliquer-Lot E8b` : 3 fichiers écrits et relus, aucune vérification requise (lot hors solution), commit `8120a5b`.
  Capture du développeur : message « 2 cas déposés dans cas-sonde-20261129-161000.json. » affiché (réserve d'E8 levée).
  Bouton « Déposer » vu plein et pâle sur une capture (fond #a6abaf, texte blanc, environ 2,3:1) : état passager du
  survol, le bouton recréé sous la souris ; souris éloignée, aspect normal (seconde capture) : aucune anomalie ouverte.
- Synthèse n° 2 (DEB-Q177, document claude.ai hors dépôt) : simuler sur le poste un déploiement servi par
  `wwwroot/dist` (environnement `Staging` par `dotnet run --no-launch-profile`, sortie de `dotnet publish`, IIS local en
  sous-application) ; ses pistes d'optimisation versées au reliquat du prompt (§6).
- Chantier « catégorie de la demande » ouvert sous la lettre T : DEB-Q187 à DEB-Q191 « recommandations ok ». DEB-Q192 :
  demande du développeur, critère mesuré par sondes automatisées plutôt que par des essais interactifs, jugés trop
  longs. DEB-Q193 posée (réalisation des sondes).
- Lot T0 (documents seuls) : plan-v2 v2.25 (§2, §4, §6 nouveau), prompt de reprise, cette entrée.

## 29/11/2026 — T0 appliqué ; T1, T1b, T1c (sondes hors dépôt) : T1 atteint ; DEB-Q193 à DEB-Q200 ; lot T1d

- `Appliquer-Lot T0` : 3 fichiers, commit `4d1a9b2`. Export des 19 cas reçu ; `Sonder-Question.ps1` et `consignes-A7.txt`
  introuvables : l'appel à Albert a été réécrit d'après `AssistantIAAlbert`.
- T1 (hors dépôt, `C:\Dev\Sondes\Demonstrateur\T1`) : jeu d'essai de 36 demandes (14 de l'export, doublons écartés ; 2
  dépôts d'E8 ; 6 hors périmètre dont DEB-A10 ; 12 écrites ; 2 parcours de la sonde A7), catégories acceptées en liste ;
  consignes candidates sans aucun exemple tiré du jeu d'essai ; grille proposée ; fonctions pures `Sonde-T.psm1` et 75
  tests Pester (syntaxe 3.4 et 4), coquilles réseau en octets UTF-8. L'assistant n'a pas pu installer PowerShell
  (refusé) : attendus calculés par une réplique Python ; heuristique d'invention rejouée sur les 138 valeurs acceptées
  des cas exportés, aucun faux signalement. Sur le poste : 75 tests passés (Pester 4.10.1) ; classement : 26 réponses 429
  (limite par minute d'Albert) ; parcours : 503 du site sur 5 cas sur 12 (même cause).
- T1b : cadence (`Get-AttenteCadence`, 15 appels par minute ; 12 messages par minute pour les parcours) et nouvels
  essais (`Get-DecisionNouvelEssai` : 429, et 503 du site, tour atomique) ; 85 tests passés. Classement CONFORME (108
  réponses, 0 erreur, catégorie 78 / 78, 0 refus ni acceptation à tort, 6 « incertain » tolérés : EB-2026-0021,
  EB-2026-0006). Parcours de référence (HEAD `4d1a9b2`) : 45 / 67 questions pertinentes (67 %), 0 suspect, 1 à 8 tours.
- Développeur : « si après T2 l'application est moins souple […] je préfère garder un système adaptable » : évaluation
  (rubriques facultatives toujours saisissables, mode dégradé, grille et consignes en données, boucle de mesure) ;
  DEB-Q194 et DEB-Q195 révisées, DEB-Q199 ajoutée ; « recommandations ok » pour DEB-Q194 à DEB-Q199. DEB-Q200 : grille AG
  Grid de la liste, évolution après T.
- T1c : une phrase aux consignes (demande d'outil ou d'automatisation pour une activité de travail → dans le périmètre)
  et trois demandes neuves (CT-13, CT-14 : extension ; CT-15 : non-débordement). Classement CONFORME : 117 réponses, 0
  erreur, catégorie 84 / 84, 0 « incertain » ; EB-2026-0021 « oui, developpement » aux trois passes. **T1 atteint.**
- Lot T1d (documents) : plan-v2 v2.26 (§2, §4, §6.1, §6.4, §6.5), grille et consignes mesurées versées dans
  `specifications/triage/` (copies de T1c), prompt de reprise (décisions anciennes condensées : taille), cette entrée.

## 29/11/2026 — T1d appliqué ; DEB-Q201 à DEB-Q206 ; lot T2 (Domaine et Application du triage)

- `Appliquer-Lot T1d` : commit `db30ae2`, publié et sauvegardé (relevé d'`Ouvrir-Session` : 0 commit à publier ; 996
  tests MESURÉS, 0 échec ; 9 pièces contrôlées, 229 entrées dans l'archive).
- Forme du code de T2 posée avant toute ligne (DEB-Q201 à DEB-Q206), « recommandations ok ».
- Lot T2 : Domaine (`Triage.cs` : catégories, issues, lecture du classement, question fixe et sa réponse ;
  `GrilleObligatoires.cs` : lecture, contrôle, mode dégradé ; `FicheBesoin.Classement` ; `Fiche.ChangerCategorie` ;
  surcharges à grille de `Completude`, `Dialogue`, `Cycle` ; `ReponseIA.Texte` passé en `internal`), Application (port
  `IClassifieurDemande`, triage du tour dans `DecisionsFiches`, second constructeur et `ChangerCategorie` de
  `ServiceFiches`). Tests : 85 au Domaine, 42 à l'Application (comptes ESTIMÉS) ; tests existants sans changement.
  Vérifié chez l'assistant : syntaxe de tous les `.cs` par un analyseur (tree-sitter, éprouvé sur un fichier fautif),
  attendus de la grille et de la réponse « non » par réplique Python, octets et fins de ligne. Non vérifié : typage,
  compilation, exécution des tests, couverture, mutations.

## 29/11/2026 — T2 atteint ; DEB-Q207 à DEB-Q214 ; lot T3 (Infrastructure et Web du triage)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 239 entrées dans l'archive, HEAD
  `30fffd6`, rien de masqué) ; `Compter-Tests` : **1123 MESURÉS**, 0 échec (Domain 425, Application 178, Infrastructure
  250, Web 247, Architecture 23), égaux aux comptes ESTIMÉS de T2 ; T2 commité par la ligne enchaînée (couverture
  mesurée avant le commit), publié et sauvegardé : **T2 atteint**.
- Forme de T3 posée avant toute ligne (DEB-Q207 à DEB-Q214), « recommandations ok ». Pièces hors dépôt reçues pour
  DEB-Q207 : `Sonder-Classement.ps1`, `Sonde-T.psm1`, `Sonde-Http.ps1`, `LISEZMOI-T1.md` ; requête de la sonde relevée
  (`New-CorpsClassement`). `Get-FileHash` : consignes et grille des sondes identiques à celles du dépôt.
- Lot T3 : Infrastructure (`ClientCompatibleOpenAI` extrait d'`AssistantIAAlbert`, `PromptTriage`, `ClassifieurDemandeIA`,
  `ClassifieurDemandeScenarise`, `RessourcesTriage`, classement du `CodecFiche`), Web (composition, projections selon la
  grille, champ `classement`, routes `PUT api/fiches/{id}/categorie` et `GET api/categories`), références JSON du contrat.
  Tests : 38 à l'Infrastructure, 20 au Web (comptes ESTIMÉS : 1181). Vérifié chez l'assistant : syntaxe de tous les `.cs`
  de la solution par tree-sitter (éprouvé sur un fichier fautif) ; références JSON produites par une réplique Python de
  la grille ; Vitest sur une réplique du ClientApp (550 passés, références régénérées comprises) ; octets, fins de ligne.
  Non vérifié : typage, compilation, exécution des tests C#, couverture, mutations, appel réel d'Albert.

## 30/11/2026 — T3 appliqué ; DEB-A14 ; DEB-Q215 à DEB-Q220 ; lot T4 (front du triage)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 249 entrées dans l'archive, HEAD
  `1ac3a51`, rien de masqué) ; `Compter-Tests` : **1181 MESURÉS**, 0 échec (Domain 425, Application 178, Infrastructure
  288, Web 267, Architecture 23), égaux aux comptes ESTIMÉS de T3 ; T3 commité par la ligne enchaînée (couverture
  mesurée avant le commit ; sortie non jointe, déduit du commit), publié et sauvegardé.
- Sondes de T3 : risque de quota exposé (le premier message coûte deux appels à Albert depuis T3 ; une panne du
  classement passe en mode dégradé sans 503, invisible de la sonde) ; parade : sondes l'une après l'autre, cadence de la
  sonde de parcours abaissée, journal du site relu (`DEB-Q205`) : aucune ligne. Les sondes s'arrêtent sur un 503
  « service inactif » : **DEB-A14** ouverte (cause non établie, Albert ou proxy soupçonnés), plus tard. Évolution
  proposée, non livrée : T1e (sonde de parcours qui marque « à rejouer » un cas sans classement).
- DEB-Q215 (choix du développeur : T4 avant la preuve des sondes de T3) ; forme de T4 DEB-Q216 à DEB-Q220 (« continue »).
- Lot T4 : front seul (`contrats`, `api`, `statuts`, `vue`, `etat`, `PageParties`, `PageDialogue`), `tests/categorie.test.ts`
  (41 tests). Vérifié chez l'assistant : `tsc -b` et Vitest exécutés sur une réplique du ClientApp (Node 22, `npm ci`
  du lock, moteur forcé) : 591 tests passés, couverture du front 100 % (406 instructions, 319 branches) ; `vite build`
  réussi ; mutations MF68 à MF78 sur une copie jetable, chacune détectée ; grille « materiel » recoupée sur
  `specifications/triage/grille-T1.json` ; octets, fins de ligne (CRLF) par script. Non vérifié : rendu au navigateur,
  compilation et tests C# du poste (aucun `.cs` touché), Node 26 du poste.

## 30/11/2026 — T4 atteint ; lot T4b (documents)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive, HEAD
  `cf83b31`, rien de masqué) ; `Compter-Tests` : **1181 MESURÉS**, 0 échec, inchangés (T4 ne touche aucun `.cs`) ; T4
  commité, publié et sauvegardé (relevé d'`Ouvrir-Session` : 0 commit à publier, sauvegarde à HEAD).
- `npm test` au poste (Vitest 5.1.1, Node du poste) : 18 fichiers, **591 MESURÉS**, 0 échec, égaux au compte relevé
  sur la réplique de l'assistant (`categorie.test.ts` : 41).
- Critère au navigateur (Edge, profil `Scenarise`, plan-v2 §6.4) : constat validé par le développeur. **T4 atteint.**
  Le critère du chantier T (§6.2) attend toujours les sondes de T3, suspendues par DEB-A14 (DEB-Q215).
- Lot T4b (documents) : prompt de reprise, plan-v2 v2.30 (§2), cette entrée.

## 30/11/2026 — sondes de T3 rejouées : T3 et chantier T atteints ; DEB-A14 close ; lot T5 (documents)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive, HEAD
  `882ba5d`, rien de masqué) ; `Compter-Tests` : **1181 MESURÉS**, 0 échec ; T4b commité, publié et sauvegardé. Le
  bloc ÉTAT disait encore « appliquer T4b » : corrigé par T5 (le numéro DEB-HY3 évoqué en séance n'est pas pris).
- Sonde de classement (`rapport-classement-20261130-201629.json`) : 117 réponses, 0 erreur ; catégorie 84 / 84 ;
  0 refus et 0 acceptation à tort ; 0 instable. Latence : 7 réponses au-delà de 20 s (22 à 42 s).
- Sonde de parcours (`rapport-parcours-20261130-203346.json`, `-Reference`, site `0.1.0+882ba5d`, base neuve) :
  12 cas, 55 tours, questions pertinentes 43 / 43, 0 suspect, 0 cas plus long que la référence, `PARCOURS CONFORME` ;
  journal du site (`site-sonde.log`) : aucune ligne `DEB-Q205` ni `503`.
- Vérifié chez l'assistant : verdicts recalculés en Python sur les résultats bruts des deux rapports (comptes,
  instabilité par demande, questions = tours − 1). Non vérifié : comparaison des tours cas par cas avec la référence
  (rapport de T1b hors dépôt, non reçu) : verdict de la sonde retenu.
- **T3 atteint ; chantier T atteint et clos** (plan-v2 §6.2, §6.9). DEB-Q221 : DEB-A14 close (cause non établie,
  panne passagère extérieure) ; DEB-Q222 : latence du classifieur au reliquat, sans code. DEB-Q223 POSÉE : fermer
  DEB-A10 et DEB-A12, traitées par T (recommandation : oui).
- Lot T5 (documents) : prompt de reprise, plan-v2 v2.31 (§2, §4, §6.4, §6.9), cette entrée.

## 30/11/2026 — DEB-Q223 : DEB-A10 et DEB-A12 closes ; lot T5b (documents)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive, HEAD
  `c669a28`, rien de masqué) ; `Compter-Tests` : **1181 MESURÉS**, 0 échec ; T5 commité, publié et sauvegardé.
- Le bloc ÉTAT disait encore « appliquer T5 » (même décalage qu'à l'ouverture précédente : le prompt est écrit dans le
  lot qu'il décrit). Parade : le bloc ÉTAT de T5b décrit l'état APRÈS le commit du lot qui l'écrit, et le dit.
- DEB-Q223 : « recommandation ok » : DEB-A10 et DEB-A12 closes, traitées par le chantier T (plan-v2 §6.9).
- Prompt condensé (ligne du chantier T au §3, §6, §7) : 30 267 → 29 522 octets. Aucun chantier ouvert ; le suivant
  est choisi par le développeur (DEB-D4).
- Lot T5b (documents) : prompt de reprise, plan-v2 v2.32 (§2, §4, §6.4, §6.9), cette entrée. Vérifié chez l'assistant :
  octets, fins de ligne (CRLF seules), absence de BOM comme les originaux, taille du prompt. Aucun code touché.

## 30/11/2026 — Ouverture du chantier K (latence du classifieur) ; lot K0 (documents)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive, HEAD
  `e1e6f5b`, rien de masqué) ; `Compter-Tests` : **1181 MESURÉS**, 0 échec ; T5b commité, publié et sauvegardé.
- DEB-Q224 : « recommandation ok » : chantier suivant = latence du classifieur (DEB-Q222). DEB-Q225 à DEB-Q227 :
  « recommandations ok » : lettre K, objet et critère, mesure avant la forme.
- Lecture des sondes (zip `T1-sondes.zip`, 18 fichiers, version T1c, sans les rapports du 30/11, reçus ensuite à part) :
  `DureeMs` de `Sonder-Classement.ps1` compte l'attente de cadence et le nouvel essai d'un 429. Rapport du 30/11 :
  14 appels au-delà de 8 s, tous aux rangs de la cadence ; les 103 autres, 3,0 s au plus (plan-v2 §7.3). DEB-Q228 :
  « recommandations ok » : hypothèse de DEB-Q222 retirée, objet de K ramené à la mesure.
- Écart : les sondes du zip (T1c) sont antérieures aux rapports du 30/11 (champs `reprise`, `complet`, `arret`) ; K1
  attend la version courante (règles §4).
- Lot K0 (documents) : prompt de reprise, plan-v2 v2.33 (§2, §4, §7), cette entrée. Vérifié chez l'assistant : rangs et
  durées recalculés en Python sur les trois rapports de classement ; octets, fins de ligne (CRLF seules), absence de
  BOM, taille du prompt. Aucun code touché.

## 01/12 et 02/12/2026 — K1 atteint (hors dépôt) ; critère 2 non tenu ; lot K1b (documents)

- K1 (sonde de classement version K1, hors dépôt, bâtie le 30/11/2026 sur la version T1e du poste) : `AppelMs` = échange
  HTTP seul, attentes de cadence et de nouvel essai relevées à part. Passes complètes : 30/11 à 21 h 43 et 21 h 54 ;
  1/12 à 11 h 17 (70 appels, arrêt sur budget « reste du jour 12 ») repris le 2/12 à 9 h 45 (47 appels) ; 2/12 à
  10 h 27, passe neuve sans reprise (DEB-Q229, demande du développeur, quotas connus).
- Session du 2/12 sans commit : DEB-Q229 à DEB-Q231 et la correction ci-dessous notés en note de passation, versés ici.
- Ouverture du 2/12 : 12 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive,
  HEAD `6167bed`, rien de masqué) ; `Compter-Tests` : **1181 MESURÉS**, 0 échec ; tests du harnais 1010 sous Pester 4
  et 3.
- Recalcul de l'assistant sur les rapports bruts (plan-v2 §7.4) : 468 appels distincts, 0 erreur, 0 nouvel essai,
  médiane 1,4 s ; deux appels lents, 19,9 s (`ecrit:CT-01`) et 20,6 s (`export:EB-2026-0017`), rien entre 4,5 et
  19,9 s ; classement conforme à chaque passe (84 / 84). Le rapport du 2/12 à 9 h 45 reprend à l'identique les 70
  mesures du 1/12 : le total de 421 de la note de passation les comptait deux fois.
- Critère 1 atteint ; critère 2 non tenu. DEB-Q230 à DEB-Q233 : « recommandations ok » : quota en production au
  reliquat ; code en K2 ; phrase fixe au tour en panne, classement retenté tant que la fiche n'en a pas ; délai du
  classement porté à 30 s (mode lent d'Albert vers 20 s, mesuré après l'accord donné à 20 s).
- Quota : 500 requêtes par 24 heures glissantes (T1e) ; l'arrêt du 1/12 se recalcule exactement (500 − 418 requêtes du
  soir du 30/11 − 70 = 12) ; question du décompte levée.
- Correction : le prompt de K0 disait la version courante des sondes à joindre, le zip reçu étant T1c ; le poste
  portait déjà T1e, sur laquelle K1 a été bâtie (`LISEZMOI-T1.md`, version K1, reçu le 2/12). Le zip `T1-sondes` joint
  de nouveau le 2/12 était toujours T1c.
- Leçon générique à verser aux règles de travail par un lot du harnais : références lisibles, tout identifiant cité
  au développeur porte un libellé parlant (prompt §2, point 5 f).
- Lot K1b (documents) : prompt de reprise, plan-v2 v2.34 (§2, §4, §7.1, §7.2, §7.4), cette entrée. Vérifié chez
  l'assistant : mesures recalculées en Python sur les six rapports de classement ; octets, fins de ligne (CRLF seules),
  absence de BOM, taille du prompt (30 332 octets). Aucun code touché.

## 02/12/2026 — Ouverture de K2 ; lot K2 (code du classement sous latence)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive, HEAD
  `a01c086`, rien de masqué) ; `Compter-Tests` : **1181 MESURÉS**, 0 échec. K1b publié et sauvegardé ensuite (seconde
  ouverture du 2/12 : 0 commit à publier, sauvegarde sur `a01c086`, 1181 MESURÉS ; archive au même commit).
- Lecture du code à l'ouverture : `AClasser` exigeait le premier message, `Trier` reprenait les arrêts du premier message
  pour tout essai, le classifieur recevait le message du tour ; un nouvel essai sans borne aurait ajouté 30 s à chaque
  tour pendant une panne durable et retenté sans fin un « non » sans catégorie. DEB-Q234 à DEB-Q237 posées, tranchées
  « Recommandation : oui » : rattrapage sans arrêt (non net pour « non » et « incertain ») ; trois essais au plus,
  comptés par la phrase dans l'historique ; réponse illisible = panne ; phrase à chaque essai manqué, en tête du message.
- Critère 3 (« panne simulée au navigateur ») : le classifieur partage le profil de l'IA principale, aucune panne du
  seul classement ne se simule sur le poste sans code ; prouvé par l'API (`ClassementEnPanneApiTests`, usine de test).
- Lot K2 : Domaine (`Triage`), Application (`DecisionsFiches`, `ServiceFiches`), Infrastructure (délai 30 s), tests
  (Domaine 437, Application 199, Infrastructure 288, Web 268, Architecture 23 : **1215 ESTIMÉS**), plan-v2 v2.35 (§2,
  §4, §7.1, §7.2, §7.5), prompt de reprise, cette entrée. Vérifié chez l'assistant : équilibre des accolades,
  parenthèses et crochets ; fins de ligne CRLF seules (contrôle éprouvé sur un fichier mixte), absence de BOM comme les
  originaux ; tables de vérité recalculées par une réplique Python (deux mutations détectées) ; taille du prompt.
  NON vérifié : compilation C# et exécution des tests (aucun SDK .NET chez l'assistant), couverture.

## 02/12/2026 — Ouverture du soir ; lot K2b (documents : K2 mesuré, pièces de K3)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive, rien de
  masqué), HEAD `df84469` = K2 ; 0 commit à publier, sauvegarde sur `df84469` : K2 publié et sauvegardé ;
  `Compter-Tests` : **1215 MESURÉS** (Domain 437, Application 199, Infrastructure 288, Web 268, Architecture 23),
  0 échec, égal à l'estimation de K2. `LISEZMOI-T1.md` joint en plus, hors dépôt.
- Préalable de K3 (demande du développeur) : vérifier que la sonde de parcours, hors dépôt, lit la question en
  DERNIÈRE ligne du message, puisque K2 place `Triage.ClassementManquant` en tête (`AvecClassementManquant` : phrase,
  `Dialogue.Separateur` = deux sauts de ligne, puis le message composé). `Ouvrir-Session` ne copie que des fichiers
  du dépôt ou du harnais : le prompt nomme les 5 fichiers de `C:\Dev\Sondes\Demonstrateur\T1\` à joindre à la main
  (`Sonder-Parcours.ps1`, `Sonde-T.psm1`, `Sonde-T.Tests.ps1`, `verification\replique_sonde.py`, `LISEZMOI-T1.md`),
  soit 14 pièces ; un correctif éventuel de la sonde partira de leur version courante, avec ses tests Pester.
- Lot K2b : prompt de reprise (bloc ÉTAT, §0, §1, §2, §7 ; 30 690 octets), cette entrée. Aucun code.

## 04/12/2026 — Ouverture ; lot G0 (documents : ouverture du chantier G, passerelle sortante)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive, rien de
  masqué), HEAD `e917ff6` = K2b ; 0 commit à publier, sauvegarde sur `e917ff6` : K2b publié et sauvegardé ;
  `Compter-Tests` : **1215 MESURÉS**, 0 échec. Les 5 fichiers de sonde hors dépôt (K3) non joints : sans objet pour
  cette session.
- Demande du développeur : intégrer un proxy pour joindre Albert depuis le serveur IIS, avec les meilleures pratiques
  d'optimisation des requêtes HTTP. Lecture du code : trois `SocketsHttpHandler` (assistant, classifieur, dictée),
  proxy du système, identifiants Windows remis au proxy, aucun délai de connexion propre. Sous IIS, l'identité du pool
  n'a pas les réglages Internet d'un utilisateur : connexion directe, refusée, 503 après 30 puis 60 s. Poste : le
  développeur confirme que `GetSystemWebProxy().GetProxy(...)` rend l'adresse d'un proxy pour Albert.
- DEB-Q238 à DEB-Q244 posées puis tranchées « recommandations ok » : proxy sortant (pas inverse) ; G0 maintenant, K3,
  puis G1 (une variable à la fois) ; lettre G ; `Reseau:Proxy` par environnement, lecture pure, arrêt au démarrage ;
  transport unique, connexion bornée à 10 s ; autres optimisations mesurées en G2 ; preuve sur le poste, IIS à la
  livraison. DEB-Q245 POSÉE au lot (dépôt public : adresse du proxy des serveurs en variable d'environnement machine).
- Lot G0 : plan-v2 v2.36 (§2, §4, §8 nouveau), prompt de reprise (bloc ÉTAT, §0, §1 condensé pour la V1, §2, §3
  condensé pour DEB-Q165 à DEB-Q176, §7), cette entrée. Aucun code. Vérifié chez l'assistant : fins de ligne CRLF
  seules (contrôle éprouvé sur un fichier mixte), absence de BOM comme les originaux, taille du prompt.

## 04/12/2026 — Après-midi ; lot K3b (documents : sondes de K3, chantier K clos)

- Pièces hors dépôt reçues : `LISEZMOI-T1.md`, `Sonde-T.psm1`, `Sonde-T.Tests.ps1`, `Sonder-Parcours.ps1`,
  `verification\replique_sonde.py`, version K3 (02/12/2026). Relecture contre le code à HEAD : la sonde ne lit pas le
  texte de la question (rubrique prise dans `fiche.prochaineRubrique`, calculée par `Dialogue.ProchaineRubrique` sur la
  même fiche et la même grille que la question du message) ; phrase recopiée identique à `Triage.ClassementManquant`
  (93 caractères) ; relevé tour par tour conforme à `DecisionsFiches.AClasser` et `Trier`. Aucun correctif. Réplique
  Python rejouée, 187 tests comptés. Sur le poste : BOM des scripts, Pester 187 sur 187, `Muter-K3` 7 sur 7.
- Relecture du code : DEB-A15 (premier message « incertain » sans catégorie : question fixe, fiche sans classement, sans
  phrase ni nouvel essai). DEB-Q246 (plus tard) et DEB-Q247 (numéros « DEB-Q238, DEB-Q239 » de la sonde, jamais
  versionnés, homonymes des décisions du chantier G : règles versées sous DEB-Q249 et DEB-Q250, pas de relivraison)
  tranchées « OK ». DEB-Q245 « recommandation ok » ; DEB-Q248 (environnement `Development`, demande du développeur)
  « recommandation ok ».
- G0 publié (`origin/main` = `6d733de`) et sauvegardé.
- K3, après-midi : site au HEAD `6d733de`, base de sonde neuve, journal par `Tee-Object` (avertissements `NU1900` de
  NuGet sans accès à nuget.org, sans effet). Classement `rapport-classement-20261204-164013.json` : 117 réponses,
  0 erreur, 84 / 84, aucun refus ni acceptation à tort, aucune demande instable ; latence médiane 1,8 s, p95 9,6 s,
  maximum 25,4 s (5 au-delà de 10 s, sous le délai de 30 s). Parcours `rapport-parcours-20261204-164848.json` : 12 cas
  finis, 42 / 42 questions pertinentes, 0 suspect, 54 tours, aucun cas plus long que la référence, triage `c` à chaque
  tour. Verdicts recalculés sur les résultats bruts. Critère 5 tenu : **chantier K clos**.
- Lot K3b : plan-v2 v2.37 (§2, §4 : DEB-Q245 à DEB-Q250, §7.1, §7.2, §7.6 nouveau, §8), prompt de reprise condensé
  (bloc ÉTAT, §0 à §3, §6, §7 ; §3 : décisions DEB-Q138 à DEB-Q177 en une ligne), cette entrée. Aucun code. Commit
  conditionné au journal du site (aucune ligne `DEB-Q205` ni réponse 503).

## 04/12/2026 — Soir ; lots G1 (code) et G1b (documents : mesures de G1)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 250 entrées dans l'archive, rien de
  masqué), HEAD `5cce9b3` = K3b ; `Compter-Tests` : 1215 mesurés, 0 échec.
- Lot G1 (`612422b`) : `Reseau:Proxy` lu par `CompositionReseau.Lire` (pure, `Resultat`) ; `Infrastructure/Reseau/` :
  `ReglageProxy`, `Contournement` (pur), `ProxyExplicite`, `TransportHttp` (un `SocketsHttpHandler` : connexion 10 s,
  inactivité 2 min, durée de vie 5 min) ; transport enregistré une fois au Web, passé aux trois adaptateurs, jamais
  libéré par eux (`HttpClient` sans `disposeHandler`), obligatoire dans leurs `Creer` ; `appsettings.Development.json`
  (DEB-Q248) ; `UsineWeb` fixe un proxy d'essai. DEB-Q251 (lecture stricte) et DEB-Q252 (DEB-A16 : page d'exception du
  développeur en `Development`, serveur) POSÉES au lot. Vérifié chez l'assistant : syntaxe C# (tree-sitter, éprouvé sur
  un cas fautif), équilibre des délimiteurs, octets (CRLF, sans BOM), tables des contournements et messages de refus
  recalculés par réplique Python ; aucun SDK .NET : compilation et tests au poste.
- Mutations M11 à M18 sur clone jetable de `612422b` : 8 détectées sur 8, échecs égaux aux estimations (2, 1, 2, 1, 3,
  1, 1, 1) ; totaux Infrastructure 334, Web 331 (estimés 334 et 331).
- Parcours au navigateur, IA réelle : `Systeme` (dictée 200, 620 ms ; message 200, 8,9 s) ; `Explicite` par variables
  de la console, adresse de `GetSystemWebProxy` (dictée 200, 775 ms ; message 200, 10,3 s) ; `Explicite` vers
  `http://192.0.2.1:8080` : dictée 503 en 2,2 s, message lisible ; l'adresse REFUSE la connexion sur le réseau du poste
  (10061), le délai de 10 s n'est pas mesuré (prouvé par test et M12). Critères 1 à 4 tenus.
- DEB-Q251, DEB-Q252 « recommandations ok » : lecture stricte gardée ; DEB-A16 plus tard, avant toute publication sur
  un serveur (reliquat).
- Lot G1b : plan-v2 v2.39 (§2, §4, §8.5 nouveau), prompt de reprise (bloc ÉTAT, §0, §1, §2, §3, §7), cette entrée.
  Aucun code ; couverture mesurée par la ligne enchaînée.

## 04/12/2026 — Soir (suite) ; G2 (sonde de transport hors dépôt) et G2b (documents : fin de la V2)

- Ouverture : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 259 entrées dans l'archive, rien de
  masqué), HEAD `cd9b3c0` = G1b, 0 commit à publier, sauvegarde du jour sur ce HEAD ; `Compter-Tests` : 1324 mesurés,
  0 échec.
- DEB-Q253 (instrument de G2 : sonde de transport, car la sonde de classement ne traverse pas le transport du site) et
  DEB-Q254 (règles de chaque optimisation) « recommandations ok » ; DEB-Q255 (point final de la V2, demande du
  développeur : « il nous faut arriver à un point final ») : « fin à la clôture de G », option recommandée.
- Sonde G2 (`C:\Dev\Sondes\Demonstrateur\G2\Sonder-Transport.cs`, hors dépôt) : version 1 arrêtée à la restauration
  (NU1301 : 407 du proxy vers nuget.org ; une application d'un seul fichier active `PublishAot`, qui réclame le
  compilateur AOT) ; version 2 (`PublishAot=false`, `RestoreIgnoreFailedSources=true`) : `--test` 21 sur 21, mutation
  de contrôle non jouée. Vérifié chez l'assistant : syntaxe C# (tree-sitter, éprouvé sur un cas fautif), attendus
  recalculés par Python, octets ; ni compilation ni exécution (aucun SDK .NET).
- Mesure (`rapport-transport-20261204-202212.json`, runtime 11.0.0) : compteur fiable (1 connexion par paire, 0 sur
  connexion ouverte) ; connexion neuve 110,5 ms contre 45,9 ms ouverte (+64,7 ms) ; HTTP/2 négocié à travers le
  tunnel, −2,0 % ; gzip servi, 1 861 octets économisés au plus ; quota 374 → 373 (`GET /models` non compté). Trois
  optimisations écartées, verdicts recalculés par l'assistant : critère 6 tenu, aucun lot G2c.
- Lot G2b : plan-v2 v2.40 (§1, §2, §4 : DEB-Q253 à DEB-Q255, §8, §8.6 et §9 nouveaux), prompt de reprise (bloc ÉTAT,
  §0, §1, §2, §3, §6, §7), cette entrée. Aucun code. Chantiers A et G clos ; reste la publication, la sauvegarde et le
  contrôle de clôture de la V2 (plan-v2 §9).

## 04/12/2026 — Soir (fin) ; contrôle de clôture de la V2, ouverture de la V3 (W0)

- Contrôle de clôture de la V2 (plan-v2 §9) : 9 pièces contrôlées (tailles et SHA-256 conformes à `PIECES.txt`, 259
  entrées dans l'archive, rien de masqué), HEAD `0013f458b8ff` = G2b, `Ouvrir-Session` « ÉTAT : conforme », 0 commit à
  publier, sauvegarde du jour sur ce HEAD, `Compter-Tests` : 1324 mesurés, 0 échec. Critères 1 à 4 tenus : **V2 close**,
  plan-v2 figé (v2.40). Aucun lot.
- Ouverture de la V3, décision du développeur (« on poursuit avec v3 ») : DEB-Q256 (point final : liste fermée, fin à
  la clôture du dernier chantier), DEB-Q257 (W, grille des demandes, qualification d'incident), DEB-Q259 (lettre W),
  DEB-Q260 (plan-v3 ; plans V1 et V2 hors des pièces de session, 8 pièces) : « recommandations ok » ; DEB-Q258 : « je
  peux utiliser un serveur IIS local en attendant d'accéder au serveur web de développement ».
- Constat à la lecture du code (`0013f45`) : aucun profil de publication ; `appsettings.Localhost.json` publié avec le
  reste ; une variable MACHINE `Reseau__Proxy__Adresse` sur le poste arrêterait le profil `Localhost` (lecture stricte,
  DEB-Q251), d'où les variables au niveau du pool de l'IIS local (DEB-Q261, POSÉE).
- Lot W0 : plan-v3 v3.0 (créé ; DEB-Q256 à DEB-Q260 tranchées, DEB-Q261 à DEB-Q264 POSÉES, critère du chantier W),
  prompt de reprise (réécrit et condensé pour l'ouverture de la V3), `harnais.config.psd1` (`Session.Documents`), cette
  entrée. Aucun code.

## 04/12/2026 — Soir (fin, suite) ; W1 (code : DEB-A16, paquet de publication)

- W0 appliqué et commité (`ca8a8a1`, 4 fichiers). DEB-Q261 à DEB-Q264 : « recommandations ok ».
- Constat à l'application de W0 : le chargeur du harnais v1.9.0 liste ses commandes, sans `Livrer-Executable` ; W2
  attend un lot du harnais (DEB-Q264).
- Lot W1 : page d'erreur partout sauf en `Localhost` (`ExigePageErreur`, pur), test d'intégration en `Development` et
  en `Production` par un contrôleur d'essai qui lève ; `appsettings.Localhost.json` retiré du paquet publié ; profil
  `IIS-win-x64.pubxml` ; garde-fous du paquet dans les tests d'architecture (`AnalysePublication`, pur, et
  `PublicationTests`). Comptes ESTIMÉS : 1351. Vérifié chez l'assistant : syntaxe C# (tree-sitter, éprouvé sur un cas
  fautif), XML bien formé, table de vérité d'`ExclutDuPaquet` et attendus des vrais fichiers recalculés par une
  réplique Python, octets ; ni compilation ni exécution (aucun SDK .NET).

## 04/12/2026 — Soir (fin, suite) ; mesure de W1, W1b (publication sans ReadyToRun)

- `Appliquer-Lot W1` puis commit `bdf9221` par la ligne enchaînée : 1351 tests MESURÉS (Web 342, Architecture 39, les
  autres inchangés), 0 échec ; couverture 3245/3245 lignes, 1333/1333 branches ; le composé démarre en `Development`.
- Publication d'essai par le profil : NU1301, 407 du proxy vers nuget.org (paquets de ReadyToRun absents du cache et du
  SDK). Même profil avec `-p:PublishReadyToRun=false` : hors ligne, 47 fichiers, `appsettings.Localhost.json` absent,
  `appsettings.Development.json`, manifeste de Vite et `web.config` présents ; NU1900 (audit injoignable) sans effet.
- Information du développeur : console IIS ouverte en administrateur local par Gestion de l'ordinateur. DEB-Q265
  (sans ReadyToRun, révise DEB-Q263) POSÉE puis appliquée par W1b ; DEB-Q266 (élévation une fois, livraisons sans
  élévation par jonction et `app_offline.htm`) POSÉE.
- Lot W1b : profil `PublishReadyToRun` à `false`, `PublicationTests` l'exige ; plan-v3 v3.2, prompt de reprise, cette
  entrée. Tests inchangés en nombre (1351).

## 04/12/2026 — Soir (fin, suite) ; mesures de W1b, W1c (documents)

- `Appliquer-Lot W1b` puis commit `592193f` : 1351 tests, 0 échec ; couverture 3245/3245 lignes, 1333/1333 branches.
  Publication par le profil seul : restauration sans NU1301, 47 fichiers, `appsettings.Localhost.json` absent,
  manifeste et `web.config` présents : critère 2 tenu.
- Mutations : le script donné dans la conversation a perdu ses `$` à l'affichage (`LASTEXITCODE` non reconnu), rien
  n'a été fait hors du clone de `%TEMP%` ; relivré en fichier hors dépôt `Mutations-W1.ps1` (UTF-8 avec BOM, analysé
  sur le poste par `Parser::ParseFile` avant exécution ; PowerShell indisponible chez l'assistant) : « MUTATIONS
  CONFORMES : témoins 2 sur 2 à 0, mutations détectées 5 sur 5 ». Critère 1 tenu ; DEB-A16 close.
- Lot W1c : plan-v3 v3.3, prompt de reprise (session suivante ouverte avec `-AvecHarnais` pour le lot du harnais de
  `Livrer-Executable`), cette entrée. DEB-Q266 toujours à préciser.

## 04/12/2026 — Soir (fin, suite) ; W1d (documents)

- Session ouverte par `Ouvrir-Session -AvecHarnais` (HEAD `91c663807fde` = W1c, harnais `e83434199c21` v1.9.0) :
  11 pièces conformes (tailles, SHA-256, 265 et 60 entrées d'archive) ; 1351 tests et 1010 tests du harnais (Pester
  4.10.1 et 3.4.0) sans échec ; avertissements : 4 commits à publier, 4 non sauvegardés.
- DEB-Q266 précisée par le développeur : « un autre compte administrateur local ». Tranchée : IIS préparé une fois
  sous ce compte ; livraisons sous le compte du développeur, sans élévation ; certificat pris dans le magasin de
  l'ordinateur ; droit du pool sur la base posé par le développeur après la création du pool.
- Lot W1d : plan-v3 v3.4, prompt de reprise, cette entrée. Documents seuls.

## 04/12/2026 — Nuit ; W2 (configuration de la livraison, préparation de l'IIS local)

- Session ouverte par `Ouvrir-Session -AvecHarnais` (`20261204-215516`) : HEAD `cb5113a7d027` (W1d), harnais
  `6f7d4d32abcc` (OT3, v1.10.0) ; 11 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 265 et 64 entrées d'archive,
  égales aux totaux de `MASQUAGE.txt`, aucune valeur masquée) ; « ÉTAT : conforme », 0 commit à publier, sauvegarde du
  jour sur HEAD ; 1351 tests sans échec ; 1136 tests du harnais sous Pester 4.10.1 et 3.4.0 : OT3 mesuré.
- Constats en préparant W2 : la clé d'Albert n'atteint pas le pool (variables du compte du développeur) alors que le
  critère 4 exige un tour avec Albert ; le certificat de DEB-Q266 (a) n'avait pas de provenance ; HAR-A8 absente des
  documents du harnais (inscrite par OT3b, HAR-Q45). DEB-Q267 (clé en variable du pool, saisie masquée), DEB-Q268
  (certificat IIS Express de l'ordinateur), DEB-Q269 (trois livraisons : W2, W2b avec `-EssaiRetourArriere`, W2c)
  POSÉES ; « recommandations ok » (04/12/2026).
- Lot W2 : `harnais.config.psd1` (`HarnaisMinimal` 1.10.0, section `Livraison` : projet Web, profil `IIS-win-x64`,
  cible `IisJonction`, racine `C:\inetpub\Demonstrateur`, `https://localhost/Demonstrateur/api/sante`, 60 s, 3 versions) ;
  plan-v3 v3.5 ; prompt de reprise ; cette entrée. Code et tests inchangés (1351).
- Hors dépôt, livrés en fichiers `.ps1` (UTF-8 avec BOM, CRLF) : `Preparer-IIS-Administrateur.ps1` (aperçu par défaut,
  `-Confirmer`, relecture complète ; prérequis contrôlés et jamais installés) et `Preparer-IIS-Developpeur.ps1`
  (`-Etape Commande`, `-Etape Droits`). Vérifié chez l'assistant : équilibre des chaînes, commentaires, parenthèses,
  accolades et crochets par un contrôle Python (témoins : les fichiers du module du harnais ; 3 mutations détectées sur 3),
  octets, BOM et fins de ligne. NON vérifié : analyse par `Parser::ParseFile` (PowerShell indisponible chez l'assistant :
  à faire sur le poste avant tout lancement), Microsoft.Web.Administration, `netsh`, `icacls`, IIS réel.

## 04/12/2026 — Nuit (suite) ; mesures de W2, W2b (documents)

- Session ouverte par `Ouvrir-Session -AvecHarnais` (`20261204-232846`) : HEAD `53e1ac7e3241` (W2), harnais
  `db6895bf3584` (OT3b, v1.10.0) ; 11 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 265 et 64 entrées
  d'archive, égales aux totaux de `MASQUAGE.txt`, aucune valeur masquée) ; « ÉTAT : conforme », 0 commit à publier,
  sauvegarde du jour sur HEAD ; 1351 tests et 1136 tests du harnais (Pester 4.10.1 et 3.4.0) sans échec.
- Scripts de préparation analysés sur le poste (`Controler-Scripts-W2.ps1`, hors dépôt, `Parser::ParseFile`) : 0
  erreur. Préparation déjà faite avant la session, relevée puis rejouée : « PRÉPARATION CONFORME : rien à faire »,
  « DROITS CONFORMES ». Première livraison déjà faite (22:21:58 UTC) : entrée `servie`, `0.1.0+53e1ac7…`, jonction
  créée ; `api/sante` en HTTPS sous Windows PowerShell 5.1 rend cette version : **W2 tenu** (plan-v3 §3.6).
- Écart relevé : les scripts de W2 citent DEB-Q270 (approbation du certificat par le compte du développeur), absente
  des documents de W2 (règles §10 : un numéro n'existe que dans un document versionné). Tranchée par le développeur
  (« compte du développeur ») et inscrite par W2b, formulation reconstituée ; révise DEB-Q268 sur ce point.
- Erreur de l'assistant : contrôle TLS donné en `powershell.exe -Command "…"` ; la console appelante a remplacé `$_`
  (« .Exception.Message » non reconnu). Relivré entre guillemets simples, conforme. Leçon (h) du prompt, §2.4.
- Lot W2b : plan-v3 v3.6 (§3.6, DEB-Q270), prompt de reprise, cette entrée. Documents seuls ; tests inchangés (1351).

## 05/12/2026 — Matin ; publication hors de l'entreprise, mesures de W2b, W2c (documents)

- `Publier-Branche` en échec hors de l'entreprise (`PUSH EN ÉCHEC (code 128)`, 21 s) : diagnostic hors dépôt
  (`C:\Dev\Sondes\Harnais\Diagnostic-Proxy-Git.ps1`, lecture seule) : réglage global `http.https://github.com.proxy`,
  aucune variable de proxy, PAC de l'entreprise configuré, `GetSystemWebProxy(github.com)` = `DIRECT`, GitHub joignable en
  direct. Erreur de l'assistant : premier dépannage proposé par `-c http.proxy=`, sans effet face à une clé propre à
  l'URL (plus précise) ; corrigé en `-c "http.https://github.com.proxy="`. HAR-Q46 (proxy de git choisi par
  `Publier-Branche` d'après le PAC, avec HAR-A8, lot OT12 du harnais) POSÉE, « recommandation ok ».
- Push de dépannage : « Everything up-to-date » ; sauvegarde `163572c8e36f` `ok`.
- `Livrer-Executable -EssaiRetourArriere -Confirmer` : 1351 tests, publication `0.1.0-163572c`, bascule, relance par
  ANCM, contrôle faussé, retour arrière vers `0.1.0-53e1ac7` contrôlé : « RETOUR ARRIÈRE FAIT ». Relevé : journal à deux
  entrées (`servie`, `retour-arriere`), aucun `app_offline.htm` restant, `api/sante` sur `53e1ac7`. **W2b tenu.**
- Lot W2c : plan-v3 v3.7 (§3.7, ligne W2d), prompt de reprise (HAR-Q46 au §2.4, push de dépannage au §0), cette
  entrée. Documents seuls ; tests inchangés (1351).

## 05/12/2026 — Après-midi ; livraison et parcours de W2c, W2d (code et documents)

- Session ouverte par `Ouvrir-Session -AvecHarnais` (`20261205-143437`) : HEAD `38f02eea300e` (W2c), harnais
  `db6895bf3584` (v1.10.0) ; 11 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 265 et 64 entrées d'archive,
  égales aux totaux de `MASQUAGE.txt`, aucune valeur masquée) ; « ÉTAT : conforme », 0 commit à publier, sauvegarde du
  jour sur HEAD ; 1351 tests et 1136 tests du harnais (Pester 4.10.1 et 3.4.0) sans échec.
- `Livrer-Executable -Confirmer` : 1351 tests en Release, publication `0.1.0-38f02ee`, bascule depuis `0.1.0-53e1ac7`,
  « LIVRAISON RÉUSSIE ». Lignes du plan collées dans la sortie copiée : chaque ligne a son propre `Write-Host` dans le
  module (lu à `db6895b`) ; attribuées au copier-coller de la console. Retrait d'`app_offline.htm` de l'ancienne version
  vérifié dans le code (`Basculer-Livraison`) puis sur le poste.
- Parcours au navigateur sous le VPN de l'entreprise ; preuves par captures, .docx et deux sondes hors dépôt en lecture
  seule, livrées en fichiers `.ps1` (`Relever-W2c.ps1`, `Relever-W2c-Details.ps1`, UTF-8 avec BOM, CRLF ; analyse
  syntaxique non faite chez l'assistant, premier lancement conforme). Mesures : plan-v3 §3.8. **W2c tenu.**
- Erreur de l'assistant : la première sonde interrogeait plusieurs sources d'événements en une requête, qui échoue en
  entier dès qu'une source manque (« WAS ») ; la seconde interroge une source à la fois.
- Constats : une panne du site (14:44:33, nom du proxy non résolu) → DEB-Q271 ; `favicon.ico` demandé à la racine du
  serveur, 500 du site racine du poste → DEB-A17 ; erreurs des tests dans le journal Windows du poste → DEB-HY3. POSÉES,
  « recommandations ok » : DEB-Q271 tranchée, DEB-A17 maintenant, DEB-HY3 plus tard.
- Lot W2d : `_Layout.cshtml` (icône vide `data:,`), `IconeTests` (2 tests : page authentifiée, page d'erreur anonyme) ;
  plan-v3 v3.8 (§3.8, DEB-Q271, DEB-A17, lignes W2d et W2e), prompt de reprise, cette entrée. Mutation M24 (ligne de
  l'icône retirée du layout, 2 échecs attendus) par `Mutations-W2d.ps1`, hors dépôt, sur clone jetable. Vérifié chez
  l'assistant : octets, fins de ligne CRLF sans BOM comme les originaux, remplacements uniques. NON vérifié : compilation
  et tests (aucun SDK .NET chez l'assistant), rendu Razor de la balise.

## 05/12/2026 — Fin d'après-midi ; mesures de W2d, W2e (documents) : W clos sur l'IIS local

- `Appliquer-Lot W2d` puis commit `ebce618` : 1353 tests MESURÉS (Web 344), 0 échec ; couverture 3245/3245 lignes,
  1333/1333 branches, conforme. Push de dépannage hors de l'entreprise (`38f02ee..ebce618`) ; sauvegarde `ok`.
- Mutation M24 : deux versions du script hors dépôt en échec AVANT toute mesure, erreurs de l'assistant. Version a :
  `dotnet` lancé depuis le dossier des sondes, SDK 11 choisi (le `global.json` est cherché depuis le dossier courant),
  arrêté par la garde DEB0001 du dépôt. Version b : `TargetPath` (une `.dll`) appelé directement (« document au milieu
  d'un pipeline »). Version c (`Mutations-W2d-c.ps1`, `dotnet <dll>` comme `Get-CommandeTests` du harnais) : témoin 0
  échec, M24 2 échecs (les deux tests d'`IconeTests`) : **détectée** ; clone supprimé à chaque essai.
- `Livrer-Executable -Confirmer` dans l'entreprise : 1353 tests en Release, `0.1.0-ebce618` publiée et servie depuis
  `0.1.0-38f02ee` ; rétention : `0.1.0-53e1ac7` supprimée ; « LIVRAISON RÉUSSIE ». Onglet Réseau sur la liste
  rechargée : 8 requêtes en 200, aucune `favicon.ico`, aucun 404, console sans erreur : **DEB-A17 close**.
- **W clos sur l'IIS local** (critères 1 à 5 tenus, plan-v3 §3.9) ; W3 attend l'accès au serveur de développement.
- Lot W2e : plan-v3 v3.9 (§3.9), prompt de reprise (bloc ÉTAT : ouverture de la grille des demandes dans une nouvelle
  session, sans `-AvecHarnais`, 8 pièces), cette entrée. Documents seuls ; tests inchangés (1353).

## 05/12/2026 — Soir ; W2e appliqué, ouverture du chantier X (grille des demandes), X0 (documents)

- `Appliquer-Lot W2e` puis commit `e652fe5` (3 fichiers). Push de dépannage en échec dans l'entreprise (« Could not
  resolve host: github.com » : proxy neutralisé, DNS externe refusé) ; `Ouvrir-Session` de 15:45 relève ensuite
  « Commits à publier : 0 », à confirmer par `git ls-remote`. `Sauvegarder-Depots` : `e652fe5a7709`, 29 467 Kio, `ok`.
- Session `20261205-154537` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 266 entrées d'archive égales au
  total de `MASQUAGE.txt`, aucune valeur masquée, commit `e652fe5`) ; 1353 tests sans échec. Réplique du front chez
  l'assistant (Node 26.13.1, `npm ci`) : Vitest 591 sur 591 ; build : `PageListe` 6,16 Ko (2,47 Ko gzip).
- Comparaison de DEB-Q200, mesurée sur un essai jetable hors dépôt : AG Grid 36.3.0 minimal (tri, filtres texte et date,
  thème Quartz) = 839 258 octets minifiés (232 830 gzip) chargés à l'accueil ; 27 Mo et 903 fichiers de plus dans
  `node_modules` (mesure sous Linux). Constat : le résumé de la liste ne porte pas la catégorie (JSON seul, schéma 2).
- POSÉES, « recommandations ok » : DEB-Q272 (lettre X), DEB-Q273 (tri et filtre purs, DEB-Q200 révisée), DEB-Q274
  (colonne Catégorie, schéma 3 ; conséquence : copie de la base avant la livraison de X1, une version antérieure
  refusant le schéma 3), DEB-Q275 (tri et filtres).
- Lot X0 : plan-v3 v3.10 (§2, §4, §7 nouveau : constat, critère de fin, lots X0 à X2b), prompt de reprise, cette entrée.
  Documents seuls. Vérifié chez l'assistant : octets, CRLF sans BOM comme les originaux, remplacements uniques, taille
  du prompt. NON vérifié : rien à compiler.

## 05/12/2026 — Soir ; X0 commité, lot X1 (code du serveur et contrat de la liste)

- Session `20261205-160139` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 266 entrées d'archive égales au
  total de `MASQUAGE.txt`, aucune valeur masquée, commit `9836f0c` = X0) ; « ÉTAT : conforme », 0 commit à publier,
  sauvegarde du jour sur HEAD ; 1353 tests sans échec.
- Lot X1 (plan-v3 v3.11, §7.4) : schéma SQLite 3 (`Categorie`, `CategorieNette` ajoutées par le même `ALTER TABLE` à la
  création et à la migration ; remplissage par `json_extract` ; migrations 1 → 3 et 2 → 3) ; `CodecFiche` :
  `ColonnesClassement`, `ClassementDesColonnes` (purs) ; dépôt : colonnes écrites et relues ; `ResumeFiche` et
  `ResumeVue` avec `classement` en dernier ; `liste-reference.json` régénéré par une réplique Python ; `lireResumes`.
  Aide d'essai `BaseTemporaire(schéma)` et `EcrireCommeAvantX1` (requête d'écriture d'avant X1 recopiée dans le test :
  l'adaptateur ne sait plus écrire une base au schéma 1 ou 2).
- Vérifié chez l'assistant : SQL rejoué en sqlite3 (contrôle d'abord mis en échec sur un schéma faussé) ; Vitest 595 sur
  595, `tsc -b`, `vite build` (`PageListe` inchangé) ; MF79 et MF80 détectées. NON vérifié : compilation C#, xUnit,
  couverture (aucun SDK .NET ; `nuget.org` et le téléchargement du SDK refusés par le proxy de l'environnement) ;
  `Mutations-X1.ps1` (M25 à M29) non analysé, aucun PowerShell chez l'assistant. Octets : CRLF sans BOM comme les
  originaux ; `liste-reference.json` sans fin de ligne.

## 05/12/2026 — Soir ; mesure de X1 (2 échecs), lot X1b

- `Appliquer-Lot X1` (deux fois, `git restore .` entre les deux) : 19 fichiers écrits et relus ; compilation Release ;
  Application 201, Infrastructure 355 dont **2 échecs**, Web 344 ; arrêt avant la couverture, rien de commité.
  `npm test` : 595 sur 595. `Parser::ParseFile` de `Mutations-X1.ps1` : 0 erreur ; le script lancé avant le commit a
  cloné X0 et s'est arrêté sur son garde-fou (M25 « trouvé 0 fois ») : conduite voulue.
- Erreur de diagnostic de l'assistant : relances de la `.dll` Debug (restée à X0, 334 tests) prises pour la preuve d'un
  test instable ; retirée après la relance de la `.dll` Release, qui donne les messages.
- Échecs et correction (X1b, tous les fichiers de X1) : `ToutSupprimer_vide_les_trois_tables…` attendait `user_version`
  2 → `SchemaFiches.Version` ; `Initialiser_leve_pour_un_contenu_illisible…` : aucune exception, le SQLite embarqué ne
  lève pas sur `json_extract` d'un contenu mal formé (la réplique 3.53 levait) → test retiré, commentaire de
  `RemplissageClassement` ramené à la mesure. Infrastructure attendue 354, total 1375 (ESTIMÉS). NON vérifié chez
  l'assistant : compilation C#, xUnit.

## 05/12/2026 — Soir ; X1b mesuré (critère 1 de X tenu), lot X2 (grille du front)

- Session `20261205-165946` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 266 entrées d'archive égales au
  total de `MASQUAGE.txt`, aucune valeur masquée, commit `485639f` = X1b) ; « ÉTAT : conforme », 0 commit à publier,
  sauvegarde du jour sur HEAD ; `Compter-Tests` : 1375 MESURÉS, 0 échec (Infrastructure 354).
- Sorties envoyées ensuite : « COUVERTURE CONFORME » ; `npm test` 595 sur 595 ; `Mutations-X1.ps1` : « 5 detectee(s)
  sur 5 », clone supprimé. **Critère 1 de X tenu.** Jointe aussi : la sortie Release d'Infrastructure de X1 (355, 2
  échecs), déjà consignée à l'entrée précédente.
- Lot X2 (plan-v3 v3.13, §7.5) : `core/categorie.ts` (badge de la catégorie, commun aux deux pages) ;
  `features/liste/grille.ts` pur (réducteur, index calculé une fois par chargement, filtres par ET, tri stable,
  absents en fin, `ajuster`) ; colonne Catégorie et grille dans `PageListe.ts` (coquille) ; `grille.test.ts` (71 cas).
- Vérifié chez l'assistant : Vitest 668 sur 668 (19 fichiers), `tsc -b`, `vite build` (`PageListe` 11,35 Ko, 4,21 Ko
  gzip), `package.json` et `package-lock.json` inchangés ; attendus par réplique Python ; MF81 à MF90 détectées, 10 sur
  10, sur copie jetable. NON vérifié : la coquille au navigateur (critère 4) ; rien de C# touché. Octets : CRLF sans BOM
  comme les originaux.

## 05/12/2026 — Soir ; X2 mesuré et livré, DEB-A18, DEB-A19, DEB-Q276, lot X2c

- `Appliquer-Lot X2` puis commit `98285ba` : 1375 tests, couverture 3284/3284 et 1367/1367, « COUVERTURE CONFORME » ;
  `npm test` 668 sur 668 ; publié, sauvegardé. Base de l'IIS local copiée (`avant-X2`, schéma 2, intégrité « ok », relue
  chez l'assistant en lecture seule) ; `Livrer-Executable -Confirmer` : « LIVRAISON RÉUSSIE », `98285ba` servie,
  `163572c` supprimée par la rétention.
- Edge : catégories des fiches classées avant la migration remplies ; tri et filtres « ok » ; un `GET api/fiches` par
  affichage ; aucun 404. Écarts : **DEB-A18** (au retour arrière, Edge recharge la page : tri et filtres perdus,
  contrairement à DEB-Q275) ; **DEB-A19** (« Tou » en largeur étroite). `favicon.ico` en 500 : `api/sante` ouvert seul,
  racine du poste, hors du site.
- **DEB-Q276** posée avec ces anomalies, « maintenant » : état de la grille dans l'entrée d'historique de la page.
- Lot X2c (plan-v3 v3.14, §7.6) : `versHistorique`, `depuisHistorique` (purs), `memoriser` dans la coquille,
  `.grille-filtre-liste`. Vérifié chez l'assistant : Vitest 686 sur 686, `tsc -b`, `vite build`, MF91 à MF95 détectées
  (5 sur 5). NON vérifié : la coquille au navigateur. Octets : CRLF sans BOM comme les originaux.

## 05/12/2026 — Soir ; X2c mesuré et livré, DEB-Q277, DEB-Q278, lot X2d

- `Appliquer-Lot X2c` puis commit `6cafb53` : 1375 tests, couverture conforme ; `npm test` 686 ; publié ;
  `Livrer-Executable -Confirmer` : « LIVRAISON RÉUSSIE » (`6cafb53` servie, `38f02ee` supprimée). Edge : F5 garde la
  grille, « Tous » entier ; retour d'une fiche par le lien « Expression de besoin » : grille à zéro (voulu par DEB-Q276,
  non souhaité par le développeur) ; ce lien cliqué sur la liste même garde la grille (même adresse : actualisation) ;
  petit écran : colonnes de droite par défilement horizontal.
- Questions par formulaire, réponses du développeur : retour par le lien de l'en-tête ; **DEB-Q277** « garder tri et
  filtres » (état de l'onglet, `sessionStorage`, bouton « Réinitialiser » ; révise DEB-Q276) ; **DEB-Q278** « accepter »
  le défilement horizontal.
- Lot X2d (plan-v3 v3.15, §7.7). Vérifié chez l'assistant : Vitest 687, `tsc -b`, `vite build`, MF96 à MF99 (4 sur 4) ;
  banc Chromium (Playwright, pages et API imitées) 12 constats sur 12 ; témoin : le banc sur X2c reproduit l'échec du
  lien de l'en-tête. NON vérifié : Edge sous IIS. Octets : CRLF sans BOM comme les originaux.

## 05/12/2026 — Soir ; X2d mesuré et livré, lot X2b : X clos

- `Appliquer-Lot X2d` puis commit `937e079` : 1375 tests, couverture 3284/3284 et 1367/1367 ; `npm test` 687 ; publié ;
  sauvegardé (`937e079426bd`) ; `Livrer-Executable -Confirmer` : « LIVRAISON RÉUSSIE » (`937e079` servie, `ebce618`
  supprimée par la rétention).
- Edge : « tout est ok » ; « Réinitialiser » fonctionne (question du développeur sur son rôle, levée par formulaire) ;
  Ctrl+F5 garde tri et filtres, conduite voulue par DEB-Q277.
- Lot X2b (plan-v3 v3.16, §7.8) : documents seuls ; **X clos**, critères 1 à 5 ; DEB-A18 et DEB-A19 closes. Leçon (j)
  au prompt §2.4 : banc Chromium avant toute livraison qui touche la navigation.

## 05/12/2026 — Soir ; session `20261205-182049`, ouverture du chantier U (lot U0)

- Session `20261205-182049` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 269 entrées d'archive, égales aux
  totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD `babe3858f51a` (X2b) ; « ÉTAT : conforme » ; `Compter-Tests`
  (Debug) : 1375, 0 échec.
- Questions d'ouverture du chantier 3 par formulaire, **DEB-Q279 à DEB-Q284** : « recommandations ok » (lettre U ;
  `nature` rendue par le classifieur ; priorité pure impact × urgence ; checklist par catégorie en données ; badge sur la
  page Dialogue ; critère par sondes, mesure de référence avant tout code).
- Lot U0 (plan-v3 v3.17, §2, §4, §8) : documents seuls. Prompt de reprise : bloc ÉTAT, identifiants ; liste des
  anomalies ouvertes du §0 corrigée (DEB-A18 et DEB-A19, closes par X2b, y figuraient encore). Octets : CRLF sans BOM
  comme les originaux.

## 05/12/2026 — Soir ; session `20261205-183045`, lot U1 (hors dépôt) tenu, lot U1b

- Session `20261205-183045` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 269 entrées d'archive, égales aux
  totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD `4b8be4f26864` (U0), U0 publié et sauvegardé ; « ÉTAT :
  conforme » ; `Compter-Tests` (Debug) : 1375, 0 échec.
- Jeu d'essai de U proposé par l'assistant (20 incidents, 5 demandes ; priorités recalculées par une réplique de la
  matrice), étiquettes validées par le développeur (« ok étiquettes ») ; mis au format du jeu de T avec les réponses de
  l'agent par rubrique et par fait ; dossier hors dépôt `U\` (plan-v3 §8.4), les sondes de T restant dans `T1\`.
- Mesure de référence sur `4b8be4f` avec les sondes de T, sans changement : parcours 25 cas, 3 à 8 tours, 93 questions
  pertinentes sur 93 ; classement 72 / 75 (U-I01 lu `reseauTelephonie`).
- **DEB-Q285 à DEB-Q287** posées pendant U1, « Recommandation OK » : faits relevés dans tous les messages, seuls les faits
  nécessaires demandés ; aucun fait propre à une catégorie ; sonde de relevé avant tout code.
- Lot U1 (hors dépôt, `U1.zip`) : `Sonde-U.psm1`, `Sonder-ClassementU.ps1`, `Sonder-Releve.ps1`, consignes candidates,
  tests, réplique, mutations. Chez l'assistant : attendus par la réplique Python, contrôle de fuite du jeu d'essai dans
  les consignes (un exemple repris de U-I06 trouvé, remplacé), textes de mutation uniques ; installation de PowerShell
  refusée dans son environnement, aucune exécution de Pester. Sur le poste : Pester 82 sur 82, MU1 à MU9 détectées (9
  sur 9) ; classement U : nature 60 / 60, aucune demande qualifiée, catégorie 72 / 75 ; relevé `avecFaits` : priorité
  exacte 60 / 60, aucune invention ; `sansFaits` : 2 faits au plus à demander par cas. **U1 tenu.**
- **DEB-Q288** posée après les sondes, « Recommandation : oui » : consignes retenues ; « bloque » lu « non » quand un
  contournement est cité (U-I07, U-I15), à surveiller en U5.
- Lot U1b (plan-v3 v3.18, §8.6) : documents seuls. Prompt de reprise condensé (dernière mesure détaillée de X renvoyée au
  plan-v3 §7). Octets : CRLF sans BOM comme les originaux.

## 05/12/2026 — Soir ; session `20261205-195726`, lot U2 (domaine pur de U)

- Session `20261205-195726` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 269 entrées d'archive, égales aux
  totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD `2d1393724fdc` (U1b), publié et sauvegardé ; « ÉTAT :
  conforme » ; `Compter-Tests` (Debug) : 1375, 0 échec.
- Passation du développeur : **DEB-D9** prise et tranchée (« Recommandation : oui ») : chaque `Publier-Branche -Confirmer`
  est suivi de la ligne de push de dépannage et du contrôle `git log --oneline origin/main..HEAD`, tant qu'OT12 n'est pas
  livré ; inscrite au §3 du prompt par U2. Aucun autre numéro pris depuis U1b.
- **DEB-Q289 à DEB-Q293** posées à l'ouverture, « recommandations ok » : fait demandé une fois ; faits avant les
  rubriques ; valeur relevée plus tard gagnante ; nature et faits gardés au changement de catégorie ; prochaine question
  choisie et rédigée par le Domaine. Pièces hors dépôt jointes à la demande de l'assistant : `consignes-U-classement.txt`,
  `consignes-U-releve.txt`, `Sonder-Releve.ps1` (forme du relevé lue par le Domaine).
- Lot U2 (plan-v3 v3.19, §4, §8.7) : `Qualification.cs`, `ChecklistIncident.cs`, `Incidents.cs` (nouveaux) ;
  `FicheBesoin`, `Triage`, `ReponseIA` (propriétés `init`) ; `specifications/triage/checklist-U.json` ; tests Domain
  (`PrioriteTests`, `IncidentsTests`, `QualificationTests`, `ChecklistIncidentTests`, `EssaisIncident`). Hors dépôt :
  `Mutations-U2.ps1` (M30 à M40). Chez l'assistant : attendus par réplique Python indépendante, règles du code comparées
  à la réplique (108 / 108, 1728 / 1728) ; aucune compilation C# ni exécution de PowerShell (aucun SDK, aucun
  PowerShell) : la compilation et les comptes du poste font foi. Octets : CRLF sans BOM comme les originaux.

## 05/12/2026 — Soir ; session `20261205-220828`, mesures de U2 (lot U2b)

- Session `20261205-220828` (`Ouvrir-Session -AvecHarnais`) : 11 pièces conformes (tailles et SHA-256 de `PIECES.txt` ;
  278 et 64 entrées d'archive, égales aux totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD `9115dd64653e` (U2),
  publié et sauvegardé ; harnais `6ad2d6d86f6e` (OT12, v1.11.0) ; « ÉTAT : conforme » ; `Compter-Tests` (Debug) : 1499,
  0 échec (Domain 561 : estimation de U2 tenue) ; harnais : 1162 tests sous Pester 4.10.1 et 3.4.0.
- Mesures demandées par l'assistant, sorties jointes en fichiers (`Tee-Object`) : `Mutations-U2.ps1` : « 11 detectee(s)
  sur 11 » (M30 à M40, témoin 561 sans échec, clone supprimé) ; `Lancer-Couverture` sur HEAD : 3507/3507 lignes,
  1505/1505 branches, « COUVERTURE CONFORME ». **Critère 1 de U tenu.**
- Demande du développeur : « n'oublie pas le point technique sur la valeur du proxy qui sera utilisée sur les serveurs ».
  Point établi d'après le code de G1 (`CompositionReseau.Lire`, `TransportHttp`, `ProxyExplicite`) : forme de l'adresse,
  origine, questions à l'exploitation, place de la variable, preuve. **DEB-Q294** posée, « recommandation ok » : variable
  du POOL (révise DEB-Q245 sur la place), texte « MACHINE » corrigé en W3. Le développeur a ensuite proposé l'adresse
  dans les `appsettings.{environnement}.json` hors `Localhost` ; question posée (dépôt public, adresse gardée par
  l'historique) : « Garder la variable », DEB-Q245 maintenue sur ce point.
- Lot U2b (plan-v3 v3.20, §3.10, §4, §8.5, §8.8) : documents seuls. Prompt de reprise : bloc ÉTAT, §2.4 condensé (OT12
  livré au harnais, HAR-Q47), session suivante avec le harnais (OT12b). Octets : CRLF sans BOM comme les originaux.

## 06/12/2026 — Session `20261205-225653`, lot U3 (branchement de la qualification)

- Session `20261205-225653` (`Ouvrir-Session -AvecHarnais`) : 11 pièces conformes (tailles et SHA-256 de `PIECES.txt` ;
  278 et 64 entrées d'archive, égales aux totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD `ca63653178af` (U2b),
  publié et sauvegardé ; harnais `e7e938ab5b42` (OT12b, v1.11.0) ; « ÉTAT : conforme » ; `Compter-Tests` (Debug) : 1499,
  0 échec ; harnais : 1162 tests sous Pester 4.10.1 et 3.4.0.
- Question du développeur : durée de `Lancer-TestsOutils-Pester3` à l'ouverture. Réponse : vérification ajoutée par
  `-AvecHarnais` (HAR-Q27), redondante avec celle d'`Appliquer-Lot` des lots du harnais ; **HAR-Q48** proposée, « plus
  tard » (lot du harnais) : notée au §2.4 du prompt. Sessions de U sans `-AvecHarnais`.
- **DEB-Q295 à DEB-Q297** posées, « recommandations ok » : question d'un fait rédigée par l'IA ; qualification dans le
  JSON de la fiche ; qualification dans l'API. Pièces hors dépôt jointes à la demande de l'assistant :
  `consignes-U-classement.txt`, `consignes-U-releve.txt` (en LF), `Sonder-ClassementU.ps1`, `Sonder-Releve.ps1`
  (`Sonde-U.psm1` non joint : forme du schéma de classement avec `nature` supposée, à comparer).
- Lot U3 (plan-v3 v3.21, §4, §8.5, §8.9) : code des quatre couches et du contrat du front ; consignes de U versées dans
  `specifications/triage/` en CRLF, embarquées avec la checklist ; tests xUnit (+96, ESTIMÉS) et Vitest (+22, 709 mesurés
  chez l'assistant) ; mutations du front MF100 à MF102 (3 sur 3, assistant) ; hors dépôt : `Mutations-U3.ps1` (M41 à M47).
  Chez l'assistant : aucune compilation C# ni exécution de PowerShell ; la compilation et les comptes du poste font foi.
  Octets : CRLF sans BOM comme les originaux ; fichiers de référence JSON compacts, sans fin de ligne.
- `Appliquer-Lot U3` : 39 fichiers écrits et relus ; Domain 595, Application 223, Infrastructure 384 dont 1 échec, Web
  354, Architecture 39 (estimation tenue) ; arrêt avant la couverture, rien de commité. Échec :
  `ClassifieurDemandeIATests.Requete_de_la_sonde_et_texte_rendu_tel_quel`, test existant oublié par l'assistant (liste des
  propriétés du schéma sans `nature`). Lot **U3b** : test corrigé, tous les fichiers de U3 ; mesures attendues en U3c.
- `Appliquer-Lot U3b`, `Lancer-Couverture` : 1595 tests, 0 échec, « COUVERTURE CONFORME » ; commité. `npm test` : 709 sur
  709. `Mutations-U3.ps1` : « 7 detectee(s) sur 7 » (M41 à M47). `Publier-Branche -Confirmer` seule, hors de
  l'entreprise : « Publication terminée » (réserve d'OT12 levée). `Sonde-U.psm1` : schéma de classement avec `nature`
  conforme à `PromptTriage`. Consignes de U1 sur le poste en LF (empreintes `BCD5CF97…`, `21446B37…`) ; versionnées en
  CRLF : U5 fera lire aux sondes les copies versionnées. Lot U3c (plan-v3 v3.22, §8.9) : documents seuls. **U3 tenu.**

## 06/12/2026 — Session `20261206-144355`, lot U4 (badge « Priorité » de la page Dialogue)

- Session `20261206-144355` (`Ouvrir-Session`, sans `-AvecHarnais`) : 8 pièces conformes (tailles et SHA-256 de
  `PIECES.txt` ; 287 entrées d'archive, égales aux totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD
  `2ef48e0894fe` (U3c), harnais `e7e938ab5b42` (v1.11.0) ; « ÉTAT : conforme » ; `Compter-Tests` (Debug) : 1595, 0 échec.
- Lot U4 (plan-v3 v3.23, §2, §8.10) : `badgePriorite` (pure) et `pastillesPriorite` (coquille) de la page Dialogue,
  `tests/priorite.test.ts` (9 cas) ; Vitest 718 sur 718 chez l'assistant ; mutations MF103 à MF107 (5 sur 5, assistant) ;
  banc Chromium du rendu (deux thèmes). Code serveur inchangé. Octets : CRLF sans BOM comme les originaux.
- `Appliquer-Lot U4`, `Lancer-Couverture` : « COUVERTURE CONFORME », commité (`cffa6ae`) ; `npm test` : 718 sur 718 ;
  `Publier-Branche -Confirmer` seule, hors de l'entreprise : « Publication terminée » ; `Livrer-Executable -Confirmer` :
  « LIVRAISON RÉUSSIE », `0.1.0+cffa6ae…` servie. Edge : « Priorité P3 » sur deux incidents (« moi seul », travail
  bloqué : impact bas × urgence haute), aucun badge sur une demande antérieure ; onglet Réseau : 19 requêtes en 200 / 201,
  aucune de plus, aucun 404 ; console sans problème. Question du développeur : échelle P1 à P4, P3 urgent ? Réponse :
  P1 la plus haute ; P3 croise l'impact et l'urgence (urgence haute pour une seule personne bloquée), priorité moyenne
  basse du service, pas une urgence de service (matrice DEB-Q281). Lot U4b (plan-v3 v3.24, §2, §8.5, §8.10) : documents
  seuls. **U4 tenu, critère 4 de U tenu.**
- Demande du développeur : badge « Priorité » non fondamental à ce stade du démonstrateur, il appellerait des
  commentaires sur le degré de priorité ; à cacher. **DEB-Q298** : badge masqué dans le front seul (constante
  `PRIORITE_AFFICHEE`), priorité gardée au Domaine, au stockage et à l'API. Lot U4c (plan-v3 v3.25, §2, §4, §8.5,
  §8.11) : code du front (+7 cas Vitest, 725 chez l'assistant ; MF108, MF109 2 sur 2 ; banc Chromium) et documents ;
  bâti sur U4b, à appliquer après lui.
- `Appliquer-Lot U4b`, puis `Appliquer-Lot U4c` et `Lancer-Couverture` : « COUVERTURE CONFORME » (sorties de
  `npm test`, de la publication et de la livraison de U4c non transmises : à consigner en U5).
- Questions du développeur sur le proxy du serveur : chemin de l'adresse dans le code expliqué (configuration →
  `CompositionReseau.Lire` → `TransportHttp.Creer` → `ProxyExplicite`) ; codé depuis G1, éprouvé sur l'IIS local (W2c).
  Administrateurs réticents aux variables d'environnement, déploiement urgent : option « fichier » retenue ; un CI/CD
  Azure DevOps est envisagé ; le développeur demande l'adresse et la clé dans `appsettings` : refusé par l'assistant pour
  un fichier versionné (dépôt public), retenu sous la forme d'un fichier présent sur le serveur seul, dans un dossier à
  part tenu par les administrateurs. **DEB-Q299**, **DEB-Q300** (« ok pour w3 »).
- Lot W3 (plan-v3 v3.26, §2, §3.4, §3.11, §4) : `FichierSecrets` (pur et coquille), `Program`, messages d'arrêt sans
  « MACHINE » ; tests Web +23 (ESTIMÉS) ; hors dépôt : `Mutations-W3.ps1` (M48 à M50). Chez l'assistant : aucune
  compilation C# ni exécution de PowerShell. Octets : CRLF sans BOM comme les originaux ; script `.ps1` avec BOM.
- `Appliquer-Lot W3` : 1618 tests (estimation tenue), 1 échec : `Program_lit_le_fichier_des_secrets` ; rien de commité.
  `--filter-method` refusé (lanceur natif de xUnit, option `-method`) ; relancé seul : vert ; suite Web entière : 377 sur
  377 : échec intermittent (course entre tests parallèles : variable d'environnement du processus et démarrage d'un
  site). Lot **W3b** (plan-v3 v3.27, §3.4, §3.11) : collection xUnit non parallélisée pour `FichierSecretsTests`, tous les
  fichiers de W3 ; l'étape du serveur devient **W3c**.
- `Appliquer-Lot W3b` : commité, « COUVERTURE CONFORME » ; M48 à M50 3 sur 3. Stabilité : `Errors: 1` au 4e de 5
  passages ; recherche sur 60 passages : erreur au 21e, sortie enregistrée (`W3\erreur-web.txt`, hors dépôt) ; premier
  bloc relevé par l'assistant (pannes d'essai voulues, mot « Exception ») inutile, second (marqueurs de xUnit) :
  nettoyage de `PointsCategorieTests`, `fiches.db` tenu par un autre processus. **DEB-A20**, « maintenant » : lot **W3d**
  (plan-v3 v3.28, §3.4, §3.11, §5) : `MenageEssai` ; nom d'abord choisi (`DossierEssai`) homonyme d'une propriété
  d'`UsineWeb`, changé avant livraison.
- `Appliquer-Lot W3d` : commité, « COUVERTURE CONFORME » ; 60 passages de la suite Web sans erreur ; publication et
  livraison « ok ». Preuve sur l'IIS local guidée pas à pas (fichier, contrôle sans valeurs, `icacls`, variables du pool
  par l'Éditeur de configuration au nœud du serveur, ou `appcmd`) : « tout est ok ». **W3 tenu**, **DEB-A20 close**.
- Demande du développeur : un document Markdown de référence sur la configuration IIS et la sécurité du fichier. Lot W3e
  (plan-v3 v3.29, §2, §3.4, §3.11, §5) : `docs/exploitation-fichier-secrets.md` (aucune valeur réelle), mesures.

## 06/12/2026 — Session `20261206-172036`, lot W3c (chemin du fichier des secrets du serveur)

- Session `20261206-172036` (`Ouvrir-Session`, sans `-AvecHarnais`) : 8 pièces conformes (tailles et SHA-256 de
  `PIECES.txt` ; 294 entrées d'archive, égales aux totaux de `MASQUAGE.txt`, aucune valeur masquée) ; HEAD
  `2c64305a6c64` (W3e), harnais `e7e938ab5b42` (v1.11.0) ; « ÉTAT : conforme » ; `Compter-Tests` (Debug) : 1621, 0 échec.
- Chemin donné par les administrateurs : `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\secrets`, un dossier ;
  `FichierSecrets.Chemin` exige un fichier `.json`. **DEB-Q301** (nom du fichier : `secrets.json`) ; dossier sous
  `SiteRacine` : **DEB-Q302** (servi par IIS ?) ; réponses du développeur : « secrets est le nom du dossier »,
  `secrets.json`, « Non, hors site ».
- Lot W3c (plan-v3 v3.30, §2, §3.4, §3.11, §4) : `appsettings.Development.json` (`Hebergement:FichierSecrets`),
  `ConfigurationEnvironnementsTests.Chemin_du_fichier_des_secrets` (chemin attendu par fichier, 5 cas : 1621 inchangés) ;
  hors dépôt : `Mutations-W3c.ps1` (M51, M52). Chez l'assistant : aucune compilation C# ni exécution de PowerShell.
  Octets : CRLF sans BOM comme les originaux ; script `.ps1` avec BOM.
- `Appliquer-Lot W3c`, `Lancer-Couverture` : « COUVERTURE CONFORME », commité ; `Mutations-W3c.ps1` : « MUTATIONS : 2
  detectee(s) sur 2 » (M51, M52). Déploiement sur le serveur : dans la semaine (développeur).
- Idée du développeur : Serilog pour tracer les connexions ; recommandation : reliquat (V3 fermée, pannes déjà au journal
  Application) ; « on laisse tomber serilog » : **DEB-Q303**. Puis : login Windows du créateur dans la liste, « important
  que les testeurs puissent identifier leurs essais » ; recommandation : V4 ; décision du développeur : dans la V3.
  Constat : Demandeur = agent FICTIF (`X-Agent`), API anonyme (DEB-Q166). Précision du développeur : login consigné en
  base et dans la liste, agents et chefs fictifs gardés pour le flux. **DEB-Q304 à DEB-Q309**, « recommandations ok ».
  Relevé en lisant la route de création : les sondes de T et U créent leurs fiches par `POST api/fiches` ; adaptées en Y1.
- Lot Y0 (plan-v3 v3.31, §1, §2, §4, §9) : documents seuls.

## 06/12/2026 — Session `20261206-182541`, lot Y1 (serveur du chantier Y)

- Ouverture : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 294 entrées d'archive, égales aux totaux de
  `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ; HEAD `29bd5e2359fc` (Y0), « ÉTAT : conforme » ;
  `Compter-Tests` (Debug) : 1621, 0 échec.
- Lot Y1 (plan-v3 v3.32, §2, §9.5) : `EnTete.CreePar`, `Fiche.LoginCreateur`, `CreerBrouillon` avec le login, codec
  (`enTete.creePar`), schéma 4 et migrations 1, 2, 3 → 4, colonne `CreePar` écrite et relue, `ResumeFiche` et `ResumeVue`
  avec `creePar` en dernier, `POST api/fiches` authentifiée ; contrat de la liste (`liste-reference.json`, `lireResumes`) ;
  tests ; comptes ESTIMÉS 1651, Vitest 728 ; hors dépôt : `Mutations-Y1.ps1` (M53 à M61). Mutations du front MF110, MF111
  (2 sur 2). Chez l'assistant : aucune compilation C# ni exécution de PowerShell. Octets : CRLF sans BOM comme les
  originaux ; script `.ps1` avec BOM. Retouche des sondes (`Sonde-Http.ps1`, `-UseDefaultCredentials`) décrite, non
  livrée (fichier non joint).
- `Appliquer-Lot Y1` : tests verts ; `Lancer-Couverture` : « COUVERTURE NON CONFORME », branches 99.88 % ; rien de
  commité. Premier relevé (`Relever-Branches.ps1`) faux : un rapport par projet, sans fusion (338 lignes) ; erreur de
  l'assistant, script remplacé par `Relever-Branches-b.ps1` : 1585 sur 1586, seule `PointsFiches.cs:66`
  (`Identity?.Name`, cas sans identité). Lot Y1b (plan-v3 v3.33, §9.5) : `PointsFiches.LoginDe` pure, +3 tests ; tous les
  fichiers de Y1 ; comptes ESTIMÉS 1654.
- Y1b appliqué : « COUVERTURE CONFORME », commité ; `npm test` 728 sur 728 ; `Mutations-Y1.ps1` : 9 sur 9 (M53 à M61).
  Sondes : `Sonde-Http.ps1` (T1, hors dépôt) reçu, livré corrigé par l'assistant (`UseDefaultCredentials` sur le client
  du site seul, UTF-8 avec BOM) ; la retouche donnée d'abord (`-UseDefaultCredentials` d'`Invoke-RestMethod`) ne
  s'appliquait pas, les sondes passant par un `HttpClient`. Demande du développeur : réclamer le fichier et rendre UNE
  ligne de commande, plutôt que décrire une retouche. Preuve contre `dotnet run` : « SONDE ADAPTEE », `creePar` = login du
  poste. Lot Y1c (plan-v3 v3.34) : documents seuls ; critères 1 et 2 de Y tenus.

## 06/12/2026 — Session `20261206-193725`, lot Y2 (front du chantier Y)

- Ouverture : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 297 entrées d'archive, égales aux totaux de
  `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ; HEAD `cd9c0ce150d6` (Y1c), « ÉTAT : conforme » ;
  `Compter-Tests` (Debug) : 1654 MESURÉS, 0 échec (estimation de Y1b tenue).
- Lot Y2 (plan-v3 v3.35, §2, §9.6) : colonne « Login Windows » après Demandeur (`grille.ts`, `vue.ts`, `PageListe.ts`),
  tri, filtre « contient », « — » en fin, état de l'onglet avec le login ; Vitest 728 → 743 ; mutations MF112 à MF117
  (6 sur 6) ; banc Chromium 12 constats sur 12, témoin d'avant Y2 en échec ; attendus par `replique_y2.py` (hors dépôt).
  Erreurs de l'assistant dans le banc (ordre attendu, agent imité incomplet, comptage), corrigées avant la mesure.
  Chez l'assistant : aucune compilation C# ni exécution de PowerShell (code serveur inchangé). Octets : CRLF sans BOM
  comme les originaux.

## 07/12/2026 — Même session, mesures de Y2 et lot W3g (DEB-A21)

- Y2 appliqué : 1654 tests, couverture 3798/3798 et 1636/1636, commit `2a1e842` ; `npm test` 743 ; « LIVRAISON
  RÉUSSIE » ; copie de la base de l'IIS local relue chez l'assistant (schéma 3, intégrité « ok », 6 fiches).
- 503 au premier tour : adresse du proxy du serveur posée par le développeur dans le fichier des secrets du poste. Sonde
  hors dépôt `Albert\Sonder-Albert.ps1` (non analysée chez l'assistant : installation de PowerShell refusée dans son
  environnement) : « ALBERT DISPONIBLE ». Adresse du poste relevée par `GetSystemWebProxy` (copiée sans affichage) ;
  redémarrage du site par la date de `web.config` ; arrêt et remise à zéro de la base par `app_offline.htm`.
- Critère 4 de Y (Firefox) : points 1, 2, 4, 6, 7 ok ; point 3 tenu par son résultat (statut non capturé) ; point 5 :
  tri stable sur cinq logins identiques, pris d'abord pour un défaut par le développeur ; deux logins : sur le serveur ;
  point 8 : `PUT …/champs/application` en 405.0, réponse HTML d'IIS : **DEB-A21**, « recommandation : ok » (maintenant).
  Constat de l'assistant d'abord inexact : le 405 attribué à un rejet de proposition (c'était « Enregistrer »).
- Proposée : **DEB-Q310** (déploiement sur le serveur par la CI/CD), sans réponse.
- Lot W3g (plan-v3 v3.36, §3.12, §5, §9.6) : `web.config` du site sans WebDAV, `AnalysePublication.RetireWebDav`, +18
  tests (1672 ESTIMÉS) ; réplique `replique_w3g.py` 0 écart sur 18 ; hors dépôt : `Mutations-W3g.ps1` (M62 à M64). Chez
  l'assistant : aucune compilation C# ni exécution de PowerShell. Octets : CRLF sans BOM comme les originaux ; script
  `.ps1` avec BOM.

## 07/12/2026 — Même session, mesures de W3g, lot W3h

- W3g appliqué, couverture conforme, commité (`8b522a5`) ; M62 à M64 : 3 sur 3. `Publier-Branche -Confirmer` en échec
  dans l'entreprise (code 128, `github.com` non résolu sans proxy) ; `git push origin main` : ok. Livré : 1672 MESURÉS.
- 405 persistant après la livraison. Sondes `PUT` sur une fiche inexistante : deux premières lignes de l'assistant sans
  résultat (flux déjà lu par `Invoke-WebRequest`, corps dans `ErrorDetails`), puis module relevé : `WebDAVModule`. Date
  du `web.config` servi changée : sans effet ; date du `web.config` de la version précédente : 404 du site. Firefox :
  `PUT` en 200. DEB-A21 close.
- Lot W3h (plan-v3 v3.37, §2, §3.4, §3.12, §5) : documents seuls ; leçons (k) à (m) au prompt de reprise §2 ; décision
  DEB-Q295 à DEB-Q297 condensée au §3 du prompt (taille).

## 07/12/2026 — Session `20261207-193520`, lots W3i à W3k constatés, lot W3l

- Pièces : 8 sur 8, tailles et SHA-256 conformes à `PIECES.txt` ; archive 301 entrées (`MASQUAGE.txt`), commit
  `cd06c51a3f97` ; 1672 tests mesurés (606, 227, 395, 387, 57), 0 échec.
- Constaté à HEAD, absent du prompt de reprise et de cet historique (documents restés à W3h) : W3i (pipelines
  `ExpressionBesoin/pipelines/build.yml`, `release.yml`, squelettes) ; W3j (DEB-Q310 actée ; DEB-Q311, base du serveur
  dans `appsettings.Development.json`, attendu de `ConfigurationEnvironnementsTests`) ; W3k
  (`docs/deploiement-serveur-Demonstrateur.md`, placé à la main et commité hors lot selon son en-tête). Commits,
  sorties d'`Appliquer-Lot`, couverture et mutations de ces lots : non transmis à cette session. Compte inchangé (1672),
  cohérent avec W3j (une valeur attendue changée, aucun test ajouté).
- Réponse du développeur : « ok pour w3i », lue comme l'accord au lot proposé W3l, avec la demande d'un exemple de build
  et de release aux variables fictives.
- Lot W3l (plan-v3 v3.38, §3.4) : documents seuls. `docs/exemple-pipelines-Demonstrateur.md` (objets et variables à
  créer dans Azure DevOps, run de build et release fictifs, échecs attendus, quatre points à observer au premier
  passage) ; prompt de reprise (ÉTAT, §0, §1, §3 : DEB-Q310, DEB-Q311 ; DEB-Q285 à DEB-Q293 condensées en une ligne pour
  la taille). Chez l'assistant : aucune exécution de PowerShell ni d'Azure DevOps ; lignes de journal de l'exemple
  déduites des scripts des deux YAML ; octets CRLF sans BOM comme les autres documents.

## 08/12/2026 — Même session, questions sur les pipelines, lot W3m

- Réponses de l'assistant, sans lot : les YAML restent dans le dépôt, chaque pipeline Azure DevOps pointe sur son fichier
  (« Existing Azure Pipelines YAML file »), le build nommé `Demonstrateur-build` ; `ProxyAgent` ne concerne que l'accès
  de l'agent de build à `api.nuget.org`, distinct du proxy du site (fichier des secrets) ; pool d'agents et pool
  d'applications IIS sont deux notions distinctes.
- Développeur : l'agent de build joint `api.nuget.org` sans proxy (`ProxyAgent` non définie) ; pools d'agents existants
  `legacy` et `netcore`, celui du .NET : `netcore`.
- Lot W3m (plan-v3 v3.39, §3.4), bâti sur W3l (commande conditionnée à W3l à HEAD) : `build.yml`, défaut de
  `poolAgents` = `netcore` ; exemple des pipelines et prompt de reprise alignés. Chez l'assistant : YAML relu par un
  analyseur YAML, aucune exécution d'Azure DevOps ; octets CRLF sans BOM.

## 08/12/2026 — Même session, premier build refusé, lot W3n

- Premier build sur Azure DevOps : refusé à l'analyse du YAML, « /ExpressionBesoin/pipelines/build.yml (Ligne : 33,
  Colonne : 9): Une expression de modèle n'est pas autorisée dans ce contexte » : `name: ${{ parameters.poolAgents }}`
  du `pool`. Valide sur Azure DevOps Services : le refus désigne un serveur Azure DevOps sans paramètres d'exécution à
  la racine. Quatre expressions de ce type dans les deux YAML (deux par fichier).
- Lot W3n (plan-v3 v3.40, §3.4, §4), bâti sur W3m : expressions et paramètres retirés ; pool `netcore` et environnement
  `Demonstrateur-dev` écrits ; compte de tests par la variable `TestsAttendus`, délai de `api/sante` par `DelaiSante`
  (60 par défaut), valeurs non entières refusées ; exemple des pipelines aligné. Posée : DEB-Q312 (version du serveur ;
  la release suppose Azure DevOps Server 2020 ou plus). Chez l'assistant : YAML relu par un analyseur, aucune
  expression `${{` restante ; aucune exécution de PowerShell ni d'Azure DevOps ; octets CRLF sans BOM.

## 08/12/2026 — Même session, build sans SDK, lot W3o

- Build suivant (W3n) : modèle accepté (critère de W3n tenu) ; échec à l'étape des prérequis : `dotnet --version` refusé,
  « Requested SDK version: 10.0.403 », liste « Installed SDKs: » VIDE ; message du script « dotnet introuvable » (DEB-A22).
  Lecture du développeur d'abord « l'agent est en 10.0.403 », corrigée par l'assistant. Poste : SDK 10.0.403 et 11.0.100.
  Question DEB-Q313 posée (A : installer 10.0.403 sur l'agent ; B : 10.0.404 partout ; C : `latestPatch`), recommandation A.
- Pipelines classiques d'un autre projet sur le même pool : tâches `DotNetCoreCLI` sans installation de SDK : hypothèse
  « `UseDotNet@2` » de l'assistant RETIRÉE. Journal « Initialiser le travail » : l'agent s'exécute derrière un proxy
  (noms internes non versionnés) : conclusion « pas de proxy pour le build » du même jour RETIRÉE (DEB-A23).
- Lot W3o (plan-v3 v3.41, §3.4, §4, §5), « ok W3o », bâti sur W3n : `build.yml` seul pour le code ; diagnostic du SDK
  (DEB-A22) ; proxy de l'agent par `Agent.ProxyUrl` pour la restauration et la publication, `ProxyAgent` retirée
  (DEB-A23) ; exemple des pipelines aligné ; prompt : décisions DEB-Q256 à DEB-Q270 condensées (taille). Chez
  l'assistant : YAML relu par un analyseur ; PowerShell NON analysé (aucun moteur disponible) ; non vérifié : proxy à
  authentification (identifiants de l'agent non transmis : un 407 le dirait) ; octets CRLF sans BOM.

## 08/12/2026 — Même session, mesure de W3o, lot W3p

- Build de W3o : prérequis en échec, cette fois avec le diagnostic (DEB-A22 mesurée, close) : agent et machine de build
  de l'entreprise (noms non versionnés), processus 64 bits, un seul `dotnet` (`C:\Program Files\dotnet`), SDK 3.1.426,
  6.0.136, 6.0.203, 8.0.206, 8.0.428, 10.0.302, 10.0.404 ; 10.0.403 absent. Lecture de l'assistant au run précédent
  (« aucun SDK », liste vide) RETIRÉE : le développeur avait raison (10.0.404). DEB-A23 non encore mesurée (arrêt avant la
  restauration).
- DEB-Q313 tranchée : **B** (le développeur ne touche pas à l'agent ; 10.0.404 sur le poste). Révise DEB-Q47 sur la
  version seule ; `rollForward: disable` et garde `VerifierSdk` maintenus.
- Lot W3p (plan-v3 v3.42) : `global.json`, `Directory.Build.props` (`SdkAttendu`), `build.yml` en 10.0.404 ;
  `docs/deploiement-serveur-Demonstrateur.md` §2.2, exemple des pipelines, prompt alignés. `SdkTests` inchangé (il
  compare déjà la garde à `global.json`) : 1672 tests attendus. Évolution notée, hors lot : un test qui compare aussi
  `SdkAttendu` de `build.yml` à `global.json` (trois endroits pour une version). Chez l'assistant : aucune compilation
  C# ; octets CRLF sans BOM comme les originaux.

## 08/12/2026 — Même session, mesure de W3p, lot W3q

- Build de W3p : SDK accepté (10.0.404) ; prérequis en échec sur Node : « Node v24.13.0, 26.x attendu ». DEB-A23 pas encore
  mesurée (arrêt avant la restauration).
- DEB-Q314 posée (B : tout en Node 24 ; C : 24 ou 26), recommandation C (l'installeur de Node remplace la version du
  poste) ; réponse du développeur : **C**. Vite 8 et Vitest 5.0.3 acceptent Node 24 (notes de version publiées).
- Lot W3q (plan-v3 v3.43) : `engines` `^24.13.0 || ^26.13.0` dans `package.json` et à la racine de `package-lock.json` ;
  `build.yml` : variable `NodeMajeurs` (24|26) ; document de déploiement §2.3, exemple, prompt alignés. Chez
  l'assistant : JSON et YAML relus par un analyseur ; aucune exécution de Node, de PowerShell ni de Vitest ; octets CRLF
  sans BOM comme les originaux.

## 08/12/2026 — Même session, Vitest en échec au build, lot W3r

- Build après W3q : Vitest 742 sur 743, deux exécutions sur deux : délai de 5 s dépassé par le premier chargement
  dynamique de `tests/maquettes.test.ts` (« partagee ») ; le second (« etapes ») en 320 ms ; « 21 workers spawned,
  ~6.88 s / ~7.17 s startup each ». DEB-A24 proposée (recommandation : maintenant) ; seconde exécution identique, lot livré.
  Machine de la sortie et lignes des étapes précédentes (restauration, tests .NET) demandées, non encore reçues :
  DEB-A23 reste à mesurer.
- Lot W3r (plan-v3 v3.44, §3.4, §5) : délai explicite de 30 000 ms sur ce seul `it.each` (dernier argument), commentaire
  de raison ; compte inchangé (743). Prompt condensé (bloc ÉTAT des pipelines). Chez l'assistant : syntaxe TypeScript
  analysée (`transpileModule`, contrôle mis en échec d'abord) ; types et Vitest NON vérifiés (`node_modules` absent) ; octets CRLF sans BOM comme les originaux (test et
  documents).

## 08/12/2026 — Même session, artefact refusé, lot W3s

- Build après W3r : arrêt à l'étape « Artefact site » : « La tâche d'artefact de pipeline n'est pas prise en charge
  localement. Utilisez la tâche d'artefact de build à la place. » Les étapes précédentes, enchaînées et arrêtées au
  premier échec, ont donc passé : prérequis, restauration (DEB-A23), compilation (`vite build` sous Node 24), tests .NET,
  Vitest (DEB-A24), publication, contrôle de l'artefact ; lignes exactes demandées pour W3f.
- Documentation Microsoft : `PublishPipelineArtifact` n'existe que sur Azure DevOps Services ; sur Azure DevOps Server,
  `PublishBuildArtifacts`. Même limite pour le téléchargement : `release.yml` (`download: build`) à adapter.
- Lot W3s (plan-v3 v3.45) : deux tâches `PublishBuildArtifacts@1` (`site`, `livraison`, conteneur du serveur). Chez
  l'assistant : YAML relu par un analyseur ; octets CRLF sans BOM.

## 12/12/2026 — Session 20261212-153246, clôture de W et de Y sur le serveur, lot W3f

- Ouverture : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 302 entrées d'archive, égales aux totaux de
  `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ; HEAD `9980f3cbfdb9`, « ÉTAT : conforme »,
  0 commit à publier, sauvegarde sur HEAD ; `Compter-Tests` (Debug) : Domain 606, Application 227, Infrastructure 395,
  Web 387, Architecture 57 : **1672 MESURÉS**, 0 échec.
- Demande du développeur : temps de réponse d'Albert à chaque envoi de message. Idée nouvelle, V3 fermée (DEB-Q256) :
  DEB-Q315 à DEB-Q318 POSÉES (chantier Z, mesure, contrat, affichage), en attente. Constat dans le code : `fin − debut`
  des deux échanges stockés par `ServiceFiches.EnvoyerMessage` donne déjà la durée du tour (classement compris).
- Développeur : site publié sur le serveur et fonctionnel ; « tous ces tests ont été validés par la publication, la
  création de plusieurs demandes ». Sonde hors dépôt `W3\Controler-Serveur-W3f.ps1` livrée avant cette réponse (lecture
  seule : `api/sante`, URL du fichier des secrets et de la base, `PUT` sur une fiche inexistante), non lancée ; chez
  l'assistant : octets contrôlés (BOM, CRLF, équilibre ; contrôle mis en échec une fois), aucune analyse PowerShell
  (installation refusée dans son environnement).
- Lot W3f (plan-v3 v3.46) : DEB-Q319 (clôture sur déclaration, points non mesurés listés) ; **W clos** (§3.13) ; **Y clos**
  (§9.7, Y3 porté par W3f) ; DEB-A23, DEB-A24 closes (build de W3s) ; prompt de reprise condensé. Documents seuls ;
  octets CRLF sans BOM comme les originaux. Reste à la V3 : U5.

## 12/12/2026 — Session 20261212-154754, ouverture du chantier Z, lot Z0

- Ouverture : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 302 entrées d'archive, égales aux totaux de
  `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ; HEAD `e379ed354ddf` (W3f), 0 commit à
  publier ; « ÉTAT : 1 point(s) d'ATTENTION » : sauvegarde d'il y a un jour, HEAD `9980f3cbfdb9`, W3f non sauvegardé ;
  `Compter-Tests` (Debug) : Domain 606, Application 227, Infrastructure 395, Web 387, Architecture 57 : **1672
  MESURÉS**, 0 échec.
- Constat relu dans le code de HEAD : `debut` relevé avant le classement, `fin` après la réponse
  (`ServiceFiches.EnvoyerMessage`), tous deux stockés en ticks UTC dans `Echanges.Le` ; `TourDialogue` sans durée ;
  bulle rendue par `PageParties.rendreConversation`, notes au style `small text-body-secondary`.
- Développeur : « il faut indiquer le temps que met Albert api pour répondre soit consigné dans la carte réponse,
  recommandations ok ». DEB-Q315 à DEB-Q318 tranchées telles que recommandées ; la « carte réponse » est la bulle de
  l'assistant (DEB-Q318).
- Lot Z0 (plan-v3 v3.47) : chantier **Z** ouvert (§2, §10 : constat, principe, critère, lots Z0 à Z2) ; précisions
  écrites à l'ouverture : millisecondes tronquées, `null` pour une réponse orpheline ou un écart négatif, arrondi de
  l'affichage au dixième le plus proche, aucun seuil. Documents seuls ; octets CRLF sans BOM comme les originaux.

## 12/12/2026 — Session 20261212-160530, code du chantier Z, lot Z1

- Ouverture : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 302 entrées d'archive, égales aux totaux de
  `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ; HEAD `c4d081b22579` (Z0) ; « ÉTAT : 1
  point(s) d'ATTENTION » : sauvegarde sur `e379ed354ddf`, Z0 non sauvegardé ; `Compter-Tests` (Debug) : **1672
  MESURÉS**, 0 échec.
- Lot Z1 (plan-v3 v3.48, §10.5) : `DureesTour` (Application, PURE) ; `TourDialogue.DureeMs`, `EchangeVue.DureeMs`,
  `TourVue.DureeMs` en dernier ; références partagées ; front : `dureeMs` exigé, `noteDuree`, note dans la bulle. Choix
  de forme : `EchangeVue` sert aussi l'export des cas de sonde, qui reçoit donc `dureeMs` (lu par les sondes qui ne
  relèvent que l'auteur et le texte). Comptes ESTIMÉS : 1698 ; Vitest 774 (mesuré chez l'assistant).
- Chez l'assistant : Vitest 774 sur 774, `tsc -b`, `vite build`, paquets inchangés ; MF118 à MF124 7 sur 7 (une
  première passe au témoin faux, 754 au lieu de 774 : copie jetable sans `Views`, que lit `themeInitial.test.ts` ;
  corrigée, témoin exigé ensuite) ; banc Chromium 12 sur 12 sur les deux maquettes, témoin d'avant Z1 en échec (8 sur
  12) ; un constat du banc d'abord mal écrit (en-tête « Assistant » pris pour une note), corrigé avant la mesure.
  NON vérifié : compilation C#, tests xUnit, `Mutations-Z1.ps1` (aucun SDK .NET ; installation de PowerShell refusée
  dans l'environnement de l'assistant). Octets CRLF sans BOM comme les originaux ; références JSON sans fin de ligne.

## 12/12/2026 — Même session, mesures de Z1, clôture de Z, lot Z2

- Sortie du poste : `Sauvegarder-Depots` (Demonstrateur à `d8dad5ba8812`) ; `Appliquer-Lot Z1` : **1698 MESURÉS**
  (Application 249, Web 391), 0 échec ; couverture 3829/3829, 1642/1642, « COUVERTURE CONFORME » ; commit : « nothing to
  commit » ; `npm test` 774 ; `Mutations-Z1.ps1` : M65 à M72 8 sur 8 ; `Publier-Branche` : à jour ; `Livrer-Executable
  -Confirmer` : « LIVRAISON REFUSÉE (rien n'est fait) », HEAD `d8dad5b` déjà livré (HAR-Q40).
- Lecture de l'assistant, confirmée par `git log` et `api/sante` : Z1 avait déjà été appliqué, commité (`d8dad5b`),
  publié et livré avant cette sortie ; la séquence rejouée a récrit des fichiers identiques. `api/sante` :
  `0.1.0+d8dad5ba8812…`. Accents du message de commit abîmés par l'affichage de `git show` seulement.
- Critère 4 au navigateur : « ok » du développeur pour les quatre points demandés, sans valeur relevée (note comparée à
  la durée de `messages` non chiffrée).
- Lot Z2 (plan-v3 v3.49, §10.6) : mesures, **Z clos** ; prompt de reprise. Documents seuls ; octets CRLF sans BOM comme
  les originaux. Reste à la V3 : U5, puis le contrôle de clôture.

## 16/12/2026 — Constat de sécurité du harnais (OT17), lot HY4

- Constat transmis par le harnais central (prompt du harnais, point 11) : `Verifier-Securite` relève une valeur
  `masquage` sur `Hebergement.FichierSecrets` (`appsettings.Development.json`), seul constat du dépôt ; archive au commit
  `4bb5536be39c`, `MASQUAGE.txt` : « 1 (nom 1) », filet de nom seulement.
- Première réponse du développeur : « site déjà publié, c'est un vrai secret ». Lecture de l'assistant dans l'archive :
  la valeur est le chemin de DEB-Q301, figé par `ConfigurationEnvironnementsTests` et contrôlé par `FichierSecrets.Chemin`
  (une clé arrêterait le site au démarrage). Contrôle proposé avant tout retrait.
- Script hors dépôt `C:\Dev\Sondes\Demonstrateur\OT17\Chercher-Secret-Historique.ps1` (lecture seule ; version b :
  `-FichierSecrets`, valeurs lues sans affichage) : deux premiers lancements sans valeur (invite « Entrée vide pour
  lancer » mal comprise, consigne précisée) ; puis, avec le fichier des secrets du poste : valeurs 1 et 2 (clé d'Albert,
  adresse du proxy) dans 0 commit et 0 fichier suivi ; valeurs 3 et 4, saisies par le développeur, = les chemins du
  fichier des secrets et de la base, dans `appsettings.Development.json` (2 et 1 commits), publiés sur GitHub comme
  voulu (DEB-Q301, DEB-Q311). Verdict « HISTORIQUE EXPOSE » du script : faux positif, il ne distingue pas un chemin d'un
  secret. Chez l'assistant : aucune exécution de PowerShell.
- Lot HY4 (plan-v3 v3.50) : DEB-Q320 ; `securite-exceptions.txt` (une exception `masquage`, commentée) ; racine ajoutée
  à `Lot.Racines` ; prompt de reprise condensé (≤ 30 Ko). Aucun secret à changer. Hors chantier (U5 inchangé), comme
  W3 avant U5. Documents et configuration seuls ; octets CRLF comme les originaux (configuration avec BOM).

## 14/12 au 17/12/2026 — Sondes finales de U (U5, U5b), garde-fou d'incertitude (U6, U6b), lot U6c

- U5 (hors dépôt, 12/12) : sonde de parcours U (DEB-Q324, ex-« DEB-Q320 » du LISEZMOI), MU10 à MU25 ; classement U
  `rapport-classementU-20261212-212305` : nature 60 / 60, catégorie 72 / 75, **critère 2 tenu**. U5b : sonde corrigée (fin
  au résumé) ; Pester 105 / 105 (3.4.0, 4.10.1), 187 / 187 ; mutations 16 / 16.
- Campagne U5b (`057c59e`, `sonde-U5b.db`, 14–15/12) : coupure à la passe 2 (`HttpRequestException`,
  `Sonde-Http.ps1:73`, après des durées en hausse et un 503 `panne.technique`) : VPN du poste ; reprise refusée sur le
  mauvais rapport (budget), puis reprise juste ; résultat 57 / 60, **3 faits inventés (U-I18)**, NON CONFORMES (code 1).
  Fiche retrouvée par recalage des heures de création (intitulé vide en brouillon), dialogue lu par l'API : « Je ne sais
  pas, parfois les courriels arrivent, parfois non. » relevé « bloque = non ». Sorties console reconstituées
  (`sorties-sondes.txt`, deux lacunes) ; dossier `Renvoi-U5b`.
- Décision du développeur (16/12) : « Corriger : un garde-fou pur : ok » (DEB-Q323). U6 (`4bb5536`) : garde au tour de
  la question ; 1745 tests, couverture 100 / 100 ; `Lancer-TestsUnitaires` a d'abord tourné sur des binaires Release
  périmés (606 / 249), recompilés à la main. Mesure : U-I18 encore P4 (l'IA relève de nouveau « bloque = non » au tour de
  la sécurité) ; nouvelle coupure après U-I19.
- U6b (`c014021`) : garde relue sur tout le dialogue ; 1747 tests (Architecture 57), couverture 3928 / 3928, 1683 / 1683.
  VPN désinstallé le 17/12. Campagne `sonde-U6b.db` : `parcoursU-20261217-104021` (interrompu), `-153502` (passes 1–2,
  `-Partielle`), `-185616` (passe 3) : **60 / 60, 0 faux, 0 inventé, CONFORMES** : **critère 3 tenu**.
- Lot U6c (plan-v3 v3.51, §2, §4, §8.5, §8.12) : DEB-Q321 à DEB-Q324 (conflit de numéro avec HY4 tranché par le
  développeur : DEB-Q324 pour l'ex-« DEB-Q320 » de U5) ; prompt de reprise ; documents seuls, octets CRLF sans BOM comme
  les originaux. Reste : critère 5 (`npm test`, publication, sauvegarde), puis le contrôle de clôture de la V3.

## 17/12/2026 — Critère 5 de U, U clos ; contrôle de clôture de la V3, V3 close ; lot U6d

- Critère 5 de U : `Appliquer-Lot U6c` (« 3 fichier(s) écrit(s) et relu(s) à l'octet près », « LOT U6c APPLIQUÉ »),
  commit `7cfd486` ; `npm test` 774 sur 774, 22 fichiers ; `Publier-Branche -Confirmer` : `74dc377..7cfd486` (U6, HY4,
  U6b, U6c) ; `Sauvegarder-Depots` : 4 dépôts `ok`, Demonstrateur à `7cfd4868702b` : **U clos**.
- Contrôle de clôture de la V3 (plan-v3 §6), session `20261217-200053` : 8 pièces conformes (tailles et SHA-256 de
  `PIECES.txt`, 310 entrées d'archive égales aux totaux de `MASQUAGE.txt`, une valeur masquée) ; « ÉTAT : conforme »,
  HEAD `7cfd4868702b`, 0 commit à publier, sauvegarde du jour sur HEAD ; `Compter-Tests` : 1747, 0 échec. Critères 1 à
  4 tenus : **V3 close**, plan-v3 figé (v3.52).
- Lot U6d : plan-v3 (§2, §6, §8.5, §8.12, version figée), prompt de reprise (état après la V3), cette entrée. Documents
  seuls, octets CRLF sans BOM comme les originaux. Aucune V4 décidée.

## 17/12/2026 — Ouverture de la V4, chantier K repris ; sonde K4 (hors dépôt) ; lot K4

- Note de passation de fin de session (17/12, hors dépôt) : DEB-Q325 (V4, plan-v4), DEB-Q326 (K repris, lots K4 et
  suivants), DEB-Q327 (quota et saturation d'Albert), DEB-Q328 (tours hors périmètre répétés, après K), numéros proposés.
- Session `20261217-224911` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 310 entrées d'archive, égales aux
  totaux de `MASQUAGE.txt`, une valeur masquée) ; HEAD `932d1d5` (U6d), « ÉTAT : conforme » ; `Compter-Tests` : 1747,
  0 échec.
- Sonde K4 (hors dépôt, `C:\Dev\Sondes\Demonstrateur\K4\`, lecture seule) : Pester 33 sur 33 sous 4.10.1 et 3.4.0 ;
  mesure à 22:10 UTC (`sonde-quota-20261217-221009.json`) : deux appels à `gemma-4-31b-it` en 200, six en-têtes
  `x-ratelimit-*` de la minute (25 requêtes, 128 000 tokens), `reset` en durée Go (`1m0s`, `54s`), `/v1/limits` non
  compté (rpm, rpd 500 reste 328, tpm, tpd), 1 requête et 19 tokens par appel. Premier `/v1/limits` en 28,5 s
  (détection du proxy de la sonde). Détail : plan-v4 §3.2. Non exécuté chez l'assistant : PowerShell (installation
  refusée dans son environnement) ; forme du reset vérifiée par réplique Python.
- DEB-Q329 à DEB-Q332 POSÉES après la sonde, « recommandations ok » (17/12/2026) : reste du jour par `GET api/quota`
  (`/v1/limits`, cache 60 s), alerte sous 10 %, 503 saturé comme DEB-Q87, heure de Paris jamais fausse.
- Lot K4 (documents seuls) : `specifications/plan-v4.md` (v4.0, créé), `harnais.config.psd1` (`Session.Documents` :
  plan-v4), prompt de reprise, cette entrée ; octets CRLF sans BOM comme les originaux (BOM gardé pour le `.psd1`).

## 17/12/2026 — Lot K5 (serveur du chantier K : quota et saturation d'Albert)

- Session `20261217-231919` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 311 entrées d'archive, égales aux
  totaux de `MASQUAGE.txt`, une valeur masquée) ; HEAD `3579156637a7` (K4), « ÉTAT : conforme » ; `Compter-Tests` :
  1747, 0 échec.
- Forme du corps de `GET /v1/limits` absente des pièces (rapport de la sonde K4 hors dépôt, non joint) : prise à
  l'OpenAPI publiée d'Albert (`LimitsResponse` : `data[].model`, `limits[]` `type`, `value`, `remaining`), cohérente
  avec les nombres de la sonde (DEB-Q336, posée).
- Lot K5 (plan-v4 §3.6) : Infrastructure/IA `DureeGo`, `EnTetesQuota`, `LimiteDebit` (classement des échecs, nouvel essai
  du 503 saturé, panne dans la chaîne des causes ; `NouvelEssai(corps, Retry-After)` remplacé par
  `NouvelEssai(EchecAlbert)`, table de DEB-Q87 rejouée telle quelle), `PanneAlbert`, `GestionnaireLimiteDebit` (lève la
  panne typée ; un 429 sans nouvel essai n'est plus rendu au client), `LimitesAlbert`, `QuotaAlbert` ; Web
  `MessagesPanne`, `PointsQuota`, `CompositionQuota`, `FiltrerPannes` (`PointsFiches`), `Program` (deux lignes) ;
  contrats `quota-reference.json`, `panne-quota-reference.json`. Tests : 7 fichiers nouveaux, 3 refaits
  (`LimiteDebitTests`, `GestionnaireLimiteDebitTests` : les 429 sans nouvel essai attendent désormais la panne typée) ;
  +194 ESTIMÉS (Infrastructure 550, Web 430 ; total 1941). DEB-Q333 à DEB-Q336 POSÉES (corps de toute réponse 503 à
  quatre champs ; classement dans le maillon, 503 « too busy » sans `Retry-After` attendu 2 s ; `api/quota` et son état
  `sansQuota` ; forme de `/v1/limits`).
- Vérifié chez l'assistant : attendus recalculés par `replique_k5.py` (hors dépôt ; durées Go, instants, heures de Paris
  par `zoneinfo`, seuils), contrôle mis en échec une fois ; syntaxe des 23 fichiers C# par tree-sitter (témoin fautif
  rejeté) ; 22 textes de mutation présents une fois chacun. NON vérifié : compilation C#, tests xUnit, couverture,
  mutations (aucun SDK .NET) ; analyse de `Mutations-K5.ps1` (installation de PowerShell refusée).
- Hors dépôt : `C:\Dev\Sondes\Demonstrateur\K5\Mutations-K5.ps1` (M73 à M94 : durée Go, fenêtre, remise à zéro,
  407, quota du jour, saturation, priorité du jour, délai dépassé, panne typée, exception réseau, `/v1/limits`, seuil,
  cache, arrondi de l'heure et du délai, fuseau, `FiltrerPannes`, alerte, composition).
- `Appliquer-Lot K5` (18/12/2026) : 28 fichiers écrits, compilation Release verte ; tests 1941 MESURÉS (Infrastructure
  550, Web 430), 1 échec : `LimitesAlbertTests.Corps_illisible_valeur_inconnue`, cas `"value":"500"` lu 500 (les
  options `JsonSerializerDefaults.Web` lisent les nombres écrits en texte). Défaut du code du lot, non commité. Lot K5b
  (K5 complet relivré sous un nouveau nom) : `LimitesAlbert` lit les nombres en mode `Strict` ; le test existant devient
  le test de non-régression.
- `Appliquer-Lot K5b` (18/12/2026) : 1941 tests, 0 échec ; « COUVERTURE CONFORME » mais lignes 4213/4213, branches
  1834/1835 (99,95 %, cliquet de 0,1 point) : critère « 100 / 100 » non tenu ; commité `a74e8ef`. `Mutations-K5.ps1` :
  témoins verts, « 22 detectee(s) sur 22 » (M73 à M94).
- Lot K5c : branche supposée non couverte, `LimiteDebit.RemiseDuJour` (comparaison levée `instant > remise` sur
  `DateTimeOffset?` : son cas « remise nulle » est inatteignable après `remise is null`) réécrite sans nullable
  (`remise is not { } retenue || instant > retenue`), comportement inchangé ; M81 de `Mutations-K5.ps1` suit le texte.

## 18/12/2026 — Lot K6 (front du chantier K : reste du jour, alerte, messages des pannes)

- Session `20261218-112851` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 330 entrées d'archive, égales aux
  totaux de `MASQUAGE.txt`, une valeur masquée) ; HEAD `dcf0449` (K5c) ; 2 commits à publier (K5b, K5c) ;
  `Compter-Tests` : 1941, 0 échec. `Lancer-Couverture` relancé à la demande de l'assistant : « COUVERTURE CONFORME »,
  comptes non transmis (à relever au critère 5, K7).
- « Recommandation ok » (18/12/2026) : DEB-Q333 à DEB-Q336 (K5) acceptées ; DEB-Q337 (quota relu après chaque tour
  seulement, ni dictée ni minuterie) et DEB-Q338 (échec de lecture → « indisponible », jamais une erreur de page).
- Lot K6 (plan-v4 §3.7) : `core/contrats.ts` (`QuotaVue`, `lireQuota` strict), `core/api.ts` (`quota()`),
  `features/dialogue/quota.ts` (nouveau, pur), `etat.ts` (champ et événement `quota`), `PageParties.ts` (bandeau
  `role="status"` sous la zone de message, pastille « Quota bas »), `PageDialogue.ts` (lecture au chargement et après
  chaque tour, bandeau rempli sur place, focus gardé) ; `tests/quota.test.ts` (nouveau). Messages des pannes : déjà
  affichés tels que reçus (DEB-Q333), figés par Vitest. `package.json`, `package-lock.json` et serveur inchangés.
- Vérifié chez l'assistant (réplique de `ClientApp`, Node 22, dépendances du lock) : `tsc -b` vert ; Vitest 774 au témoin,
  836 après (+62) ; couverture des modules touchés 100 / 100 (seule branche manquante : `grille.ts`, antérieure) ;
  attendus par `replique_k6.py` (hors dépôt) ; mutations MF125 à MF143, 19 détectées sur 19 (`mutations_k6.py`, copie
  jetable, témoin vert) ; banc Chromium (`banc_k6.py`, build servi sous `/Demonstrateur/`, API imitée) : 6 cas sur 6,
  témoin du build d'avant le lot 0 sur 6. Fichiers rendus en CRLF sans BOM comme les originaux. NON vérifié : compilation
  C# et cibles MSBuild (`ViteBuild`), Node 26 du poste, Edge et l'IIS local (critère 4).
- Numéros pris : DEB-Q337, DEB-Q338 ; mutations MF125 à MF143.

## 18/12/2026 — Mesures de K6, critère 4 sur l'IIS local, lot K7 (clôture de K)

- `Appliquer-Lot K6` : 10 fichiers, compilation Release (`ViteBuild`), 1941 tests, 0 échec ; `Lancer-Couverture` : lignes
  4213/4213, branches 1833/1833 (100 / 100, K5c compris) ; commit `ea26cc3`. `npm test` au poste : 23 fichiers, 836
  tests. `Livrer-Executable` refusé d'abord (3 commits à publier, HAR-Q39), puis `Publier-Branche -Confirmer`
  (`3579156..ea26cc3`), aperçu, `-Confirmer` : « LIVRAISON RÉUSSIE », `0.1.0+ea26cc3…`. `Sauvegarder-Depots` : HEAD
  `ea26cc3` sauvegardé.
- `Ouvrir-Session` refusée (« Harnais : arbre propre : non (15 fichier(s)) ») : lot OT19b du harnais appliqué, non
  commité (d'où « v1.16.0 » affiché au HEAD `a2b15fb53890`) ; commité ensuite dans sa session (`4753612`, 1580 tests
  Pester). DEB-Q339 tranchée : une session par dépôt.
- Au navigateur : `api/quota` « indisponible » sur 5080 puis sur l'IIS. Hypothèse de l'assistant (première lecture trop
  lente) FAUSSE, retirée : journal Application, « Quota d'Albert illisible », `HttpRequestException`, hôte du proxy
  inconnu (IIS en `Development`, proxy explicite, hors de l'entreprise). En cherchant, DEB-A26 relevée dans le code de K5
  (corps illisible de `/v1/limits` non journalisé), plus tard. DEB-Q340 : contournement d'Albert dans le fichier des
  secrets du poste (proposé d'abord en variable du pool, abandonné : élévation), ligne ajoutée par le développeur après un
  contrôle qui l'a trouvée absente ; `web.config` redaté ; `api/quota` → `ok` (322 sur 500).
- Critère 4 (Edge, IIS local, page Dialogue, VPN coupé) : `quota` 200 au chargement (2,49 s), après le tour 1 (292 ms,
  322 → 320) et après le tour 2 (8 ms, lecture gardée 60 s) ; aucun 404 ni erreur du site. DEB-Q336 confirmée.
- Lot K7 (documents seuls) : plan-v4 v4.3 (§2, §3.5, §3.8 : mesures et **K clos** ; DEB-Q339, DEB-Q340 ; DEB-A26),
  `docs/exploitation-fichier-secrets.md` (§9 : IIS local hors de l'entreprise), prompt de reprise, cette entrée ; octets
  CRLF sans BOM comme les originaux. Numéros pris : DEB-Q339, DEB-Q340, DEB-A26.

## 18/12/2026 — Ouverture de session, lot HP0 (ouverture du chantier HP), sonde HP0 hors dépôt

- Session `20261218-223933` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 332 entrées d'archive, égales aux
  totaux de `MASQUAGE.txt`, une valeur masquée) ; HEAD `0a478a3db484` (K7), arbre propre, 0 commit à publier, harnais
  v1.16.0 (`ed1a5677904e`). `Compter-Tests` : **1949**, 0 échec (Domain 648, Application 256, Infrastructure 558, Web
  430, Architecture 57). Écart : 1941 annoncés après K6 (Infrastructure 550), K7 de documents seuls ; +8 non expliqué
  dans l'archive (sans historique git) ; à rapprocher par `git log --oneline ea26cc3..HEAD` et
  `git diff --stat ea26cc3..HEAD -- '*.cs'` avant toute hypothèse (règles §8).
- Lecture du code de `0a478a3` (plan-v4 §7.1) : `horsPerimetre` non stocké (`Echanges` : auteur, texte, instant ;
  `etat.ts` : connu pour le tour joué seulement) ; précédent de K pour relire l'historique par phrase fixe
  (`EchecsClassement`, `AttendReponse`) ; les arrêts du triage stockent déjà `Dialogue.HorsPerimetre` ; aucun statut
  d'abandon. Lecture littérale de DEB-Q328 (réponse fixe comptée hors périmètre) : fiche bloquée → règle du disjoncteur.
- « Recommandations ok » (18/12/2026) : DEB-Q341 (lettre HP), DEB-Q342 (marque en tête du message enregistré), DEB-Q343
  (disjoncteur, précise DEB-Q328), DEB-Q344 (seuil mesuré : rapports de U, puis sonde HP0), DEB-Q345 (texte de la
  réponse fixe).
- Sonde HP0 livrée hors dépôt (`C:\Dev\Sondes\Demonstrateur\HP0\`, plan-v4 §7.3) : coquille
  `Sonder-HorsPerimetre.ps1`, module pur `Sonde-HP0.psm1`, `Sonde-HP0.Tests.ps1`, `parcours-HP0.json` (11 parcours),
  `LISEZMOI-HP0.md`. Vérifié chez l'assistant (PowerShell 7.4.6, Linux) : 51 tests sur 51 sous Pester 4.10.1 et 3.4.0 ;
  attendus par `replique_hp0.py` (hors dépôt) ; mutations MH1 à MH8, 8 détectées sur 8, témoin vert ; coquille jouée
  contre une fausse API (aperçu sans POST, profil scénarisé refusé, 132 tours, accents à l'octet, `panne.quota` → arrêt,
  `panne.saturation` → parcours interrompu). Deux écarts trouvés par cet essai et corrigés avant livraison :
  PowerShell 7 exige `AllowUnencryptedAuthentication` pour l'identité Windows en `http` (ajouté à partir de la
  version 7 seulement) ; natures passées « a,b » en une chaîne (découpées). NON vérifié : Windows PowerShell 5.1,
  authentification Windows réelle, site du poste, Albert.
- Lot HP0 (documents seuls) : plan-v4 v4.4 (§2, §4 : DEB-Q341 à DEB-Q345 ; §7 réécrit : constat, principe, mesure,
  critère, lots HP0 à HP3), prompt de reprise (30 127 octets ; §2 point 2 condensé), cette entrée ; octets CRLF sans BOM
  comme les originaux. Numéros pris : DEB-Q341 à DEB-Q345 ; mutations MH1 à MH8.

## 18/12/2026 — HP0 appliqué, mesures des sondes HP0 et HP0b, lot HP1 (seuil 2, K6b inscrit)

- `Appliquer-Lot HP0` : 3 fichiers écrits et relus, aucune vérification (lot hors solution) ; commit `5e5c684`.
- **Correction de l'entrée précédente** (« +8 non expliqué ») : `git log --oneline ea26cc3..HEAD` montre `3df719c K6b`
  (« quota d'Albert au délai du profil, échec gardé 10 s, corps illisible journalisé »), absent de tous les documents ;
  `git diff --stat` : `LimitesAlbert.cs`, `QuotaAlbert.cs` et leurs tests (89 lignes ajoutées, 31 retirées). Ses
  numéros (code et message de commit) : DEB-Q339, DEB-Q340, DEB-Q341, DEB-A25, déjà donnés par K7 et HP0 à d'autres
  objets. DEB-Q346 (« recommandations ok ») : les documents font foi ; K6b → DEB-Q347 à DEB-Q349, DEB-A25 gardée (close),
  DEB-A26 close (traitée par K6b) ; commentaires du code au lot HP2. Aucun document de K6b reçu : contenu lu dans le code.
- Sonde HP0 (`sonde-hp0-20261218-231925.json`, 5 hors périmètre et 1 mixte, 3 passes) : 64 tours, 58 répondus, 6 en 503
  au code « inconnu » ; 48 tours hors périmètre signalés sur 52 ; congé 1, 2, 2 ; 59 requêtes. Rapports de U : aucun ne
  garde `horsPerimetre` par tour. Journal Application (23:19 à 23:45) : erreurs de `PointsFiches` et deux
  avertissements du classifieur ; premières lignes seulement (en-têtes), cause non lue.
- Défauts de la sonde HP0 vus à la mesure, corrigés par HP0b (hors dépôt) : corps des 503 perdu (Windows PowerShell
  5.1 : `ErrorDetails` vide, contrairement à l'annexe des règles ; leçon (n) à verser au harnais) ; quota de la MINUTE
  traité comme celui du jour (arrêt de toute la sonde). HP0b : corps relu sur le flux, attente puis même message pour la
  minute ou la saturation, pause de 2 s, verdict à deux lectures ; 65 tests sur 65 (Pester 4.10.1 et 3.4.0 chez
  l'assistant et 4.10.1 au poste) ; mutations MH9 à MH16 détectées (MH12 a d'abord survécu : cas « quota du jour avec
  délai » ajouté) ; fausse API : quota de la minute, corps vide, quota du jour.
- Sonde HP0b (`sonde-hp0-20261218-233835.json`, 5 légitimes, 3 passes) : 51 tours, 47 répondus, **0 signalé**, 4 en 503
  `panne.reseau` (corps lus sur le flux) ; 11 parcours complets, suite max 0 ; 61 requêtes ; durée médiane 11,4 s.
  Verdict : DEB-Q344 « incomplet » (aucun N, congé à 1) ; sans coupure à tort : 2.
- « Recommandations ok » (18/12/2026) : DEB-Q346 et DEB-Q350 (seuil = plus petit N qu'aucun légitime n'atteint,
  révise DEB-Q344) → **seuil 2**. DEB-A27 ouverte (10 tours sur 115 en 503, cause à lire), maintenant ou plus tard posé.
- Lot HP1 (documents seuls) : plan-v4 v4.5 (§2, §3.9 K6b, §4 DEB-Q346 à DEB-Q350, §5 DEB-A25 à DEB-A27, §7.3, §7.4,
  §7.5, §7.6 mesures), prompt de reprise (30 302 octets ; ligne DEB-Q279 à DEB-Q284 condensée), cette entrée ; CRLF sans
  BOM. Numéros pris : DEB-Q346 à DEB-Q350, DEB-A27 ; mutations MH9 à MH16.

## 19/12/2026 — Session d'ouverture de HP2, HP1 appliqué, lot HP2 (code du chantier HP)

- Session `20261218-234418` ouverte AVEC `-AvecHarnais` (11 pièces, suites Pester 4 et 3 du harnais : 1580 tests
  chacune, durée jugée « très longue ») ; pièces conformes (tailles et SHA-256 de `PIECES.txt`, 332 entrées d'archive) ;
  HEAD `5e5c684` (HP0) : HP1 non encore appliqué. Rappel : sans `-AvecHarnais` (DEB-Q339) ; HAR-Q48 en attente au harnais.
- `Appliquer-Lot HP1` : 3 fichiers, commit `0d3ee7a` ; `Publier-Branche -Confirmer` (`0a478a3..0d3ee7a`) ;
  `Sauvegarder-Depots -Depot Demonstrateur` : HEAD `0d3ee7a` sauvegardé.
- Lot HP2 (plan-v4 §7.7) : `ToursHorsPerimetre` (Domaine, nouveau), `Dialogue.MarquerHorsPerimetre`,
  `DecisionsFiches.Disjoncter` et `NotesDuPlusRecent`, disjoncteur branché dans `ServiceFiches.EnvoyerMessage` avant le
  classifieur ; tests `ToursHorsPerimetreTests`, `DisjoncteurTests` (nouveaux), `DialogueTests`, `DecisionsFichesTests`,
  `IncidentTourTests` (attendus du message hors périmètre marqué) ; commentaires de K6b renumérotés (DEB-Q346).
  Vérifié chez l'assistant : syntaxe C# (tree-sitter, contrôle mis en échec une fois), attendus par `replique_hp2.py`,
  octets CRLF sans BOM comme les originaux ; `Mutations-HP2.ps1` en aperçu sur une copie git (11 textes trouvés une fois,
  cas fautif refusé, copie retirée). NON vérifié : compilation, tests, couverture, mutations jouées (aucun SDK .NET).
  Comptes ESTIMÉS : Domain 648 → 702, Application 256 → 269, total 2016. Numéros pris : mutations M95 à M105.

## 19/12/2026 — HP2 appliqué sans commit (2 échecs), lot HP2b

- `Appliquer-Lot HP2` : 16 fichiers écrits, compilation Release VERTE ; tests : Domain 702 dont **2 échecs**
  (`GrilleFicheTests.Composer_relance_selon_la_grille`, `IncidentsTourTests.Hors_perimetre_message_du_dialogue_aucun_fait_demande`),
  Application 269, Infrastructure 558, Web 430, Architecture 57 (2016 tests, égal à l'estimation) ; aucun commit (ligne
  enchaînée arrêtée). Cause : deux tests qui figeaient le message hors périmètre NON marqué, appelant `Composer` avec
  `true` en argument positionnel, manqués par la recherche de l'assistant (motif « horsPerimetre » seul) ; recherche
  refaite sur tous les appels de `Composer` des tests : ces deux-là seulement.
- Lot HP2b (correctif, ne corrige que l'écart) : les deux attendus marqués ; plan-v4 §7.7 et cette entrée. Appliqué
  par-dessus HP2 non commité ; un seul commit pour HP2 et HP2b.

## 19/12/2026 — HP2 et HP2b commités, mesures de HP2, lot HP3 (clôture de HP)

- Session `20261219-002601` (sans `-AvecHarnais`) : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 335 entrées
  d'archive égales à « Totaux » de `MASQUAGE.txt`, commit `18e87d4`) ; une pièce en plus, la note de passation du
  17/12/2026, déjà inscrite par K4, non utilisée. HEAD `18e87d4` : HP2 et HP2b en un commit ; `Compter-Tests` : 2016
  MESURÉS, 0 échec (égal à l'estimation).
- `Publier-Branche -Confirmer` : `0d3ee7a..18e87d4` ; `Sauvegarder-Depots -Depot Demonstrateur` : HEAD `18e87d4`.
- `Mutations-HP2.ps1` : refusé d'abord (script non signé, stratégie du poste), lancé après `Unblock-File` (commande de
  l'assistant sans ce déblocage, contraire aux règles §11) ; témoin vert ; M95 à M105 : 11 détectées sur 11.
- `Livrer-Executable -Confirmer` : 2016 tests en Release, « LIVRAISON RÉUSSIE », `0.1.0+18e87d4…` servie, rétention :
  `0.1.0-d8dad5b` supprimé. `Lancer-Couverture` : 4263/4263, 1863/1863, « COUVERTURE CONFORME ».
- Parcours « recette de cuisine » au navigateur (Edge, IIS local) : tours 1 et 2 hors périmètre (2,6 s ; 11,6 s) ;
  tour 3 réponse fixe en 16 ms, « Réponse en 0,0 s » ; tour 4 dans le sujet lu par Albert (13,8 s) ; tour 5 hors
  périmètre après un tour ordinaire : tour ordinaire (1,1 s). Reste du jour : 375, 373 (après le tour 2), 372 (après le
  tour 4), 371 après F5 (appel du tour 5, garde de 60 s) : une seule requête pour les tours 3 et 4. Remarque du
  développeur : l'actualisation ne consomme pas de requête (confirmé, DEB-Q329). Aucun 404, console sans erreur.
- Développeur : temps cumulé des réponses de l'assistant dans la liste, pour le tri et les filtres. Hors chantier :
  évolution. « Recommandations ok » : DEB-Q351 (au reliquat, ajout à la V4 par décision du développeur), DEB-A27
  plus tard.
- Lot HP3 (documents seuls) : plan-v4 v4.7 (§2, §4 DEB-Q351 et DEB-Q352, §5, §6, §7.5, §7.8 mesures et verdicts :
  **HP clos**) ; prompt de reprise (lignes de la V3 DEB-Q298 à DEB-Q324 condensées) ; cette entrée ; CRLF sans BOM.
  Numéros pris : DEB-Q351, DEB-Q352 (posée : chantier TC, recommandation oui).

## 19/12/2026 — Session du chantier TC, lot TC0 (ouverture de TC)

- Session `20261219-171905` (sans `-AvecHarnais`) : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 335 entrées
  d'archive égales à « Totaux » de `MASQUAGE.txt`, commit `8df02f1`, HP3) ; `Compter-Tests` : 2016, 0 échec.
- Développeur : DEB-Q352 « recommandation ok » : chantier **TC** (temps cumulé des réponses de l'assistant dans la
  liste) ajouté à la V4, dernier de la liste. Question du développeur : pourquoi le prompt de reprise reste sous 30 Ko
  (règles §15 : relu en entier à chaque session ; réponse donnée en séance).
- Constat (code de `8df02f1`) : `DureesTour` pure sert déjà bulles et historique ; la liste ne lit que `Fiches` ;
  `Echanges` rangée par `(FicheId, Rang)`, `WITHOUT ROWID` ; aucun volume ni temps de `GET api/fiches` relevé.
- Lot TC0 (documents seuls) : plan-v4 v4.8 (§2, §4 DEB-Q352 tranchée, DEB-Q353 à DEB-Q357 POSÉES, §6, §8 nouveau :
  constat, principe, sonde, critère de fin, lots) ; prompt de reprise (bloc ÉTAT ; lignes DEB-Q299 à DEB-Q340
  condensées ; 29 143 octets en CRLF, sous 30 720) ; cette entrée ; CRLF sans BOM comme les originaux.
- Sonde TC0 livrée HORS DÉPÔT (`sonde-TC0.zip` → `C:\Dev\Sondes\Demonstrateur\TC0\`) : lecture seule, aucun appel à
  Albert ; relevé AVANT tout code (volume, médiane de `GET api/fiches`, oracle du temps cumulé par fiche), comparaison et
  budget après TC. NON vérifié chez l'assistant : Pester et exécution de la sonde (PowerShell absent de son
  environnement, installation refusée) ; vérifié : octets (BOM des `.ps1`/`.psm1`, CRLF), attendus des tests par
  réplique Python.
- Numéros pris : DEB-Q353 à DEB-Q357 (posées) ; lettres TC (lots TC0 à TC3 prévus).

## 19/12/2026 — TC0 commité, relevé de la sonde TC0, lot TC1 (serveur du chantier TC)

- `Appliquer-Lot TC0` : 3 fichiers écrits et relus, commit `75dd16b` ; `Publier-Branche -Confirmer` : `8df02f1..75dd16b` ;
  `Sauvegarder-Depots` : HEAD `75dd16b`. Pester de la sonde TC0 : 35 sur 35 sous 4.10.1, puis sous 3.4.0.
- Sonde TC0 (lecture seule) : IIS local 16 fiches, 106 échanges, 53 tours, médiane de `GET api/fiches` 40,1 ms ; 5080
  48 fiches, 334 échanges, 167 tours, 46,9 ms (plan-v4 §8.6). Commande demandée pour lancer 5080 :
  `dotnet run -c Release --launch-profile Localhost` dans `ExpressionBesoin.Web` (et `npm run dev` pour les pages).
- Développeur : « recommandations ok » pour DEB-Q353 à DEB-Q357 ; demande d'un bouton « Graphiques » sur la page
  Liste (par catégorie, brouillons, terminées, temps moyen des validées) : hors de TC (règles §2), inscrit en évolution,
  DEB-Q358 POSÉE (chantier GR après TC, recommandation oui).
- Lot TC1 : `TempsCumule` (Application, pur), `InstantEchange`, `LigneListe`, port `InstantsEchanges`,
  `ServiceFiches.Lister` ; `SchemaFiches.InstantsEchanges`, `DepotFichesSqlite.InstantsEchanges` ; `ResumeVue`
  (`tempsCumuleMs` en dernier) ; `liste-reference.json` ; tests `TempsCumuleTests` (nouveau), `ServiceFichesTests`,
  `DepotFichesSqliteTests`, `SchemaFichesTests`, `FicheVueTests`, `ParcoursFicheTests` ; plan-v4 v4.9 (§2, §4, §6,
  §8.6, §8.7) ; prompt de reprise ; cette entrée ; CRLF sans BOM comme les originaux. Vérifié chez l'assistant :
  syntaxe C# (tree-sitter, contrôle mis en échec une fois), attendus par `replique_tc1.py` (contrôle mis en échec une
  fois), plan de requête sous sqlite3 avec et sans M113, textes des mutations uniques. NON vérifié : compilation,
  tests, couverture, mutations jouées, `npm test`. Comptes ESTIMÉS : Application 269 → 292, Infrastructure 558 → 560,
  total 2040. Numéros pris : DEB-Q358 ; mutations M106 à M116 (`Mutations-TC1.ps1`, hors dépôt).

## 19/12/2026 — TC1 appliqué sans commit (compilation en échec), lot TC1b

- `Appliquer-Lot TC1` : 18 fichiers écrits et relus ; compilation Release en ÉCHEC : CS1061 aux lignes 427 et 428 de
  `ServiceFichesTests.cs` (`Numero`, `Statut` lus sur le résultat de `ServiceFiches.Lister`, désormais `LigneListe`) ;
  aucun commit (ligne enchaînée arrêtée). Cause : un troisième appel du service dans le parcours complet du fichier,
  manqué par l'assistant ; recherche refaite sur tous les appels `.Lister(` de `src` et `tests` : seul celui-là lisait le
  résultat du service (ceux de `SchemaFichesTests` visent le dépôt, inchangé).
- Lot TC1b (correctif, ne corrige que l'écart) : `.Resume` sur ce résultat ; plan-v4 §8.7 ; cette entrée. Appliqué
  par-dessus TC1 non commité ; un seul commit pour TC1 et TC1b.

## 19/12/2026 — TC1b appliqué sans commit (1 échec), lot TC1c

- `Appliquer-Lot TC1b` : compilation Release VERTE ; tests : Domain 702, Application 292, Infrastructure 560 (égaux à
  l'estimation), Web 430 dont **1 échec** (`PointsCreateurTests.Creation_consigne_le_login_de_l_identite_rendu_par_la_liste_seule`),
  Architecture 57 ; aucun commit. Cause : ce test figeait `creePar` en dernier champ du résumé (Y1, DEB-Q306) ; DEB-Q355
  place `tempsCumuleMs` après lui ; manqué par l'assistant (recherche limitée aux appels de `Lister` et aux contrats) ;
  recherche refaite sur toutes les assertions d'ordre des champs (`EnumerateObject`) : celle-là seule vise le résumé.
- Lot TC1c (correctif, ne corrige que l'écart) : le test attend `creePar` puis `tempsCumuleMs`, nul sans dialogue ;
  plan-v4 §8.7 ; cette entrée. Appliqué par-dessus TC1 et TC1b non commités ; un seul commit.

## 19/12/2026 — Session du 19/12/2026 (18:37) : mesures de TC1, DEB-Q358 tranchée

- `Ouvrir-Session` : « ÉTAT : conforme », HEAD `7a58a59` (TC1, TC1b, TC1c en un commit), 8 pièces contrôlées (tailles et
  SHA-256 égaux à `PIECES.txt`, 337 entrées comme `MASQUAGE.txt`). `Compter-Tests` : Domain 702, Application 292,
  Infrastructure 560, Web 430, Architecture 57, **2041** MESURÉS, 0 échec ; l'estimation de 2040 était une erreur
  d'addition de l'assistant (2016 + 23 + 2), retirée.
- `Mutations-TC1.ps1` (poste) : M106 à M116, 11 détectées sur 11 ; critères 2 et 3 de TC tenus (plan-v4 §8.8).
- DEB-Q358 (chantier GR, graphiques de la liste, après TC) : « recommandations ok ».

## 19/12/2026 — Lot TC2 (front du chantier TC)

- `core/duree.ts` (nouveau, pur) : `secondesDixiemes` (règle de la bulle, reprise par `noteDuree`, texte inchangé),
  `dureeCumulee` ; `core/contrats.ts` : `ResumeVue.tempsCumuleMs` exigé, en dernier ; `features/liste/vue.ts` :
  `LigneListe.temps` ; `features/liste/grille.ts` : colonne `tempsCumule`, filtre `seuil`, `seuilMs`, état gardé (ancien
  état relu, seuil vide) ; `PageListe.ts` : cellule et champ « au moins (s) ». Tests : `tempsCumule.test.ts` (nouveau),
  `grille.test.ts`, `listeVue.test.ts`, `contrats.test.ts` ; plan-v4 v4.10 (§2, §4, §6, §8.5, §8.8, §8.9) ; prompt de
  reprise ; cette entrée ; CRLF sans BOM comme les originaux.
- Vérifié chez l'assistant (réplique de ClientApp, Node 22, `engines` contourné dans la réplique seulement) : `tsc -b`
  vert ; Vitest **902** verts (836 avant) ; attendus par `replique_tc2.py` ; mutations MF144 à MF158 15 sur 15
  (`mutations_tc2.py`, témoin vert d'abord ; première forme de MF152 équivalente, remplacée) ; banc Chromium 6 sur 6,
  témoin d'avant le lot 0 sur 6 (`banc_tc2.py` ; un premier échec venait du banc lui-même : page Dialogue imitée sans
  icône déclarée, `/favicon.ico` en 404, corrigé dans le banc). NON vérifié : `Appliquer-Lot`, compilation C#,
  `npm test` sous Node 26, Edge, IIS local.
- Numéros pris : DEB-Q359 (POSÉE : mise en forme du temps cumulé) ; mutations MF144 à MF158 (hors dépôt).

## 19/12/2026 — Mesures de TC2, lot TC3 (clôture de TC)

- `Appliquer-Lot TC2` : 13 fichiers, 2041 tests, 0 échec ; `Lancer-Couverture` : 4320/4320, 1885/1885, conforme ;
  commit `792c83f`. `npm test` (Node 26) : 902 verts. Un premier `Livrer-Executable -Confirmer` refusé (commit à
  publier, HAR-Q39, rien fait) ; `Publier-Branche -Confirmer` : `7a58a59..792c83f` ; `Livrer-Executable -Confirmer` :
  « LIVRAISON RÉUSSIE », `0.1.0+792c83f…`. Sonde TC0 rejouée sur l'IIS local (`sonde-tc0-20261219-190706.json`) :
  0 écart sur 16 fiches, médiane 17,9 ms (limite 48,1), premier appel 109,1 ms (limite 117,1) : conforme. Edge : « tous
  contrôles ok ». `Sauvegarder-Depots` : HEAD `792c83f` sauvegardé. DEB-Q359 : « recommandation ok ».
- Paramètres de la sonde TC0 relevés par `Get-Help` : `-Base`, `-Repetitions`, `-Reference`, `-DossierRapports` ;
  adresse par défaut `https://localhost/Demonstrateur`.
- Lot TC3 (documents seuls) : plan-v4 v4.11 (§2, §4, §6, §8.5, §8.10), prompt de reprise, cette entrée ; CRLF sans BOM.
  **TC clos le 19/12/2026** ; prochain chantier : GR (GR0). Aucun numéro pris.

## 19/12/2026 — Session du 19/12/2026 (19:33) : plan de GR, lot GR0 (ouverture du chantier GR)

- `Ouvrir-Session` : « ÉTAT : conforme », HEAD `8ae9fd5` (TC3), 8 pièces contrôlées (tailles et SHA-256 égaux à
  `PIECES.txt`, 339 entrées comme `MASQUAGE.txt`) ; `Compter-Tests` : 2041, 0 échec.
- Plan de GR proposé en session d'après le code de HEAD (liste, cycle, catalogue, front de la liste), DEB-Q360 à
  DEB-Q368 posées avec recommandation : « recommandations ok ». Précision à la rédaction de DEB-Q361 : libellé de chaque
  catégorie dans le contrat (le front n'a pas de liste des catégories ; il lit `classement.libelle` ou `api/categories`).
- Lot GR0 (documents seuls) : plan-v4 v4.12 (§2, §4, §6, §9 nouveau), prompt de reprise, cette entrée ; CRLF sans BOM
  comme les originaux. Sonde GR0 livrée hors dépôt (`C:\Dev\Sondes\Demonstrateur\GR0\`, zip `Sonde-GR0`) :
  `Sonder-Statistiques.ps1`, `Sonde-GR0.psm1`, `Sonde-GR0.Tests.ps1`, `LISEZMOI-GR0.md` (UTF-8 avec BOM et CRLF pour les
  scripts).
- Vérifié chez l'assistant (PowerShell 7.4.6 sous Linux) : Pester 45 sur 45 sous 3.4.0 et sous 4.10.1 ; attendus par
  `replique_gr0.py` (hors dépôt) ; mutations MG1 à MG18 sur copie jetable, témoin vert d'abord, 18 détectées sur 18
  (première forme de MG16 ÉQUIVALENTE : `[long] + [decimal]` rend un `[decimal]`, remplacée par une somme en `long`,
  test durci par des valeurs proches de 2^62) ; faiblesse trouvée par un test et corrigée avant livraison : un texte
  `"null"` comparé égal au `null` JSON (textes désormais cités) ; coquille jouée contre un faux site : point absent →
  RELEVÉ (code 0), réponse juste → CONFORME, valeur fausse → NON CONFORME (code 1) ; `-UseDefaultCredentials` refusé par
  PowerShell 7 en HTTP (5080), retiré (API anonyme). NON vérifié : Windows PowerShell 5.1, HTTPS de l'IIS local, site
  réel.
- Numéros pris : DEB-Q360 à DEB-Q368 ; mutations MG1 à MG18 (sonde GR0, hors dépôt).

## 19/12/2026 — Session du 19/12/2026 (20:12) : relevé de la sonde GR0, lot GR1 (serveur du chantier GR)

- `Ouvrir-Session` : « ÉTAT : conforme », HEAD `ec54227` (GR0, publié et sauvegardé), 8 pièces contrôlées (tailles et
  SHA-256 égaux à `PIECES.txt`, 339 entrées comme `MASQUAGE.txt` ; documents de GR0 identiques à l'octet au lot livré) ;
  `Compter-Tests` : 2041, 0 échec. Rapports de la sonde GR0 joints (IIS local, 5080), verdict « RELEVÉ » sur les deux ;
  relevé inscrit au plan-v4 §9.6 (critère 1 de GR tenu).
- Sonde GR0 au poste : Pester 44 sur 45 au premier passage (sous Windows PowerShell 5.1, le test « champ absent » emballait
  dans `@(…)` le tableau émis comme UN objet par `ConvertFrom-Json`, piège déjà à l'annexe des règles ; défaut du TEST, la
  coquille affecte d'abord et n'est pas touchée). Reproduit chez l'assistant en imitant 5.1 (`ConvertFrom-Json
  -NoEnumerate`), corrigé (affecter d'abord), relivré seul sous un nouveau nom (`Sonde-GR0b.zip`) : 45 sur 45 sous Pester
  3.4.0 et 4.10.1, avec et sans imitation ; mutations MG1 à MG18 toujours 18 sur 18 ; repassage au poste non joint.
  Leçon de l'assistant : imiter 5.1 (`-NoEnumerate`) à chaque essai d'un code qui lit du JSON, tests compris.
- Commande de lancement de 5080 pour une sonde, demandée par le développeur (« donne la cli à chaque fois ») : `dotnet
  run -c Release --launch-profile Localhost` dans `ExpressionBesoin.Web`, arrêt par Ctrl+C ; inscrite au §0 du prompt.
- Lot GR1 (serveur) : `StatistiquesListe` (nouveau, Application, pur), `ServiceFiches.Statistiques`, `GET
  api/fiches/statistiques` (`PointsFiches`), `StatistiquesVue`, `CompteStatutVue`, `CompteCategorieVue` (`Vues.cs`),
  `statistiques-reference.json` (nouveau) ; tests `StatistiquesListeTests` (nouveau), `ServiceFichesTests`,
  `FicheVueTests`, `AuthentificationTests`, `ParcoursFicheTests` ; plan-v4 v4.13 (§2, §6, §9.4 à §9.7) ; prompt de
  reprise ; cette entrée ; CRLF sans BOM comme les originaux. Script `Mutations-GR1.ps1` hors dépôt (M117 à M128).
- Vérifié chez l'assistant : syntaxe C# (tree-sitter, contrôle mis en échec une fois) ; attendus par `replique_gr1.py` ;
  contrat : oracle de la sonde GR0 contre `statistiques-reference.json`, 0 écart (mis en échec une fois) ; script de
  mutations rejoué sur un dépôt de démonstration avec un faux `dotnet` (aperçu, déroulé 12 sur 12, témoin rouge → arrêt,
  tests qui ne mordent pas → code 1). NON vérifié : compilation, tests xUnit, couverture, mutations jouées. Comptes
  ESTIMÉS : Application 292 → 316, Web 430 → 433, total 2068.
- Numéros pris : mutations M117 à M128 (hors dépôt). Aucune décision ni anomalie nouvelle.

## 20/12/2026 — Session du 19/12/2026 (22:43) : mesures de GR1, lot GR2 (front du chantier GR)

- Ouverture : HEAD `0af35e6` (GR1, publié et sauvegardé), 8 pièces contrôlées (tailles et SHA-256 égaux à `PIECES.txt`,
  342 entrées comme `MASQUAGE.txt`) ; `Compter-Tests` : **2068**, 0 échec (égal à l'estimation de GR1).
- `Mutations-GR1.ps1` au poste (après `Unblock-File`) : 12 textes trouvés une fois, témoin vert, M117 à M128 **12 sur 12**.
  Comptes de couverture non joints (conforme au commit par la ligne enchaînée) : relevés au critère 6 (GR3), comme TC1.
  Critères 2 et 3 de GR tenus (plan-v4 §9.8).
- Lot GR2 (front) : `core/contrats.ts` (`StatistiquesVue`, `lireStatistiques` strict), `core/api.ts` (`statistiques()`),
  `features/liste/graphiques.ts` (nouveau, pur), `features/liste/PanneauGraphiques.ts` (nouveau, coquille chargée par
  `import()`), `features/liste/PageListe.ts` (bouton, panneau), `styles/main.scss`, `vitest.config.ts` (exclusion de
  `PanneauGraphiques.ts` par son nom), tests `graphiques.test.ts` (nouveau), `contrastes.test.ts` ; plan-v4 v4.14 (§2, §6,
  §9.5, §9.8, §9.9) ; prompt de reprise (DEB-Q310 à DEB-Q318 condensées en une ligne pour garder la marge des 30 Ko) ;
  cette entrée ; CRLF sans BOM comme les originaux.
- Vérifié chez l'assistant (réplique du ClientApp, Node 22, `node_modules` installé par `npm ci` depuis le lock) :
  `tsc -b`, `vite build` (`PanneauGraphiques` à part, 1,19 Ko), Vitest **980** (902 avant, mesuré sur la réplique de
  HEAD) ; attendus par `replique_gr2.py` ; couverture des modules touchés 100 / 100 ; mutations MF159 à MF185 **27 sur
  27** (`mutations_gr2.py`, contrôle d'unicité mis en échec une fois) ; banc Chromium **8 sur 8** (`banc_gr2.py`), témoin
  d'avant le lot 0 sur 7. NON vérifié : `Appliquer-Lot` (compilation C#, `ViteBuild`), Node 26, Edge, IIS local.
- Erreur de l'assistant, corrigée avant livraison : premier passage des mutations 26 sur 27, MF182 (réponse ancienne
  affichée) SURVIVANTE. Cause : le banc, pas le code. Chromium met en file deux GET identiques tant que les en-têtes du
  premier ne sont pas reçus ; l'API imitée attendait AVANT ses en-têtes, la réponse lente arrivait donc toujours la
  première et le garde de la coquille n'était pas éprouvé. Banc corrigé (en-têtes `no-store` aussitôt, corps retardé) ;
  MF180 à MF185 rejouées : 6 sur 6 ; témoin rejoué : 0 sur 7. Leçon (o) au §2 du prompt, à verser au harnais.
- Numéros pris : mutations MF159 à MF185 (hors dépôt). Aucune décision ni anomalie nouvelle.

## 20/12/2026 — Session 20261220-150528 : mesures de GR2, lot GR3 (clôture de GR)

- Ouverture : HEAD `bdc060e` (GR2, publié), 8 pièces contrôlées (tailles et SHA-256 égaux à `PIECES.txt`, 345 entrées
  comme `MASQUAGE.txt`, une valeur masquée) ; `Compter-Tests` : **2068**, 0 échec ; sauvegarde en ATTENTION (HEAD
  `0af35e6` sauvegardé, 1 commit de plus).
- Sorties de GR2 : `Lancer-Couverture` 4393/4393, 1901/1901, conforme ; `npm test` (Node 26) 25 fichiers, **980** verts ;
  `Livrer-Executable -Confirmer` REFUSÉ, rien fait (`bdc060e` déjà livré, HAR-Q40), donc `Sauvegarder-Depots` non lancé
  par la ligne, relancé à part : HEAD `bdc060eec40a` sauvegardé ; `api/sante` : version `0.1.0+bdc060e…`. Sonde GR0
  rejouée sur l'IIS local (`sonde-gr0-20261220-151047.json`) : 0 écart, médiane des statistiques 8 ms pour une limite de
  17,3 ms, « CONFORME » ; Edge : « tout est conforme ». Critères 4 à 6 tenus : **GR clos**.
- Erreurs de l'assistant : (1) `Livrer-Executable` demandé pour un HEAD déjà livré, sans lire `api/sante` ni le journal
  de livraison ; leçon au §7 du prompt. (2) Ligne de la sonde donnée d'après les paramètres de TC0 (la sonde GR0 est hors
  dépôt, ses paramètres non relevés) ; `-Base` accepté. (3) Code de sortie 0 annoncé : le script lancé dans la console ne
  fait `exit` qu'en échec (code 1), `$LASTEXITCODE` reste vide quand il réussit.
- Lot GR3 (documents seuls) : plan-v4 v4.15 (§2, §6, §9.5, §9.10 nouveau), prompt de reprise (DEB-Q351 à DEB-Q359 en une
  ligne pour la marge des 30 Ko), cette entrée ; CRLF sans BOM comme les originaux. Tous les chantiers de la V4 sont
  clos ; contrôle de clôture à la session suivante, lot GR4. Aucun numéro pris.

## 20/12/2026 — Session 20261220-152231 : contrôle de clôture de la V4, V4 close ; lot GR4

- Contrôle de clôture de la V4 (plan-v4 §6) : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 345 entrées
  d'archive égales aux totaux de `MASQUAGE.txt`, une valeur masquée) ; documents de HEAD identiques à l'octet au lot
  GR3 ; « ÉTAT : conforme », HEAD `18023a9ac8f0` (GR3), 0 commit à publier, sauvegarde du jour sur HEAD ;
  `Compter-Tests` : 2068, 0 échec. Critères 1 à 4 tenus : **V4 close**, plan-v4 figé (v4.16). Développeur : « cela me
  convient ».
- Lot GR4 : plan-v4 (§6, §9.5, version figée), prompt de reprise (état après la V4 ; lignes K, HP, TC, GR du §1
  réunies en une), cette entrée. Documents seuls, octets CRLF sans BOM comme les originaux. Aucune V5 décidée ; aucun
  numéro pris.

## 20/12/2026 — GR4 appliqué, V4 close ; ouverture de la V5, chantier PJ ; lot PJ0

- `Appliquer-Lot GR4` : 3 fichiers écrits et relus, « LOT GR4 APPLIQUÉ », commit `c230f27` ; `Publier-Branche
  -Confirmer` : `18023a9..c230f27` ; `Sauvegarder-Depots` : 4 dépôts `ok`, Demonstrateur à `c230f276b078`.
- Demande du développeur : initialiser l'échange par des fichiers (pdf, docx, md, txt), complétés par le dialogue ;
  « 3ème maquette ? ». Plan des conséquences en session (le document renvoyé à chaque tour si on en faisait un message :
  `PromptFiche.Messages` renvoie tout l'historique ; extraction par format ; prompt dédié ; sécurité ; RGPD ; une
  maquette n'est qu'une disposition du front). DEB-Q369 à DEB-Q377 : « recommandations ok ».
- Volumétrie : « 1 Mo, l'équivalent de 2 pages de texte maximum », dans les réglages. Signalé par l'assistant : 1 Mo vaut
  50 à plus de 300 fois 2 pages selon le format ; deux limites distinctes (octets, caractères). Mesures chez l'assistant
  sur un texte fictif de 6 000 caractères (plan-v5 §3.3) : txt 6,2 Ko, UTF-16 12 Ko, docx 37 Ko (61 Ko avec logo), PDF
  22 Ko (35 Ko) ; limites retenues 16, 16, 128, 256 Ko, 1 Mo par envoi, 6 000 caractères, 3 fichiers. DEB-Q378 à
  DEB-Q381 : « OK ». Quota de requêtes par testeur : évolution au reliquat.
- Lot PJ0 (documents seuls) : `specifications/plan-v5.md` (v5.0, créé), `harnais.config.psd1` (`Session.Documents` :
  plan-v5 ; BOM gardé), prompt de reprise (décisions de la V4 réunies en une ligne), cette entrée ; CRLF comme les
  originaux. Sonde PJ0 décrite (plan-v5 §3.4), livrée après ce lot. Numéros pris : DEB-Q369 à DEB-Q381.

## 20 et 21/12/2026 — Sonde PJ0 (hors dépôt) jouée ; lot PJ1 non commité ; lot PJ1b (extraction et limites, sans PDF)

- Session 20261220-220458 : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 346 entrées d'archive égales aux
  totaux de `MASQUAGE.txt`), HEAD `2a06e4e` (PJ0) publié et sauvegardé, 2068 tests sans échec.
- Sonde PJ0 livrée hors dépôt (`sonde-PJ0.zip` → `C:\Dev\Sondes\Demonstrateur\PJ0\`) : coquille `Sonder-Documents.ps1`,
  module pur `Sonde-PJ0.psm1`, `Sonde-PJ0.Tests.ps1` (101 tests), corpus FICTIF de 14 fichiers et `corpus.json`, textes de
  référence, `outils-assistant\`. Chez l'assistant (PowerShell 7.4.6) : 101 sur 101 sous Pester 4.10.1 et 3.4.0,
  mutations MP1 à MP10 détectées (témoin vert), coquille jouée contre une fausse API. Au poste : 101 sur 101 (Pester 4.10.1).
- PJ0b (hors dépôt) : l'emballage de l'assistant convertissait tous les `.md` en CRLF, `corpus/fiche-2p.md` compris
  (6 093 octets pour 6 040) ; le contrôle du manifeste a arrêté la sonde avant toute requête ; fichier relivré seul,
  empreinte contrôlée au poste ; emballage corrigé. Cause : aperçu fait sur le dossier de travail, pas sur le zip (leçon (q)).
- Sonde jouée (Windows PowerShell 5.1) : premier passage arrêté par la garde à 20 requêtes restantes, reste de la fenêtre
  de la MINUTE lu comme celui du jour (défaut déjà corrigé par HP0b, leçon (p)) ; relance avec `-ResteMin 5` : « RELEVÉ »,
  7 requêtes. Mesures : plan-v5 §3.4. Modèle d'OCR `lightonocr-3-4b` listé mais non signalé (critère sur le type, retiré).
- Session 20261220-222933 : 8 pièces conformes, archive identique. Plan de PJ1 et DEB-Q382 à DEB-Q388 : « recommandations
  ok ». nuget.org non joignable chez l'assistant : PdfPig 0.1.16 relevée sur les étiquettes du dépôt GitHub, API vérifiée
  dans son source.
- Lot PJ1 (avec PDF, PdfPig 0.1.16 ; DEB-Q389 proposée) : `Appliquer-Lot PJ1` a écrit 20 fichiers, compilation bloquée
  au poste (réseau) ; restauration depuis un dossier local tentée : la version 0.1.16 n'existe pas sur nuget.org
  (`BlobNotFound`, page de téléchargement du 21/12/2026). Aucun commit ; arbre remis à HEAD (`git restore`, `git clean`).
  Développeur (21/12/2026) : « on ne s'occupe pas du format pdf pour l'instant » → DEB-Q390. Leçon (r).
- Lot PJ1b (remplace PJ1, sans paquet) : Application `Documents/` (`LimitesDocuments`, `DecisionsDocuments`,
  `LectureDocuments`, `IExtracteurTexte`), Infrastructure `Documents/` (`ExtracteurDocx`, `ExtracteurTexte`), Web
  (`CompositionDocuments` ; `CompositionFiches` : trois services, limites vérifiées au démarrage ; `appsettings.json` :
  section `Documents` sans `pdf`) ; tests `DecisionsDocumentsTests`, `LectureDocumentsTests`, `ExtracteurDocxTests`,
  `CompositionDocumentsTests` ; plan-v5 v5.1, prompt de reprise (30 610 octets), cette entrée.
- Vérifié chez l'assistant : syntaxe C# des 12 fichiers (tree-sitter, contrôle mis en échec une fois) ; attendus par
  `replique_pj1.py` (hors dépôt) ; boucles `Normaliser` et `Compter` transcrites en Python et comparées à la réplique sur
  20 000 textes tirés au hasard (0 écart ; témoin faussé divergent) ; un attendu corrigé avant livraison (20 octets UTF-8,
  et non 18) ; `Mutations-PJ1b.ps1` (hors dépôt) : aperçu (13 textes trouvés une fois, cas fautif refusé), joué de bout
  en bout sur une copie git avec un faux `dotnet` (témoin vert, 13 sur 13). NON vérifié : compilation, tests, couverture,
  mutations réelles. Comptes ESTIMÉS : Application 316 → 402, Infrastructure 560 → 573, Web 433 → 464, total 2068 → 2198.
- Numéros pris : DEB-Q382 à DEB-Q390 (DEB-Q388 et DEB-Q389 sans objet par DEB-Q390) ; mutations M129 à M141 ; MP1 à MP10
  (sonde PJ0, hors dépôt, inscrits ici).

## 21/12/2026 — PJ1b clos ; lot PJ2 (documents joints : point d'API, lecture par l'IA, métadonnées)

- Session 20261221-194251 : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 357 entrées d'archive égales aux
  totaux de `MASQUAGE.txt`), HEAD `96888e9` (PJ1b) publié et sauvegardé. Comptes de PJ1b MESURÉS : Domain 702,
  Application 402, Infrastructure 573, Web 464, Architecture 57, total 2198, 0 échec (les estimations de PJ1b étaient
  justes). Mutations M129 à M141 (`Mutations-PJ1b.ps1`) : 13 détectées sur 13, témoin vert ; PJ1b clos.
- Plan de PJ2 et DEB-Q391 à DEB-Q400 : « recommandations ok ». Question du développeur sur les tests qui citent encore le
  PDF : réponse, ils vérifient le refus de DEB-Q390 (reconnu par `%PDF-`, refusé avant lecture), aucune extraction.
  Durée du script de mutations (une extraction et une compilation à froid par essai) : DEB-Q401, « recommandation ok ».
- Écart à la proposition, signalé : DEB-Q397 citait « 404 et 409 comme les autres points » ; une fiche non modifiable rend
  422 (`fiche.nonModifiable`) sur tous les points (`StatutHttp`) : plan-v5 écrit 422.
- Lot PJ2 : Domain `DocumentJoint`, `FicheBesoin.Documents` ; Application `DecisionsDocuments` (mention, métadonnées, texte
  du classifieur, refus `envoiTropLourd`, `envoiInvalide`, `ficheDialoguee`), `ContexteTour.Documents`,
  `DecisionsFiches` (`Recevable`, `PreparerDocuments`, `Joindre`, `DemandeDeLAgent`, `DemandeInitiale` et `Trier`
  étendus), `ServiceFiches` (`JoindreDocuments`, déroulé `Derouler` partagé avec `EnvoyerMessage`, constructeur avec
  `LectureDocuments`) ; Infrastructure `CodecFiche` (`documents`), `PromptFiche` (documents encadrés, `ConsigneDocuments`),
  `ScenarioDialogue` (`Source`) ; Web `EnvoiDocuments`, `PointsFiches` (deux routes), `StatutHttp` (413, 415), `Vues`
  (`DocumentJointVue`, `LimitesDocumentsVue`, `documents` en dernier de `FicheVue`), `CompositionFiches` ; front
  `contrats.ts` (`documents`, `lireLimitesDocuments`) ; contrats : `,"documents":null` ajouté aux cinq références de
  fiche, deux références nouvelles ; tests `EnvoiDocumentsTests` (Application et Web), `DocumentsTourTests`,
  `ServiceFichesDocumentsTests`, `CodecDocumentsTests`, `PromptFicheDocumentsTests`, `PointsDocumentsTests`,
  `documents.test.ts`, compléments de `FicheVueTests`, `StatutHttpTests`, `AuthentificationTests`, `categorie.test.ts`,
  `qualification.test.ts` ; plan-v5 v5.2 ; prompt de reprise (lignes U, Y et secrets de la V3 réunies en une, pour rester
  sous 30 Ko) ; cette entrée.
- Vérifié chez l'assistant : syntaxe C# des 23 fichiers (tree-sitter, contrôle mis en échec une fois sur un cas fautif) ;
  front sur une réplique de ClientApp (`npm ci`, Node 22) : `tsc -b` sans erreur, Vitest 999 sur 999 (980 avant le lot,
  mesuré sur la même réplique), mutations MF186 à MF188 détectées (témoin vert) ; attendus par réplique Python (octets,
  SHA-256 et caractères du texte d'essai : 43 octets, 42 caractères ; un attendu corrigé avant livraison, 41 → 42 ;
  consigne du prompt comparée à l'octet) ; textes des 21 mutations trouvés une fois chacun. NON vérifié : compilation C#,
  tests xUnit, couverture, mutations C# ; analyse syntaxique de `Mutations-PJ2.ps1` (PowerShell absent chez l'assistant :
  lancer d'abord `-Apercu`). Comptes ESTIMÉS : Application 402 → 446, Infrastructure 573 → 591, Web 464 → 499, total
  2198 → 2295.
- Numéros pris : DEB-Q391 à DEB-Q401 ; mutations M142 à M159, MF186 à MF188 (script hors dépôt, inscrits ici).
- PJ2 au poste : 37 fichiers écrits, compilation Release en échec, deux erreurs : `Vues.cs` sans `using
  ExpressionBesoin.Domain` (CS0246, `ListeImmuable<>`) ; `ServiceFichesDocumentsTests.cs` : expression de collection vers
  `ReadOnlyMemory<byte>` (CS9174). Aucun commit ; arbre remis à HEAD. Lot PJ2b : PJ2 complet, les deux corrections
  (`using` ajouté ; `new byte[] { … }`). Leçon : un type cible non constructible (`ReadOnlyMemory<T>`) refuse une
  expression de collection, l'analyse syntaxique ne le voit pas.
- PJ2b au poste : compilation verte, tests Domain 702, Application 446, Infrastructure 591, Web 499 (1 échec),
  Architecture 57 : comptes égaux aux estimations. Échec : `PointsDocumentsTests.Envoi_sans_taille_annoncee_arrete_au_plafond_413`,
  relancé seul (`dotnet <dll> -method "*…"`, lanceur natif de xUnit ; `--filter-method` refusé) : message « envoi de
  1 048 586 octets pour 1 048 576 au plus, refusé avant lecture » : le client de l'hôte de test ANNONCE la taille d'un
  flux non déplaçable ; le code est juste, le test ne jouait pas le cas qu'il nomme. Aucun commit ; arbre remis à HEAD.
- Lot PJ2c : PJ2b complet ; les deux tests « sans taille annoncée » de `PointsDocumentsTests` retirés, remplacés dans
  `EnvoiDocumentsTests` (Web) par quatre tests sans hôte de `EnvoiDocuments.Lire` (`DefaultHttpContext`, taille annoncée
  ou non, au-delà ou en deçà du plafond ; corps non lu à la taille annoncée). Comptes ESTIMÉS : Web 499 → 501, total 2297.
- DEB-A28 (ouverte, « maintenant ou plus tard ? ») : `PointsDicteeTests.Envoi_sans_longueur_annoncee_lu_en_entier` utilise
  le même flux et n'exerce donc pas l'envoi sans taille annoncée de la dictée (`LireCorps`, longueur nulle) ; correction
  envisagée : le même test sans hôte que PJ2c. Non corrigée en passant (règles §10).

## 21/12/2026 — PJ2c appliqué, critère 3 tenu ; sonde de lecture (critère 4 non tenu) ; lot PJ2d (cadre des documents)

- Sessions 20261221-230410, 20261221-231811 et 20261221-234113 : 8 pièces conformes à chaque fois, archives identiques, HEAD
  `d23b868` (PJ2c) publié et sauvegardé. Comptes MESURÉS : Domain 702, Application 446, Infrastructure 591, Web 501,
  Architecture 57, total 2297, 0 échec ; couverture « CONFORME » (développeur) ; Vitest 999 sur 999 (assistant, Node 22 ; témoin
  vert au poste). Mutations M142 à M159 et MF186 à MF188 : 21 détectées sur 21, témoins verts. Critère 3 tenu.
- DEB-Q402 à DEB-Q407 et DEB-A28 dans PJ3 : « recommandation ok ». Sonde de lecture livrée hors dépôt
  (`sonde-PJ2-Lecture.zip`) : 67 tests sous Pester 4.10.1 et 3.4.0, mutations MP11 à MP24 (14 sur 14), corpus lu par le code
  d'extraction du dépôt, coquille jouée contre une fausse API (six cas).
- Sonde jouée au poste (`sonde-lecture-20261221-233158`) : NON CONFORME, 4 valeurs, toutes sur L8 (plan-v5 §3.7). Relecture des
  98 propositions de L1 à L7 : 0 inventée. DEB-Q408 à DEB-Q410, DEB-A29 plus tard : « validation ok ».
- Lot PJ2d : Application `EncadrementDocuments` (nouvelle), `DecisionsDocuments.TexteClassement`, commentaire de
  `DecisionsFiches.DemandeInitiale` ; Infrastructure `PromptFiche` (cadre commun, `Documents` retirée) ; tests
  `EncadrementDocumentsTests` (6 cas), attendus de `EnvoiDocumentsTests`, `DocumentsTourTests`, `ServiceFichesDocumentsTests`,
  `PromptFicheDocumentsTests` ; plan-v5 v5.3 ; prompt de reprise ; cette entrée.
- NOUVEAU chez l'assistant : SDK .NET 10.0.116 (paquet Ubuntu) ; nuget.org toujours injoignable. Banc de substitution (xUnit
  minimal écrit pour l'essai, hors dépôt) : tests d'Application compilés et exécutés, 446 à HEAD comme au poste, 452 avec le lot,
  0 échec ; part de l'Infrastructure sans paquet : 228 tests sur 591, 0 échec, dont ceux du prompt. `Mutations-PJ2d.ps1` joué
  de bout en bout sur ce banc et une copie git : 7 sur 7, témoins verts, copie retirée ; arbre non propre refusé. NON vérifié :
  Infrastructure à paquets, Web, couverture, Windows PowerShell 5.1 pour le script. Comptes ESTIMÉS : Application 446 → 452,
  total 2297 → 2303.
- Sonde complétée (`sonde-PJ2d-Lecture.zip`, hors dépôt) : L9, catégorie affichée, signe du cadre recopié jugé ; 71 tests sous les
  deux Pester, mutations MP11 à MP25 (15 sur 15).
- Numéros pris : DEB-Q402 à DEB-Q410, DEB-A29 ; mutations M160 à M166, MP11 à MP25 (sonde de lecture).

## 22/12/2026 — PJ2d clos, critère 4 tenu ; lot PJ3 (front des documents joints)

- Session 20261222-110709 : 8 pièces conformes, archive de 370 entrées, HEAD `b21f4c0` (PJ2d) publié et sauvegardé. Comptes MESURÉS :
  Domain 702, Application 452, Infrastructure 591, Web 501, Architecture 57, total 2303, 0 échec, égaux aux estimations.
  Mutations M160 à M166 : 7 détectées sur 7, témoins verts ; « COUVERTURE CONFORME » (développeur).
- Sonde de lecture rejouée (`sonde-lecture-20261222-092608`) : 18 lectures, 0 valeur inventée, 92 sur 98 (L1 à L8), 12 sur 12 (L9) ;
  122 propositions relues. Critère 4 tenu (plan-v5 §3.7). DEB-A29 constatée aussi sur L8.
- DEB-Q411 à DEB-Q414 : « recommandations ok » du développeur.
- Lot PJ3 : front `documents.ts` et `PageDocuments.ts` (nouveaux), `etat.ts`, `vue.ts`, `quota.ts` (`milliers` à séparateur, quota relu
  après un envoi), `PageParties.ts`, `PageDialogue.ts`, `api.ts`, `main.scss` ; tests `documentsJoints.test.ts` (62), `api.test.ts`
  (+ 2) ; référence partagée `mention-documents-reference.json` (réplique Python) et son test xUnit dans `FicheVueTests` ; DEB-A28 :
  `PointsDicteeTests.Envoi_sans_longueur_annoncee_lu_en_entier` par `TestServer.SendAsync`, sans client HTTP ; plan-v5 v5.4 ;
  prompt de reprise ; cette entrée.
- Vérifié chez l'assistant (Node 22) : `tsc -b`, Vitest 1063 sur 1063, `vite build`, mutations 22 sur 22, banc Chromium 22 sur 22,
  témoin 22 échecs sur 22 (plan-v5 §3.8) ; mention du code C# (Application compilée, SDK 10.0.116) égale à la référence ; méthode de
  DEB-A28 compilée contre une doublure de `TestServer`. Défaut du lot corrigé avant livraison : messages d'écart en `text-danger`,
  sous 4,5:1 sur le gris de la colonne, passés en `text-danger-emphasis` (mesuré au banc, deux thèmes). NON vérifié : tests Web
  (nuget.org injoignable), couverture, IIS réel, Edge ; aucune mutation C# jouée sur le test de DEB-A28.
- Comptes ESTIMÉS : Web 501 → 502, total 2303 → 2304.
- Numéros pris : DEB-Q411 à DEB-Q414 ; mutations MF189 à MF210.

## 22/12/2026 — PJ3 appliqué ; lot I3 (sous-titre du modèle FEB)

- `Appliquer-Lot PJ3` : 17 fichiers écrits et relus, commit `7dc5dc5`. Comptes MESURÉS : Domain 702, Application 452, Infrastructure
  591, Web 502, Architecture 57, total 2304, 0 échec, égaux aux estimations ; Vitest 1063 sur 1063 au poste. Couverture
  « CONFORME », lignes 5022/5022, branches 2221/2222 (99,95 %) : une branche manque, non identifiée (rapport à lire) ; PJ3 n'a
  modifié aucun fichier C# de `src`. Edge sur l'IIS local : txt accepté, PDF refusé (415), aucun 404.
- DEB-Q415, demande du développeur : « Demande d’évolution du système d’information » inadaptée à certaines catégories.
- Lot I3 : `FEB.docx` (un paragraphe retiré de `word/document.xml`, les 24 autres parties à l'octet, même ordre) ; empreinte
  `FF095571…79F3` ; `EssaisDocuments` (54 paragraphes attendus), `GenerateurDocumentFebTests` (empreinte, rangs).
- Vérifié chez l'assistant : tests du document (gabarit, générateur, métadonnées, plan) compilés et exécutés sur un banc de
  substitution (xUnit minimal), 61 cas, 0 échec ; témoin (ancien modèle, nouveaux tests) : 4 échecs ; fiche produite convertie par
  LibreOffice avant et après : 2 pages, texte remonté d'une ligne (sur cet exemple, le titre du bloc 5 finit seul en bas de la page 1). NON vérifié : Word, suite complète, couverture.
  Compte inchangé : 2304.
- Numéro pris : DEB-Q415.

## 22/12/2026 — I3 en service ; lot I4 (titre du modèle FEB)

- I3 appliqué et livré sur l'IIS local : sous-titre absent de la fiche téléchargée (développeur). Edge : envoi d'un docx accepté.
- DEB-Q416 : titre « EXPRESSION DE BESOIN INFORMATIQUE ». Lot I4 : `FEB.docx` (texte d'un run de `word/document.xml`, les 24 autres
  parties à l'octet), empreinte `27383000…4AE1` ; attendus d'`EssaisDocuments` et de `GenerateurDocumentFebTests`.
- Vérifié chez l'assistant : 61 cas du document sur le banc de substitution, 0 échec ; témoin (modèle d'I3, nouveaux tests) :
  2 échecs ; rendu LibreOffice, titre sur une ligne. NON vérifié : Word, suite complète, couverture. Compte inchangé : 2304.
- Numéro pris : DEB-Q416.

## 22/12/2026 — lot PJ3b (branche non couverte, docx nommé .txt, libellé de la barre)

- I4 annulé (DEB-Q417) : la demande visait le libellé de la barre, non le titre de la fiche ; mal comprise par l'assistant. PJ3b
  remet `FEB.docx` et ses attendus d'I3 à l'octet, que I4 ait été appliqué ou non.
- Edge : `docx-renomme.txt` (38,2 Ko) bloqué par la page, alors que le serveur le lit comme un docx (DEB-Q387) ; limite connue et
  annoncée à la livraison de PJ3, à tort laissée : contraire à DEB-Q50. DEB-Q418, `documents.ts` (`ecarts`).
- Branche 2222 : rapport de couverture lu par le développeur, `ExtracteurDocx` ligne 112, 9 sur 10. Méthode désassemblée (Debug) :
  dixième branche = nœud de type 0 ou 2, jamais rendu par `XmlReader.Read` ; `switch` réécrit en tests tous atteignables. DEB-A30
  (CDATA perdu) trouvée et corrigée au passage, test ajouté.
- Vérifié chez l'assistant : Vitest 1064 sur 1064, mutations MF211 et MF212 détectées, banc Chromium 24 sur 24 (cas « docx nommé txt »
  ajouté ; il échoue sur le build de PJ3) ; tests de l'extracteur sur banc de substitution, 14 sur 14 ; l'ancien code échoue au
  test CDATA. NON vérifié : tests Web, couverture, Edge.
- Comptes ESTIMÉS : Infrastructure 591 → 592, total 2305 ; couverture 100 / 100.
- Numéros pris : DEB-Q417, DEB-Q418, DEB-A30 ; mutations MF211, MF212.

## 22/12/2026 — PJ3b appliqué, critère 6 tenu ; PJ clos ; lot PJ4

- `Appliquer-Lot PJ3b` : 12 fichiers écrits et relus, commit `a97e30e`. Comptes MESURÉS : Infrastructure 592, total 2305, 0 échec ;
  Vitest 1064 sur 1064 ; « COUVERTURE CONFORME », lignes 5030/5030, branches 2218/2218 (100 / 100), égaux aux estimations.
- Edge, IIS local, PJ3b livré : barre « Expression Besoin Informatique » ; `docx-renomme.txt` accepté, 5 822 caractères (égal au
  manifeste de la sonde PJ0), propositions, réponse en 30,9 s. Critère 6 tenu.
- Lot PJ4 (documents seuls) : plan-v5 v5.8 (§3.9 : sept critères tenus, **PJ clos**), prompt de reprise, cette entrée. Contrôle de
  clôture de la V5 à la session suivante, lot PJ4b. Aucun numéro pris.

## 22/12/2026 — Session 20261222-192255 : contrôle de clôture de la V5, V5 close ; lot PJ4b

- Contrôle de clôture de la V5 (plan-v5 §6) : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt`, 374 entrées d'archive
  égales aux totaux de `MASQUAGE.txt`, une valeur masquée) ; « ÉTAT : conforme », HEAD `fcc77507f11c` (PJ4), 0 commit à publier,
  sauvegarde du jour sur HEAD ; `Compter-Tests` : 2305, 0 échec. Critères 1 à 4 tenus : **V5 close**, plan-v5 figé (v5.9).
- Vérifié chez l'assistant sur l'archive de HEAD (Node 22) : `tsc -b` sans erreur, Vitest 1064 sur 1064 (27 fichiers).
- Constaté : `docs/Benchmark des modèles d'IA d'Albert — Démonstrateur Expression de besoin.md`, versionné, n'était cité ni au
  prompt ni ici ; lu, aucun secret relevé ; ajouté à la cartographie du prompt (§4), avec les deux documents de déploiement.
- Lot PJ4b (documents seuls) : plan-v5 (§3.6, §6, version figée), prompt de reprise (état après la V5 ; ligne V5 du §1 remise
  dans le tableau, dont une ligne vide la séparait), cette entrée ; CRLF sans BOM comme les originaux. Aucune V6 décidée ;
  aucun numéro pris.

## 22/12/2026 — Session 20261222-192949 : contrôle d'ouverture ; lot HY5 (cartographie du prompt)

- Ouverture conforme : 8 pièces (tailles et SHA-256 de `PIECES.txt`), 374 entrées d'archive égales aux totaux de `MASQUAGE.txt` ;
  HEAD `15d3f7714578` (PJ4b), arbre propre, 0 commit à publier, sauvegarde du jour sur HEAD ; `Compter-Tests` : 2305, 0 échec.
  Critère de fin de PJ4b tenu.
- Développeur : « pas de V6 maintenant, traitons les 2 écarts mineurs si simples ».
- Lot HY5 (documents seuls) : `securite-exceptions.txt` (HY4, DEB-Q320) et `ExpressionBesoin/pipelines/` (W3), versionnés mais
  absents de la cartographie du prompt (§4), y sont ajoutés ; bloc ÉTAT et dernière mesure à jour ; cette entrée. Aucun numéro pris.
- Hors dépôt, projet Claude « Demonstrateur » : copie du prompt de reprise du 05/12/2026 à remplacer par celle de HEAD, note de
  passation de la V4 (17/12/2026) à supprimer, ses décisions étant inscrites au plan-v4 (DEB-Q325 à DEB-Q328).

## 22/12/2026 — HY5 appliqué ; lot HY6 (en-tête de la page Liste centré)

- HY5 : commit `a04bfa7`, publié, sauvegardé. Le prompt a ensuite été écrasé sur le disque par une copie de PJ4b en LF (blob
  `63400f0`), jamais commitée ; `git restore` indiqué. Le prompt de HY6 repart de la version commitée.
- **DEB-Q419** (22/12/2026, demande du développeur, capture à l'appui : « un détail d'affichage, centre les éléments de l'image
  dans la page ») : titre, texte d'accueil, « Nouvelle fiche » et « Graphiques » centrés ; le message d'erreur de « Nouvelle fiche »
  l'est aussi. Boutons du ménage (poste seulement), panneau « Graphiques » et tableau inchangés. Correctif d'affichage hors
  chantier, sans ouvrir de V6 ; plan-v5, figé, non touché.
- Lot HY6 : `Views/Home/Index.cshtml` seul (classe `text-center` de Bootstrap) ; ni TypeScript, ni CSS, ni test modifiés.
- Vérifié chez l'assistant : banc Chromium (build de HEAD, vue rendue par substitution, API imitée ; 1700, 1280 et 390 px, deux
  thèmes, avec et sans ménage) : écart au centre 0 px, témoin (vue d'avant) décalé de 12 à 710 px ; Vitest 1064 sur 1064.
  NON vérifié : compilation Razor, tests Web, couverture, Edge.
- Comptes attendus inchangés : 2305 ; Vitest 1064. Numéro pris : DEB-Q419.

## 23/12/2026 — Session 20261223-195611 : analyse critique du code, V6 ouverte ; lot CE0

- Ouverture : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 374 entrées d'archive, égales aux totaux de `MASQUAGE.txt`) ;
  HEAD `7ed8791f4763` (HY6), « ÉTAT : conforme » ; `Compter-Tests` : 2305, 0 échec.
- Demande du développeur : « juste une analyse du code produit », failles, freins, auto-analyse. Aucun chantier.
- Relevé de l'assistant : `Enregistrer` réécrit la fiche sans condition de version. Banc hors dépôt (SDK 10.0.404, Domain et
  Application compilés, dépôt en mémoire à l'upsert identique) : saisie perdue, fiche soumise revenue en brouillon et numéro
  réattribué, deux décisions acceptées, numéro calculé en double. Vitest rejoué : 1064 sur 1064 ; `npm audit` : 0 vulnérabilité
  connue. NON rejoués : tests .NET (nuget.org inaccessible à l'assistant) ; configuration réelle d'IIS non vue.
- Développeur : « ok pour la V6 et inscrire les erreurs ou les réflexes à développer pour traiter la concurrence et une demande
  supplémentaire pour prendre en compte la reprise des fiches publiées en production le 11/12/2026 ».
- Lot CE0 (documents seuls) : `specifications/plan-v6.md` (v6.0, créé : CE, JL, AC, RF ; erreurs et réflexes de concurrence §3.5),
  `harnais.config.psd1` (`Session.Documents` : plan-v6 ; BOM gardé), prompt de reprise (lignes de la V4 et de la V5 condensées),
  cette entrée ; CRLF comme les originaux.
- Écart signalé : le dépôt ne connaît qu'une publication déclarée le 12/12/2026 sur le serveur de développement (DEB-Q319), version
  jamais relevée ; « production, 11/12/2026 » est lu comme la même, à confirmer (DEB-Q422).
- Sonde RF0 livrée hors dépôt (base du serveur, copie, lecture seule, aucun contenu rendu) : essayée sur quatre bases fictives
  (schémas 1 et 4 saines, une fautive, un schéma inconnu) ; fautes détectées, bases inchangées à l'octet, aucun contenu au rapport.
  Non essayée sous Windows ni sur la vraie base.
- Numéros pris : DEB-Q420 à DEB-Q427 (Q422 à Q427 POSÉES) ; DEB-A31 à DEB-A37 ; lettres CE, JL, AC, RF.

## 23/12/2026 — CE0 commité ; lot CE1 (serveur de la concurrence des écritures)

- `Appliquer-Lot CE0` : 4 fichiers écrits et relus, « LOT CE0 APPLIQUÉ », commit `f70f6d6` ; `Publier-Branche -Confirmer` :
  `7ed8791..f70f6d6` ; `Sauvegarder-Depots` : 4 dépôts `ok`, Demonstrateur à `f70f6d68e7a3` ; harnais v1.20.0 (`4e931048f297`).
- Développeur : « recommandations ok » : DEB-Q422 à DEB-Q427 tranchées.
- Lot CE1 (plan-v6 v6.1, §3.6) : schéma SQLite 5 (`Fiches.Version`), upsert remplacé par `Creer` et `Remplacer` conditionnel,
  décision pure rejouée sur un conflit (trois essais, IA jamais rappelée), 409 `fiche.modifiee`, `version` en dernier de
  `FicheVue`. Corrige DEB-A31 côté serveur ; close avec CE2 (page).
- Vérifié chez l'assistant, sur substituts de xUnit et de Microsoft.Data.Sqlite : 2262 cas joués, aucun échec nouveau face au
  témoin ; mutations M167 à M186, 20 sur 20 ; Vitest 1064 sur 1064. NON vérifié : compilation et tests réels, couverture, vraie
  base.
- Trois tests Vitest alignés (ordre des derniers champs du contrat) ; aucun fichier de `ClientApp/src` modifié.
- Comptes ESTIMÉS : Application 452 → 485, Infrastructure 592 → 602, Web 502 → 505, total 2305 → 2351 ; Vitest 1064.
- Numéros pris : DEB-Q428 (à confirmer) ; mutations M167 à M186.

## 23/12/2026 — CE1 validé au poste ; lot CE2 (page de la concurrence des écritures)

- `Appliquer-Lot CE1` : 33 fichiers écrits ; 2351 tests (702, 485, 602, 505, 57), 0 échec ; couverture 100 / 100 (5132 lignes,
  2280 branches) ; commit `4122c07`, publié (`f70f6d6..4122c07`), 4 dépôts sauvegardés ; harnais v1.20.0 ; session
  `20261223-234352` préparée (8 pièces, non jointes : suite de la même conversation).
- Lot CE2 (plan-v6 v6.2, §3.7) : la page envoie la version affichée pour soumettre, décider, reprendre ; l'API l'exige (422
  `version.absente`) ; sur un refus de page dépassée, tout est relu et les saisies en cours sont gardées. DEB-A31 corrigée côté
  page ; close avec CE3.
- Vérifié chez l'assistant : banc Chromium à deux onglets, 16 sur 16, témoin CE1 12 échecs sur 16 ; 2257 cas .NET sur substituts,
  aucun échec nouveau ; Vitest 1083 sur 1083 ; mutations M187 à M195 et MF213 à MF227, 24 sur 24. NON vérifié : compilation et
  tests réels, couverture, Edge.
- Erreur de l'assistant au banc : le parcours seul échouait sur CE2 ET sur le témoin ; le scénario supposait « Valider » proposé à
  la seconde décision. Scénario corrigé ; l'écart de la page est réel et antérieur : DEB-A38.
- Comptes ESTIMÉS : Application 485 → 479, Web 505 → 506, total 2351 → 2346 ; Vitest 1064 → 1083.
- Numéros pris : DEB-Q429 (à confirmer ; DEB-Q428 soldée) ; DEB-A38 ; mutations M187 à M195, MF213 à MF227.

## 25/12/2026 — Session 20261225-142256 : CE2 validé au poste ; lot CE3 (DEB-A38, clôture de CE)

- Ouverture : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ; 379 entrées d'archive, égales aux totaux de `MASQUAGE.txt`,
  une valeur masquée) ; HEAD `6f99195b6dc1` (CE2), arbre propre ; « 2 point(s) d'ATTENTION » : 1 commit à publier, 1 non sauvegardé.
- Au poste, ensuite : 2346 tests (702, 479, 602, 506, 57), 0 échec ; couverture 100 / 100 (5138 lignes, 2284 branches) ; `main` à
  jour avec `origin/main` ; 4 dépôts sauvegardés, Demonstrateur à `6f99195b6dc1` ; Vitest 1083 sur 1083. Edge : non rapporté.
- Lot CE3 : `etat.ts` (décision remise à sa valeur initiale quand le statut change) et `dialogueEtat.test.ts` (test qui figeait
  l'ancien comportement aligné, décision gardée à statut égal, parcours complet ajouté) ; plan-v6 v6.3 (§3.8 : **CE clos**, DEB-A31 et
  DEB-A38 closes) ; prompt de reprise (lignes de la V4 et de la V5 du §3 condensées, taille) ; cette entrée.
- Recommandations de l'assistant sur DEB-A38 et DEB-Q429 : le développeur a envoyé les sorties sans y répondre. DEB-A38 est livrée,
  l'application du lot valant accord ; DEB-Q429 reste à confirmer.
- Vérifié chez l'assistant (Node 22) : `tsc -b`, `vite build`, Vitest 1084 sur 1084 ; banc Chromium, 2 sur 2, témoin en défaut 2 sur 2 ;
  mutations MF228 à MF230, 3 sur 3. NON vérifié : Edge, poste. Aucun fichier C# modifié : comptes .NET attendus inchangés (2346).
- Numéros pris : mutations MF228 à MF230.

## 25/12/2026 — Session 20261225-143458 : CE3 validé ; répétition locale de RF ; lot JL1 (journal sans contenu)

- Ouverture : 8 pièces conformes (379 entrées d'archive, égales aux totaux de `MASQUAGE.txt`) ; HEAD `c6db67b0671b` (CE3), publié et
  sauvegardé, « ÉTAT : conforme » ; 2346 tests, 0 échec. Sorties de Vitest et de la couverture de CE3 non transmises.
- Développeur : « confirmation deb-q429 ».
- Sonde RF0 introuvable sur le poste : réécrite hors dépôt (RF0b, puis RF0c : fausse alerte « copie modifiée » due au `-wal` vide que
  SQLite crée en lecture). Serveur inaccessible ce jour : relevé reporté.
- IIS local livré en CE3 (`Livrer-Executable`, « LIVRAISON RÉUSSIE ») : base migrée de 4 à 5, relevés identiques avant et après, aucune
  fiche réécrite (plan-v6 §6.4). Les cinq gestes dans Edge restent à rapporter.
- Développeur : « dès que j'aurais [accès] au serveur on déroulera la procédure sécurisée complète ; recommandation ok ».
- Lot JL1 (plan-v6 v6.4, §4.1) : `ResumeCorps` (pure) ; `CorpsRequete.Diagnostic`, `GestionnaireCorpsRequete` (échec non classé levé
  ici), `GestionnaireLimiteDebit`, `TranscripteurWhisper` ne citent plus aucun corps ; `ReponseTranscription.Extrait` supprimé.
  Corrige DEB-A32, étendue à trois chemins que l'analyse du 23/12 n'avait pas vus.
- Vérifié chez l'assistant (SDK 10.0.116, substituts de xUnit et du client OpenAI) : 370 cas, 0 échec (témoin 324) ; 12 échecs des
  nouveaux tests sur l'ancien code ; mutations M196 à M208, 13 sur 13. NON vérifié : vrais paquets, couverture, poste.
- Comptes ESTIMÉS : Infrastructure 602 → 648, total 2346 → 2392 ; Vitest 1084 inchangé.
- Numéros pris : DEB-Q430, DEB-Q431, DEB-Q432 (POSÉE) ; mutations M196 à M208.

## 25/12/2026 — JL1 validé ; session 20261225-154810 : AC ouvert ; lot AC1 (identité et origine)

- JL1 : commit `8926b9a`, publié (`c6db67b..8926b9a`), 4 dépôts sauvegardés ; 2392 tests, 0 échec ; couverture 100 / 100 (5170 lignes, 2306
  branches) ; Vitest 1084. Edge, IIS local en CE3 : les cinq gestes de concurrence et de reprise conformes, captures à l'appui.
- Ouverture : 8 pièces conformes (382 entrées d'archive, égales aux totaux de `MASQUAGE.txt`) ; HEAD `8926b9a2100e`, « ÉTAT : conforme ».
- Développeur : « oui, on cloisonne avec AC » (AC avant JL2, sonde RF0 versionnée).
- Lot AC1 (plan-v6 v6.5, §5.1) : identité exigée sur toute l'API sauf `api/sante` ; `ControleOrigine` (pure) avant l'authentification, 403
  `origine.refusee` ; message du front sur 401 ; `specifications/sondes/RF0/`. Révise DEB-Q166 et DEB-Q305.
- Falsification de requête REPRODUITE au navigateur sur l'ancien code (proposition acceptée par une page d'une autre origine), refusée avec AC1.
- Vérifié chez l'assistant : application web entière sur substituts, 547 cas, les 12 échecs du banc déjà là avant le lot ; Vitest 1086 ;
  mutations M209 à M219 et MF231, 12 sur 12. NON vérifié : Negotiate réel, vrais paquets, couverture, Edge.
- Comptes ESTIMÉS : Web 506 → 547, total 2392 → 2433 ; Vitest 1084 → 1086.
- Numéros pris : DEB-Q433 (à confirmer), DEB-Q434 ; mutations M209 à M219, MF231.

## 25/12/2026 — AC1 validé sur l'IIS local ; lot AC2 (droits par le créateur)

- AC1 : commit `2f0964c`, publié. Premier contrôle sur l'IIS local trompeur : le site servait encore JL1 (`8926b9a`), et la commande de
  l'assistant perdait un argument vide (`-d ""`) sous Windows PowerShell 5.1. Une fois AC1 livré (« LIVRAISON RÉUSSIE ») : 200, 401, 403 ;
  Edge : ok. Sorties des tests non transmises (« tout est ok pour le lot AC1 »).
- Développeur : fiches d'un autre auteur en lecture seule ; créateur seul valideur de sa fiche pour le POC (DEB-Q435, révise DEB-Q425).
- Lot AC2 (plan-v6 v6.6, §5.2) : `Droits` et `Personne` (Domaine, purs), exigés par les neuf cas d'usage qui écrivent ; 403
  `fiche.autreAuteur` ; `droits` en dernier de la consultation ; page en lecture seule. Schéma de la base inchangé (5).
- 104 appels des tests existants complétés de la personne qui agit, sans autre changement.
- Vérifié chez l'assistant (substituts) : 1844 et 555 cas, aucun échec nouveau ; Vitest 1098 ; mutations 23 sur 23 ; Chromium 13 sur 13.
  NON vérifié : poste, couverture, Edge, deux comptes Windows réels.
- Comptes ESTIMÉS : Domain 702 → 713, Application 479 → 483, Web 547 → 555, total 2433 → 2456 ; Vitest 1086 → 1098.
- Numéros pris : DEB-Q435 ; mutations M220 à M231, MF232 à MF242.

## 25/12/2026 — AC2 commité, livraison manquée ; lot AC2b (documents)

- `Appliquer-Lot AC2` : premier essai interrompu (sortie non transmise), 32 fichiers écrits ; second refusé, arbre non propre. Fichiers mis de
  côté par `git stash`, lot réappliqué : 2456 tests, 0 échec ; Vitest 1098.
- Couverture : 2 échecs d'Infrastructure sous la collecte (DEB-A39) ; 30 passages sans collecte, 0 échec ; commit `d51e90f` ensuite.
- `Livrer-Executable -Confirmer` : site IIS arrêté, contrôle sans réponse, « RETOUR ARRIÈRE FAIT » vers `2f0964c` ; relance refusée (HAR-Q40).
  Erreur de l'assistant : « site arrêté » demandé sans dire qu'il s'agit du `dotnet run`, ni de démarrer l'IIS avant de livrer.
- Lot AC2b (documents seuls) : constats d'AC2, DEB-A39, règle sur l'IIS local ; son HEAD porte AC2 sur l'IIS local. Edge à constater.
- Numéros pris : DEB-A39.

## 25/12/2026 — Sessions 20261225-173033 et 20261225-192921 ; lot AC3 (débit, nom de fichier)

- AC2b : commit `a26c8a4`, publié ; 2456 tests, 0 échec. Deux ouvertures au même HEAD, 8 pièces conformes chacune, archives identiques (393
  entrées). Version servie par l'IIS local non transmise.
- Edge, AC2 : sa propre fiche ok ; fiche d'un autre compte « pas vérifiable en ce moment ».
- Développeur : « recommandations ok » : découpage AC3 / AC3b, DEB-Q436 à DEB-Q440.
- Lot AC3 (plan-v6 v6.8, §5.3) : limite de débit par personne (`DecisionsDebit` pure, `CompteurDebit`, 429 `debit.depasse`), section `Debit`
  des réglages ; nom de fichier retiré de la marque ET de la mention relue dans l'historique (DEB-A37, second chemin trouvé à la lecture).
- Vérifié chez l'assistant (substituts) : 67 cas C# de plus et 1 cas Vitest, aucun échec nouveau ; mutations 20 sur 20 ; Chromium : refus lisible,
  message gardé. NON vérifié : poste, couverture, Edge, effet du prompt de documents sur le modèle.
- Comptes ESTIMÉS : Application 483 → 523, Infrastructure 648 → 652, Web 555 → 578, total 2456 → 2523 ; Vitest 1098 → 1099.
- Numéros pris : DEB-Q436 à DEB-Q440 ; mutations M232 à M251.

## 25/12/2026 — AC3 commité ; lot HY7 (plan des tickets, essai de `Creer-Tickets`)

- Ouverture (`20261225-200228`) : 8 pièces conformes, HEAD `1dd79ef` (AC3), 0 commit à publier, sauvegardé ; `Compter-Tests` : 2523, 0
  échec, égal à l'estimation d'AC3. Vitest, couverture, Edge et sonde de lecture d'AC3 non transmis.
- Développeur : accès à GitHub retrouvé ; l'essai de `Creer-Tickets` (HAR-T024, différé le 23/12/2026) est repris dans une session du harnais.
- DEB-Q441 (proposée le 23/12/2026 ; l'application de HY7 vaut accord) : fournisseur GitHub, un seul ticket public, DEB-T001 (DEB-HY3, erreurs
  des tests au journal Application de Windows) ; correction future : lot HY8. Écarté : mettre les chantiers de la V6 en tickets (doublon de
  plan-v6).
- Lot HY7 (documents et configuration) : `specifications/tickets.psd1` ; section `Tickets`, `HarnaisMinimal` 1.10.0 → 1.14.0. Désormais 9 pièces
  de session (`INVENTAIRE.txt`). Prompt : HAR-A7, HAR-A8 (closes) et HAR-Q48 (sans objet) retirées du §2.
- Vérifié chez l'assistant : lot appliqué par le module v1.20.0 (PowerShell 7) sur une copie du dépôt, puis aperçu, création et relance avec un
  FAUX `gh`. NON vérifié : `gh` réel, Windows PowerShell 5.1.
- Numéros pris : DEB-Q441, DEB-T001 ; lot HY8 réservé.

## 25/12/2026 — Session 20261225-195515, parallèle à celle de HY7 ; lot AC3b (zip AC3b2 ; en-têtes de sécurité, hôtes admis)

- AC3 : commit `1dd79ef` ; 2523 tests, 0 échec, égal aux estimations. 8 pièces conformes, archive de 401
  entrées. Couverture, Vitest et Edge non transmis.
- Première version du lot (`AC3b.zip`, bâtie sur `1dd79ef`) REFUSÉE par `Appliquer-Lot`, rien d'écrit : HY7 (`a0fae5f`) avait changé ce fichier et le
  prompt, et pris DEB-Q441. Lot rebâti sur `a0fae5f`, décisions décalées d'un numéro, livré sous le nom AC3b2.
- Développeur : « recommandations ok » : DEB-Q442 (empreinte du script), DEB-Q443 (politique élargie au poste), DEB-Q444 (arrêt si `AllowedHosts`
  est vide ou `*`).
- Lot AC3b (plan-v6 v6.9, §5.4) : `EnTetesSecurite` et `CompositionHotes` (purs, coquilles minces) ; `AllowedHosts` = `localhost` ; hôtes lus avant
  l'ouverture de la base ; jauge posée par le CSSOM.
- Erreur de l'assistant : « aucun style en ligne dans le front » annoncé à l'ouverture sur une recherche incomplète (`style:` passé à un
  utilitaire) ; le banc Chromium l'a démenti, une garde lit désormais les sources.
- Vérifié chez l'assistant : 38 cas C# et 8 cas Vitest de plus, aucun échec nouveau ; mutations 20 sur 20 ; Chromium : 0 violation, script
  injecté et encadrement bloqués, témoin en échec. NON vérifié : poste, couverture, IIS, Edge.
- Observé au banc, antérieur au lot, à confirmer dans Edge avant d'ouvrir une anomalie : à 1 280 px de large, le titre de la barre recouvre
  le mot « Maquette » (polices de Linux).
- Comptes ESTIMÉS : Web 578 → 616, total 2523 → 2561 ; Vitest 1099 → 1107.
- Numéros pris : DEB-Q442 à DEB-Q444 ; mutations M252 à M270, MF243.

## 25/12/2026 — Session 20261225-205122 ; AC3b validé ; lot AC4 (documents, clôture d'AC)

- AC3b : zip AC3b2, commit `49109f1`, publié et sauvegardé ; 13 fichiers du commit comparés au zip livré : identiques. `Compter-Tests` : 2561, 0
  échec, égal aux estimations. IIS local : `0.1.0+49109f1…`, hôte étranger → 400. Edge : ok. Couverture et Vitest non transmis.
- 9 pièces conformes, archive de 407 entrées ; harnais v1.20.0, HEAD `96918b9bc24f`.
- Lot AC4 (plan-v6 v6.10, §5.5) : critères d'AC relevés un à un ; AC clos avec une réserve (DEB-Q445) ; DEB-A33, DEB-A36, DEB-A37 closes. Prompt
  condensé. Aucun fichier de code.
- Relevé en passant : `docs/deploiement-serveur-Demonstrateur.md` porte des comptes de tests et un schéma périmés ; à reprendre avant RF (§6.3).
- Titre de la barre sur « Maquette » à 1 280 px (observé au banc d'AC3b) : question posée, sans réponse ; aucune anomalie ouverte.
- Numéros pris : DEB-Q445.

## 27/12/2026 — Session 20261225-205934 ; AC4 validé ; lot HY8 (DEB-T001, tests hors du journal de Windows)

- Ouverture : 9 pièces conformes, archive de 407 entrées, HEAD `2e92b9f` (AC4), publié et sauvegardé ; `Compter-Tests` : 2561, 0 échec.
- Développeur : « poursuivons », sur la recommandation « essai de `Creer-Tickets`, puis HY8 ». L'essai se joue AVANT HY8 : l'état d'un ticket se
  tire aussi des commits. Résultat à inscrire par le lot suivant.
- Lot HY8 : `JournalWindows` (tests) retire l'inscription du fournisseur `EventLog` ; appelé une fois, dans `UsineWeb`, dont héritent toutes
  les usines. Aucun fichier de `src` modifié : rien à livrer sur l'IIS local. DEB-HY3 corrigée.
- Relevé dans les sources de .NET 10.0.0 : l'hôte par défaut n'inscrit ce fournisseur que sous Windows, à partir du niveau « avertissement »,
  journal Application, source « .NET Runtime ».
- Vérifié chez l'assistant (SDK 10.0.116, substitut de xUnit) : les deux fichiers neufs compilés sans avertissement ; les 2 cas joués sur
  l'hôte par défaut d'ASP.NET Core, `EventLog` ajouté à la main ; mutations 3 sur 3, M273 (appel retiré) sur un substitut de `UsineWeb`. NON
  vérifié : compilation de `UsineWeb`, suite Web, Windows, journal Application (mesure avant / après au poste).
- Comptes ESTIMÉS : Web 616 → 618, total 2561 → 2563 ; Vitest inchangé.
- Numéros pris : mutations M271 à M273.

## 27/12/2026 — Session 20261227-152736 ; HY8 validé ; lot HY8b (documents : mesures de HY8)

- HY8 : commit `05acf37`, publié et sauvegardé ; ses 5 fichiers comparés au zip livré : identiques. 2563 tests, 0 échec, égal à l'estimation ;
  couverture : lignes 5396 sur 5396, branches 2430 sur 2430.
- Critère de DEB-T001 tenu : entrées « .NET Runtime » du journal Application pendant `Compter-Tests -Compiler`, 17 avant le lot, 0 après. Les 5
  du relevé d'origine ne comptaient que les erreurs ; le témoin de 17 compte tous les niveaux. DEB-HY3 close ; ticket à fermer sur GitHub.
- `Creer-Tickets` (harnais v1.21.0), joué trois fois avant HY8 : « RIEN À CRÉER », DEB-T001 déjà présent dans le suivi. Sa création n'a pas
  été vue dans une session de ce dépôt ; HAR-T024 se solde dans le harnais.
- Ouverture : 9 pièces conformes, archive de 409 entrées ; règles de travail complétées par OT27.
- Sonde de lecture : absente du dépôt et des pièces, son dossier est demandé au développeur.
- Lot HY8b : aucun fichier de code. Numéros pris : aucun.

## 27/12/2026 — Même session (20261227-152736) ; HY8b commité ; panne d'Albert ; DEB-A40 ; lot HY9

- HY8b : commit `bc8c9d0`, arbre propre ; 2 fichiers de documents.
- Sonde de lecture adaptée à AC3, hors dépôt (`C:\Dev\Sondes\Demonstrateur\AC3\Lecture\`) : le nom des fichiers n'est plus une source du
  jugement ; un nom de fichier cité ou une marque du prompt recopiée est une valeur inventée. Rien à changer pour l'identité, déjà envoyée à
  chaque requête : consigne d'AC1 reprise à tort par l'assistant. 83 tests sous Pester 3.4 et 4 ; mutations MP26 à MP29, 4 sur 4 ; réponses
  du 22/12/2026 rejouées par un faux site : 18 sur 18, 0 inventée, 92 sur 98 hors L9.
- Passage au poste (site `bc8c9d0`) : SANS RÉSULTAT, aucun envoi lu. Quota d'Albert lu en 0,4 s, mais aucun octet du modèle en 30 s (classement)
  ni en 60 s (rédaction), L1 comme L2. « Bonjour » envoyé à `gemma-4-31b-it` hors de l'application : HTTP 500 après 60,3 s. Panne d'Albert.
- **DEB-A40** (trouvée au journal de ce passage) : un délai dépassé était rendu `panne.technique` au lieu de `panne.reseau`. Le client OpenAI
  portait le même délai que le client HTTP, l'armait le premier et levait une `TaskCanceledException` sans `TimeoutException`, seule reconnue par
  `LimiteDebit.Classer`. Les tests fabriquaient l'exception attendue. Piste pour DEB-A27, non prouvée.
- Lot HY9 : `NetworkTimeout` infini (réglage prévu par la bibliothèque), le client HTTP seul maître du délai, lecture du corps comprise ;
  `DelaiDepasseTests` : IA muette, corps jamais terminé, annulation par l'agent. L'attente ne change pas (30 s, puis 60 s).
- Vérifié chez l'assistant : vraies sources de System.ClientModel (branche principale, 1.19.0-beta.1) et vrais maillons HTTP du projet ; client
  OpenAI, Microsoft.Extensions.AI et xUnit remplacés. Témoin (`bc8c9d0`) : 2 échecs sur 3, le défaut reproduit ; HY9 : 3 sur 3. Mutations M274
  (l'ancien réglage) à M276, 3 sur 3. NON vérifié : compilation du projet, versions exactes des paquets, couverture, Albert réel.
- Comptes ESTIMÉS : Infrastructure 652 → 655, total 2563 → 2566 ; Vitest inchangé.
- Numéros pris : DEB-A40 ; mutations M274 à M276, MP26 à MP29.

## 27/12/2026 — Session 20261227-182658 ; HY9 validé ; lot RF1 (préparation de la release)

- Ouverture : 9 pièces conformes, archive de 410 entrées, HEAD `24ba2c9` (HY9), publié et sauvegardé. `Compter-Tests` : 2566, 0 échec, égal à
  l'estimation (Infrastructure 655). Couverture de HY9 non transmise.
- Vitest mesuré chez l'assistant (Node 24.24.0, Linux) : 1107 sur 1107, égal à l'estimation d'AC3b.
- Développeur : Albert toujours indisponible, « avançons sur des sujets indépendants » (DEB-Q446).
- Lot RF1 (plan-v6 v6.11, §6.5) : reprise sur erreur de `release.yml` (DEB-A35, plus large que son énoncé) ; base copiée une fois libérée ;
  banc `specifications/sondes/RF1/` ; procédure de déploiement réécrite pour la V6, exemple des pipelines aligné. Aucun fichier C# ni
  TypeScript.
- Banc : 22 sur 22 ; témoin 5 sur 22 ; mutations 12 sur 12. NON vérifié : Windows PowerShell 5.1, IIS, Azure DevOps.
- Comptes inchangés : 2566 ; Vitest 1107.
- Numéros pris : DEB-Q446, DEB-Q447 ; mutations M277 à M288.

## 27/12/2026 — Même session (20261227-182658) ; RF1 validé ; lot RF1b (documents)

- RF1 : commit `897e1c7`, 7 fichiers ; 2566 tests, 0 échec ; banc 22 sur 22 sous Windows PowerShell 5.1.26100.
- DEB-Q312 (version d'Azure DevOps Server) : relevée par le développeur, postérieure à 2022. Tranchée par DEB-Q448 : `release.yml` inchangé.
  L'assistant annonçait que `download: build` risquait d'être refusé : retiré, la documentation dit que ce mot-clé accepte les artefacts de build.
- Lot RF1b : aucun fichier de code. Numéros pris : DEB-Q448.

## 28/12/2026 — Session 20261227-210537 ; RF1b validé ; panne d'Albert ; DEB-A41 ; lot HY10

- Ouverture : 9 pièces conformes, archive de 411 entrées, HEAD `e31da06` (RF1b), publié et sauvegardé. `Compter-Tests` : 2566, 0 échec.
- IIS local : `api/sante` rend `0.1.0+e31da06…`. `Livrer-Executable` refusé (HEAD déjà livré) : demandé par l'assistant sans faire lire
  `api/sante` d'abord, erreur déjà notée en GR3.
- Serveur : version `9980f3c` déclarée par le développeur dans sa demande de courriel aux testeurs ; `api/sante` non transmise.
- Panne d'Albert, page d'état lue : vers 09:38 UTC, infrastructure GPU en partie inaccessible, six alias `openweight-*` sans réponse,
  `openweight-large` en service ; à 11:19 UTC, tout en panne, façade comprise.
- Essai de `gpt-oss-120b` au poste (`IA__Profils__Albert__Modele`, aucun fichier modifié) : appel direct avec un message de l'assistant dans
  l'historique et un format imposé, JSON conforme en 4,1 s. La réponse vide de DEB-Q96 (10 sur 10 le 21/11) n'est pas reproduite, sur UN essai
  aux consignes différentes. `ministral-3-8b-instruct-2512` et `deepseek-v4-flash-0731` : HTTP 500 après 60 s. Invention non rejugée : l'essai
  dans l'application est tombé pendant la panne générale. DEB-Q96 et DEB-Q104 inchangées ; modèle de secours inscrit au reliquat.
- **DEB-A41** (journal de cet essai) : quota, classement et rédaction en HTTP 502, corps de 150 caractères, 357 ms en tout ; l'agent lisait
  « Service momentanément indisponible ; réessayer. ». `LimiteDebit.Classer` ne classait que 407, 429 et le 503 saturé.
- **DEB-Q449** (« ok pour HY10 » du développeur) : 500, 502, 504 et tout 503 sans signe de saturation → `panne.fournisseur`, « Albert est en
  panne ; votre message est conservé, réessayez plus tard. » ; jamais réessayé (un 500 arrive après 60 s). Écarté : `panne.reseau`, qui
  orienterait vers le proxy. Reste `panne.technique` : 400, 401, 403, 404, 422 et tout autre statut.
- Lot HY10 : `ClassePanne.Fournisseur`, une ligne de décision PURE dans `LimiteDebit.Classer`, un message dans `MessagesPanne` ; ni la page, ni
  les adaptateurs, ni le contrat à quatre champs ne changent. Quatre tests qui figeaient un 500 non classé passent au 400.
- Vérifié chez l'assistant (SDK 10.0.116 ; xUnit, client OpenAI, Microsoft.Extensions.AI et Agents remplacés) : tests d'`IA/` et de
  `MessagesPanne`, témoin (`e31da06`) 401 sur 401, HY10 418 sur 418 ; le cas du 502 ajouté au banc échoue sur le témoin. Mutations M289 à M299,
  11 sur 11. `tsc` et Vitest 1108 sur 1108 (Node 22). NON vérifié : `PannesAlbertApiTests`, compilé seulement ; vrais paquets,
  couverture, Edge.
- Comptes ESTIMÉS : Infrastructure 655 → 671, Web 618 → 620, total 2566 → 2584 ; Vitest 1107 → 1108. Les comptes des documents de déploiement et
  des pipelines (`TestsAttendus`) restent ceux du 27/12 : à changer sur mesure, avant la release.
- Numéros pris : DEB-Q449, DEB-A41 ; mutations M289 à M299.

## 28/12/2026 — HY10 validé et livré ; essai de gpt-oss-120b ; DEB-Q450, DEB-A42 ; lot HY10b (documents)

- HY10 constaté au poste (commit `605a3cb`) : Domain 713, Application 523, Infrastructure 671, Web 620, Architecture 57, total 2584, 0 échec ;
  lignes 5402 sur 5402, branches 2435 sur 2435 ; Vitest 1108 sur 1108 : égaux aux estimations. IIS local : `api/sante` rend
  `0.1.0+605a3cb…`, démarrage 13:12:33 UTC. NON constaté : le nouveau message affiché dans Edge pendant une vraie panne.
- Albert, page d'état à 13:07 UTC : modèles de secours mis en service (`openweight-small` = `ministral-3-8b-instruct-2512`, OCR, embeddings,
  rerank), `openweight-large` rétabli ; `openweight-medium` et `openweight-code` toujours en panne. `gemma-4-31b-it` n'y est pas nommé.
- Essai de `gpt-oss-120b` au poste, trois fiches jugées sur captures (données fictives) :

| Fiche | Constat |
| --- | --- |
| « Mon pc ne s'allume plus », 5 tours | 7 sur 7 ; aucune invention visible ; « Vous-même » en utilisateur concerné ; résumé proposé, valeurs mises bout à bout ; 5,8 s en moyenne |
| Logiciel de plannings, 9 tours visibles | aucune invention visible ; 9 sur 10, résumé jamais proposé ; 4,1 s en moyenne |
| Salle de réunion, 3 envois | hors périmètre dès le premier (0,7 s) ; disjoncteur au troisième |

- Les deux motifs du rejet de DEB-Q96 (réponse vide, invention) ne sont pas reproduits avec les consignes actuelles. Trois fiches ne valent
  pas les sondes.
- **DEB-A42** (OUVERTE) : « résumé » envoyé deux fois, le modèle l'écrit dans son message sans proposition pour la rubrique ; la relance
  redemande « résumé » sans fin. Le filet de DEB-Q160 (`Dialogue.ReponseALaQuestion`) exclut le résumé. Contournement : coller le texte
  dans la rubrique, puis Enregistrer. Correction envisagée : résumé composé par une fonction PURE à partir des valeurs retenues quand l'IA
  n'en propose pas, soumis à l'agent comme les autres. Aucune trace trouvée avec Gemma.
- **DEB-Q450** (développeur : « on peut inscrire Gpt-oss comme secours après validation par les sondes ») : `gpt-oss-120b` devient le modèle de
  secours APRÈS correction de DEB-A42 (condition ajoutée par l'assistant, l'application de HY10b valant accord) et sondes de classement et
  de parcours conformes. Bascule par la configuration seule (DEB-D8) ; bascule automatique non décidée. DEB-Q96 révisée à ce
  moment-là seulement ; DEB-Q104 inchangée.
- Quota affiché pour gpt-oss : 1 000 requêtes et 1 280 000 tokens par jour (Gemma : 500 et 2 460 000, sonde K4). Compteur en retard : 982 requêtes
  affichées avant et après au moins deux appels, à 12 minutes d'écart ; aucune consommation par tour n'en est déduite.
- Cosmétique, non numéroté : hors périmètre dit deux fois quand le message de l'IA commence par la marque sans son point
  (`Dialogue.MarquerHorsPerimetre` compare la phrase, point compris).
- Comptes des documents de déploiement et des pipelines portés à 2584 et 1108 ; la variable `TestsAttendus` d'Azure DevOps se change à la main.
- Numéros pris : DEB-Q450, DEB-A42.

## 28/12/2026 — Session 20261228-143446 ; HY10b validé ; état d'Albert ; lot HY11 (DEB-A42)

- Ouverture : 9 pièces conformes, archive de 411 entrées, HEAD `2004a05` (HY10b), publié et sauvegardé. `Compter-Tests` : 2584, 0 échec.
- Projet Claude : prompt de reprise remplacé par celui de HY10b ; `decision-modele-ia.md` complété (essai de gpt-oss, DEB-Q450, alias). Ce
  document ne vit que là ; le prompt le nomme désormais.
- Albert à 13:42 UTC : `openweight-medium` et `openweight-code` en panne depuis trois heures au moins, les autres alias en service. Alias relevés par
  le développeur (`GET /v1/models`) : `openweight-medium` = `gemma-4-31b-it`, `openweight-code` = `deepseek-v4-flash-0731`. « Bonjour » à Gemma :
  HTTP 500 après 59,6 s. La page d'état ne nomme que les alias : suivre la ligne `openweight-medium`.
- **DEB-Q451** (« HY11 : ok » du développeur) : résumé demandé que l'IA ne propose pas → l'application le propose, une ligne « libellé : valeur » par
  rubrique obligatoire RETENUE (saisie ou acceptée), selon la grille de la catégorie ; aucune retenue → phrase fixe qui invite à accepter d'abord
  (choix de l'assistant, annoncé avant l'accord : sans elle, la boucle demeurait). Seulement si le résumé est la seule rubrique encore à
  questionner. Écartés : reprendre le texte du message de l'IA (rien ne garantit qu'il ne contient que le résumé ni qu'il n'invente rien) ; y
  mettre les propositions en attente (l'agent peut encore les rejeter).
- Lot HY11 : `Dialogue.ResumeDesRubriques`, `Dialogue.InviterAAccepter` (purs, Domaine), appelés par `DecisionsFiches.ConclureTour` ;
  `ScenarioDialogue` reprend les deux textes du Domaine, valeurs inchangées. Ni les consignes de l'IA, ni le contrat, ni la base, ni la page ne
  changent. **DEB-A42 close** par ce lot, sous réserve de l'essai avec gpt-oss.
- Vérifié chez l'assistant (SDK 10.0.116 ; vraies assertions de xUnit, lanceur remplacé) : témoin (`2004a05`) Domain 713, Application 523,
  `ScenarioDialogueTests` 17, 0 échec ; HY11 : 723, 529, 17, 0 échec. Tests de `BoucleResumeTests` joués sur le témoin : 3 échecs, dont les deux
  « résumé » de suite. Mutations M300 à M313, 14 sur 14, dont M313 (grille du tour non transmise) après ajout d'un test. NON vérifié :
  Infrastructure (hors `ScenarioDialogue`), Web, vrais paquets, couverture, gpt-oss réel.
- Comptes ESTIMÉS : Domain 713 → 723, Application 523 → 529, total 2584 → 2600 ; Vitest inchangé. Les comptes des documents de déploiement et
  des pipelines (`TestsAttendus`) restent à 2584 : à changer sur mesure.
- Numéros pris : DEB-Q451 ; mutations M300 à M313.

## 29/12/2026 — Même session (20261228-143446) ; HY11 validé ; lot HY11b (documents)

- HY11 constaté au poste (commit `1a505f8`) : Domain 723, Application 529, Infrastructure 671, Web 620, Architecture 57, total 2600, 0 échec ;
  lignes 5423 sur 5423, branches 2449 sur 2449 : égaux aux estimations. Vitest non rejoué : aucun fichier du front dans le lot.
- Essai au poste avec Albert (profil `Localhost`, quota affiché de 1 000 requêtes, celui de gpt-oss), fiche « gestion des plannings » (données
  fictives, capture) : demande complète en un message, neuf rubriques proposées en 6,5 s, « résumé » en 2,5 s, résumé accepté, 10 sur 10.
  Le résumé est RÉDIGÉ, sans lignes « libellé : valeur » : l'IA l'a proposé elle-même, le filet de HY11 n'a pas servi. Il reste prouvé par les
  tests seuls ; son effet avec une IA qui oublie le résumé n'a pas été vu en réel. DEB-A42 close sur les tests.
- Quota affiché après cet essai : 997 requêtes sur 1 000, 1 271 396 tokens sur 1 280 000, soit 3 requêtes et 8 604 tokens (compteur parfois en
  retard, §28/12).
- Comptes des documents de déploiement et des pipelines portés à 2600 ; la variable `TestsAttendus` d'Azure DevOps se change à la main.
- Aucun numéro pris.

## 29/12/2026 — Même session (20261228-143446) ; HY11b commité ; sondes MS1 ; lot HY12 (nom du modèle à l'écran)

- HY11b : commit `2f6f5dd`, sauvegardé. `Publier-Branche -Confirmer` en échec depuis l'entreprise (code 128, limite connue) : repli
  `git push origin main` donné, sortie non transmise.
- Sondes MS1, hors dépôt (T1 et U complétées pour un modèle de secours, DEB-Q450) : reste du jour en tokens compris, site vérifié sur le modèle
  sondé, inventions dans les rubriques relevées. Mutations MP30 à MP38, 9 sur 9.
- Relevé `GET /v1/limits` pour gpt-oss : **10 requêtes par minute** (Gemma : 25), 128 000 tokens par minute, 1 000 requêtes et 1 280 000 tokens par
  jour. Classement en cours : 65 réponses, 6 rejouées après un 429, 0 en erreur, médiane 869 ms.
- **DEB-Q452** (demande du développeur : « indiquer le modèle utilisé dans la zone du dialogue gemma, gpt-oss plutot que openweight-medium ou
  large ») : `GET api/quota` rend `modele` en dernier, et le bandeau commence par « Modèle : gpt-oss-120b. ». Nom EXACT de la configuration, sans
  table de noms courts (elle serait à tenir à chaque changement) ; affiché aussi quand le quota est illisible ; rien en IA scénarisée. Limite : une
  configuration qui porterait un alias afficherait l'alias ; aucune n'en porte.
- **DEB-Q453** (POSÉE ; demande du développeur : « ajouter une colonne modèle à la liste des fiches pour trier et filtrer ») : le modèle n'est
  enregistré nulle part. Recommandation : le garder par RÉPONSE de l'IA (`Echanges.Modele`, schéma 6), la liste montrant les modèles distincts
  de la fiche ; fiches antérieures sans modèle, jamais deviné.
- Vérifié chez l'assistant : Vitest 1111 sur 1111 (témoin 1108), `tsc` et `vite build` verts (Node 22) ; `PointsQuotaTests`, `QuotaAlbertTests`
  et `LimitesAlbertTests`, 64 cas sur un vrai Kestrel (témoin 63), composition du site remplacée. Mutations MF244 à MF249, 6 sur 6 ; M314, 1 sur 1.
  NON vérifié : vrais paquets, couverture, `CompositionQuota`, Edge.
- Comptes ESTIMÉS : Infrastructure 671 → 672, total 2600 → 2601 ; Vitest 1108 → 1111. Documents de déploiement inchangés (2600, 1108) : à
  changer sur mesure.
- Numéros pris : DEB-Q452, DEB-Q453 ; mutations M314, MF244 à MF249, MP30 à MP38.

## 29/12/2026 — Session 20261229-113724 ; HY12 validé ; modèles de secours mesurés ; lot HY13 (colonne « Modèle »)

- Ouverture : 9 pièces conformes à `PIECES.txt`, archive de 413 entrées, HEAD `9b52df0` (HY12). Note de passation du projet Claude lue
  d'abord : elle corrigeait le prompt ; son contenu est porté ici et dans le prompt.
- HY12 constaté au poste (commit `9b52df0`) : Domain 723, Application 529, Infrastructure 672, Web 620, Architecture 57, total 2601, 0 échec ;
  couverture 100 / 100 ; Vitest 1111 : égaux aux estimations. « Modèle : … » devant le quota non encore confirmé dans Edge.
- Sondes MS1 terminées, puis ARRÊTÉES par le développeur (rien à relancer sans son accord) : gpt-oss 70/75 sur U1, une demande hors périmètre
  acceptée à tort sur T1 ; ministral 66/75 sur U1 ; DeepSeek non jugé (HTTP 500). Aucun modèle de secours admis : constat, la recherche reste
  ouverte. Détail : `specifications/essais-modeles-ia.md` et `decision-modele-ia.md`, qui ne vivaient que dans le projet Claude, versés au dépôt
  par ce lot après relecture (dépôt public).
- **DEB-Q454** (décision du développeur du 29/12/2026, numérotée par ce lot) : gemma est l'étalon ; un modèle de secours est admis s'il fait au
  moins aussi bien que lui, mêmes jeux, mêmes consignes. Précise la condition de DEB-Q450.
- **DEB-Q455** (POSÉE) : préciser la consigne de classement, qui ne distingue pas un compte bloqué d'une panne collective (U-I01 manqué par
  les trois modèles). Recommandation : d'abord dans les sondes, avec de nouveaux cas d'essai, gemma remesuré en premier. Attend l'accord de
  relancer des sondes.
- **DEB-Q453** (ACCEPTÉE par le développeur le 29/12/2026) : colonne « Modèle » de la liste. Le modèle peut changer au cours d'un dialogue : il est
  enregistré par RÉPONSE, et la fiche montre tous les siens, dans l'ordre de leur première réponse.
  - Porté si l'IA a contribué : assistant appelé, ou classifieur qui a répondu (arrêt hors périmètre, question fixe). Absent : message de
    l'agent, disjoncteur, réponse à la question fixe, IA scénarisée, tout échange antérieur (jamais deviné).
  - Nom CONFIGURÉ, jamais celui que la réponse annonce : le même que devant le quota (DEB-Q452).
  - Filtre : une fiche mixte sort pour chacun de ses modèles ; « Sans modèle » offert s'il y a lieu ; tri sur les noms à la suite, absents en fin.
- Lot HY13 : `Echange.Modele`, `InstantEchange.Modele`, `IAssistantIA.Modele` ; purs : `ModelesFiche.Des`, `DecisionsFiches.ModeleDuTour`,
  `Attribuer`, `TempsCumule.Joindre` ; schéma 6 (`Echanges.Modele`, `ALTER TABLE`, migrations 1 à 5 → 6, aucune donnée réécrite) ;
  `ResumeVue.Modeles` en dernier ; front `grille.ts`, `vue.ts`, `PageListe.ts`, `contrats.ts`. Aucune requête ni lecture de plus : le modèle est lu
  avec les instants des échanges. Sondes : RF0 admet le schéma 6 (RF0d), banc RF1 aligné (4 → 6).
- **Migration sans retour** : une version antérieure refuse une base au schéma 6. Sur l'IIS local, `Livrer-Executable` migre au premier démarrage :
  copier `C:\Dev\Demonstrateur-data-iis\fiches.db` (et `-wal`) avant, site arrêté, puis redémarrer
  le site (il doit répondre pour livrer). La base du profil `Localhost` migre de même au premier lancement.
- Vérifié chez l'assistant (SDK 10.0.116 ; code réel entier ; vraies sources d'assertions de xUnit, de Microsoft.Data.Sqlite, de
  `WebApplicationFactory` ; substituts : lanceur de tests, clients d'IA, Negotiate ; SQLite d'Ubuntu). Témoin (`9b52df0`) : 723, 529, 672, 620, 57,
  soit les comptes du poste, 13 échecs du banc (chemins Windows, valeur masquée, verrou, page d'erreur, SDK). HY13 : 723, 550, 675, 622, 57, les
  mêmes 13, aucun autre. Vitest 1133 sur 1133 (témoin 1111), `tsc` et `vite build` verts (Node 22). Mutations M315 à M334, 20 sur 20 ; MF250 à
  MF262, 13 sur 13. Banc RF1 : 22 sur 22 (PowerShell 7.4.6). RF0 : base migrée de 5 à 6 lue, schéma 7 refusé, aucun nom de modèle rendu.
- Chromium, vrai Kestrel, vraie base, IA imitée changeant de modèle en cours de dialogue : colonne, filtre par modèle (fiche mixte comprise),
  « Sans modèle », tri dans les deux sens, filtre gardé à l'actualisation, état stocké avant le lot relu ; aucune violation de la politique de
  contenu. Trouvé au banc, corrigé avant livraison : les noms se coupaient à leurs tirets ; chacun est désormais insécable.
- NON vérifié : vrais paquets, couverture, Windows, Edge, Albert réel, migration d'une vraie base.
- Comptes ESTIMÉS : Application 529 → 550, Infrastructure 672 → 675, Web 620 → 622, total 2601 → 2627 ; Vitest 1111 → 1133. Documents de
  déploiement et des pipelines portés aux mesures de HY12 (2601, 1111) ; ceux de HY13 à changer sur mesure, `TestsAttendus` d'Azure DevOps à la main.
- Numéros pris : DEB-Q454, DEB-Q455 ; mutations M315 à M334, MF250 à MF262.

## 29/12/2026 — Même session (20261229-113724) ; HY13 validé ; lot HY13b (documents)

- HY13 constaté au poste (commit `a6fe732`) : Domain 723, Application 550, Infrastructure 675, Web 622, Architecture 57, total 2627, 0 échec ;
  lignes 5472 sur 5472, branches 2473 sur 2473 ; Vitest 1133 sur 1133 : égaux aux estimations. DEB-Q453 faite. NON constaté : Edge, migration
  d'une vraie base.
- Relevé, sans suite : dans `maquettes.test.ts`, le premier chargement à la demande a pris 12,0 s au poste. Lenteur connue (DEB-A24 : graphe de la
  page Dialogue transformé à froid), sous le délai explicite du test ; à surveiller s'il s'en approche.
- Comptes des documents de déploiement et des pipelines portés à 2627 et 1133 ; `TestsAttendus` d'Azure DevOps se change à la main.
- Aucun numéro pris.

## 29/12/2026 — Même session (20261229-113724) ; HY14 validé ; lot HY15 (résumé demandé par un appel dédié)

- Écran de HY12 et HY13 confirmé par le développeur (modèle devant le quota ; colonne « Modèle », filtre gpt-oss : 2 fiches sur 91). Base du
  poste au schéma 6.
- Incident du matin, « Albert est injoignable » : noms non résolus au poste, à cause d'un contournement du proxy laissé dans le fichier des
  secrets de l'IIS local. Commande de retrait donnée, exécution non confirmée. Aucun défaut de l'application, mais **DEB-A43** relevée en lisant
  le code (OUVERTE, plan-v6 §7.2). Le même jour, gemma en panne chez Albert : essais menés avec gpt-oss, sans l'admettre comme secours.
- Lot HY14 (**DEB-Q456**, révise DEB-Q451 ; **DEB-A44**) : résumé oublié par l'IA composé des valeurs retenues, à défaut des propositions en
  attente ; `Dialogue.InvitationAccepter` supprimée. Mutations M335 à M341, 7 sur 7. Constaté au poste (commit `90b16b9`) : Domain 721,
  Application 550, Infrastructure 676, Web 622, Architecture 57, total 2626, 0 échec ; lignes 5471 sur 5471, branches 2477 sur 2477. Essai réel
  avec gpt-oss : résumé proposé alors que rien n'était accepté.
- Au même essai, le développeur relève un écart avec gemma : gpt-oss écrit le résumé dans le dialogue, et la rubrique reçoit une liste non
  rédigée. **DEB-Q457** (« accord ») : appel dédié au résumé. **DEB-A45** : sauts de ligne d'une proposition perdus à l'écran.
- Lot HY15 : purs `Dialogue.DemandeLeResume`, `Dialogue.MessageResume`, `ReponseIA.LireResume`, `DecisionsFiches.DemandeDeResume`,
  `PromptResume` ; `ContexteTour.ResumeDemande` ; troisième agent dans `AssistantIAAlbert` ; `ScenarioDialogue` au même contrat ; classe
  `proposition-valeur` (`white-space: pre-wrap`). Aucune requête de plus par tour ; ni base, ni API, ni consignes ordinaires changées. Un tour
  rejoué après un conflit garde son contrat de lecture.
- Vérifié chez l'assistant (banc de HY13) : 740, 553, 680, 622, 57, les 13 échecs habituels du banc, aucun autre ; mutations M342 à M355, 14 sur 14 ;
  Vitest 1133 sur 1133, `tsc` et `vite build` verts. Chromium, vrai Kestrel, IA scénarisée : « « Résumé » » envoyé après la relance, message fixe,
  résumé de neuf lignes affiché sur neuf lignes, aucune erreur de console.
- NON vérifié : Albert réel, donc la qualité du résumé rédigé, avec gemma comme avec gpt-oss ; couverture ; Edge.
- Comptes ESTIMÉS : Domain 721 → 740, Application 550 → 553, Infrastructure 676 → 680, total 2626 → 2652 ; Vitest inchangé (1133). Documents de
  déploiement et des pipelines portés à la mesure de HY14 (2626).
- Numéros pris : DEB-Q456, DEB-Q457, DEB-A43 à DEB-A45 ; mutations M335 à M355.

## 29/12/2026 — Session 20261229-152205 ; HY15 validé ; lot HY15b (documents)

- Ouverture : 9 pièces conformes à `PIECES.txt`, archive de 421 entrées, HEAD `65edcaf` (HY15).
- HY15 constaté au poste : Domain 740, Application 553, Infrastructure 680, Web 622, Architecture 57, total 2652, 0 échec : égaux aux
  estimations. Sorties de la couverture et de Vitest non transmises.
- Publié et livré sur l'IIS local, DEB-T001 fermé (développeur). `api/sante` non transmise ; le message fixe de HY15 à l'écran de l'IIS le prouve.
  L'IIS local joint Albert ; retrait du contournement du proxy non confirmé en toutes lettres.
- Essai réel, même demande (véhicules de service) : gemma sur l'IIS local, gpt-oss au poste. Verdict du développeur : résumé conforme, à une
  question pertinente près, que gemma pose en plus (critères de réussite). DEB-Q457 atteinte : elle ne portait que sur le résumé. Contenu de
  cette rubrique chez gpt-oss non relevé ; aucune conclusion sur son admission (DEB-Q454).
- DEB-A43 relue, toujours OUVERTE : précision au plan-v6 §7.2.
- Comptes des documents de déploiement et des pipelines portés à 2652 ; `TestsAttendus` d'Azure DevOps se change à la main.
- Aucun numéro pris.

## 29/12/2026 — Même session (20261229-152205) ; HY17 livré ; lot HY17b (défaut de HY17, documents)

- Confirmés par le développeur : couverture de HY15 conforme, contournement du proxy retiré de l'IIS local. HY16 (DEB-A43) différé.
- Relecture critique du code, à sa demande : six défauts, DEB-A46 à DEB-A51 (plan-v6 §7.2) ; DEB-A46 à DEB-A48 rejouées sur le vrai code.
- Lot HY17 (**DEB-Q458**, DEB-A46), commit `e5b45dc`, publié. Purs : `Incertitude.SansReponse`, `Dialogue.Inexploitable`, `Exploitables`,
  `Passer`, `ACompleter`, `RelanceACompleter` ; `RubriquesPassees` ; `passees` au codec. Ni schéma, ni API, ni consignes changés. Lot livré sans
  numéro, faute de document dans le même zip : ils sont pris ici. Vérifié chez l'assistant : Domain 779, Application 558, 149 tests
  d'Infrastructure, sur un substitut de xUnit (témoin : 740, 553, 141). Mutations M356 à M378, 23 sur 23. Comptes du poste non transmis.
- Essai du développeur (gemma, IIS local, imprimante en panne) : « je ne sais pas » à « Difficultés rencontrées » → question suivante, puis rubrique
  réclamée ; complétée dans le dialogue. **DEB-A52** vue sur ses écrans : résumé composé en liste, non demandé. La relance finale de HY17 est
  reconnue comme celle du résumé, et le message qui complétait la fiche passait pour sa demande.
- Lot HY17b : résumé composé seulement s'il était déjà la suite avant le message. Application 559, 0 échec ; mutation M379, détectée.
- Comptes ESTIMÉS : 779, 559, 688, 622, 57, total 2705. Documents de déploiement et des pipelines inchangés (2652) : à changer sur mesure.
- Numéros pris : DEB-Q458, DEB-A46 à DEB-A52 ; mutations M356 à M379.

## 30/12/2026 — Même session (20261229-152205), reprise ; lot HY18 (demande classée après un refus)

- HY17b à HEAD (`16c08cd`), publié. Essai du développeur (gemma, IIS local) : résumé rédigé en phrases. Comptes du poste non transmis.
- **DEB-A53** vue au même essai : « tableau blanc » refusé, puis « l'ordinateur ne s'allume plus » jamais classé (« Sans catégorie », 10/10).
  Aucune erreur de l'IA : l'application ne lui demandait rien. **DEB-Q459**, bâtie sur la reprise du développeur.
- Lot HY18, dans `DecisionsFiches` (pur) : `AClasser`, `DemandeInitiale`, `Trier` ; `RefusDuTriage`, `DepuisLeRefus`, `OuvreUneDemande`. Ni schéma,
  ni API, ni consignes changés. Trouvé par un test pendant l'écriture : après la réponse fixe, le message NON LU était classé à la place du
  nouveau ; corrigé dans le lot. Deux tests de comportement alignés (`TriageTourTests`, `DisjoncteurTests`) : ils figeaient l'ancienne règle.
- Vérifié chez l'assistant (substitut de xUnit) : Application 573, 0 échec (témoin : 559) ; mutations M380 à M393, 14 sur 14. Non joués :
  Domain, Infrastructure, Web, Architecture (aucun de leurs fichiers changé). ESTIMÉ : total 2719.
- Idée du développeur, classement de fin de dialogue : au reliquat (plan-v6 §8).
- HY18 écrit au poste, jamais commité : compilation refusée, trois CS8602 dans les tests (`FicheDe` peut rendre `null`). Le banc de l'assistant
  taisait ces avertissements, que le projet traite en erreurs ; il est désormais strict et a reproduit les trois. Relivré complet, **HY18b**.
- Numéros pris : DEB-Q459, DEB-A53 ; mutations M380 à M393.

## 30/12/2026 — Même session (20261229-152205) ; HY18b validé ; lot HY18c (documents, clôture)

- HY18b commité (`d204807`), publié (`git push origin main`), livré sur l'IIS local : « LIVRAISON RÉUSSIE », `0.1.0+d204807…`.
- Mesuré au poste : Domain 779, Application 573, Infrastructure 688, Web 622, Architecture 57, total 2719, 0 échec : égaux aux
  estimations. Couverture 5615 lignes sur 5615, 2603 branches sur 2603 ; Vitest 1133 sur 1133.
- Essai du développeur (gemma, Edge, IIS local), « comportement attendu conforme » : tableau blanc refusé ; « je ne sais pas » non classé ;
  « l'ordinateur ne s'allume plus » → « Assistance au poste », 7 rubriques, question « Personnes touchées ». DEB-Q459 confirmée, DEB-A53 close.
- **DEB-A54** relevée sur le même écran : « question en cours » sur une rubrique qui n'est pas la question posée. Au reliquat.
- Comptes des documents de déploiement et des pipelines portés à 2719 ; `TestsAttendus` d'Azure DevOps se change à la main.
- Numéro pris : DEB-A54.
