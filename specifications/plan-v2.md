# Plan de la V2 du démonstrateur « Expression de besoin »

> Version 2.13 du 28/11/2026 (lot E6 ; 2.12 au lot E5b ; 2.11 au lot E5 ; 2.10 au lot A8d ; 2.9 au lot A8c ; 2.8 au lot A8 ; 2.7 au lot E4 ; 2.6 au lot E2 ; 2.5 au lot E1f ; 2.4 au lot E1e ; 2.3 au lot E1d ; 2.2 au lot E1c ; 2.1 au lot E1b ; 2.0 au lot E1, qui crée ce plan : DEB-Q140). La V1 est close (contrôle C5 du 28/11/2026 : 0 commit
> à publier, sauvegarde à jour sur HEAD `5d21418`) ; son plan `specifications/plan-demonstrateur.md` (v1.35) est figé et
> reste la référence du périmètre de la V1, de l'architecture, des contrats et des décisions DEB-Q1 à DEB-Q142 (§8).
> Ce plan-ci ne recopie rien de la V1 : il n'y ajoute que les chantiers de la V2 et leurs décisions (DEB-Q143 et
> suivantes). Arbitrages DEB-Q143 à DEB-Q149 : « recommandations ok » (28/11/2026) ; DEB-Q150 à DEB-Q154 : demandes du développeur ; DEB-Q155 à DEB-Q159 : demandes du développeur et réponses à ses questions ; DEB-Q160 à DEB-Q163 : « recommandations ok » (28/11/2026) ; DEB-Q164 : « recommandation ok » (28/11/2026) ; DEB-Q165 à DEB-Q167 : « recommandations ok » après la sonde Negotiate (28/11/2026) ; DEB-Q168 : « recommandation ok » (28/11/2026) ; DEB-Q169 à DEB-Q172 : « recommandations ok » (28/11/2026).

## 1. Principe

Un chantier à la fois (DEB-Q141), chacun ouvert par décision du développeur avec son critère de fin vérifiable sur le
poste, avant tout code (règles §2, « Converger »). Les règles de la V1 restent valables : clean architecture, décisions
pures testées par table de vérité, coquilles sans décision, aucune règle métier dans le front (DEB-Q50), couverture
100 / 100, tests Vitest des fonctions pures du front.

## 2. Chantiers de la V2

| Chantier | Objet | État |
| --- | --- | --- |
| E — ergonomie et démonstration | Jauge et zone de message toujours visibles (E1) ; maquettes sélectionnables, dont une maquette « par étapes » (E2) ; ménage des fiches pour les démonstrations (E3) | ouvert le 28/11/2026 ; E1 (`3f4e3e2`), E1b (`8574729`), E1c (`2f4d626`), E1d (`c5c25b8`, critère tenu), E1e (`e6b2061`), E1f (`38b0805`) : E1 atteint ; E2 (`da22b23`) atteint ; E4 (`2f75f7d`) atteint ; E5 (`5b57111`, barre, utilisateur Windows) atteint ; E6 livré (thème RGAA) ; puis E3 (DEB-Q165) |
| A — IA et dialogue (reprise) | DEB-A9 : question reposée en boucle quand l'IA range la réponse dans une autre rubrique (DEB-Q160) ; DEB-A11 : intitulé d'une demande claire demandé à l'agent (DEB-Q162) | A8 (`1116342`) et A8c (`882cb76`) atteints ; critères au §3.1 ; DEB-A12 renvoyée au chantier « catégorie de la demande » (DEB-Q164) |
| (lettre à fixer) — catégorie de la demande | Catégorie, rubriques obligatoires selon la catégorie, qualification d'incident (DEB-Q90, DEB-Q110, DEB-Q139) ; cas DEB-A10 et DEB-A12 au jeu d'essai de sa sonde (DEB-Q161, DEB-Q164) | après E ; critère et sonde à son ouverture |

Reliquat des évolutions : prompt de reprise §6 (DEB-A7, relance groupée, livraison IIS…).

## 3. Chantier E — ergonomie et démonstration

### 3.1 Lots et critères de fin

| Lot | Contenu | Critère de fin |
| --- | --- | --- |
| E1 | Page Dialogue (DEB-Q142) : en-tête de la fiche (titre, badge, jauge) collant ; en grand écran, colonne Dialogue collante, hauteur bornée par la fenêtre, fil qui défile seul, zone de message au pied ; en petit écran, zone de message en bandeau fixé en bas, place réservée sous la fiche ; marges de défilement pour qu'une zone qui reçoit le focus ne passe ni sous l'en-tête ni sous le bandeau. Front seul (`main.scss`, classes de `PageDialogue.ts`) ; création de ce plan ; plan ajouté aux documents de session | `Appliquer-Lot E1` vert (couverture inchangée, aucun code C#) et commité ; `npm test` vert (313) ; au navigateur, grand et petit écran : jauge et zone de message visibles pendant la saisie de la dernière rubrique (« Points restant à clarifier »), fin de la fiche (cycle de vie) jamais masquée par le bandeau ; `Ouvrir-Session` suivante : 9 pièces |
| E1b | Correctif demandé au critère d'E1 (DEB-Q150) : barre d'application (titre, sélecteur d'agent) collante, `sticky-top` ; sa hauteur réelle exposée en variable CSS `--hauteur-barre` par `main.ts` (coquille, `ResizeObserver` : la barre passe sur deux lignes en petit écran) ; en-tête de la fiche, colonne Dialogue et marges de défilement placés sous elle | `Appliquer-Lot E1b` vert, couverture inchangée, commité ; `npm test` vert (313) ; critère d'E1 rejoué au navigateur, grand et petit écran, la barre d'application visible en plus |
| E1c | Correctif demandé au critère d'E1 (DEB-Q151) : la fenêtre ne défile plus, seul `<main>` défile (`corps-app`, `zone-app`) : l'ascenseur commence sous la barre, un débordement horizontal ne décale plus la barre ; éléments collants dans `<main>` ; la barre passe à la ligne quand la place manque (DEB-A8, close) | `Appliquer-Lot E1c` vert, couverture inchangée, commité ; `npm test` vert (313) ; au navigateur, accueil et page Dialogue : aucun ascenseur à côté de la barre, rien de décalé à gauche ; critère d'E1 tenu (barre, jauge, zone de message) ; petit écran : sélecteur d'agent entier sous le titre |
| E1d | Correctifs demandés au critère d'E1c (DEB-Q152) : espacement haut de `<main>` en bloc qui défile (`::before`) au lieu de `pt-3` (l'en-tête collant restait à 1rem du bord, rubriques visibles au-dessus) ; petit écran : plus de bandeau fixe, zone de message contiguë au fil, au-dessus de la fiche | `Appliquer-Lot E1d` vert, couverture inchangée, commité ; `npm test` vert (313) ; au navigateur : en-tête de la fiche collé au bord haut de la zone qui défile, rien au-dessus, grand et petit écran ; petit écran : fil, zone de message, puis fiche ; barre et en-tête de la fiche visibles pendant la saisie de la dernière rubrique ; grand écran inchangé |
| E1e | Demande du développeur au critère d'E1d (DEB-Q153) : les deux zones de la page Dialogue distinguées par le fond, sans contraste violent : colonne Dialogue sur une teinte douce du bleu primaire (`$zone-dialogue-fond`, `#ecf3ff`), coins arrondis ; fiche sur le fond blanc de la page ; bulle de l'assistant blanche (elle se confondait avec la teinte) ; `main.scss` seul | `Appliquer-Lot E1e` vert, couverture inchangée, commité ; `npm test` vert (313) ; au navigateur, grand et petit écran : colonne Dialogue (en petit écran, bloc fil + zone de message) sur fond teinté, fiche sur fond blanc, bulles de l'agent et de l'assistant lisibles ; critère d'E1d inchangé |
| E1f | Correctif demandé au critère d'E1e (DEB-Q154) : fond de la colonne Dialogue en gris clair (`$gray-200`, `#e9ecef`) au lieu du bleu pâle ; `main.scss` seul (une variable) | `Appliquer-Lot E1f` vert, couverture inchangée, commité ; `npm test` vert (313) ; au navigateur, grand et petit écran : colonne Dialogue sur gris clair, le reste du critère d'E1e inchangé |
| E2 | Maquettes sélectionnables (DEB-Q143 à DEB-Q147) : maquette 1 « écran partagé » (la page actuelle) et maquette 2 « par étapes » ; front seul | `Appliquer-Lot E2` vert et commité ; `npm test` vert (tables de vérité du registre et de la règle d'écran) ; au navigateur : maquette 1 conforme au parcours de la recette R1 ; maquette 2 : écran 1 (dialogue) jusqu'à la proposition du résumé, bascule automatique, écran 2 (accepter, rejeter, saisir au clavier et en dictée, soumettre, décider, cycle de vie) ; une fiche `Soumise` rouverte s'ouvre sur l'écran 2 ; un changement de maquette en cours de saisie garde le brouillon |
| E4 | Demandes du développeur au critère d'E2 (DEB-Q155, DEB-Q156) : après un tour (réussi ou refusé), la zone de message reprend le focus pour enchaîner la saisie (`focusApres`, pur) ; alerte d'erreur en dernier élément de la page, collée au bas de la zone qui défile (`position: sticky`), visible en haut comme en bas de la fiche sans masquer « Décider », annoncée (`role="alert"`), fermée par un bouton à l'intitulé accessible (événement `fermerErreur`) ; front seul | `Appliquer-Lot E4` vert, couverture inchangée, commité ; `npm test` vert (363) ; au navigateur, grand et petit écran, deux maquettes : après la réponse de l'assistant, la saisie reprend sans clic ; « Décider » sans commentaire en bas de la fiche : alerte visible sans défiler, fermée par sa croix |
| E5 | Barre en trois zones et utilisateur Windows (DEB-Q158, DEB-Q159, DEB-Q165, DEB-Q166), après la sonde Negotiate du 28/11/2026 (conforme : Kestrel, NTLM sur localhost, Edge sans invite, `fetch` authentifié) : barre titre \| maquette et agent \| utilisateur (grille en grand écran, zones qui passent à la ligne en dessous) ; `Microsoft.AspNetCore.Authentication.Negotiate` 10.0.15 ; pages MVC sous `RequireAuthorization()`, `Home/Error`, `api/*` et `api/sante` anonymes ; nom lu par le layout (`#utilisateur-courant`, encodé), aucun appel ajouté au front ; tests sur un schéma d'essai (`UsineWeb`, Negotiate retiré du serveur de test) ; serveur, layout, `main.scss` | `Appliquer-Lot E5` vert (922 tests ESTIMÉS), couverture 100 / 100, commité ; `npm test` vert (363) ; au navigateur (Edge ; Chrome absent du poste), grand et petit écran : barre en trois zones, les zones passent à la ligne en petit écran ; `CCRF\…` affiché sans invite sur l'accueil et la page Dialogue ; `GET api/sante` et `GET api/fiches` : 200 sans identité |
| E6 | Thème clair / sombre conforme au RGAA (DEB-Q157, DEB-Q165, DEB-Q169 à DEB-Q172) : script `theme-initial` dans le `<head>` du layout (thème posé avant le premier affichage), même règle que `choisirTheme` (`core/theme.ts`, pur), garde-fou `themeInitial.test.ts` ; bascule « Thème sombre » (`aria-pressed`) dans la zone droite de la barre, choix mémorisé (`expressionBesoin.theme`), préférence du système suivie tant que rien n'est mémorisé ; couleurs propres par variables CSS (colonne Dialogue `--bs-secondary-bg`, `--bordure-champ`, `--contour-focus`) ; bordure des champs ≥ 3:1, focus `:focus-visible` 2 px ; mesure (`contrastes.test.ts`, `main.scss` compilé) : boutons à contour sous 4,5:1 en sombre et, en clair, sur la barre et la colonne Dialogue, `.text-danger` en sombre → couleurs d'emphase de Bootstrap ; front et layout, aucun code C# hors tests | `Appliquer-Lot E6` vert (924 tests ESTIMÉS), couverture 100 / 100, commité ; `npm test` vert (464, mesurés sur la réplique de l'assistant) ; au navigateur (Edge, DEB-Q168) : premier affichage au thème du système, bascule mémorisée, sans éclair de l'autre thème ; accueil et page Dialogue lisibles dans les deux thèmes (contrastes mesurés : texte ≥ 4,5:1, composants ≥ 3:1), clavier seul, focus visible |
| A8 | Correctif de DEB-A9 (DEB-Q160) : après la fusion des propositions de l'IA, la réponse de l'agent est proposée pour la rubrique questionnée (dernière question de l'application, lue dans l'historique) si elle est restée vide et sans proposition (`Dialogue.ReponseALaQuestion`, pur, Domaine ; `DecisionsFiches.Questionnee`, Application) ; justification « Réponse de l'agent à la question posée. » ; sans effet hors périmètre, pour le résumé, sans question reconnue ; front, base, contrat de l'API inchangés | `Appliquer-Lot A8` vert (896 tests), couverture 100 / 100, commité ; au navigateur, profil `Albert` (gemma) : parcours « vélo » rejoué jusqu'à « Résultat recherché » puis « gagner du temps » : la question suivante est posée, la réponse est proposée pour « Résultat recherché » (acceptée ou rejetée par l'agent) ; sur tout le parcours, aucune question reposée deux fois de suite ; profil `Scenarise` inchangé |
| A8c | Correctif de DEB-A11 (DEB-Q162) : au premier message de l'agent (aucun message de l'agent dans l'historique), si l'IA ne propose pas d'intitulé et que l'intitulé est vide et sans proposition après la fusion, la demande rognée lui est proposée, justification « Reprend la demande de l'agent. », pour une demande d'une ligne de 100 caractères au plus (`Dialogue.IntituleDeLaDemande`, pur ; `DecisionsFiches.PremierMessage`) ; jamais hors périmètre ; front, base, contrat inchangés | `Appliquer-Lot A8c` vert (912 tests), couverture 100 / 100, commité ; au navigateur, profil `Albert` : « je souhaite obtenir un prêt d'un disque dur » : intitulé proposé (accepté ou corrigé par l'agent), la première question porte sur une autre rubrique que l'intitulé ; une première demande sur plusieurs lignes garde la question de l'intitulé si l'IA n'en propose pas ; profil `Scenarise` inchangé |
| E3 | Ménage des fiches (DEB-Q148) : `DELETE api/fiches`, bouton de l'accueil, garde de configuration ; serveur et front | `Appliquer-Lot E3` vert, couverture 100 / 100, commité ; `npm test` vert ; au navigateur, profil `Localhost` : N fiches → 0 après confirmation, numérotation repartie à `EB-2026-0001` à la soumission suivante ; sans `Demonstration:Menage` : bouton absent, route refusée |

Ordre : E1, E2, E3 (DEB-Q149), révisé par DEB-Q159, DEB-Q160, DEB-Q162 et DEB-Q165 : E1, E2, E4, A8, A8c, E5, E6, puis E3.

### 3.2 Maquette 2 « par étapes » (E2)

```
Écran 1 — Dialogue                              Écran 2 — Fiche
┌ EB-…  [Brouillon]  ▓▓▓▓▓░░  7/10  [Aller à la fiche] ┐   ┌ EB-…  [Brouillon]  ▓▓▓▓▓▓▓  10/10  [Revoir la conversation] ┐
│ Agent : La DGCCRF doit contrôler…                     │   │ Assistant : Relisez la fiche, acceptez ou corrigez…        │
│ IA : Situation actuelle : comment … ?                 │   │ 2. Situation actuelle   [IA acceptée]            [🎙][Enr.]│
│                                                       │   │ 2. Difficultés          [Proposée ✓ ✗]                     │
│ [ saisie…                       ] [🎙] [Envoyer]      │   │ ☐ Je confirme…  [Soumettre] ; décision ; cycle de vie      │
└───────────────────────────────────────────────────────┘   └────────────────────────────────────────────────────────────┘
```

- Écran 1 : conversation en pleine largeur, jauge compacte (numéro, statut, progression), sans les rubriques ; les
  propositions de l'IA s'accumulent et se traitent sur l'écran 2 (DEB-Q146).
- Écran 2 : les rubriques comme dans la maquette 1 (propositions à accepter ou rejeter, saisie au clavier ou dictée,
  « Enregistrer »), puis le bas de page de la maquette 1 (confirmation, soumission, simulation de la décision, reprise,
  téléchargement, cycle de vie) ; le dernier message de l'assistant en bandeau en tête (DEB-Q145).
- Règle d'écran (pure, sur les seuls champs calculés par le serveur, DEB-Q144) : écran 2 si `fiche.prochaineRubrique`
  est `null` (plus rien à questionner : résumé proposé ou retenu, `Dialogue.Relance` rend la relance de fin) ou si le
  statut n'est pas `Brouillon` ; appliquée à l'ouverture de la fiche et après chaque tour de dialogue, jamais après une
  autre action (rejeter le résumé sur l'écran 2 n'y renvoie pas l'agent à l'écran 1).

### 3.3 Découpage technique d'E2 (DEB-Q147)

| Module | Nature | Rôle |
| --- | --- | --- |
| `features/dialogue/maquettes.ts` | pur | registre `{ code, libelle, charger }` ; `choisirMaquette(codes, memorise)` (comme `choisirAgent`) : code mémorisé s'il existe, sinon la première (maquette 1) |
| `features/dialogue/etat.ts` | pur | champ `ecran` (`dialogue` ou `fiche`) et événement `ecran` (choix de l'agent) ; `consultation` et `tour` y appliquent la règle d'écran ; tables de vérité Vitest |
| `features/dialogue/vue.ts` | pur | inchangé pour la maquette 1 ; au besoin, jauge compacte et bandeau |
| `features/dialogue/PageParties.ts` | coquille | parties extraites de `PageDialogue.ts` sans changement (conversation, fiche, circuit, cycle) ; nom en `Page…` : exclusion de couverture de DEB-Q49 inchangée |
| `features/dialogue/PageMaquettePartagee.ts`, `PageMaquetteEtapes.ts` | coquilles | disposition des parties ; chargées à la demande (un fichier par maquette) |
| `PageDialogue.ts` | coquille | cycle de vie de la page (état, appels de l'API), délègue la disposition à la maquette courante |
| `_Layout.cshtml`, `main.ts` | coquilles | sélecteur « Maquette » dans l'en-tête, rempli depuis le registre, mémorisé par navigateur ; changement appliqué sans rechargement |

Une maquette future = un module de disposition et une ligne du registre ; aucune ligne de l'API ni du serveur.

Réalisé par E2 : `maquettes.ts` porte aussi `maquetteDe` (code inconnu → première maquette) et la lecture et l'écriture
tolérantes du choix (`expressionBesoin.maquette`) ; `etat.ts` porte `ecranPour` (règle d'écran) ; `vue.ts` porte
`dernierMessageAssistant` (bandeau) ; les parties de `PageParties.ts` reçoivent l'« atelier » de la page (état lu au
moment de l'action, appels, commandes, dictée) et quelques options de disposition (classe de la colonne, en-tête de la
conversation, bouton d'écran, bandeau, jauge compacte qui passe à la ligne) ; la maquette 1 rend un DOM identique à
celui d'E1f. La page reçoit la maquette par le contexte (`maquette()`, `surMaquette`) ; garde-fou du layout :
`PointsFichesTests` (sélecteur `maquette-courante` présent).

### 3.4 Ménage (E3, DEB-Q148)

- `DELETE api/fiches` → `ServiceFiches.ToutSupprimer` → `IDepotFiches.ToutSupprimer` : `Transitions`, `Echanges`,
  `Fiches` vidées en une transaction ; réponse `{ supprimees: N }` ; numérotation repartie de zéro (`DernierNumero` nul).
- Garde : `Demonstration:Menage = true` dans `appsettings.Localhost.json` seulement ; absent ou faux → refus
  `menage.indisponible` (422) et bouton absent (attribut de la vue d'accueil) ; garde-fou :
  `ConfigurationEnvironnementsTests`.
- Accueil : bouton « Supprimer toutes les fiches », confirmation en deux temps dans la page (« Supprimer les N fiches ? »
  puis « Confirmer »), état de confirmation pur, sans `window.confirm` ; liste rechargée ensuite.
- Effet connu : les fiches de la recette R1 (EB-2026-0020, EB-2026-0021) disparaissent avec les autres ; leurs résultats
  restent à l'historique.

## 4. Arbitrages et décisions

| N° | Arbitrage ou décision |
| --- | --- |
| DEB-Q143 | (28/11/2026, « recommandations ok ») Choix de la maquette par un sélecteur de l'en-tête, à côté de l'agent, mémorisé par navigateur ; maquette 1 par défaut ; changement à chaud, sans rechargement (brouillons gardés). Écartés : `appsettings` (redémarrage en démonstration), paramètre d'URL |
| DEB-Q144 | (28/11/2026, « recommandations ok ») Règle d'écran de la maquette 2 : écran 2 si `prochaineRubrique` est nul ou si le statut n'est pas `Brouillon` ; fonction pure des champs calculés par le serveur (DEB-Q50) ; appliquée à l'ouverture et après un tour, jamais après une autre action |
| DEB-Q145 | (28/11/2026, « recommandations ok ») Bascule automatique après le tour qui finit le questionnement ; dernier message de l'assistant en bandeau en tête de l'écran 2 ; « Aller à la fiche » sur l'écran 1, « Revoir la conversation » sur l'écran 2 |
| DEB-Q146 | (28/11/2026, « recommandations ok ») Écran 1 : conversation pleine largeur et jauge compacte, sans rubriques ; écran 2 : rubriques, propositions, saisie et dictée, bas de page de la maquette 1 (confirmation, soumission, décision, cycle de vie) |
| DEB-Q147 | (28/11/2026, « recommandations ok ») Découpage : réducteur et vue partagés, état d'écran par événement du réducteur, parties extraites en coquille `Page….ts`, registre pur, une maquette = un module chargé à la demande (§3.3) |
| DEB-Q148 | (28/11/2026, « recommandations ok ») Ménage : `DELETE api/fiches`, une transaction, numérotation repartie de zéro ; permis seulement si `Demonstration:Menage = true` (poste) ; confirmation en deux temps dans la page (§3.4) |
| DEB-Q172 | (28/11/2026, « recommandations ok ») Limites d'origine de Bootstrap corrigées dans E6 : bordure des zones de texte, listes et cases à 3:1 au moins dans les deux thèmes (`--bordure-champ` : `$gray-600` en clair, `$gray-500` en sombre) ; focus clavier par un contour net (`:focus-visible`, 2 px, `--contour-focus` : `$blue-600`, `$blue-300`), à 3:1 au moins contre le fond. Réalisé par E6, sur mesure de DEB-Q171 : le texte des boutons à contour (sous 4,5:1 en sombre ; en clair, environ 3,8:1 à 4,45:1 sur la barre et la colonne Dialogue, dès avant E6) et `.text-danger` en sombre prennent la couleur d'emphase de Bootstrap ; ailleurs, en clair, aucune apparence changée |
| DEB-Q171 | (28/11/2026, « recommandations ok ») Contrastes mesurés par Vitest : `main.scss` compilé par le Sass du projet, variables réelles des deux thèmes, aucune couleur recopiée ; rapport WCAG 2 sur la table des paires affichées (texte ≥ 4,5:1 : texte courant et secondaire, bulle, liens, alertes, boutons à contour, `.text-danger`, badges ; composants ≥ 3:1 : bordure des champs, contour du focus ; sur la page, la colonne Dialogue et la barre) ; témoins sur les couleurs d'origine de Bootstrap ; s'y ajoute le contrôle au navigateur (Edge, clavier seul, focus visible) |
| DEB-Q170 | (28/11/2026, « recommandations ok ») Bascule à deux états dans la zone droite de la barre : `<button aria-pressed>`, intitulé visible « Thème sombre », icône masquée aux lecteurs d'écran ; choix mémorisé par navigateur (`expressionBesoin.theme`, `clair` / `sombre`, lecture tolérante) ; tant que rien n'est mémorisé, la préférence du système est suivie en direct |
| DEB-Q169 | (28/11/2026, « recommandations ok ») Thème posé avant le premier affichage par un script court dans le `<head>` du layout (aucune requête de plus), même règle que la fonction pure `choisirTheme` ; garde-fou : Vitest extrait le script du layout et l'exécute sur la table de vérité de `choisirTheme`. Écarté : un fichier `.js` séparé (requête bloquante) |
| DEB-Q168 | (28/11/2026, « recommandation ok ») Tranchée telle que posée ci-dessous : DEB-A13 sans changement de code, Edge navigateur de démonstration |
| DEB-Q168 | (28/11/2026, POSÉE ; recommandation : aucun changement de code) Anomalie DEB-A13, vue au critère d'E5 : Firefox ne fait pas l'authentification Windows automatique vers `localhost`, adresse qu'il ne tient pas pour approuvée (fenêtre de connexion ; 401 si elle est annulée) ; Edge la fait sans invite. Réglage du navigateur, pas défaut du site : Edge navigateur de démonstration (critères d'E5 et d'E6) ; réglage de Firefox au §0 du prompt (`network.automatic-ntlm-auth.trusted-uris`, `network.negotiate-auth.trusted-uris` ou stratégie d'entreprise `Authentication`, non éprouvé) ; sous IIS, nom du serveur déclaré aux navigateurs par stratégie (reliquat, avec DEB-Q167). Écarté : pages tolérantes à un navigateur qui refuse l'identité (défi facultatif, nom absent) : complexité pour un affichage seul, et Firefox afficherait l'invite de toute façon |
| DEB-Q167 | (28/11/2026, « recommandations ok ») Sous IIS (livraison en V2, DEB-Q56) : le même code sert, l'authentification Windows étant réglée dans IIS (le gestionnaire Negotiate s'efface devant l'authentification du serveur) ; noté au reliquat « livraison IIS » du prompt, rien dans E5 |
| DEB-Q166 | (28/11/2026, « recommandations ok ») L'identité n'est demandée que par les pages MVC (`RequireAuthorization()` sur la route des contrôleurs ; `Home/Error` anonyme) ; `api/*` et `api/sante` restent anonymes : contrat et tests de l'API inchangés ; le nom est lu côté serveur par le layout (texte Razor encodé), aucun appel ajouté au front. Écarté : identité exigée sur tout le site (politique par défaut) : l'API changerait sans besoin pour un affichage ; la sonde (ligne « fetch ») montre qu'un appel authentifié reste possible plus tard |
| DEB-Q165 | (28/11/2026, « recommandations ok ») E5 découpé : E5 = barre en trois zones et utilisateur Windows (serveur, layout) ; E6 = thème clair / sombre RGAA (DEB-Q157, front et layout), questions posées à son ouverture ; une variable à la fois, critères courts. Ordre : E5, E6, puis E3 (révise DEB-Q159 sur l'ordre et le contenu d'E5). Sonde Negotiate du 28/11/2026 conforme (C1 à C5, Edge ; Chrome absent du poste) : critères d'E5 et d'E6 au navigateur joués dans Edge |
| DEB-Q164 | (28/11/2026, « recommandation ok ») DEB-A12, vue au critère d'A8c (gemma, « prêt d'un disque dur ») : une réponse de l'agent qui porte aussi le contenu d'une autre rubrique (« sécuriser la sauvegarde des dossiers », un bénéfice) n'est proposée par l'IA que pour la rubrique questionnée (« Difficultés rencontrées », puis « Critères de réussite ») ; l'application pose plus tard la question de « Bénéfices attendus », superflue. Rien n'est perdu ni inventé : une question en trop. Corrigée plus tard, dans le chantier « catégorie de la demande » : cas ajouté au jeu d'essai de sa sonde, avec la pertinence des questions (§5, point 4) ; aucun garde-fou déterministe possible (reconnaître un bénéfice relève de la compréhension) ; pas de consigne non mesurée (DEB-Q97) |
| DEB-Q163 | (28/11/2026, « recommandations ok ») Lot de DEB-Q162 nommé A8c : « A9 » se confondrait avec l'anomalie DEB-A9 (règles §14, un mot = une chose) |
| DEB-Q162 | (28/11/2026, « recommandations ok » ; constat du développeur : « pourquoi demander un titre alors que la demande est claire ») DEB-A11 : au premier tour, gemma propose l'application sans l'intitulé, et l'application, qui choisit la rubrique (DEB-Q100), demande le titre. Garde-fou déterministe plutôt qu'une consigne : la première demande d'une ligne, 100 caractères au plus, proposée comme intitulé si l'IA n'en propose pas (comme l'IA scénarisée, DEB-Q41) ; l'agent accepte ou corrige. Lot A8c, après A8 |
| DEB-Q161 | (28/11/2026, « recommandations ok ») DEB-A10 (« prêt d'un vélo 2.0 » accepté comme demande de matériel, alors que l'ascenseur est bien refusé) corrigée plus tard, dans le chantier « catégorie de la demande » : sa sonde ajoute les cas vélo, mobilier, véhicule de service ; pistes au §5 |
| DEB-Q160 | (28/11/2026, « recommandations ok ») DEB-A9 corrigée maintenant, lot A8 avant E5 : garde-fou mécanique (règles §1 : un piège qui revient, après DEB-A3) plutôt qu'une consigne de plus à l'IA ; la réponse rangée ailleurs par l'IA reste proposée aussi, l'agent arbitre ; comme l'IA scénarisée (DEB-Q41) |
| DEB-Q159 | (28/11/2026, réponse du développeur : « Authentification Windows ») Nom de l'utilisateur connecté `DOMAINE\nom` à droite de la barre, obtenu par l'authentification Windows Negotiate (paquet Microsoft `Microsoft.AspNetCore.Authentication.Negotiate`, dernière 10.0.x, DEB-Q45), valable plus tard sous IIS ; AFFICHAGE SEUL : l'agent fictif reste l'identité de la fiche, aucune autorisation (DEB-Q6 inchangée) ; `GET api/sante` reste anonyme (contrat) ; tests d'intégration sur un schéma d'authentification de test. Sonde sur le poste avant E5. Ordre : E4, E5, puis E3 (révise DEB-Q149) |
| DEB-Q158 | (28/11/2026, demande du développeur) Barre d'application en trois zones : à gauche le titre (inchangé) ; au centre « Maquette » et « Agent » ; à droite le bouton clair / sombre et l'utilisateur connecté ; en petit écran, les zones passent à la ligne. Lot E5 |
| DEB-Q157 | (28/11/2026, demande du développeur ; réponse : « celui du système ») Thème clair / sombre en tenant compte du RGAA : premier affichage selon la préférence du système (`prefers-color-scheme`), puis le choix du bouton, mémorisé par navigateur ; `data-bs-theme` de Bootstrap 5.3 posé avant le premier affichage (pas d'éclair) ; choix par une fonction pure ; bouton à l'intitulé explicite et à l'état annoncé (`aria-pressed`) ; couleurs propres du projet par variables de Bootstrap (colonne Dialogue `--bs-secondary-bg`, révise la variable Sass de DEB-Q154 sans changer le clair) ; contrastes mesurés dans les deux thèmes (RGAA 3.2 et 3.3), focus visible (10.7). Lot E5 |
| DEB-Q156 | (28/11/2026, demande du développeur au critère d'E2, capture « commentaire obligatoire » ; réponse : « la zone d'alerte sur fond rose ») L'alerte d'erreur, affichée en tête de page, n'était pas visible quand l'agent agissait en bas de la fiche : elle devient le dernier élément de la page, collée au bas de la zone qui défile, annoncée et fermée par l'agent. Lot E4 |
| DEB-Q155 | (28/11/2026, demande du développeur) Après l'envoi d'un message et la réponse de l'assistant, la zone de message reprend le focus pour enchaîner la saisie ; aussi après un tour refusé ; jamais après une autre action. Lot E4 |
| DEB-Q154 | (28/11/2026, demande du développeur au critère d'E1e : « j'aurais préféré un gris clair, sinon tout est ok ») Révise DEB-Q153 pour la teinte seule : `$zone-dialogue-fond` = `$gray-200` de Bootstrap (`#e9ecef`), plus net que `$gray-100` (`#f8f9fa`, fond de la barre) ; bulles inchangées. Lot E1f, puis E2 |
| DEB-Q153 | (28/11/2026, demande du développeur au critère d'E1d, tenu : « on pourrait distinguer les 2 zones par une couleur de fond différent sans contraste violent ») Colonne Dialogue sur une teinte douce du bleu primaire de Bootstrap (`tint-color($primary, 92%)`, une variable Sass), fiche sur le fond blanc de la page (une feuille) ; bulle de l'assistant passée du gris très clair au blanc ; grand et petit écran. Lot E1e, avant E2 |
| DEB-Q152 | (28/11/2026, demande du développeur au critère d'E1c : « pour la logique, la zone message devrait être au-dessus de nouvelle fiche, contiguë au dialogue ») Révise DEB-Q142 pour le petit écran : la zone de message suit le fil, avant la fiche, et défile avec lui (plus de bandeau fixe) ; restent visibles la barre et l'en-tête de la fiche ; grand écran inchangé. Lot E1d, avec la correction de l'espacement au-dessus de l'en-tête collant |
| DEB-Q151 | (28/11/2026, demande du développeur au critère d'E1b : « la barre d'application ne devrait pas avoir d'ascenseur sur sa partie droite ») Seul `<main>` défile, la fenêtre jamais (lot E1c) ; DEB-A8 corrigée dans le même lot, la fenêtre ne défilant plus, le sélecteur qui débordait serait devenu inaccessible |
| DEB-Q150 | (28/11/2026, demande du développeur au critère d'E1) La barre d'application reste visible elle aussi : lot correctif E1b (le critère d'E1 s'étend à la barre) ; hauteur lue par `main.ts`, jamais fixée en dur (deux lignes en petit écran) |
| DEB-Q149 | (28/11/2026, « recommandations ok ») Chantier E « ergonomie et démonstration » : E1 (DEB-Q142, tel que décidé, crée ce plan), E2 (maquettes), E3 (ménage, avançable) ; puis le chantier « catégorie de la demande » (DEB-Q139). E1 ajoute ce plan aux documents de session (`Session.Documents`) : 9 pièces à l'ouverture |

Questions ouvertes : DEB-Q128 (appliquée par A6, à confirmer), DEB-Q109 à DEB-Q111 (V2) — plan de la V1, §8.

## 5. Pistes pour le chantier « catégorie de la demande » (DEB-Q161)

Notées le 28/11/2026 après DEB-A10, à reprendre à l'ouverture du chantier (critère et sonde avant tout code) ; rien
n'est décidé ici. L'IA ne peut pas être garantie sans erreur : on rend l'erreur rare, mesurée et sans conséquence.

1. Classer dans une liste fermée (énumération du schéma) plutôt que juger « informatique ou non » : familles du
   catalogue de services (assistance au poste, comptes et accès, matériel numérique, applications, réseau et
   téléphonie, exploitation, développement) et « hors périmètre » ; c'est le champ « catégorie » de DEB-Q90.
2. Définir le périmètre par des critères (équipement numérique, logiciel, compte ou accès, données, réseau), avec
   quelques contre-exemples de frontière tirés des erreurs mesurées (vélo, mobilier, ascenseur, véhicule de service).
3. Troisième issue « incertain » : l'application pose une question fixe (« S'agit-il d'un équipement informatique ou
   numérique ? ») au lieu de trancher ; issue déterministe et testable. **Retenue a priori par le développeur.**
4. Mesurer : jeu d'essai étiqueté (une trentaine de demandes), seuil de réussite, rejoué à chaque changement de
   consignes ou de modèle ; une erreur vue en démonstration devient un cas du jeu d'essai. Cas déjà notés : DEB-A10
   (vélo, mobilier, véhicule de service) ; DEB-A12 (réponse qui renseigne aussi une autre rubrique que la rubrique
   questionnée, question superflue ensuite ; DEB-Q164), mesurée par la pertinence des questions.

Coût des erreurs : accepter à tort coûte peu (le chef de service refuse) ; refuser à tort bloque l'agent. Le réglage
penche vers « incertain → question » plutôt que vers le refus.
