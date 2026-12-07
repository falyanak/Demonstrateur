namespace ExpressionBesoin.Architecture.Tests;

/// <summary>
/// Paquet publié pour IIS (W1, DEB-Q263), lu dans les vrais fichiers de la solution : réglages du poste jamais publiés,
/// fichiers des serveurs toujours publiés ; profil Windows x64, dépendant du framework, sans ReadyToRun (W1b, DEB-Q265 :
/// publication hors ligne) ; aucun RuntimeIdentifier dans les .csproj de src (modèle générique §4.1) ; WebDAV retiré du
/// site par son web.config, publié (W3g, DEB-A21).
/// </summary>
public sealed class PublicationTests
{
    private const string FichierPoste = "appsettings.Localhost.json";

    private static readonly string DossierWeb = Path.Combine(SolutionTests.Racine, "src", ReglesSolution.Web);

    private static string TexteWeb => File.ReadAllText(Path.Combine(DossierWeb, ReglesSolution.Web + ".csproj"));

    [Fact]
    public void Les_reglages_du_poste_ne_sont_jamais_publies()
    {
        Assert.True(File.Exists(Path.Combine(DossierWeb, FichierPoste)), $"{FichierPoste} attendu dans {DossierWeb}");
        Assert.True(AnalysePublication.ExclutDuPaquet(TexteWeb, FichierPoste), $"{FichierPoste} doit être retiré du paquet publié");
    }

    [Fact]
    public void Les_autres_appsettings_sont_publies()
    {
        var texte = TexteWeb;
        var exclus = Directory.GetFiles(DossierWeb, "appsettings*.json")
            .Select(chemin => Path.GetFileName(chemin))
            .Where(nom => !string.Equals(nom, FichierPoste, StringComparison.OrdinalIgnoreCase))
            .Where(nom => AnalysePublication.ExclutDuPaquet(texte, nom!))
            .ToArray();

        Assert.Empty(exclus);
    }

    [Fact]
    public void Profil_IIS_win_x64_dependant_du_framework_sans_ReadyToRun()
    {
        var chemin = Path.Combine(DossierWeb, "Properties", "PublishProfiles", "IIS-win-x64.pubxml");
        Assert.True(File.Exists(chemin), $"profil de publication attendu : {chemin}");
        var proprietes = AnalysePublication.Proprietes(File.ReadAllText(chemin));

        Assert.Equal("win-x64", proprietes.GetValueOrDefault("RuntimeIdentifier"));
        Assert.Equal("false", proprietes.GetValueOrDefault("SelfContained"));
        // ReadyToRun réclamerait nuget.org à chaque publication (paquets absents du SDK) : build hors ligne (DEB-Q265).
        Assert.Equal("false", proprietes.GetValueOrDefault("PublishReadyToRun"));
    }

    [Fact]
    public void WebDav_retire_par_le_web_config_du_site_et_publie()
    {
        // W3g, DEB-A21 : sous IIS, le module WebDAV refusait PUT (405.0) avant ASP.NET Core.
        var chemin = Path.Combine(DossierWeb, "web.config");
        Assert.True(File.Exists(chemin), $"web.config attendu : {chemin}");
        Assert.True(AnalysePublication.RetireWebDav(File.ReadAllText(chemin)), "web.config doit retirer WebDAVModule et le gestionnaire WebDAV du site");
        Assert.False(AnalysePublication.ExclutDuPaquet(TexteWeb, "web.config"), "web.config doit être publié");
    }

    [Fact]
    public void Aucun_RuntimeIdentifier_dans_les_csproj_de_src()
    {
        var fautifs = Directory.GetDirectories(Path.Combine(SolutionTests.Racine, "src"))
            .Select(dossier => Path.Combine(dossier, Path.GetFileName(dossier) + ".csproj"))
            .Where(csproj => AnalysePublication.Proprietes(File.ReadAllText(csproj)).Keys
                .Any(cle => cle is "RuntimeIdentifier" or "RuntimeIdentifiers"))
            .ToArray();

        Assert.Empty(fautifs);
    }
}
