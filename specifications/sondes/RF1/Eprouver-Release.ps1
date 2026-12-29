<#
Banc de pipelines/release.yml (lot RF1, DEB-A35) : le script de la release, extrait du YAML tel quel, est joué contre un FAUX IIS,
une FAUSSE base et une horloge simulée, une panne à la fois. Aucun effet hors d'un dossier temporaire, supprimé à la fin : ni IIS,
ni réseau, ni base réelle. Un scénario est conforme si le site finit en ligne sur une version ET la base qui va avec, ou, dans le
seul cas voulu (DEB-Q447), hors ligne avec un message qui le dit.
Code de sortie : 0 si tout est conforme, 1 sinon. Témoin : -Release vers une version antérieure de release.yml doit échouer.
#>
param([string] $Release = (Join-Path $PSScriptRoot '../../../ExpressionBesoin/pipelines/release.yml'))
$ErrorActionPreference = 'Stop'
$M = 'Microsoft.PowerShell.Management'

# --- Fonctions pures ---
function Get-ScriptRelease([string] $yaml) {
    $lignes = $yaml -split "`r?`n"
    $debut = [Array]::IndexOf($lignes, '                - powershell: |')
    if ($debut -lt 0) { throw 'Étape « powershell » introuvable dans release.yml.' }
    $corps = foreach ($l in $lignes[($debut + 1)..($lignes.Count - 1)]) {
        if ($l -ne '' -and -not $l.StartsWith(' ' * 20)) { break }
        if ($l -eq '') { '' } else { $l.Substring(20) }
    }
    return ($corps -join "`n")
}
# Schéma lu comme SQLite le ferait : le journal -wal l'emporte sur le fichier principal.
function Get-Schema([string] $principal, [string] $journal) {
    if (($principal + '|' + $journal) -match 'schema6') { return 6 } else { return 4 }
}
function Test-Admise([string] $version, [int] $schema) { return ($version -eq 'neuve' -or $schema -eq 4) }

# --- Faux monde ---
$W = @{}
function Lire([string] $f) { if ([System.IO.File]::Exists($f)) { return [System.IO.File]::ReadAllText($f) } else { return '' } }
function Ecrire([string] $f, [string] $t) { [System.IO.File]::WriteAllText($f, $t) }
function Tenir([string] $f) { return [System.IO.File]::Open($f, 'Open', 'Read', 'Read') }
function Panne([string] $nom) {
    if (-not $W.pannes.ContainsKey($nom) -or $W.pannes[$nom] -le 0) { return $false }
    $W.pannes[$nom]--
    return $true
}
# Application servie par IIS : démarre si elle le peut (la neuve migre la base), rend sa version ou $null.
function Servir {
    if ([System.IO.File]::Exists((Join-Path $W.chemin 'app_offline.htm'))) { return $null }
    $version = Lire (Join-Path $W.chemin 'version.txt')
    if ($version -eq '') { return $null }
    $schema = Get-Schema (Lire $W.base) (Lire "$($W.base)-wal")
    if (-not (Test-Admise $version $schema)) { return $null }
    if ($version -eq 'neuve' -and $W.verrouNeuve -and -not $W.verrou) { $W.verrou = Tenir $W.base; $W.verrouJusqua = [double]::MaxValue }
    if ($version -eq 'neuve') { if ($schema -eq 4) { Ecrire "$($W.base)-wal" 'schema6' }; if ($W.neuveMuette) { return $null } }
    if ($version -eq 'ancienne' -and $W.ancienneMuette) { return $null }
    return $version
}
function Import-Module { }
function Invoke-RestMethod { $v = Servir; if ($v) { return [pscustomobject]@{ version = $v } } else { throw '503' } }
function Get-Date { return $W.heure }
function Start-Sleep([int] $Seconds) {
    $W.heure = $W.heure.AddSeconds($Seconds)
    if ($W.debut -eq $null -and [System.IO.File]::Exists((Join-Path $W.ancien 'app_offline.htm'))) { $W.debut = $W.heure.AddSeconds(-$Seconds) }
    if ($W.debut -eq $null) { return }
    $ecoule = ($W.heure - $W.debut).TotalSeconds
    # Version neuve mise hors ligne par le retour arrière : elle tient encore la base 20 s.
    if ($W.verrouNeuve -and $W.verrou -and [System.IO.File]::Exists((Join-Path $W.cible 'app_offline.htm'))) { $W.verrouNeuve = $false; $W.verrouJusqua = $ecoule + 20 - $Seconds }
    # Tour en cours au moment de la mise hors ligne : il écrit 8 s plus tard, puis lâche la base à l'instant voulu.
    if ($W.tourEnCours -and $ecoule -ge 8) { $W.tourEnCours = $false; Ecrire "$($W.base)-wal" 'schema4 tour' }
    if ($W.verrou -and $ecoule -ge $W.verrouJusqua) { $W.verrou.Dispose(); $W.verrou = $null }
}
function Test-Path { if (@($args) -like 'IIS:*') { return $true } else { return (& "$M\Test-Path" @args) } }
function Get-Item { if (@($args) -like 'IIS:*') { return [pscustomobject]@{ physicalPath = $W.chemin } } else { return (& "$M\Get-Item" @args) } }
function Set-ItemProperty([string] $Path, [string] $Name, [string] $Value) {
    if (Panne-Si 'cibleAncien' ($Value -eq $W.ancien)) { throw 'panne simulée : retour au chemin d''avant refusé' }
    if (Panne 'cibleAvant') { throw 'panne simulée : chemin physique refusé' }
    $W.chemin = $Value; [void](Servir)
    if (Panne 'cibleApres') { throw 'panne simulée : chemin physique écrit, puis erreur' }
}
function Restart-WebAppPool([string] $Name) { if (Panne 'pool') { throw 'panne simulée : pool non recyclé' }; [void](Servir) }
function New-Item { if ((Panne-Si 'dossierCopie' ("$args" -match 'sauvegardes'))) { throw 'panne simulée : dossier de sauvegarde' }; & "$M\New-Item" @args }
function Panne-Si([string] $nom, [bool] $condition) { return ($condition -and (Panne $nom)) }
function Remove-Item {
    if (Panne-Si 'enLigne' ("$args" -match 'app_offline')) { throw 'panne simulée : app_offline.htm non supprimé' }
    & "$M\Remove-Item" @args
}
function Valeur([object[]] $arguments, [string] $nom) {
    for ($i = 0; $i -lt $arguments.Count - 1; $i++) { if ("$($arguments[$i])".TrimEnd(':') -eq $nom) { return [string]$arguments[$i + 1] } }
    return ''
}
function Copy-Item {
    $versSauvegarde = (Valeur $args '-Destination') -match 'sauvegardes'; $versBase = (Valeur $args '-LiteralPath') -match 'sauvegardes'
    if (Panne-Si 'copieSite' ([bool](Valeur $args '-Path'))) { throw 'panne simulée : copie du site' }
    if (Panne-Si 'copieBase' $versSauvegarde) { throw 'panne simulée : copie de la base' }
    if (Panne-Si 'restauration' $versBase) { throw 'panne simulée : base non remise' }
    & "$M\Copy-Item" @args
    if (Panne-Si 'copieTronquee' $versSauvegarde) {
        $f = & "$M\Get-ChildItem" $W.sauvegardes -Recurse -File | Select-Object -First 1
        Ecrire $f.FullName 'x'
    }
}

function Jouer([hashtable] $cas, [string] $script) {
    $racine = Join-Path ([System.IO.Path]::GetTempPath()) ('banc RF1 ' + [guid]::NewGuid().ToString('N'))
    foreach ($d in 'pipeline/build/site', 'pipeline/build/livraison', 'releases/A', 'data', 'sauvegardes') { [void][System.IO.Directory]::CreateDirectory((Join-Path $racine $d)) }
    $W.Clear()
    $W.ancien = Join-Path $racine 'releases/A'; $W.cible = Join-Path $racine 'releases/B'; $W.chemin = $W.ancien; $W.base = Join-Path $racine 'data/fiches.db'
    $W.sauvegardes = Join-Path $racine 'sauvegardes'; $W.heure = [datetime]'2026-12-27T10:00:00'; $W.debut = $null
    $W.pannes = @{}; if ($cas.Pannes) { foreach ($k in $cas.Pannes.Keys) { $W.pannes[$k] = $cas.Pannes[$k] } }
    $W.neuveMuette = [bool]$cas.NeuveMuette; $W.ancienneMuette = [bool]$cas.AncienneMuette; $W.tourEnCours = [bool]$cas.TourEnCours
    $W.verrouNeuve = [bool]$cas.VerrouNeuve
    Ecrire (Join-Path $W.ancien 'version.txt') 'ancienne'
    Ecrire (Join-Path $racine 'pipeline/build/site/version.txt') 'neuve'
    Ecrire (Join-Path $racine 'pipeline/build/site/ExpressionBesoin.Web.dll') ''
    Ecrire (Join-Path $racine 'pipeline/build/livraison/livraison.json') '{ "version": "neuve", "dossier": "B" }'
    Ecrire $W.base 'schema4 fiches'
    if ($cas.SansWal) { $walAttendu = '' } else { $walAttendu = 'schema4 wal'; Ecrire "$($W.base)-wal" $walAttendu }
    if ($cas.TourEnCours) { $walAttendu = 'schema4 tour' }
    if ($cas.VerrouJusqua) { $W.verrou = Tenir $W.base; $W.verrouJusqua = $cas.VerrouJusqua }
    $env:SITE_IIS = 'S/Demonstrateur'; $env:SITE_POOL = 'P'; $env:SITE_RELEASES = Join-Path $racine 'releases'; $env:SITE_BASE = $W.base
    $env:SITE_SAUVEGARDES = $W.sauvegardes; $env:SITE_URLSANTE = 'https://faux/api/sante'; $env:DELAI_SANTE = '60'
    $message = ''; $journal = @()
    try {
        $bloc = [scriptblock]::Create($script.Replace('$(Pipeline.Workspace)', (Join-Path $racine 'pipeline')))
        try { & $bloc 6>&1 | ForEach-Object { $journal += "$_" } } catch { $message = $_.Exception.Message }
        if ($W.verrou) { $W.verrou.Dispose(); $W.verrou = $null }
        $W.ancienneMuette = $false; $W.verrouNeuve = $false
        $servie = Servir; if (-not $servie) { $servie = 'hors ligne' }
        $intacte = (Lire $W.base) -eq 'schema4 fiches' -and (Lire "$($W.base)-wal") -eq $walAttendu
        $ecarts = @()
        if ($servie -ne $cas.Servie) { $ecarts += "servie : $servie, attendue : $($cas.Servie)" }
        if ($cas.Servie -eq 'ancienne' -and -not $intacte) { $ecarts += "base différente de celle d'avant" }
        if ($cas.Message) { if ($message -notmatch $cas.Message) { $ecarts += "message : $message" } } elseif ($message) { $ecarts += "erreur inattendue : $message" }
        if ($cas.Journal -and -not (@($journal) -match $cas.Journal)) { $ecarts += "journal sans « $($cas.Journal) »" }
        return [pscustomobject]@{ Cas = $cas.Nom; Conforme = ($ecarts.Count -eq 0); Detail = ($ecarts -join ' ; ') }
    } finally { & "$M\Remove-Item" -LiteralPath $racine -Recurse -Force }
}

$faite = 'RETOUR ARRIERE FAIT \(version retablie controlee : True\)'; $remis = 'SITE REMIS EN LIGNE SANS BASCULE \(version retablie controlee : True\)'
$dessein = 'SITE LAISSE HORS LIGNE A DESSEIN'
$cas = @(
    @{ Nom = 'livraison sans panne'; Servie = 'neuve' },
    @{ Nom = 'sans fichier -wal'; Servie = 'neuve'; SansWal = $true },
    @{ Nom = 'copie du site en échec'; Servie = 'ancienne'; Pannes = @{ copieSite = 1 }; Message = 'SITE NON TOUCHE' },
    @{ Nom = 'dossier de sauvegarde refusé'; Servie = 'ancienne'; Pannes = @{ dossierCopie = 1 }; Message = 'SITE NON TOUCHE' },
    @{ Nom = 'copie de la base en échec (DEB-A35)'; Servie = 'ancienne'; Pannes = @{ copieBase = 1 }; Message = $remis },
    @{ Nom = 'copie de la base tronquée'; Servie = 'ancienne'; Pannes = @{ copieTronquee = 1 }; Message = $remis },
    @{ Nom = 'base jamais libérée'; Servie = 'ancienne'; VerrouJusqua = 9999; Message = $remis },
    @{ Nom = 'base libérée après 25 s'; Servie = 'neuve'; VerrouJusqua = 25 },
    @{ Nom = 'tour en cours, puis version neuve muette'; Servie = 'ancienne'; TourEnCours = $true; NeuveMuette = $true; Message = $faite },
    @{ Nom = 'chemin physique refusé une fois'; Servie = 'ancienne'; Pannes = @{ cibleAvant = 1 }; Message = $faite },
    @{ Nom = 'chemin physique toujours refusé'; Servie = 'ancienne'; Pannes = @{ cibleAvant = 99 }; Message = $faite },
    @{ Nom = 'chemin physique écrit, puis erreur'; Servie = 'ancienne'; Pannes = @{ cibleApres = 1 }; Message = $faite },
    @{ Nom = 'pool non recyclé une fois'; Servie = 'ancienne'; Pannes = @{ pool = 1 }; Message = $faite },
    @{ Nom = 'pool jamais recyclé'; Servie = 'ancienne'; Pannes = @{ pool = 99 }; Message = $faite },
    @{ Nom = 'version neuve muette'; Servie = 'ancienne'; NeuveMuette = $true; Message = $faite },
    @{ Nom = 'version neuve muette, sans -wal au départ'; Servie = 'ancienne'; NeuveMuette = $true; SansWal = $true; Message = $faite },
    @{ Nom = 'aucune version lue avant, version neuve muette'; Servie = 'ancienne'; AncienneMuette = $true; NeuveMuette = $true; Message = 'controlee : non lue avant la livraison' },
    @{ Nom = 'retour arrière : base tenue 20 s par la version neuve'; Servie = 'ancienne'; NeuveMuette = $true; VerrouNeuve = $true; Message = $faite },
    @{ Nom = 'retour arrière : chemin d''avant refusé'; Servie = 'hors ligne'; NeuveMuette = $true; Pannes = @{ cibleAncien = 99 }; Message = $dessein },
    @{ Nom = 'retour arrière : base non remise'; Servie = 'hors ligne'; NeuveMuette = $true; Pannes = @{ restauration = 99 }; Message = $dessein },
    @{ Nom = 'app_offline.htm non supprimé après la réussite'; Servie = 'neuve'; Pannes = @{ enLigne = 1 }; Journal = 'A FAIRE' },
    @{ Nom = 'app_offline.htm non supprimé à la reprise'; Servie = 'hors ligne'; Pannes = @{ copieBase = 1; enLigne = 99 }; Message = 'SITE HORS LIGNE : supprimer app_offline.htm' }
)
$script = Get-ScriptRelease ([System.IO.File]::ReadAllText((& "$M\Resolve-Path" $Release).ProviderPath))
$bilan = @($cas | ForEach-Object { Jouer $_ $script })
foreach ($b in $bilan) { Write-Host ("{0}  {1}{2}" -f $(if ($b.Conforme) { 'ok   ' } else { 'ÉCART' }), $b.Cas, $(if ($b.Detail) { " : $($b.Detail)" } else { '' })) }
$ko = @($bilan | Where-Object { -not $_.Conforme }).Count
Write-Host "BANC RF1 : $($bilan.Count - $ko) conforme(s) sur $($bilan.Count) (PowerShell $($PSVersionTable.PSVersion))."
if ($ko -gt 0) { exit 1 } else { exit 0 }
