# Modèle de l'IA du démonstrateur : choix, historique, état

> Mis à jour le 29/12/2026 ; versé au dépôt par le lot HY13. Ce document fait foi sur le modèle de l'IA ; les mesures sont dans
> `specifications/essais-modeles-ia.md`. L'état du projet est donné par `docs/prompt-reprise-Demonstrateur.md` et par
> `specifications/plan-v6.md` ; détail des essais du 28/12 : `docs/historique-Demonstrateur.md`.

## 1. Modèle en service

**`gemma-4-31b-it` sur Albert API** (`https://albert.api.etalab.gouv.fr/v1`), constaté le 05/12/2026 ; profil, modèle et
température relus inchangés dans les `appsettings` à `2004a05` (28/12/2026). Gemma reste la référence (DEB-Q104) ;
modèle de secours recherché, aucun admis : §6.

- `IA:Profil = "Albert"` dans `appsettings.Development`, `.Localhost`, `.Staging` et `.Production.json` ; aucune
  variable `IA__Profil` (processus ni utilisateur) ; aucun secret utilisateur `IA:`.
- Profil `IA:Profils:Albert` : `Modele = gemma-4-31b-it`, `Temperature = 0.1`, `VariableCle = ALBERT_API_KEY`,
  `ModeleTranscription = whisper-large-v3` (dictée, lot S1, DEB-Q130 à DEB-Q134).
- En service depuis le commit `bf75669` (A5, 21/11/2026 23:20) ; décision prise dans `345a707` (A4b, 21/11/2026 23:06).
- **Depuis le 01/12/2026, gemma-4-31b-it est au catalogue d'Albert et n'est plus en « expérimentation »**
  (information du développeur, 05/12/2026). Le risque de retrait noté par DEB-Q104 (503 dès le premier tour) est
  levé en conséquence.
- Depuis HY13 (DEB-Q453), chaque réponse garde en base le nom exact du modèle configuré, et la liste des fiches le montre.

## 2. Comment le choix a été fait (21/11/2026)

1. **A1 (DEB-Q83 à DEB-Q88)** : Albert API retenu ; `openweight-medium` (mistral-small-3-2-24b) choisi sur mesure contre
   `openweight-large` (gpt-oss-120b : 35 s par tour, sept rubriques inventées à partir d'une seule phrase).
2. **DEB-Q95, DEB-Q96** : gpt-oss écarté (réponse vide dès qu'un message de l'assistant figure dans l'historique avec
   un format imposé ; invention sans historique ; 6 à 30 s par tour). Motifs non reproduits le 28/12/2026 : §6.
3. **Défaut des modèles rapides** : ils posent leur question sur la rubrique qu'ils viennent de proposer. Consignes
   resserrées sans effet (DEB-Q97, 12 essais) ; précision au premier message sans effet (DEB-Q98, 6 essais).
4. **DEB-Q99, sonde `Sonder-Modeles`** (42 réponses, consignes d'A4, requête de l'adaptateur) :

   | Modèle | Question juste au 1er tour | 2e tour et hors périmètre | Temps moyen du 1er tour |
   | --- | --- | --- | --- |
   | mistral-small-3-2-24b | 1/10 | justes | 2,5 s |
   | gemma-4-31b-it | 4/10 | justes | 3,8 s |
   | deepseek-v4-flash-0731 | 10/10 | justes | 27,3 s (énergie 100 à 200 fois plus forte) |

5. **DEB-Q100 (« option a »)** : la question devient **déterministe** (lot A5). L'IA comprend, propose et nomme la
   prestation ; le serveur choisit la rubrique après la fusion (`Dialogue.ProchaineRubrique`) et pose la question type
   du `Catalogue` (DEB-Q101) ; relances fixes (DEB-Q102) ; garde-fou : une fonction pure retire du message de l'IA les
   phrases terminées par « ? » (DEB-Q103). Le seul critère qui départageait les modèles ne relève plus de l'IA.
6. **DEB-Q104** : `gemma-4-31b-it`, figé par son nom exact ; meilleur compromis vitesse et qualité sur ce qui reste
   confié à l'IA.
7. **DEB-D8, A6 (DEB-Q105 à DEB-Q107)** : bascule de fournisseur ou de modèle par la configuration seule (`IA:Profil`
   parmi `IA:Profils` : Albert, Claude par la couche compatible OpenAI, Scénarisé).

Gemma n'a donc pas été retenu comme « meilleur » sur tous les critères : il l'a été une fois que l'architecture a
rendu déterministe le critère où il était faible.

## 3. Faits survenus depuis

- **01/12/2026** : `mistral-small-3-2-24b` (`openweight-medium`) retiré par Albert ; l'alias change de modèle sans
  préavis. L'autre candidat de A1 n'existe plus.
- **01/12/2026** : gemma-4-31b-it passe au catalogue d'Albert, hors expérimentation.
- **Validation de gemma par les sondes T, K, U** (29/11 au 05/12/2026, toutes sur gemma, température 0,1) :
  - classement (39 demandes × 3 passes) : 84/84 catégories justes à chaque passe depuis T1c, aucun refus ni acceptation
    à tort, aucune instabilité ;
  - classement U (25 cas × 3 passes) : 72/75 (96 %), conforme ; écart sur U-I01 ; nature « incident » 60/60 ;
  - relevé des faits U (avec les faits) : priorité exacte 60/60, faits justes 213/213, aucune invention ;
  - parcours : 100 % de questions pertinentes depuis le 30/11 (référence du 29/11 : 67 %), aucune valeur suspecte
    d'invention ;
  - latence par appel : médiane 1,3 à 1,8 s ; p95 2,4 à 2,9 s jusqu'au 02/12, 5,1 s le 03/12, 9,6 s le 04/12 (cinq
    appels au-delà de 10 s, jusqu'à 25 s), 1,5 à 1,8 s le 05/12. À suivre avant la démonstration.
- **Quota** (sonde A14b, 30/11/2026, `GET /v1/limits`) : gemma 500 requêtes par 24 heures glissantes et 25 par minute
  (mistral-small et gpt-oss : 1 000 par jour). Une passe complète de sondes ≈ 208 requêtes. Limites de gemma inchangées
  après le passage au catalogue (sonde K4, 17/12/2026) : 500 requêtes et 2 460 000 tokens par jour, 25 requêtes et
  128 000 tokens par minute. `GET /v1/limits` ne consomme pas le quota.
- **Panne d'Albert, 27 et 28/12/2026** : `gemma-4-31b-it` en HTTP 500 après 60 s le 27/12 ; le 28/12, infrastructure GPU
  en partie inaccessible, puis HTTP 502 partout. À 13:42 UTC le 28/12, la page d'état
  (`albert.status.etalab.gouv.fr`, groupe « Modèles Openweight » à déplier) donne `openweight-large` en service,
  `openweight-medium` et `openweight-code` en panne sans interruption depuis trois heures au moins ; « Bonjour » envoyé à
  gemma : HTTP 500 après 59,6 s. Depuis HY10 (DEB-Q449), l'agent lit « Albert est en panne » (`panne.fournisseur`), sans
  nouvel essai.
- **Alias d'Albert** (`GET /v1/models`, relevé par le développeur le 28/12/2026) : `openweight-medium` = **gemma-4-31b-it**,
  `openweight-large` = gpt-oss-120b, `openweight-code` = deepseek-v4-flash-0731, `openweight-small` =
  ministral-3-8b-instruct-2512, `openweight-audio` = whisper-large-v3. La page d'état ne nomme que les alias : l'état de
  gemma se lit sur la ligne `openweight-medium`. La configuration garde le nom exact (DEB-Q104), un alias change sans préavis.

## 4. Points de vigilance pour la démonstration

- Quota journalier : ne pas jouer de sonde complète dans les 24 heures qui précèdent.
- Repli : profil `Scenarise` (hors réseau) par `IA__Profil`, à vérifier la veille ; `gpt-oss-120b` seulement une fois les
  conditions du §6 remplies ; profil Claude seulement si ses préalables sont réunis (DEB-Q107).
- gpt-oss passe par Albert, comme gemma : il couvre la panne d'un modèle, pas une panne générale d'Albert.

## 5. Erreurs d'analyse à ne pas reproduire

Session du 05/12/2026. Cause : des pièces d'une session ancienne (21 et 22/11 : sonde mistral-small contre gpt-oss,
sonde de la dictée, fiche EB-2026-0012 dialoguée avant l'arrivée de gemma, journaux du site du lot S1) ont été jointes
par erreur à l'ouverture, avec un plan v1.2 du 20/11 alors présent dans le projet Claude (retiré depuis). Erreur de
l'assistant : il les a lues comme l'état actuel sans contrôler leur date, et a recommandé un modèle depuis retiré.
Parade : n'analyser que les pièces d'`Ouvrir-Session` contrôlées contre `PIECES.txt` (règles §2) ; dater toute autre
pièce (horodatage, identifiant UUIDv7 d'une fiche, commit) et la situer par rapport à HEAD avant d'en tirer une
conclusion ; sur l'IA, partir de ce document, du prompt de reprise et des rapports de sonde datés.

## 6. Modèle de secours : `gpt-oss-120b` envisagé (DEB-Q450, 28/12/2026), non admis

**Décision** (développeur : « on peut inscrire Gpt-oss comme secours après validation par les sondes ») : `gpt-oss-120b`
devient le modèle de secours quand les DEUX conditions sont remplies. Au 29/12/2026, la première seule l'est.

1. DEB-A42 corrigée (condition ajoutée par l'assistant, admise par l'application de HY10b) : **remplie** par HY11 (`1a505f8`).
2. Sondes de classement et de parcours conformes avec ce modèle : **non remplie** au 29/12/2026, un classement sur deux non
   conforme ; parcours non joué. gpt-oss n'est donc PAS admis comme secours, sauf décision contraire du développeur.

**Règle d'admission depuis le 29/12/2026** (DEB-Q454, décision du développeur) : gemma est l'étalon ; un modèle de secours doit faire au
moins aussi bien que lui, mêmes jeux et mêmes consignes. Détail, seuils et registre de tous les essais :
`specifications/essais-modeles-ia.md`. Les verdicts ci-dessous sont ceux des sondes (seuil de 90 %) ; la nouvelle règle n'admet aucun
des deux modèles mesurés.

**Classements du 29/12/2026** (sondes MS1, trois passes, température 0,1, consignes U, critère fixé avant la mesure) :

| Jeu | Réponses | Catégories justes | Écarts | Verdict |
| --- | --- | --- | --- | --- |
| U1 | 75, 0 erreur | 70 sur 75 (93,3 %) ; nature 60 sur 60 | U-I02 faux aux trois passes, U-I01 à deux (« comptesAcces ») | conforme |
| T1 | 117, 0 erreur | 82 sur 84 (97,6 %) | CT-15 (« organiser la réunion de service ») acceptée à tort une fois sur trois | **non conforme** |

Latence médiane : 1,1 s et 0,9 s. Repère, pas comparaison stricte : gemma, sur le jeu T1, 84 sur 84 et aucune acceptation à tort,
mais avec les consignes de T. À jouer sur gemma dans les mêmes conditions quand il répondra.

Bascule par la configuration seule (DEB-D8 ; à l'essai, variable `IA__Profils__Albert__Modele`) ; bascule automatique non
décidée. DEB-Q96 ne sera révisée qu'à ce moment-là ; DEB-Q104 inchangée.

**Essais du 28/12/2026**, au poste, aucun fichier modifié :

- Appel direct, message de l'assistant dans l'historique et format imposé : JSON conforme en 4,1 s. La réponse vide de
  DEB-Q96 (10 essais sur 10 le 21/11) n'est pas reproduite, sur UN essai aux consignes différentes.
- Trois fiches dans l'application, données fictives, jugées sur captures :

  | Fiche | Constat |
  | --- | --- |
  | « Mon pc ne s'allume plus », 5 tours | 7 rubriques sur 7 ; aucune invention visible ; résumé proposé, valeurs mises bout à bout ; 5,8 s en moyenne |
  | Logiciel de plannings, 9 tours visibles | 9 rubriques sur 10, résumé jamais proposé ; aucune invention visible ; 4,1 s en moyenne |
  | Salle de réunion, 3 envois | hors périmètre dès le premier (0,7 s) ; disjoncteur au troisième |

- Les deux motifs du rejet (réponse vide, invention) ne sont donc pas reproduits avec les consignes actuelles ; trois
  fiches ne valent pas les sondes.
- `ministral-3-8b-instruct-2512` et `deepseek-v4-flash-0731`, essayés pendant la panne : HTTP 500 après 60 s, non jugés ce jour-là
  (ministral mesuré le 29/12 : ci-dessous).

**Autre candidat mesuré le 29/12/2026 : `ministral-3-8b-instruct-2512`** (mêmes sondes, consignes et critère que gpt-oss). Aucun
modèle de secours n'est admis à cette date : c'est un constat, la recherche continue.

| Jeu | Réponses | Catégories justes | Écarts | Verdict |
| --- | --- | --- | --- | --- |
| U1 | 75, 0 erreur | 66 sur 75 (88 %, seuil 90 %) ; nature 60 sur 60 | U-I01, U-I02, U-I18 faux aux trois passes (« comptesAcces ») | **non conforme** |
| T1 | 117, 0 erreur | 81 sur 84 (96,4 %) | EB-2026-0006 fausse aux trois passes (« comptesAcces ») ; aucun refus ni acceptation à tort, CT-15 juste trois fois sur trois | conforme |

Latence médiane : 0,9 s sur les deux jeux ; un appel sur 192 au-delà de 10 s (10,4 s). Les 12 erreurs vont toutes vers
« comptesAcces » ; U-I01 est aussi manqué par gemma et gpt-oss, U-I02 aussi par gpt-oss. Parcours non joué.

**DEB-A42 (close par HY11, DEB-Q451)** : l'agent demandait « résumé », le modèle l'écrivait dans son message sans le proposer
pour la rubrique, et la relance le redemandait sans fin. Désormais, l'application compose elle-même le résumé des seules
valeurs retenues quand l'IA n'en propose pas (fonction PURE), soumis à l'agent comme les autres. Prouvé par les tests ; à
l'essai du 29/12/2026 (fiche « gestion des plannings », 10 rubriques sur 10, tours de 6,5 s et 2,5 s), l'IA a proposé son
résumé elle-même : le filet n'a pas encore servi en réel.

**DEB-A44 (corrigée par HY14, DEB-Q456, qui révise DEB-Q451)** : à un autre essai du 29/12/2026, gpt-oss a annoncé le résumé sans le proposer
alors que rien n'était encore accepté ; le filet, limité aux valeurs retenues, n'avait rien à composer. Il reprend désormais aussi les
propositions en attente, comme le résumé rédigé par gemma.

**DEB-Q457 (HY15)** : le résultat ne doit pas dépendre du modèle. Le résumé demandé fait l'objet d'un appel dédié, à un seul champ obligatoire ;
le message est celui de l'application. La rédaction, elle, reste propre à chaque modèle : à juger sur l'IA réelle.

**Quota affiché** pour gpt-oss : 1 000 requêtes et 1 280 000 tokens par jour, soit deux fois plus de requêtes que gemma mais
environ moitié moins de tokens. Relevé du 29/12/2026 : 8 604 tokens pour 3 requêtes de dialogue (environ 2 900 par requête : à ce
rythme, les tokens s'épuisent vers 450 requêtes, avant les 1 000 requêtes) ; environ 500 par requête de classement.

**Limite par minute** (`GET /v1/limits`, 29/12/2026) : **10 requêtes** et 128 000 tokens pour gpt-oss ; gemma : 25 requêtes et 128 000
tokens. Elle vaut pour la clé, donc pour TOUS les agents ensemble, alors que le débit de l'application est réglé par personne
(6 tours par minute, DEB-Q437) et qu'un premier message coûte 2 requêtes : deux agents actifs peuvent suffire à l'atteindre. À
peser avant d'admettre gpt-oss comme secours. Sondes : 8 classements ou 5 messages de parcours par minute au plus.
