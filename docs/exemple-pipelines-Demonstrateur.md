# Exemple de build et de release — valeurs FICTIVES

> Lot W3l (07/12/2026), pour préparer la mise en œuvre de DEB-Q310 : pipelines `ExpressionBesoin/pipelines/build.yml` et
> `release.yml` (W3i, squelettes) tels qu'à HEAD `cd06c51a3f97`. **Toutes les valeurs ci-dessous sont fictives**
> (domaine `exemple.intra`, suffixe `-fictif`, empreintes inventées), sauf celles marquées « réelle, déjà versionnée ».
> Les vraies valeurs vont dans Azure DevOps, jamais dans le dépôt (public, DEB-D1 ; DEB-Q245, DEB-Q299). Liste des cases
> à cocher : `docs/deploiement-serveur-Demonstrateur.md` ; fichier des secrets : `docs/exploitation-fichier-secrets.md`.
> Retour arrière, schéma et comptes mis à jour par le lot RF1 (27/12/2026).
> Rien de ce document n'a été exécuté : les lignes de journal sont déduites des scripts des deux YAML.

## 1. À créer une fois dans Azure DevOps

| Objet | Nom attendu par les YAML | Exemple fictif | Remarque |
| --- | --- | --- | --- |
| Dépôt (remote `azure`) | — | `https://dev.azure.com/OrgFictive/Demonstrateur/_git/Demonstrateur`, branche `main` | `git push azure main` après `origin` |
| Pool d'agents | **`netcore`**, écrit dans `build.yml` (W3m, W3n) | `netcore` (réel : pool .NET ; `legacy` sert au .NET Framework) | agent **Windows x64** auto-hébergé (DEB-D6) |
| Agent de build | — | `AGT-BUILD-FICTIF`, SDK **10.0.404** (DEB-Q313), Node **24.13.0** dans le PATH (24 ou 26 acceptés, DEB-Q314) | contrôlé par l'étape « Prerequis de l'agent » |
| Pipeline de build | **`Demonstrateur-build`** | fichier `/ExpressionBesoin/pipelines/build.yml` | ce nom DOIT être celui de `resources.pipelines.source` de `release.yml` |
| Pipeline de release | `Demonstrateur-release` (libre) | fichier `/ExpressionBesoin/pipelines/release.yml` | `trigger: none` : lancement manuel |
| Environnement | **`Demonstrateur-dev`**, écrit dans `release.yml` (W3n) | ressource machine virtuelle `SRV-DEV-FICTIF` | inscrite par le script « Ajouter une ressource > Machines virtuelles > Windows » lancé en administrateur sur le serveur |
| Compte de l'agent d'environnement | — | `EXEMPLE\svc-azdo-deploiement-fictif` | administre IIS (module `WebAdministration`) ; écrit dans `Site.Releases`, `Site.Sauvegardes` et le dossier de la base ; **aucun** droit sur le dossier `secrets` |

Au premier lancement de chaque pipeline, Azure DevOps demande d'« Autoriser » le pool, l'environnement et l'accès aux
artefacts du build : une fois par ressource.

## 2. Variables

Les YAML ne déclarent **aucun groupe de variables** : les variables se définissent dans l'onglet « Variables » de
chaque pipeline (« Modifier > Variables »), case « Laisser les utilisateurs remplacer cette valeur » décochée. Une
variable non définie reste écrite `$(Nom)` : les scripts le détectent (`^\$\(`) et l'ignorent (build) ou s'arrêtent
(release, « Variables non definies : … »).

### 2.1 Build (`Demonstrateur-build`)

Aucun paramètre d'exécution (W3n : le serveur Azure DevOps refuse les expressions `${{ }}` à la racine) ; le pool
d'agents `netcore` est écrit dans le YAML : pool d'AGENTS, sans rapport avec le pool d'applications IIS (`Site.Pool`).

| Variable | Exemple | Secret | Effet |
| --- | --- | --- | --- |
| (aucune variable de proxy) | proxy de l'agent lu dans la variable prédéfinie `Agent.ProxyUrl` (W3o, DEB-A23) | — | `HTTPS_PROXY` le temps de `dotnet restore` et de `dotnet publish` ; rien à définir |
| `TestsAttendus` | **2719**, case « modifiable au lancement » cochée | — | compte exact exigé (779 + 573 + 688 + 622 + 57) ; absente ou 0 = pas de contrôle ; autre chose qu'un entier = échec |

Les autres variables (`Solution`, `ProjetWeb`, `ClientApp`, `SdkAttendu`, `NodeMajeurs`) sont écrites dans le YAML et ne
se définissent pas dans Azure DevOps.

### 2.2 Release (`Demonstrateur-release`)

| Variable | Exemple fictif | Règle |
| --- | --- | --- |
| `Site.Iis` | `SiteFictif/Demonstrateur` | chemin IIS de l'application (site / application) ; elle doit exister avant la première release (préalable 1.5) |
| `Site.Pool` | `DemonstrateurFictif` | pool DÉDIÉ (préalable 1.5) |
| `Site.Releases` | `D:\SitesWeb\Versions-fictif\Demonstrateur` | un sous-dossier par version ; hors du dossier des secrets ; jamais chemin physique d'un site |
| `Site.Base` | `D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\data\fiches.db` (réelle, déjà versionnée, DEB-Q311) | DOIT être `Fiches:Base` de `appsettings.Development.json` (sauf variable `Fiches__Base` du pool) : sinon la release copie un autre fichier que celui que le site migre |
| `Site.Sauvegardes` | `D:\Sauvegardes-fictif\Demonstrateur` | copies de la base avant chaque livraison (migration sans retour) |
| `Site.UrlSante` | `https://srv-dev-fictif.exemple.intra/Demonstrateur/api/sante` | nom couvert par le certificat du site ; certificat approuvé pour le compte de l'agent (`Invoke-RestMethod` de Windows PowerShell 5.1) |

| `DelaiSante` (facultative) | 60 si absente | délai borné du contrôle de `api/sante`, après la bascule puis après un retour arrière |

**Aucun secret** dans la release : adresse du proxy du serveur et clé d'Albert restent dans le fichier des secrets
(W3c), jamais lu ni copié par le pipeline.

## 3. Un build fictif

Entrée : commit `1a2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b` poussé sur `azure/main` (déclencheur `main`), run
`20261208.1` (`name: $(Date:yyyyMMdd)$(Rev:.r)`), variable `TestsAttendus = 2719`.

| Étape | Ligne attendue au journal |
| --- | --- |
| Prérequis de l'agent | `Prerequis : SDK 10.0.404 ; Node v24.13.0` |
| Restauration NuGet | `Proxy de l agent (Agent.ProxyUrl) applique a dotnet (valeur non affichee).` ou `Agent sans proxy configure : acces direct.` (si `ProxyAgent` est définie) |
| Compilation Release | sortie de `dotnet build`, dont `tsc -b` et `vite build` (cible `ViteBuild`) |
| Tests .NET | une ligne `Total: …` par projet, puis `Total : 2719 test(s) dans 5 projet(s).` |
| Tests du front | `Tests  1133 passed (1133)` (Vitest) |
| Publication | sortie de `dotnet publish` (profil `IIS-win-x64`) |
| Contrôle de l'artefact | `Artefact conforme : 0.1.0-1a2b3c4, version attendue 0.1.0+1a2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b` |

Artefacts de build produits (`PublishBuildArtifacts`, W3s) : `site` (paquet IIS publié) et `livraison`, dont `livraison.json` (UTF-8 sans BOM, mis en forme
par `ConvertTo-Json` de Windows PowerShell 5.1) :

```json
{
    "version":  "0.1.0+1a2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b",
    "dossier":  "0.1.0-1a2b3c4",
    "commit":  "1a2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b",
    "build":  "20261208.1"
}
```

| Échec du build | Message (la tâche s'arrête) | Suite |
| --- | --- | --- |
| SDK de l'agent | `SDK 10.0.404 absent pour le dotnet de l agent (global.json, rollForward disable) : …`, précédé des lignes `Diagnostic :` (agent, copies de `dotnet`, SDK de chacune) | installer 10.0.404 sur l'agent désigné, ou aligner `global.json` sur un SDK de l'agent (lot) |
| Accès NuGet | `dotnet restore en echec (code 1) : acces a api.nuget.org ?` | proxy de l'agent (configuration de l'agent ; 407 = proxy à authentification, non géré), pare-feu de l'agent |
| Compte de tests | `Compte de tests : 2717 mesures, 2719 attendus.` | un projet n'a pas tourné ou un test a disparu : comparer au poste |
| Artefact | `Artefact non conforme : web.config sans <remove\s+name="WebDAVModule"` (exemple) | W3g absent du commit construit |
| Artefact | `Artefact non conforme : appsettings.Localhost.json publie` | profil de publication modifié |

## 4. Une release fictive

Lancement manuel de `Demonstrateur-release`, ressource « build » = run `20261208.1`. En service avant : version
`0.1.0+9f8e7d6c5b4a39281706f5e4d3c2b1a098765432`, dossier `D:\SitesWeb\Versions-fictif\Demonstrateur\0.1.0-9f8e7d6`.

| Étape du script | Ligne attendue ou effet |
| --- | --- |
| Variables | les six sont définies (sinon `Variables non definies : Site.Pool, …`) |
| Relevé | `En service : 0.1.0+9f8e7d6c5b4a39281706f5e4d3c2b1a098765432 (D:\SitesWeb\Versions-fictif\Demonstrateur\0.1.0-9f8e7d6). A livrer : 0.1.0+1a2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b (D:\SitesWeb\Versions-fictif\Demonstrateur\0.1.0-1a2b3c4).` |
| 1. Copie | `…\0.1.0-1a2b3c4\` rempli à côté de la version en service ; arrêt si `ExpressionBesoin.Web.dll` manque |
| 2. Hors ligne, base | `app_offline.htm` dans l'ANCIEN dossier ; 15 s, puis attente que la base soit libérée (30 s au plus) ; `Base copiee dans D:\Sauvegardes-fictif\Demonstrateur\20261208-081502-avant-0.1.0-1a2b3c4.` (horodatage UTC ; `fiches.db` et, s'ils existent, `-wal`, `-shm`) |
| 3. Bascule | chemin physique de `SiteFictif/Demonstrateur` → `…\0.1.0-1a2b3c4` ; recyclage du pool `DemonstrateurFictif` |
| 4. Contrôle | `LIVRAISON REUSSIE : 0.1.0+1a2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b.` (au premier démarrage, migration de la base au schéma 6), puis `app_offline.htm` retiré de l'ancien dossier |
| 5. Rétention | s'il reste au moins deux autres versions : `Versions anciennes (a supprimer a la main au-dela de 3) : 0.1.0-5c4b3a2, 0.1.0-0f1e2d3` ; rien n'est supprimé |

Arborescence après la release (fictive) :

```
D:\SitesWeb\Versions-fictif\Demonstrateur\
  0.1.0-1a2b3c4\   ← chemin physique de l'application (en service)
  0.1.0-9f8e7d6\   ← version précédente, gardée pour le retour arrière
D:\Sauvegardes-fictif\Demonstrateur\
  20261208-081502-avant-0.1.0-1a2b3c4\fiches.db
D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\
  data\fiches.db   ← base migrée (schéma 6)
  secrets\secrets.json   ← jamais touché par la release
```

| Échec de la release | Message | Ce qui a été fait |
| --- | --- | --- |
| Même version | `Version deja en service : rien a livrer.` | rien |
| Application absente | `Application IIS introuvable : SiteFictif\Demonstrateur` | rien |
| `api/sante` ne rend pas la version dans `delaiSante` | `api/sante : <lue>, <attendue> attendue.` puis `LIVRAISON EN ECHEC, RETOUR ARRIERE FAIT (version retablie controlee : True). Cause : …` | base remise depuis la copie, ancien chemin physique, pool recyclé ; la nouvelle version reste dans `Site.Releases` pour diagnostic |
| Toute autre erreur | `SITE NON TOUCHE`, `SITE REMIS EN LIGNE SANS BASCULE`, `SITE LAISSE HORS LIGNE A DESSEIN`… | tableau du §8.1 de `docs/deploiement-serveur-Demonstrateur.md` |

## 5. Ensuite, à la main (même passage)

La release ne prouve que `api/sante`, qui ne passe pas par le proxy : le tour avec Albert, le login Windows, le `PUT` en
200 et les URL non servies se vérifient au §6 de `docs/deploiement-serveur-Demonstrateur.md`, puis se consignent par
W3f.

## 6. Points à observer au premier passage (constats sur les squelettes, non corrigés ici)

| # | Point | Où le voir |
| --- | --- | --- |
| 1 | La release ne fait que recycler le pool après le changement de chemin physique ; le document de déploiement (§5.3) dit « redémarrer le site, puis recycler le pool ». Un changement de chemin physique (et non de cible de jonction, cas de W3g) devrait suffire à IIS pour relire le `web.config` | vérification 6.6 (`PUT` en 200) ; sinon redémarrer le site à la main |
| 2 | Si le site ne répond pas avant la release (première mise en place), la version « en service » est vide : un retour arrière se conclut par `version retablie controlee : non lue avant la livraison` (RF1) : contrôler à la main | journal de la release |
| 3 | Le contrôle de `api/sante` se fait avec le compte de l'agent d'environnement : le certificat du site doit être approuvé pour ce compte (magasin de l'ordinateur) | `api/sante : , … attendue` alors que le navigateur répond |
| 4 | Le compte de tests exigé (`TestsAttendus`) suit les lots : 2719 le 30/12/2026 (HY18b), à changer quand un lot ajoute des tests | journal du build |
