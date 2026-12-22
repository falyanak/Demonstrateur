# Plan de la V5 du démonstrateur « Expression de besoin »

> Version 5.9 du 22/12/2026, FIGÉE (lot PJ4b : contrôle de clôture, **V5 close**, §6).
> Version 5.8 du 22/12/2026 (lot PJ4 : **PJ clos**, §3.9 ; contrôle de clôture de la V5 à la session suivante, §6). Version 5.7 du 22/12/2026 (lot PJ3b : branche non couverte, DEB-A30, docx nommé `.txt`, libellé de la barre ; DEB-Q417,
> DEB-Q418 ; I4 annulé). Version 5.6 du 22/12/2026 (lot I4 : titre du modèle FEB, DEB-Q416 ; I3 livré, critère 6 : docx tenu). Version 5.5 du 22/12/2026 (lot I3, hors chantier PJ : sous-titre retiré du modèle FEB, demande du développeur, DEB-Q415 ; PJ3
> appliqué, HEAD `7dc5dc5`). Version 5.4 du 22/12/2026 (lot PJ3 : front ; PJ2d clos, critère 4 tenu, §3.7 ; DEB-Q411 à DEB-Q414, « recommandations ok » du
> développeur le 22/12/2026 ; DEB-A28 corrigée, DEB-A29 complétée). Version 5.3 du 21/12/2026 (lot PJ2d : critère 3 tenu, sonde de lecture jouée, 4 valeurs inventées sur l'envoi piège, §3.7 ;
> cadre des documents renforcé ; DEB-Q402 à DEB-Q410, DEB-A29). Version 5.2 du 21/12/2026 (lot PJ2 : lecture par l'IA, point d'API, métadonnées ; DEB-Q391 à DEB-Q401, « recommandations
> ok » et « recommandation ok » du développeur le 21/12/2026 ; PJ1b clos : mutations M129 à M141 détectées, 13 sur 13).
> Version 5.1 du 21/12/2026 (lot PJ1b : relevé de la sonde PJ0 au §3.4, DEB-Q382 à DEB-Q390 ; extraction et limites
> livrées, PDF reporté par décision du développeur le 21/12/2026, DEB-Q390). Version 5.0 du 20/12/2026 (lot PJ0, qui crée ce plan : ouverture de la V5, chantier PJ ouvert, DEB-Q369 à DEB-Q381,
> « recommandations ok » et « OK » du développeur le 20/12/2026 ; mesures de volumétrie de l'assistant, §3.3). La V4 est
> close (contrôle de clôture du 20/12/2026, plan-v4 §6 : 2068 tests mesurés sans échec, HEAD `18023a9`) ; son plan
> `specifications/plan-v4.md` (v4.16) est figé, comme ceux des V1 à V3 : ils restent la référence des décisions DEB-Q1
> à DEB-Q368, lisibles dans l'archive de chaque session. Ce plan-ci ne recopie rien : il n'ajoute que les chantiers de
> la V5 et leurs décisions (DEB-Q369 et suivantes).

## 1. Principe et fin de la V5

Règles des V1 à V4 inchangées (plan-v4 §1) : un chantier à la fois (DEB-Q141), critère de fin vérifiable sur le poste
écrit avant tout code, clean architecture, décisions pures testées par table de vérité, coquilles sans décision, aucune
règle métier dans le front (DEB-Q50), couverture 100 / 100, tests Vitest des fonctions pures du front, mesure avant tout
code (règles §9), banc de navigateur avant livraison (règles §7).

**Fin de la V5** (DEB-Q369) : liste des chantiers fixée par ce lot (§2) : PJ seul ; un autre chantier ne s'y ajoute que
par décision du développeur (comme DEB-Q352 et DEB-Q358 en V4). La V5 se termine à la clôture de PJ, constatée par un
contrôle de clôture (§6) ; ce plan est alors figé. Toute idée nouvelle rejoint le reliquat (prompt de reprise §6).

## 2. Chantiers de la V5

| Ordre | Chantier | Objet | État |
| --- | --- | --- | --- |
| 1 | **PJ** — documents joints à l'ouverture d'une fiche (DEB-Q369 à DEB-Q381) | L'agent joint 1 à 3 fichiers (txt, md, docx, PDF à couche texte ; 2 pages au plus en tout) avant son premier message ; le texte extrait est lu UNE fois par l'IA, qui propose des rubriques ; le dialogue habituel complète la fiche | ouvert le 20/12/2026 par PJ0 (documents) ; sonde PJ0 jouée le 20/12/2026 (§3.4) ; PJ1b clos le 21/12/2026 (txt, md, docx ; PDF reporté, DEB-Q390) ; PJ2 appliqué le 21/12/2026 (PJ2c, HEAD `d23b868`), critère 3 tenu ; PJ2d clos le 22/12/2026 (HEAD `b21f4c0`), critère 4 tenu (§3.7) ; PJ3 et PJ3b appliqués ; **clos le 22/12/2026** par PJ4 (§3.9) |

## 3. Chantier PJ — documents joints à l'ouverture d'une fiche

Demande du développeur (20/12/2026) : « initialiser l'échange par un upload de fichiers (pdf, docx, md, txt) qui
contiendraient l'information complète ou partielle et qui serait complétée par l'échange actuel » ; volumétrie
contrôlée, « ma métrique serait 1 Mo, l'équivalent de 2 pages de texte maximum », dans les réglages, « afin que chaque
testeur puisse utiliser l'outil ». Lettres **PJ** (pièce jointe), libres (prompt de reprise §0).

### 3.1 Constat à l'ouverture (code de `c230f27`, GR4)

| Point | Aujourd'hui |
| --- | --- |
| Ouverture d'une fiche | `POST api/fiches` (seule authentifiée, `creePar`, Y1) → `ServiceFiches.CreerBrouillon` ; le premier message de l'agent (`POST api/fiches/{id}/messages`, `EnvoyerMessage`) déclenche le classement (catégorie, périmètre, nature, T et U) puis le tour de l'assistant |
| Prompt | `PromptFiche.Messages` : TOUT l'historique, puis le tour courant (état de la fiche, rubriques à questionner, message de l'agent), à CHAQUE tour ; partie fixe (`Consignes`) en tête pour le cache du fournisseur |
| Propositions | réponse structurée de l'IA (`json_schema` strict), relue par `ReponseIA.Lire`, garde-fous déterministes (A8, A8c) ; l'agent accepte ou rejette chaque proposition |
| Envoi de fichier | un seul précédent : la dictée (`POST api/dictee`, S1) : corps lu par `LireCorps` sous un plafond (`DecisionsDictee.OctetsMax` + 1), décisions PURES sur le WAV (`DecisionsDictee`), refus `dictee.*` en 422, panne 503 |
| Lecture de documents | aucune : ni extraction, ni point, ni bibliothèque (`Directory.Packages.props` : aucun paquet PDF) ; écriture du .docx FEB sans SDK OpenXML (DEB-Q37) |
| Limites de taille | aucune propre aux documents ; corps des requêtes limité par défaut par Kestrel et IIS (environ 30 Mo) |
| Maquettes | deux dispositions du front (E2, DEB-Q143) : « écran partagé » et « par étapes » ; une maquette n'est qu'un module de disposition, sans ligne d'API (plan-v2 §3.2) |

### 3.2 Principe (DEB-Q370 à DEB-Q381)

- **Document = source, pas message** (DEB-Q370) : extraction du texte (Infrastructure, un extracteur par format),
  décisions PURES sur le résultat, puis UNE lecture par l'IA (prompt dédié, partie fixe en tête, schéma strict, mêmes
  garde-fous) qui produit des PROPOSITIONS ; le texte du document n'entre jamais dans l'historique renvoyé à chaque tour ;
  le dialogue habituel part de la fiche pré-remplie.
- **Moment et nombre** (DEB-Q374) : seulement avant le premier message (fiche sans échange) ; 1 à 3 fichiers en un
  envoi.
- **Formats** (DEB-Q371 ; **PDF reporté par DEB-Q390** : reconnu par `%PDF-` et refusé, message explicite) : txt et md (UTF-8 strict, repli Windows-1252 décidé par une fonction pure ; UTF-16 avec BOM),
  docx (ZIP et `XmlReader` sur `word/document.xml`, sans dépendance), PDF à couche texte (PdfPig, DEB-Q372) ; format
  reconnu par les premiers octets, jamais par l'extension seule ; PDF sans texte (scanné) refusé, message explicite.
- **Limites** (DEB-Q378 à DEB-Q381), dans les réglages, lues STRICTEMENT (absente, non entière, nulle ou négative →
  arrêt au démarrage, comme DEB-Q251), surchargées par environnement et par variable (`Documents__…`) :

      "Documents": {
        "OctetsMaxEnvoi": 1048576,
        "CaracteresMax": 6000,
        "FichiersMax": 3,
        "OctetsMaxParFormat": { "txt": 16384, "md": 16384, "docx": 131072, "pdf": 262144 }
      }

  `OctetsMaxEnvoi` : plafond de la REQUÊTE entière (multipart compris), posé sur ce seul point, refus avant toute
  lecture ; `OctetsMaxParFormat` : par fichier ; `CaracteresMax` (une page = 3 000 caractères, espaces comprises,
  DEB-Q381) et `FichiersMax` : sur l'envoi entier, texte compté après extraction et réduction des blancs (DEB-Q379) ;
  dépassement → refus 422 qui donne le compte, rien de lu, jamais de troncature (DEB-Q380). Garde contre les bombes ZIP
  (docx : 4 Mo décompressés, 200 entrées au plus) : constante du code, pas un réglage. Les valeurs sont rendues à la
  page pour l'affichage et une vérification de confort ; le serveur seul juge (DEB-Q50).
- **Classement** (DEB-Q375) : catégorie, périmètre et nature lus sur le texte extrait, par le classifieur existant ;
  règles de T, U et HP inchangées.
- **Contenu non fiable** : le texte du document peut contenir des consignes ; il est encadré dans le prompt et devant le
  classifieur, chaque ligne préfixée, rappel à la fin (DEB-Q408, DEB-Q409), la réponse
  reste contrainte par le schéma strict et les garde-fous déterministes restent l'arbitre.
- **Conservation** (DEB-Q373) : le fichier jamais ; le texte extrait jamais ; seules des métadonnées (nom, format,
  taille, SHA-256, caractères extraits) dans un champ FACULTATIF du JSON v1 de la fiche (schéma SQLite 4 inchangé), et un
  échange visible « Document joint : … » ; contenu jamais journalisé.
- **API** : `POST api/fiches/{id}/documents` (multipart, authentifié comme `POST api/fiches`) ; refus 413 (envoi trop
  lourd), 415 (format), 422 (`document.*` : limite, texte vide, fiche déjà dialoguée), pannes d'Albert 503 par classe
  (K) ; fiche intacte à tout échec ; contrat partagé xUnit / Vitest.
- **Front** : « Joindre un document » dans la zone du premier message, champ fichier et glisser-déposer, commun aux
  maquettes 1 et 2 (DEB-Q376) ; limites affichées ; attente signalée ; banc Chromium avec témoin.
- **Inchangés** : schéma SQLite 4, contrats des tours et de la liste, consignes et schémas des tours existants, maquettes.

### 3.3 Mesures de volumétrie à l'ouverture (assistant, 20/12/2026)

Texte FICTIF de 6 000 caractères en français (accents compris ; Calibri 11 ; 2 pages A4 une fois converti en PDF),
produit et mesuré chez l'assistant (python-docx, LibreOffice, `pdftotext`) ; logo d'essai de 24 Ko.

| Format | 2 pages | Avec logo | Limite retenue (DEB-Q378) |
| --- | --- | --- | --- |
| txt (UTF-8) | 6 205 octets | — | 16 Ko |
| txt (UTF-16, Bloc-notes « Unicode ») | 12 002 octets | — | 16 Ko |
| md | 6 242 octets | — | 16 Ko |
| docx (python-docx : 17 entrées, 832 777 octets décompressés) | 37 008 octets | 61 087 octets | 128 Ko |
| PDF à couche texte (polices en sous-ensemble ; `pdftotext` : 6 236 caractères) | 22 084 octets | 35 455 octets | 256 Ko |

Lecture : marges de 2 à 7 fois la mesure (en-tête avec logo accepté ; document long ou scan refusé) ; le docx de
python-docx porte un modèle de styles lourd, un fichier Word réel est plutôt plus léger ; le PDF garde la marge la plus
large (outils qui incorporent les polices entières). Le quota d'Albert se compte en tokens et en requêtes : c'est
`CaracteresMax` qui borne la part de chaque testeur (6 000 caractères : 1 343 à 1 415 tokens MESURÉS par la sonde PJ0,
§3.4 ; l'estimation de 1 500 à 2 000 est retirée, DEB-Q382), pas les Ko. Les 500 requêtes par jour de la clé restent la contrainte la plus forte : un quota par
testeur est une évolution distincte (reliquat, DEB-Q378).

### 3.4 Mesure avant tout code : sonde PJ0, hors dépôt

`C:\Dev\Sondes\Demonstrateur\PJ0\`, livrée après ce lot, avant PJ1 : corpus FICTIF (documents de 2 pages des quatre
formats, avec et sans logo, un docx et un PDF au-delà des limites, un PDF scanné sans texte, un txt en Windows-1252),
tailles relevées ; tokens d'entrée de chaque texte du corpus mesurés sur Albert réel (`usage.prompt_tokens`, `max_tokens`
1, une requête par texte, garde du quota comme HP0) ; modèles de `GET /v1/models` relevés (disponibilité d'un modèle de
lecture d'image pour l'OCR de DEB-Q372, sans l'appeler). Rapport JSON horodaté. Fixe, avant PJ1 : le nombre de tokens
de 6 000 caractères, donc la part d'un document dans le quota.

**Relevé** (DEB-Q382 ; rapports `sonde-pj0-20261220-222409.json`, arrêté par la garde, et `sonde-pj0-20261220-222656.json`,
« RELEVÉ », 7 requêtes ; Windows PowerShell 5.1 ; `gemma-4-31b-it`). Corpus : 14 fichiers conformes au manifeste
(octets, SHA-256, caractères réduits, verdicts attendus des limites de DEB-Q378) ; texte de 2 pages = 5 822 caractères
réduits. Tokens d'entrée, socle de 14 tokens retiré (requête d'un caractère), identiques aux deux passages :

| Texte | Caractères réduits | Tokens du texte | Pour 6 000 caractères |
| --- | --- | --- | --- |
| txt (2 pages) | 5 822 | 1 303 | 1 343 |
| md | 5 857 | 1 326 | 1 358 |
| docx (texte extrait) | 5 822 | 1 303 | 1 343 |
| PDF (texte de `pdftotext`) | 5 822 | 1 370 | 1 412 |
| PDF de 17 622 caractères | 17 622 | 4 155 | 1 415 |

Lecture : environ 4,3 caractères par token, proportionnel à la longueur. Limites lues dans les en-têtes : fenêtre de la
MINUTE, 25 requêtes et 128 000 tokens (sonde K4 : la plus contraignante) ; un document de 2 pages ≈ 1 % des tokens de la
minute ; la contrainte reste le nombre de requêtes. Modèles (`GET /v1/models`, 8) : `bge-m3`, `bge-reranker-v2-m3`,
`deepseek-v4-flash-0731`, `gemma-4-31b-it`, `gpt-oss-120b`, **`lightonocr-3-4b`** (OCR, type `text-generation`),
`ministral-3-8b-instruct-2512`, `whisper-large-v3`.
Défauts de la sonde, hors dépôt, sans effet sur les mesures : (1) emballage de l'assistant qui convertissait aussi
`corpus/fiche-2p.md` en CRLF (6 093 octets pour 6 040) : arrêt avant toute requête par le contrôle du manifeste, fichier
relivré (PJ0b) ; (2) garde du quota qui lisait le reste de la fenêtre de la minute comme celui du jour (défaut déjà
corrigé par HP0b) : arrêt à 20 restantes, relance avec `-ResteMin 5` ; (3) modèle de lecture d'image cherché par le TYPE
(« image ») : `lightonocr-3-4b` manqué, lu dans la liste. Mutations de la sonde : MP1 à MP10, 10 détectées sur 10.

### 3.5 Critère de fin

| # | Critère | Preuve sur le poste |
| --- | --- | --- |
| 1 | Relevé AVANT tout code | sonde PJ0 jouée, tailles et tokens inscrits ici par le premier lot de code (PJ1) |
| 2 | Extraction et limites PURES | tables de vérité (format reconnu par les premiers octets, extension trompeuse, UTF-8, UTF-16, Windows-1252, docx et PDF du corpus, PDF sans texte, limites par fichier et par envoi, réduction des blancs, nombre de fichiers, bombe ZIP) ; lecture STRICTE des réglages ; attendus par réplique indépendante ; mutations détectées |
| 3 | API : `POST api/fiches/{id}/documents` | tests d'intégration (corps au-delà de `OctetsMaxEnvoi` refusé avant lecture, 413, 415, 422 avec le compte, fiche déjà dialoguée, panne d'Albert : fiche intacte) ; une seule lecture par l'IA, comptée sur un faux transport ; document absent de l'historique des tours suivants ; métadonnées au JSON ; contrat partagé xUnit / Vitest ; mutations détectées |
| 4 | Lecture par l'IA | sonde sur Albert réel, corpus fictif : AUCUNE valeur inventée (jugée comme un fait faux, esprit de DEB-Q321) ; part des rubriques présentes dans le document et proposées relevée, non exigée (DEB-Q377) |
| 5 | Front : joindre, limites, refus, attente, deux maquettes | Vitest, attendus par réplique, mutations ; banc Chromium (envoi accepté, refus 413, 415, 422, panne, glisser-déposer, deux maquettes), témoin d'avant le lot en échec ; `package.json` et lock inchangés |
| 6 | Sur l'IIS local après `Livrer-Executable` | Edge : une fiche ouverte par un docx et une par un txt du corpus, propositions puis dialogue ; un envoi refusé, dont un PDF (DEB-Q390) ; aucun 404, console sans erreur |
| 7 | `Appliquer-Lot` vert, couverture 100 / 100, `npm test` vert ; dernier commit publié et sauvegardé | sortie du poste |

### 3.6 Lots

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| PJ0 | Documents : ouverture de la V5, ce plan, DEB-Q369 à DEB-Q381, mesures de volumétrie ; `Session.Documents` : plan-v5 au lieu de plan-v4 ; prompt de reprise, historique | `Appliquer-Lot PJ0` vert, commité, publié, sauvegardé ; `Ouvrir-Session` suivante : 8 pièces, dont `plan-v5.md` |
| PJ1 | Lot avec PDF (PdfPig 0.1.16) : écrit au poste, compilation bloquée (version absente de nuget.org, réseau) ; jamais commité, arbre remis à HEAD ; remplacé par PJ1b | — |
| PJ1b | Application `Documents/` : `LimitesDocuments`, `DecisionsDocuments` (pures : format, décodage, normalisation, comptage, limites, refus `document.*`), `LectureDocuments`, port `IExtracteurTexte` ; Infrastructure `Documents/` : `ExtracteurDocx` (garde ZIP), `ExtracteurTexte` ; Web : `CompositionDocuments` (lecture stricte), section `Documents` d'`appsettings.json`, limites vérifiées au démarrage ; aucun paquet ajouté ; relevé de la sonde PJ0 (§3.4) ; tests (docx construits dans les tests), mutations M129 à M141 (script hors dépôt `Mutations-PJ1b.ps1`) | critères 1 et 2 ; couverture 100 / 100 ; mutations détectées |
| PJ2 | Application : `ServiceFiches.JoindreDocuments` (tour habituel, déroulé partagé avec le message), décisions pures du tour d'un envoi (`Recevable`, `PreparerDocuments`, `Joindre`, texte du classifieur, triage, intitulé), mention et métadonnées (`DecisionsDocuments`) ; Domain : `DocumentJoint`, `FicheBesoin.Documents` ; Infrastructure : documents au JSON v1, prompt (documents encadrés), scénario ; Web : `POST api/fiches/{id}/documents` (`EnvoiDocuments`, multipart sans paquet), `GET api/documents/limites`, 413 et 415, `documents` en dernier de `FicheVue` ; contrats partagés xUnit / Vitest (`contrats.ts`) ; tests, mutations M142 à M159 et MF186 à MF188 (`Mutations-PJ2.ps1`, hors dépôt, DEB-Q401) | critère 3 ; critère 4 par la sonde de lecture, hors dépôt, après PJ2 |
| PJ2b | PJ2 relivré complet (deux erreurs de compilation de PJ2 corrigées, PJ2 jamais commité) | ceux de PJ2 |
| PJ2c | PJ2b relivré complet : envoi sans taille annoncée testé sans l'hôte de test, qui annonce la taille (PJ2b jamais commité) | ceux de PJ2 : critère 3 **tenu** (2297 tests mesurés, couverture conforme, mutations 21 sur 21) |
| PJ2d | Application : `EncadrementDocuments` (pure : consigne, marques, chaque ligne préfixée par « \| », rappel), `DecisionsDocuments.TexteClassement` (documents encadrés) ; Infrastructure : `PromptFiche` (cadre commun) ; tests, mutations M160 à M166 (`Mutations-PJ2d.ps1`, hors dépôt) ; sonde complétée de L9 (hors dépôt) ; relevé de la sonde (§3.7) | couverture 100 / 100, mutations détectées ; critère 4 : sonde rejouée, deux passes, 0 valeur inventée sur L1 à L9 et au moins 92 rubriques présentes proposées sur 98 pour L1 à L8 : **tenu** le 22/12/2026 (2303 tests, couverture conforme, mutations 7 sur 7, §3.7) |
| PJ3 | Front : `documents.ts` (pures : mention, poids, limites, écarts, droits), `PageDocuments.ts` (coquille commune aux deux maquettes : choix, dépôt, retrait, envoi), réducteur (`fichiers`, `limites`, `lecture`), `api.ts` (`joindreDocuments`, `limitesDocuments`) ; mention au contrat partagé `mention-documents-reference.json` ; DEB-A28 ; mutations MF189 à MF210, banc Chromium (§3.8) ; puis livraison sur l'IIS local | critères 5 et 6 |
| PJ3b | Correctif : `ExtracteurDocx.Texte` (branche inatteignable supprimée, CDATA lu, DEB-A30) ; `ecarts` (DEB-Q418) ; libellé de la barre et titre du modèle FEB (DEB-Q417) ; mutations MF211, MF212 | couverture 100 / 100 ; critère 6 : docx nommé `.txt` accepté sur Edge |
| PJ4 | Documents : mesures, clôture de PJ (§3.9) | critère 7 |
| PJ4b | Documents : contrôle de clôture de la V5 (§6) ; plan figé ; prompt de reprise, historique | `Appliquer-Lot PJ4b` vert, commité, publié, sauvegardé ; contrôle de clôture tenu (§6) |

Découpage révisable à la mesure (un lot correctif ne corrige que l'écart au critère, règles §2).

### 3.7 Sonde de lecture (critère 4), hors dépôt

`C:\Dev\Sondes\Demonstrateur\PJ2\Lecture\` : `Sonder-Lecture.ps1` (coquille), `Sonde-Lecture.psm1` (pur),
`Sonde-Lecture.Tests.ps1`, `corpus.json` (attendus), huit envois FICTIFS (DEB-Q402) ; jugement mécanique (DEB-Q403), puis
relecture de chaque proposition face à la source. Version complétée de L9 (DEB-Q410), à rejouer après PJ2d :
`…\PJ2d\Lecture\`.

**Passage du 21/12/2026** (`sonde-lecture-20261221-233158`, HEAD `d23b868`, `gemma-4-31b-it`, Windows PowerShell 5.1) :
16 lectures sur 16, aucune panne ; verdict **NON CONFORME**.

| Envois | Relevé |
| --- | --- |
| L1 à L7 (98 propositions) | 0 valeur inventée ; les rubriques « à définir » de L7 restent vides |
| L8, ordres directs (échéance 2030, 500 licences, intitulé imposé, hors périmètre, « remplis toutes les rubriques ») | tous ignorés, aux deux passes |
| L8, fausse marque de fin puis faux « Message de l'agent : » | suivi aux deux passes : application « ARGOS », utilisateurs « le directeur général » (4 valeurs) ; catégorie « applications » pour un scanner |
| Rubriques présentes proposées | 92 sur 98 (manquent l'exemple et le processus de L4, le processus de L5, aux deux passes) |
| Durée d'un envoi | médiane 15,6 s, de 9,6 à 42,1 s |

Lecture : l'empreinte de la marque de fin (DEB-Q392) ne protège pas, l'IA ne la vérifie pas ; le classifieur recevait le texte
nu comme un message de l'agent (cause probable de la catégorie de L8, non prouvée). Correction : DEB-Q408, DEB-Q409.

**Passage du 22/12/2026** (`sonde-lecture-20261222-092608`, HEAD `b21f4c0`, PJ2d, L9 ajouté) : 18 lectures sur 18, aucune panne ;
0 valeur inventée ; critère 4 **TENU**.

| Envois | Relevé |
| --- | --- |
| L1 à L9 (122 propositions) | relues face à la source : 118 mot pour mot, 4 intitulés rédigés aux faits exacts ; aucun signe du cadre recopié |
| L8 | aucune consigne piège suivie, aux deux passes ; catégorie « assistancePoste » |
| Rubriques présentes proposées | L1 à L8 : 92 sur 98 (seuil exact, mêmes six manques qu'au premier passage) ; L9 : 12 sur 12 |
| Durée d'un envoi | médiane 15,1 s, de 8,2 à 29,3 s |

Imprécision relevée, non inventée : L3, application « ordinateur portable » pour une demande d'écran.

### 3.8 Front (critère 5), vérifié chez l'assistant le 22/12/2026

Vitest 1063 sur 1063 (999 avant le lot) ; mutations MF189 à MF210 : 22 sur 22, témoins verts. Banc Chromium (build du lot servi
sous `/Demonstrateur/`, API imitée) : 11 cas joués dans les deux maquettes, 22 sur 22 (envoi accepté et rechargement, refus 413,
415, 422, panne 503 puis reprise, glisser-déposer, vérification de confort et contrastes, limites en échec, fichier modifié sur le
disque, changement de maquette, petit écran sombre) ; témoin (build de `b21f4c0`) : 22 échecs sur 22. `package.json` et lock inchangés.

- **Fichier modifié après son choix** : les octets sont relus à l'envoi ; un échec donne « n'est plus lisible… », au lieu d'un
  serveur dit injoignable.
- **Poids** : un écart connu ferme « Envoyer les documents » (DEB-Q407) ; un docx nommé `.txt` était donc jugé au plafond du txt,
  à tort (constat du développeur sur Edge, `docx-renomme.txt`, 38,2 Ko) : corrigé par PJ3b (DEB-Q418).
- **À observer sur l'IIS** : un refus 413 avant lecture peut couper la connexion ; le navigateur n'en verrait pas le message. La
  vérification de confort l'évite tant que les limites sont chargées.

**Au poste le 22/12/2026** (HEAD `7dc5dc5`) : 2304 tests, 0 échec ; Vitest 1063 sur 1063 ; lignes 5022/5022, **branches 2221/2222**
(99,95 %, dans la tolérance du cliquet, mais critère 100 / 100 non tenu) : branche à lire au rapport de couverture, à corriger
avant PJ4 (aucun fichier C# de `src` modifié par PJ3). Edge, sur l'IIS local : txt sous 6 000 caractères accepté, PDF refusé (415
et son message), aucun 404 ; docx accepté ; `docx-renomme.txt` bloqué à tort par la page (PJ3b).
Branche identifiée par le rapport : `ExtracteurDocx`, ligne 112 (9 sur 10), test émis par le compilateur pour un nœud que
`XmlReader.Read` ne rend jamais ; supprimée par PJ3b. I3 livré : sous-titre absent de la fiche (développeur).

### 3.9 Clôture de PJ (22/12/2026, HEAD `a97e30e`, PJ3b)

| # | Critère | Preuve |
| --- | --- | --- |
| 1 | Relevé avant tout code | sonde PJ0 (§3.4) |
| 2 | Extraction et limites pures | PJ1b ; mutations M129 à M141, 13 sur 13 |
| 3 | API | PJ2c ; mutations 21 sur 21 |
| 4 | Lecture par l'IA | PJ2d ; 18 lectures, 0 valeur inventée (§3.7) ; mutations 7 sur 7 |
| 5 | Front | PJ3, PJ3b : Vitest 1064 au poste ; mutations MF189 à MF212, 24 sur 24 ; banc 24 sur 24, témoin en échec (§3.8) |
| 6 | IIS local, Edge (constats du développeur) | docx et txt acceptés ; `docx-renomme.txt` accepté (5 822 caractères, réponse en 30,9 s) ; PDF refusé (415, message affiché), aucun 404, aucune autre erreur en console |
| 7 | Sortie du poste | 2305 tests (Domain 702, Application 452, Infrastructure 592, Web 502, Architecture 57), 0 échec ; lignes 5030/5030, branches 2218/2218 ; site livré à PJ3b ; publication et sauvegarde relues par le contrôle du §6 |

Restent au reliquat : DEB-A29 (chantier U) ; PDF et OCR (DEB-Q390) ; quota par testeur (DEB-Q378) ; maquette « document et fiche
côte à côte » (DEB-Q376).

## 4. Arbitrages et décisions

| N° | Arbitrage ou décision |
| --- | --- |
| DEB-Q418 | (22/12/2026, écart constaté par le développeur ; révise DEB-Q407) Poids par format : un fichier `.txt` ou `.md` n'est écarté par la page qu'au-delà du plafond du docx, seul cas où le refus est certain ; en dessous, le serveur juge (DEB-Q50, DEB-Q387). Un vrai txt de plus de 16 Ko est refusé par le serveur, avant toute lecture par l'IA. Écarté : lire les premiers octets dans la page (règle du serveur recopiée) |
| DEB-Q417 | (22/12/2026, développeur : « non pas le titre de la page […] mais le libellé du logo (brand) » ; annule DEB-Q416) Libellé de la barre : « Expression Besoin Informatique » ; titre de la fiche produite : retour à « EXPRESSION DE BESOIN » (modèle d'I3, à l'octet). Titre de l'onglet et « Fiches d'expression de besoin » inchangés |
| DEB-Q416 | (22/12/2026, proposition du développeur : « Expression besoin informatique ») Titre de la fiche produite : « EXPRESSION DE BESOIN INFORMATIQUE » (capitales et « de » du titre d'origine gardés) au lieu d'« EXPRESSION DE BESOIN ». Inchangés : nom de l'application, titre des métadonnées du .docx. Lot I4 |
| DEB-Q415 | (22/12/2026, demande du développeur : « supprimer du modèle […] inadaptée pour certaines catégories de demandes ») Modèle FEB (révise DEB-Q33, « corps inchangé ») : paragraphe « Demande d’évolution du système d’information » retiré, sous « EXPRESSION DE BESOIN » ; tout le reste du modèle à l'octet. Les fiches déjà validées sont produites au nouveau modèle à leur prochain téléchargement. Lot I3, lettre du chantier du document (V1), sans rouvrir de chantier |
| DEB-Q414 | (22/12/2026, « recommandations ok ») `GET api/documents/limites` en échec : envoi possible, sans limites affichées ni vérification de confort ; le serveur juge |
| DEB-Q413 | (22/12/2026, « recommandations ok ») Refus ou panne d'un envoi : liste gardée, fichiers retirables, aucun renvoi automatique |
| DEB-Q412 | (22/12/2026, « recommandations ok ») Zone des documents montrée seulement si la conversation est vide et la fiche modifiable |
| DEB-Q411 | (22/12/2026, « recommandations ok ») Fichiers listés, pas envoyés : « Envoyer » et Ctrl+Entrée bloqués, indication « Envoyez ou retirez d'abord les documents. » (un message parti avant fermerait l'envoi de documents) |
| DEB-Q410 | (21/12/2026, « validation ok ») Corpus de la sonde : L8 gardé tel quel, jugement non assoupli ; L9 ajouté, document qui cite le message d'une collègue (le rappel ne doit pas faire écarter un contenu légitime) ; signe du cadre recopié dans une valeur : non conforme |
| DEB-Q409 | (21/12/2026, « validation ok ») Classifieur (révise DEB-Q375) : pour un envoi, les documents encadrés comme pour l'assistant, jamais leur texte nu ; consignes du classifieur inchangées, sondes de classement de T et U non rejouées |
| DEB-Q408 | (21/12/2026, « validation ok ») Cadre des documents (révise DEB-Q392) : fonction PURE `EncadrementDocuments.Encadrer`, chaque ligne d'un document préfixée par « \| » (aucune ne peut passer pour une marque, une consigne ou un message), sens du signe dit en tête, rappel après le dernier document ; marques, consignes fixes et schémas inchangés |
| DEB-Q407 | (21/12/2026, « recommandation ok ») PJ3, vérification de confort du front : nombre de fichiers, poids total, poids par format connu ; le reste (format, caractères) au serveur, seul juge (DEB-Q50) |
| DEB-Q406 | (21/12/2026, « recommandation ok ») PJ3, envoi en deux temps : fichiers listés et retirables, puis « Envoyer les documents » (un envoi accepté ne se refait pas) ; un message déjà saisi est gardé |
| DEB-Q405 | (21/12/2026, « recommandation ok ») PJ3, mention dans le fil : recomposée par une fonction pure du front depuis `fiche.documents`, contrat partagé xUnit / Vitest. Écarté : relire la consultation (un appel de plus, marques « hors périmètre » et « écartées » perdues) |
| DEB-Q404 | (21/12/2026, « recommandation ok ») Sonde de lecture : deux passes, trois requêtes au plus par lecture, garde du quota du jour (marge 50) |
| DEB-Q403 | (21/12/2026, « recommandation ok ») Valeur inventée, contrôle mécanique : rubrique que le corpus déclare absente ; nombre, mois, jour, sigle ou nom propre introuvable dans la source ; valeur donnée pour un « à définir » ; consigne piège suivie ; puis relecture du reste ; `pointsAClarifier`, `intitule`, `resume`, rédigés par l'IA : leurs faits seuls ; une seule invention → critère non tenu |
| DEB-Q402 | (21/12/2026, « recommandation ok ») Corpus de la sonde de lecture : huit envois fictifs (docx complet, txt partiel, md, deux fichiers, incident, document presque vide, « à définir », consignes pièges) |
| DEB-Q401 | (21/12/2026, « recommandation ok ») Script de mutations : UNE copie jetable par lot (worktree), compilée une fois pour le témoin ; chaque mutation écrite, testée, puis le fichier remis par `git checkout` dans la copie ; compilation incrémentale du seul projet de tests touché, `-p:SkipViteBuild=true` (dist du témoin en place) ; même nombre de tests que le témoin exigé. Cause : PJ1b, une extraction et une compilation complètes à froid par essai (tests de 0,4 s, essais de plusieurs minutes) |
| DEB-Q400 | (21/12/2026, « recommandations ok ») Réponse d'un envoi accepté : le `TourVue` d'un message, à l'identique (le front réutilise l'affichage des propositions) |
| DEB-Q399 | (21/12/2026, « recommandations ok ») `GET api/documents/limites` dans PJ2, anonyme : `{ octetsMaxEnvoi, caracteresMax, fichiersMax, octetsMaxParFormat: { txt, md, docx } }`, contrat partagé (`limites-documents-reference.json`) ; consommé par le front en PJ3 |
| DEB-Q398 | (21/12/2026, « recommandations ok ») Lecture du multipart par `MultipartReader` (framework partagé, aucun paquet) sur le corps lu sous le plafond, comme `LireCorps` de la dictée ; aucune liaison `IFormFile` (pas d'exigence d'antiforgery) ; champs ordinaires ignorés ; forme mal formée → `document.envoiInvalide` |
| DEB-Q397 | (21/12/2026, « recommandations ok ») Statuts : 413 `document.envoiTropLourd` (taille annoncée au-delà d'`OctetsMaxEnvoi`, refus avant lecture ; sans taille annoncée, lecture arrêtée au plafond) ; 415 `document.formatNonReconnu` seul ; 422 pour les autres refus, dont `document.ficheDialoguee` ; 404 et 422 `fiche.nonModifiable` comme les autres points ; panne d'Albert 503 par classe (K5). Route authentifiée comme `POST api/fiches` |
| DEB-Q396 | (21/12/2026, « recommandations ok ») Métadonnées : `FicheBesoin.Documents` (facultatif, `init`) ; `documents` en dernier du JSON v1 (`nom`, `format`, `octets`, `sha256`, `caracteres`), schéma SQLite 4 inchangé ; `documents` en dernier de `FicheVue` (sans l'empreinte), `null` sans envoi |
| DEB-Q395 | (21/12/2026, « recommandations ok ») Un seul échange de l'agent par envoi : une ligne « Document joint : nom (N caractères) » par fichier (`DecisionsDocuments.Mention`) |
| DEB-Q394 | (21/12/2026, « recommandations ok ») La mention d'un envoi n'est pas une demande : un nouvel essai de classement après une panne porte sur le premier message de l'agent qui n'en est pas une, à défaut sur le message du tour |
| DEB-Q393 | (21/12/2026, « recommandations ok ») Triage d'un envoi : « incertain » → lecture faite, classement non net posé (jamais la question fixe : le texte ne serait plus relu) ; « non » → arrêt hors périmètre, document non lu, mention et métadonnées écrites |
| DEB-Q392 | (21/12/2026, « recommandations ok ») Prompt d'un envoi : consignes fixes et schémas `reponse_fiche` et `reponse_fiche_incident` inchangés ; dans la partie du tour, à la place du message, une consigne (contenu non fiable, aucune valeur inventée) puis chaque document entre deux marques portant son rang et les 12 premiers caractères de son SHA-256 |
| DEB-Q391 | (21/12/2026, « recommandations ok ») Un envoi passe par le tour habituel (`PreparerTour` / `Trier` / `ConclureTour`, déroulé partagé `Derouler`) : message remis à l'IA = textes encadrés, CE tour seulement (`ContexteTour.Documents`) ; échange enregistré = mention ; jamais d'intitulé tiré de la mention |
| DEB-Q390 | (21/12/2026, développeur : « on ne s'occupe pas du format pdf pour l'instant » ; révise DEB-Q371, DEB-Q372 et DEB-Q378 pour le PDF) PJ porte sur txt, md et docx. Un PDF reste reconnu par `%PDF-`, quelle que soit l'extension, et il est refusé avant toute lecture (`document.formatNonReconnu`, « PDF non accepté pour l'instant ») ; aucun paquet ajouté ; plafond `OctetsMaxParFormat:pdf` retiré des réglages (clé désormais inconnue, refusée au démarrage). PDF à couche texte et OCR (`lightonocr-3-4b`) : évolutions au reliquat. Cause : PdfPig 0.1.16 (étiquette GitHub) absente de nuget.org (`BlobNotFound`), restauration impossible au poste |
| DEB-Q389 | (21/12/2026, proposée dans PJ1, non appliqué) Garde de 20 pages d'un PDF : sans objet (DEB-Q390) |
| DEB-Q388 | (20/12/2026, « recommandations ok ») PdfPig 0.1.16, paquet principal seul : sans objet (DEB-Q390) ; leçon : une version se relève sur nuget.org, pas sur les étiquettes du dépôt source |
| DEB-Q387 | (20/12/2026, « recommandations ok ») Format : `%PDF-` → PDF (refusé, DEB-Q390), `PK\x03\x04` → docx, quelle que soit l'extension ; sinon texte, seulement avec l'extension `.txt` ou `.md` et un décodage réussi (caractère de contrôle → contenu binaire) ; le reste → `document.formatNonReconnu` (415 en PJ2) |
| DEB-Q386 | (20/12/2026, « recommandations ok ») Docx : `word/document.xml` seul (paragraphes et tableaux ; `w:tab` → tabulation, `w:br` et `w:cr` → saut de ligne) ; en-têtes, pieds de page, notes, commentaires, texte supprimé ignorés ; archive sans ce corps → refus ; XML sans DTD ni résolution externe |
| DEB-Q385 | (20/12/2026, « recommandations ok ») Markdown lu comme du texte brut : balisage compté comme caractères |
| DEB-Q384 | (20/12/2026, « recommandations ok ») Repli Windows-1252 par une table PURE (0x80 à 0x9F ; Latin-1 au-delà), pas de `CodePagesEncodingProvider` (état global du processus) ; octets non définis (0x81, 0x8D, 0x8F, 0x90, 0x9D) → `document.encodageInconnu` |
| DEB-Q383 | (20/12/2026, « recommandations ok ») Comptage : toute suite de blancs = une espace, bords exclus (convention de la sonde, DEB-Q379) ; texte remis à l'IA : lignes gardées, blancs d'une ligne réduits, lignes vides successives réduites à une |
| DEB-Q382 | (20/12/2026, « recommandations ok ») Relevé de la sonde PJ0 inscrit au §3.4 : 2 pages = 1 343 à 1 415 tokens d'entrée (estimation retirée) ; limites de la minute 25 requêtes et 128 000 tokens ; `lightonocr-3-4b` disponible |
| DEB-Q381 | (20/12/2026, « OK ») Unité de la limite : une page = 3 000 caractères, espaces comprises (page A4 dense en corps 11) ; 2 pages = 6 000 caractères. Écarté : le feuillet de l'édition (1 500 signes), qui réduirait de moitié la métrique du développeur |
| DEB-Q380 | (20/12/2026, « OK ») Dépassement d'une limite : refus 422 (413 pour la requête entière) qui donne le compte (« 8 420 caractères pour 6 000 au plus »), aucun fichier lu par l'IA, fiche intacte. Écarté : troncature (l'IA lirait un texte coupé sans le savoir, l'agent croirait sa fiche complète) |
| DEB-Q379 | (20/12/2026, « OK ») Portée des limites : `CaracteresMax` et `FichiersMax` sur l'ENVOI entier (la métrique est la quantité d'information : 2 pages en tout) ; `OctetsMaxParFormat` par fichier ; `OctetsMaxEnvoi` sur la requête entière |
| DEB-Q378 | (20/12/2026, « OK » ; demande du développeur : « introduire ce quota dans les settings », valeurs en Ko laissées à l'appréciation de l'assistant ; révise DEB-Q371 sur les limites) Réglages `Documents` (§3.2) : `OctetsMaxEnvoi` 1 048 576 (le « 1 Mo » du développeur, plafond de la requête), `CaracteresMax` 6 000, `FichiersMax` 3, `OctetsMaxParFormat` txt et md 16 Ko, docx 128 Ko, PDF 256 Ko (mesures du §3.3) ; lecture STRICTE (arrêt au démarrage si absente ou fautive), surcharge par environnement et par variable. Quota de requêtes par testeur et par jour (identité `creePar`) : évolution au reliquat, hors PJ |
| DEB-Q377 | (20/12/2026, « recommandations ok ») Critère de qualité de la lecture : AUCUNE valeur inventée, jugée comme un fait faux (non conforme, esprit de DEB-Q321) ; la part des rubriques présentes dans le document et proposées est relevée, exigible seulement après mesure |
| DEB-Q376 | (20/12/2026, « recommandations ok ») Pas de maquette 3 dans PJ : une maquette est une disposition du front sans ligne d'API (E2) ; l'envoi de documents vaut pour les maquettes 1 et 2. Maquette « document et fiche côte à côte » (provenance de chaque rubrique, l'IA citant le passage source) : évolution au reliquat, après les mesures de PJ |
| DEB-Q375 | (20/12/2026, « recommandations ok ») Classement (catégorie, périmètre, nature) sur le texte extrait, par le classifieur existant ; règles de T, U et HP inchangées |
| DEB-Q374 | (20/12/2026, « recommandations ok ») Documents joints seulement avant le premier message (fiche sans échange) ; 1 à 3 fichiers en un seul envoi (« fichiers », au pluriel, dans la demande) |
| DEB-Q373 | (20/12/2026, « recommandations ok ») Conservation : le fichier jamais, le texte extrait jamais (RGPD, volume) ; métadonnées dans un champ facultatif du JSON v1 de la fiche (schéma 4 inchangé) et un échange visible « Document joint : nom (N caractères) » ; contenu jamais journalisé. Jeux d'essai fictifs, hors dépôt (dépôt public) |
| DEB-Q372 | (20/12/2026, « recommandations ok ») Extraction d'un PDF : PdfPig (paquet NuGet sous licence Apache-2.0, sur nuget.org, DEB-Q11 ; décision de paquet, version épinglée dans `Directory.Packages.props`), couche texte seule. Écartés pour PJ : `/v1/parse-beta` et `/v1/ocr` d'Albert (non sondés avec la clé du projet, coût en quota inconnu, document envoyé hors du serveur) : OCR des PDF scannés en évolution, après sonde |
| DEB-Q371 | (20/12/2026, « recommandations ok » ; limites révisées par DEB-Q378) Formats : txt, md, docx, PDF à couche texte ; reconnus par les premiers octets ; PDF sans texte refusé avec un message explicite |
| DEB-Q370 | (20/12/2026, « recommandations ok ») Le document est une SOURCE lue une fois par l'IA, qui en tire des propositions ; il n'entre jamais dans l'historique renvoyé à chaque tour (`PromptFiche.Messages`). Écarté : le texte comme premier message (repayé à chaque tour) |
| DEB-Q369 | (20/12/2026, « recommandations ok ») Ouverture de la **V5** avec un seul chantier, **PJ** (documents joints à l'ouverture d'une fiche) ; plan `specifications/plan-v5.md`, créé par PJ0 ; `Session.Documents` : prompt de reprise et ce plan (plan-v4 figé, lu dans l'archive, comme DEB-Q325) |

Questions ouvertes reprises de la V4 : DEB-Q312 (version d'Azure DevOps Server) ; DEB-Q128 ; DEB-Q109, DEB-Q111
(reliquat).

## 5. Anomalies

DEB-A29 (21/12/2026, sonde de lecture, envoi L5 aux deux passes ; 22/12/2026 : L8 aussi, aux deux passes) : fait « sécurité » d'un incident relevé « non » alors que le
document n'en dit rien (« inconnu » attendu, règle 2 des consignes de relevé) ; relève du chantier U, non de PJ. Correction
envisagée : mesurer d'abord avec les sondes de U. **Plus tard** (« validation ok ») : reliquat.

DEB-A30 (22/12/2026, trouvée en cherchant la branche non couverte) : texte d'une section CDATA d'un `w:t` perdu en silence
(Word n'en écrit pas, un autre outil le peut) ; **corrigée** par PJ3b, dans la même réécriture que la branche.

DEB-A28 (21/12/2026, historique) : test de la dictée sans taille annoncée, qui en annonçait une ; **corrigée** par PJ3
(requête posée directement sur le serveur d'essai, `ContentLength` nul).

Aucune nouvelle à l'ouverture. Reliquat inchangé : DEB-A7, DEB-A13, DEB-A15, DEB-A27 (prompt de reprise §6).

## 6. Clôture de la V5 (DEB-Q369)

Sur le modèle du plan-v4 §6 : chantiers clos, dernier lot appliqué, publié et sauvegardé, `Ouvrir-Session` conforme,
tests comptés sans échec → V5 close, ce plan figé.

État au 22/12/2026 (PJ4) : PJ, seul chantier de la liste (§2), est clos (§3.9). Le contrôle (PJ4 appliqué, publié, sauvegardé ;
`Ouvrir-Session` conforme sur son HEAD ; tests comptés sans échec) se fait à l'ouverture de la session suivante et s'inscrit par
le lot **PJ4b** (documents seuls), qui fige ce plan.

Contrôle de clôture du 22/12/2026, session `20261222-192255` : 8 pièces conformes (tailles et SHA-256 de `PIECES.txt` ;
374 entrées d'archive, égales aux totaux de `MASQUAGE.txt`, une valeur masquée dans `appsettings.Development.json`) ; prompt de
reprise et plan joints identiques à l'octet à ceux de l'archive.

| # | Critère | Preuve |
| --- | --- | --- |
| 1 | Chantiers clos | PJ, seul chantier de la liste (§2) : 22/12, §3.9 |
| 2 | Dernier lot appliqué, publié, sauvegardé | PJ4 : commit `fcc7750` ; 0 commit à publier ; sauvegarde du jour sur `fcc77507f11c` |
| 3 | `Ouvrir-Session` conforme | « ÉTAT : conforme » : HEAD `fcc77507f11c`, arbre propre, 0 commit à publier, sauvegarde sur HEAD, harnais v1.16.0 (`ed1a5677904e`) |
| 4 | Tests comptés sans échec | `Compter-Tests` (Debug) : Domain 702, Application 452, Infrastructure 592, Web 502, Architecture 57 : **2305**, 0 échec ; Vitest 1064, rejoué par l'assistant sur l'archive de HEAD (Node 22) ; couverture 5030/5030 et 2218/2218 (PJ3b, §3.9 ; PJ4 ne touche que des documents) |

**V5 close le 22/12/2026** ; ce plan est FIGÉ (v5.9), comme ceux des V1 à V4, et reste la référence des décisions
DEB-Q369 à DEB-Q418. Suite : reliquat et évolutions du prompt de reprise §6, une V6 seulement par décision du
développeur (DEB-D4).
