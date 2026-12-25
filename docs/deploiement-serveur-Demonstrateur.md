# Déploiement sur le serveur de développement — Demonstrateur

> Versionné par le lot W3k (placé à la main dans `docs/`, commité hors lot avec W3i ou W3j). Rédigé le 07/12/2026 pour le déploiement unique de W3c, Y et W3g (DEB-Q309). Révisé le même jour : déploiement par
> **pipelines Azure DevOps** (build et release), créés et conduits par le développeur, qui gère aussi le serveur de
> développement et le proxy (DEB-Q310, actée par W3j ; mesures consignées par W3f). Dépôt Azure
> DevOps interne, branche `main` (remote `azure`). Sources : `specifications/plan-v3.md` §3.10 à §3.12 et §9.2,
> `docs/exploitation-fichier-secrets.md` (procédure de référence du fichier des secrets, à laquelle ce document renvoie).
> Pipelines : `ExpressionBesoin/pipelines/build.yml` et `release.yml` (lot W3i, squelette). Ce document ne contient
> **ni adresse de proxy ni clé** (DEB-Q245, DEB-Q299).

## 0. Ce que porte ce déploiement

| Lot | Changement visible sur le serveur | Point de vigilance |
| --- | --- | --- |
| W3c | le site lit l'adresse du proxy et la clé d'Albert dans `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\secrets\secrets.json` (chemin dans `appsettings.Development.json`) | fichier absent ou incomplet → le site ne démarre pas (500.30) |
| Y (Y1, Y2) | chaque nouvelle fiche porte le login Windows de son créateur ; colonne « Login Windows » dans la liste | migration de la base SQLite vers le schéma 4 au premier démarrage ; `POST api/fiches` authentifiée |
| W3g | WebDAV retiré du site par le `web.config` : l'enregistrement d'une rubrique (`PUT`) ne répond plus 405 | IIS peut garder l'ancien `web.config` après une bascule de chemin ou de jonction (§5) |

## 1. Préalables

| # | Préalable | Qui | Fait |
| --- | --- | --- | --- |
| 1.1 | HEAD à déployer commité ; `Appliquer-Lot` et `Lancer-Couverture` verts sur le poste (la couverture n'est pas mesurée par le pipeline : harnais central absent de l'agent) ; `npm test` vert (743) ; poussé sur `azure` (`git ls-remote azure refs/heads/main` = `git rev-parse HEAD`) | développeur | ☐ |
| 1.2 | Adresse du proxy de la zone réseau du serveur : `http://`, nom DNS complet, `:port` (ni PAC, ni IP) ; jamais dans le dépôt, un journal ni la conversation | développeur | ☐ |
| 1.3 | Vérifié avec le proxy : identité acceptée par le proxy (compte machine du serveur ou compte de service) ; `albert.api.etalab.gouv.fr:443` autorisé ; inspection TLS (si oui : racine de l'entreprise dans `Cert:\LocalMachine\Root` du serveur) | développeur | ☐ |
| 1.4 | Clé d'Albert **propre au serveur** (révocable seule) | développeur | ☐ |
| 1.5 | Pool d'applications **dédié** : `AlwaysRunning`, délai d'inactivité 0, un processus, recyclage désactivé ou de nuit, identité `ApplicationPoolIdentity` ; variable du pool `ASPNETCORE_ENVIRONMENT = Development` ; Hosting Bundle .NET 10 installé | développeur | ☐ |
| 1.6 | Authentification **Windows et anonyme** activées sur l'application (pages et API exigent l'identité depuis AC1 ; `api/sante` et la page d'erreur restent anonymes) ; HTTPS | développeur | ☐ |
| 1.7 | Dossier de la base `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\data\` (DEB-Q311, lot W3j) : volume local, droit Modification pour `IIS AppPool\<pool>` sur le DOSSIER (SQLite y crée `-wal`, `-shm`) ; variable `Site.Base` de la release = `…\data\fiches.db` | développeur | ☐ |
| 1.8 | `D:\SitesWeb\SiteRacine` n'est le chemin physique d'aucun site ni application IIS (DEB-Q302) | développeur | ☐ |

## 2. Pipeline de build (artefact)

| # | Exigence | Fait |
| --- | --- | --- |
| 2.1 | Agent **Windows x64** auto-hébergé (`node_modules` versionné avec des binaires Windows, DEB-D6) | ☐ |
| 2.2 | SDK .NET **10.0.404** exactement (DEB-Q313) (`global.json`, `rollForward: disable`, garde DEB0001) ; `dotnet` lancé depuis la racine du dépôt | ☐ |
| 2.3 | Node.js `^24.13.0` ou `^26.13.0` dans le PATH (DEB-Q314) (la cible `ViteBuild` lance `npm run build` pendant le build .NET) | ☐ |
| 2.4 | Accès de l'agent à `api.nuget.org` (seule source, DEB-Q11), par le proxy si nécessaire | ☐ |
| 2.5 | Tests .NET en Release lancés par leur `.dll` (`dotnet <dll>`), jamais `dotnet test` ; échec sur code de sortie ≠ 0 ; **1672** attendus (606, 227, 395, 387, 57) | ☐ |
| 2.6 | `npm test` dans `ExpressionBesoin\src\ExpressionBesoin.Web\ClientApp` : **743** attendus | ☐ |
| 2.7 | Publication : `dotnet publish ExpressionBesoin\src\ExpressionBesoin.Web\ExpressionBesoin.Web.csproj -c Release -p:PublishProfile=IIS-win-x64` (version informative laissée au SDK : `0.1.0+<SHA complet>`, comme `Livrer-Executable`, plan-v3 §3.6) | ☐ |
| 2.8 | Contrôles de l'artefact : `web.config` avec les deux `remove` (WebDAVModule, WebDAV) puis `aspNetCore` ; `wwwroot\dist\.vite\manifest.json` présent ; **pas** d'`appsettings.Localhost.json` ; aucun secret ni base | ☐ |
| 2.9 | Noter la **version** attendue (`0.1.0+<SHA complet>` ; dossier de version `0.1.0-<commit court>`), écrite par le build dans l'artefact `livraison` (`livraison.json`) : c'est elle que doit rendre `api/sante` au §6 | ☐ |

## 3. Release, avant la copie : sauvegarde

| # | Action | Fait |
| --- | --- | --- |
| 3.1 | Relever la version en service : `GET https://<serveur>/Demonstrateur/api/sante` (champ `version`) | ☐ |
| 3.2 | Arrêter le site (ou poser `app_offline.htm`), puis **copier `fiches.db`** (et ses `-wal`, `-shm` s'il y en a) hors du dossier de données : la migration vers le schéma 4 est sans retour | ☐ |
| 3.3 | Garder le dossier de la version en service : c'est le retour arrière (§8) | ☐ |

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

| # | Action | Fait |
| --- | --- | --- |
| 5.1 | Copier l'artefact (copie en place, ou dossier neuf de version sans toucher la version en service) | ☐ |
| 5.2 | Si dossier neuf : faire pointer le site (chemin physique ou jonction) vers la nouvelle version | ☐ |
| 5.3 | **Redémarrer le site, puis recycler le pool**. Indispensable après une bascule de chemin ou de jonction : IIS garde sinon la configuration de l'**ancien** `web.config` (plan-v3 §3.12), et le `PUT` reste en 405 | ☐ |
| 5.4 | Retirer `app_offline.htm` s'il a été posé | ☐ |
| 5.5 | `api/sante` interrogé par la release avec un délai borné : version du §2.9, sinon échec (et retour arrière, §8) | ☐ |

Au premier démarrage, la base est migrée vers le schéma 4 (colonne `CreePar`) ; les fiches existantes restent lisibles,
sans login (« — »).

## 6. Vérifications manuelles (critère 4 de W3c, réserves de Y, W3g)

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
| 6.11 | Console et Réseau | aucune erreur, aucun 404 | |

Lecture d'un échec :

| Constat | Cause probable | Suite |
| --- | --- | --- |
| 500.30 au démarrage | fichier des secrets absent, illisible, adresse de forme fautive, ou `AllowedHosts` vide ou `*` | message exact dans l'Observateur d'événements, journal Application |
| 400 sur toute adresse, `api/sante` comprise (retour arrière de la release) | nom du serveur absent d'`AllowedHosts` | l'ajouter au fichier des secrets (exploitation §3.2), relancer la release |
| 407 au premier message | le proxy refuse l'identité du pool (compte machine) | compte de service pour le pool |
| 503 en 10 s au plus | proxy injoignable | adresse, port, pare-feu |
| erreur de certificat | inspection TLS | racine de l'entreprise dans `Cert:\LocalMachine\Root` |
| panne de l'IA, réponse 401 d'Albert au journal | clé refusée | clé du fichier révoquée ou erronée |
| `PUT` en 405 (6.6) | ancien `web.config` encore actif | refaire 5.3 ; si le 405 persiste, relever module et gestionnaire de la page d'erreur d'IIS |

## 7. Après les vérifications

| # | Action |
| --- | --- |
| 7.1 | Transmettre : journal du build (restauration, `ViteBuild`, comptes des tests), journal de la release, tableau du §6 rempli (statuts, version, constats ; **aucune valeur secrète**) |
| 7.2 | Lot W3f : DEB-Q310 actée (pipelines conduits par le développeur), mesures consignées dans plan-v3 §3 et §9, réserves de Y levées |
| 7.3 | Puis Y3 (clôture de Y) et U5 (clôture de U et de la V3) |

## 8. Retour arrière

1. Refaire pointer le site vers la version gardée au §3.3 (ou relancer la release de l'artefact précédent).
2. Remettre la copie de `fiches.db` du §3.2 : une base au schéma 4 n'est pas garantie lisible par une version antérieure.
3. Redémarrer le site et recycler le pool ; vérifier `api/sante` (version précédente).
4. Le fichier des secrets n'est pas touché par un retour arrière (il est hors des versions).
