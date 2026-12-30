# Déploiement sur le serveur de développement — Demonstrateur

> **Remis à jour par le lot RF1 (27/12/2026) pour la livraison de la V6** (chantier RF, plan-v6 §6). Origine :
> versionné par le lot W3k (placé à la main dans `docs/`, commité hors lot avec W3i ou W3j). Rédigé le 07/12/2026 pour le déploiement unique de W3c, Y et W3g (DEB-Q309). Révisé le même jour : déploiement par
> **pipelines Azure DevOps** (build et release), créés et conduits par le développeur, qui gère aussi le serveur de
> développement et le proxy (DEB-Q310, actée par W3j ; mesures consignées par W3f). Dépôt Azure
> DevOps interne, branche `main` (remote `azure`). Sources : `specifications/plan-v3.md` §3.10 à §3.12 et §9.2,
> `docs/exploitation-fichier-secrets.md` (procédure de référence du fichier des secrets, à laquelle ce document renvoie).
> Pipelines : `ExpressionBesoin/pipelines/build.yml` et `release.yml` (lot W3i, squelette). Ce document ne contient
> **ni adresse de proxy ni clé** (DEB-Q245, DEB-Q299).

## 0. Ce que porte ce déploiement

W3c, Y et W3g sont sur le serveur depuis le 11/12/2026 (DEB-Q319). La V6 y arrive en une fois, en dernier :

| Lot | Changement visible sur le serveur | Point de vigilance |
| --- | --- | --- |
| CE1, CE2 | deux personnes sur la même fiche : aucune écriture perdue sans le dire | **migration de la base vers le schéma 5, sans retour** ; une page ouverte pendant la livraison doit être rechargée (422) |
| JL1 | le journal ne contient plus aucun texte saisi | — |
| AC1, AC2 | toute l'API exige l'identité Windows ; la fiche d'une autre personne est en lecture seule | une sonde envoie l'identité à chaque requête |
| AC3 | débit par personne (6 tours par minute, 60 par 24 heures) | 429 au-delà |
| AC3b | en-têtes de sécurité, hôtes admis | `AllowedHosts` au fichier des secrets AVANT la livraison (§4.1), sinon 400 partout |
| HY9 | IA muette : message de panne de réseau | — |
| HY10 | Albert en panne (500, 502, 503, 504) : message qui le nomme | — |
| HY12, HY13 | nom du modèle d'IA devant le quota ; colonne « Modèle » de la liste | **migration de la base vers le schéma 6, sans retour**, dans le même démarrage que celle de CE1 ; « — » sur toutes les fiches antérieures |
| HY14, HY15 | résumé composé des propositions si l'IA l'oublie ; résumé demandé par un appel dédié | aucun sur la base ni la configuration |
| JL2 (à venir) | longueurs maximales | valeurs fixées d'après le relevé RF0 |

## 1. Préalables

| # | Préalable | Qui | Fait |
| --- | --- | --- | --- |
| 1.1 | HEAD à déployer commité ; `Appliquer-Lot` et `Lancer-Couverture` verts sur le poste (la couverture n'est pas mesurée par le pipeline : harnais central absent de l'agent) ; `npm test` vert (1133) ; poussé sur `azure` (`git ls-remote azure refs/heads/main` = `git rev-parse HEAD`) | développeur | ☐ |
| 1.2 | Adresse du proxy de la zone réseau du serveur : `http://`, nom DNS complet, `:port` (ni PAC, ni IP) ; jamais dans le dépôt, un journal ni la conversation | développeur | ☐ |
| 1.3 | Vérifié avec le proxy : identité acceptée par le proxy (compte machine du serveur ou compte de service) ; `albert.api.etalab.gouv.fr:443` autorisé ; inspection TLS (si oui : racine de l'entreprise dans `Cert:\LocalMachine\Root` du serveur) | développeur | ☐ |
| 1.4 | Clé d'Albert **propre au serveur** (révocable seule) | développeur | ☐ |
| 1.5 | Pool d'applications **dédié** : `AlwaysRunning`, délai d'inactivité 0, un processus, recyclage désactivé ou de nuit, identité `ApplicationPoolIdentity` ; variable du pool `ASPNETCORE_ENVIRONMENT = Development` ; Hosting Bundle .NET 10 installé | développeur | ☐ |
| 1.6 | Authentification **Windows et anonyme** activées sur l'application (pages et API exigent l'identité depuis AC1 ; `api/sante` et la page d'erreur restent anonymes) ; HTTPS | développeur | ☐ |
| 1.7 | Dossier de la base `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\data\` (DEB-Q311, lot W3j) : volume local, droit Modification pour `IIS AppPool\<pool>` sur le DOSSIER (SQLite y crée `-wal`, `-shm`) ; variable `Site.Base` de la release = `…\data\fiches.db` | développeur | ☐ |
| 1.8 | `D:\SitesWeb\SiteRacine` n'est le chemin physique d'aucun site ni application IIS (DEB-Q302) | développeur | ☐ |
| 1.9 | Premier lancement de la release : les deux étapes de téléchargement (`site`, `livraison`) vertes. Elles précèdent tout effet : si elles échouent, le site n'est pas touché ; repli dans DEB-Q448 (plan-v6 §7.1) | développeur | ☐ |
| 1.10 | Banc de la release vert sur le poste : `powershell -NoProfile -File C:\Dev\Demonstrateur\specifications\sondes\RF1\Eprouver-Release.ps1`, attendu « BANC RF1 : 22 conforme(s) sur 22 » | développeur | ☐ |

## 2. Pipeline de build (artefact)

| # | Exigence | Fait |
| --- | --- | --- |
| 2.1 | Agent **Windows x64** auto-hébergé (`node_modules` versionné avec des binaires Windows, DEB-D6) | ☐ |
| 2.2 | SDK .NET **10.0.404** exactement (DEB-Q313) (`global.json`, `rollForward: disable`, garde DEB0001) ; `dotnet` lancé depuis la racine du dépôt | ☐ |
| 2.3 | Node.js `^24.13.0` ou `^26.13.0` dans le PATH (DEB-Q314) (la cible `ViteBuild` lance `npm run build` pendant le build .NET) | ☐ |
| 2.4 | Accès de l'agent à `api.nuget.org` (seule source, DEB-Q11), par le proxy si nécessaire | ☐ |
| 2.5 | Tests .NET en Release lancés par leur `.dll` (`dotnet <dll>`), jamais `dotnet test` ; échec sur code de sortie ≠ 0 ; **2719** attendus (779, 573, 688, 622, 57 ; mesurés le 30/12/2026, à relire au §1 du prompt de reprise) ; même valeur dans `TestsAttendus` | ☐ |
| 2.6 | `npm test` dans `ExpressionBesoin\src\ExpressionBesoin.Web\ClientApp` : **1133** attendus | ☐ |
| 2.7 | Publication : `dotnet publish ExpressionBesoin\src\ExpressionBesoin.Web\ExpressionBesoin.Web.csproj -c Release -p:PublishProfile=IIS-win-x64` (version informative laissée au SDK : `0.1.0+<SHA complet>`, comme `Livrer-Executable`, plan-v3 §3.6) | ☐ |
| 2.8 | Contrôles de l'artefact : `web.config` avec les deux `remove` (WebDAVModule, WebDAV) puis `aspNetCore` ; `wwwroot\dist\.vite\manifest.json` présent ; **pas** d'`appsettings.Localhost.json` ; aucun secret ni base | ☐ |
| 2.9 | Noter la **version** attendue (`0.1.0+<SHA complet>` ; dossier de version `0.1.0-<commit court>`), écrite par le build dans l'artefact `livraison` (`livraison.json`) : c'est elle que doit rendre `api/sante` au §6 | ☐ |

## 3. Avant la release : relevé et répétition (plan-v6 §6.2, §6.3)

| # | Action | Fait |
| --- | --- | --- |
| 3.1 | Relever la version en service : `GET https://<serveur>/Demonstrateur/api/sante` (champ `version`) | ☐ |
| 3.2 | Site arrêté : copier `fiches.db` ET ses `-wal`, `-shm` s'ils existent, puis relancer le site. Sans le `-wal`, les dernières écritures manquent | ☐ |
| 3.3 | Relevé RF0 sur cette copie (`specifications/sondes/RF0/LISEZMOI.md`) ; seul le rapport JSON se transmet, jamais la copie | ☐ |
| 3.4 | Répétition sur l'IIS local avec cette copie : critères 2 et 3 du plan-v6 §6.3 tenus ; fiches en écart arbitrées une à une (DEB-Q427) | ☐ |
| 3.5 | Le jour de la livraison : prévenir les testeurs, refaire 3.2 et 3.3 (comptes de référence du §6.13) | ☐ |

La release fait en plus SA copie de la base, site hors ligne, juste avant la bascule (`Site.Sauvegardes`). Le dossier de la
version précédente est gardé.

## 4. Fichier des secrets (une fois, hors pipeline)

Procédure complète : `docs/exploitation-fichier-secrets.md` §3 et §4. La release ne transporte **aucun** secret (ni
variable de pipeline, ni fichier de l'artefact) et ne touche jamais le dossier `secrets`.

| # | Action | Fait |
| --- | --- | --- |
| 4.1 | Créer `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\secrets\secrets.json`, UTF-8 : `{ "Reseau": { "Proxy": { "Adresse": "…" } }, "ALBERT_API_KEY": "…", "AllowedHosts": "…" }` ; `AllowedHosts` (depuis AC3b, DEB-Q440) : noms du site, celui de `Site.UrlSante` compris, **avant** toute livraison d'AC3b ou d'une version suivante | ☐ |
| 4.2 | Contrôle **sans afficher les valeurs** (exploitation §3.3) : attendu `adresse présente : True ; clé présente : True ; hôtes présents : True` | ☐ |
| 4.3 | Droits : héritage retiré ; Lecture pour `IIS AppPool\<pool>` ; Contrôle total pour le compte qui maintient le fichier ; aucun autre compte (le compte de l'agent de release n'en a pas besoin) | ☐ |
| 4.4 | Aucune variable `Reseau__Proxy__Adresse` ni `ALBERT_API_KEY` au pool ni à la machine (elles l'emporteraient sur le fichier) | ☐ |

## 5. Release : mise en place

`release.yml` fait seul les étapes 5.1 à 5.5, dans cet ordre : copie de la version à côté, site hors ligne, attente que la base soit
libérée, copie de la base, bascule, contrôle. Si une étape échoue, elle remet le site en ligne ou revient en arrière (RF1) ; son
message dit lequel, et le §8 dit quoi faire. Le tableau sert à une livraison À LA MAIN.

| # | Action | Fait |
| --- | --- | --- |
| 5.1 | Copier l'artefact (copie en place, ou dossier neuf de version sans toucher la version en service) | ☐ |
| 5.2 | Si dossier neuf : faire pointer le site (chemin physique ou jonction) vers la nouvelle version | ☐ |
| 5.3 | **Redémarrer le site, puis recycler le pool**. Indispensable après une bascule de chemin ou de jonction : IIS garde sinon la configuration de l'**ancien** `web.config` (plan-v3 §3.12), et le `PUT` reste en 405 | ☐ |
| 5.4 | Retirer `app_offline.htm` s'il a été posé | ☐ |
| 5.5 | `api/sante` interrogé par la release avec un délai borné : version du §2.9, sinon échec (et retour arrière, §8) | ☐ |

Au premier démarrage, la base est migrée vers le schéma 6 (colonnes `Version` et `Modele`), sans réécrire une fiche ; les fiches sans login
(« — ») restent modifiables par toute personne authentifiée (DEB-Q435).

## 6. Vérifications manuelles

`api/sante` ne passe pas par le proxy : la release ne prouve ni l'adresse ni la clé. À faire **dans le même passage**,
de préférence avec deux testeurs de logins différents. Navigateur : Edge (Firefox demande le compte, DEB-A13). Onglet
Réseau et console ouverts.

| # | Vérification | Résultat attendu | Relevé |
| --- | --- | --- | --- |
| 6.1 | `GET https://<serveur>/Demonstrateur/api/sante` | `etat` = `ok`, `version` = celle du §2.9 | |
| 6.2 | Liste des fiches | s'ouvre sans invite ; colonne « Login Windows » ; « — » sur les fiches antérieures | |
| 6.3 | Nouvelle fiche, premier message | l'assistant répond (preuve du proxy et de la clé) | |
| 6.4 | Onglet Réseau, création | `POST …/api/fiches` en **201** ; relever s'il y a un 401 de négociation avant | |
| 6.5 | Fiche créée | porte le login complet du testeur (`DOMAINE\compte`) | |
| 6.6 | « Enregistrer » une rubrique | `PUT …/champs/…` en **200** (et non 405) | |
| 6.7 | Changement de catégorie | `PUT …/categorie` en 200 | |
| 6.8 | Tri sur la colonne « Login Windows » avec deux logins distincts | ▲ puis ▼ ; « — » en fin dans les deux sens | |
| 6.9 | Filtre sur la colonne, F5, « Réinitialiser » | filtre appliqué, gardé au rechargement, effacé par le bouton | |
| 6.10 | `https://<serveur>/Demonstrateur-maintenance/secrets/secrets.json`, sans identifiants | **404 ou 403** ; un 200 = clé exposée : la révoquer, la remplacer, déplacer le fichier | |
| 6.10b | `https://<serveur>/Demonstrateur-maintenance/data/fiches.db`, sans identifiants | **404 ou 403** ; un 200 = base téléchargeable : arrêter le site, déplacer la base | |
| 6.11 | Console et Réseau | aucune erreur, aucun 404, aucune violation de la politique de contenu | |
| 6.12 | Fiche créée par un AUTRE compte (réserve d'AC, DEB-Q445) | bandeau « Lecture seule », aucun bouton | |
| 6.13 | Relevé RF0 rejoué sur une copie d'après la livraison, avant toute nouvelle saisie | schéma 6 ; mêmes nombres de fiches, d'échanges et de transitions qu'au 3.5 | |
| 6.14 | Un brouillon d'avant reçoit un tour ; une fiche à compléter est reprise ; une fiche validée rend son .docx | conformes (plan-v6 §6.3, critère 3) | |

Lecture d'un échec :

| Constat | Cause probable | Suite |
| --- | --- | --- |
| 500.30 au démarrage | fichier des secrets absent, illisible, adresse de forme fautive, ou `AllowedHosts` vide ou `*` | message exact dans l'Observateur d'événements, journal Application |
| 400 sur toute adresse, `api/sante` comprise (retour arrière de la release) | nom du serveur absent d'`AllowedHosts` | l'ajouter au fichier des secrets (exploitation §3.2), relancer la release |
| page « Maintenance en cours » qui reste | release interrompue (annulée, agent arrêté) ou arrêt voulu du retour arrière | §8.2 |
| 407 au premier message | le proxy refuse l'identité du pool (compte machine) | compte de service pour le pool |
| 503 en 10 s au plus | proxy injoignable | adresse, port, pare-feu |
| erreur de certificat | inspection TLS | racine de l'entreprise dans `Cert:\LocalMachine\Root` |
| panne de l'IA, réponse 401 d'Albert au journal | clé refusée | clé du fichier révoquée ou erronée |
| `PUT` en 405 (6.6) | ancien `web.config` encore actif | refaire 5.3 ; si le 405 persiste, relever module et gestionnaire de la page d'erreur d'IIS |

## 7. Après les vérifications

| # | Action |
| --- | --- |
| 7.1 | Transmettre : journal du build (restauration, `ViteBuild`, comptes des tests), journal de la release, tableau du §6 rempli (statuts, version, constats ; **aucune valeur secrète**) |
| 7.2 | Lot de clôture de RF : mesures et critères du plan-v6 §6.3, réserve DEB-Q445 levée ou anomalie ouverte ; copies de la base supprimées |

## 8. Retour arrière

**Tout retour à une version d'avant la V6 perd les fiches créées depuis la bascule** : cette version refuse une base au schéma 6, il
faut donc remettre la copie.

### 8.1 Ce que dit la release

| Message | État du site | Suite |
| --- | --- | --- |
| `SITE NON TOUCHE` | en ligne, version d'avant | corriger la cause, relancer |
| `SITE REMIS EN LIGNE SANS BASCULE` | en ligne, version d'avant, base jamais migrée | corriger la cause, relancer |
| `RETOUR ARRIERE FAIT` | en ligne, version et base d'avant | lire la cause ; `version retablie controlee : False` → contrôler `api/sante` à la main |
| `SITE LAISSE HORS LIGNE A DESSEIN` | hors ligne : la base ou l'ancien dossier n'a pas pu être remis (DEB-Q447) | §8.2, en entier |
| `SITE HORS LIGNE : supprimer app_offline.htm` | hors ligne, version et base d'avant en place | §8.2, points 4 et 5 |
| `A FAIRE : supprimer app_offline.htm` (livraison réussie) | en ligne, version neuve | supprimer ce fichier de l'ANCIEN dossier, sinon un retour à cette version resterait en maintenance |

### 8.2 À la main

Les deux chemins (copie de la base, dossier d'avant) sont dans le journal de la release : `Copie de la base : … ; dossier d avant : …`.

1. Arrêter le pool d'applications du site.
2. Si la bascule a eu lieu : supprimer `fiches.db`, `fiches.db-wal` et `fiches.db-shm`, puis recopier TOUS les fichiers de la copie. Un
   `-wal` laissé par la version neuve contient la migration : il ne doit pas rester. Release interrompue AVANT la bascule (chemin
   physique inchangé) : ne pas toucher à la base.
3. Refaire pointer le chemin physique de l'application vers le dossier d'avant.
4. Supprimer `app_offline.htm` de ce dossier.
5. Démarrer le pool ; `api/sante` rend la version d'avant.

Le fichier des secrets n'est pas touché par un retour arrière (il est hors des versions).
