using ExpressionBesoin.Infrastructure.IA;
using ExpressionBesoin.Infrastructure.Reseau;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.Extensions.Configuration;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Dossier de données et IA fixés par environnement (DEB-Q54, DEB-Q55 ; DEB-Q126 pour l'IA) : chaque fichier
/// <c>appsettings.{environnement}.json</c> du projet Web porte un chemin ABSOLU de base, distinct des autres, et le profil
/// de l'IA ; <c>appsettings.json</c> ne porte que le catalogue des profils (ni emplacement ni profil implicite sur un
/// serveur oublié), aucun fichier ne porte de clé. Proxy sortant (lot G1, DEB-Q241, DEB-Q245) : proxy du système sur le
/// poste, explicite sur les serveurs, adresse jamais dans un fichier. Environnement <c>Development</c> = serveur de
/// développement (DEB-Q248). Fichiers lus depuis les sources, trouvés en remontant jusqu'à la solution.
/// </summary>
public sealed class ConfigurationEnvironnementsTests
{
    [Theory]
    [InlineData("Localhost", @"C:\Dev\Demonstrateur-data\fiches.db")]
    [InlineData("Development", @"D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\data\fiches.db")]
    [InlineData("Staging", @"D:\Donnees\Demonstrateur-data-staging\fiches.db")]
    [InlineData("Production", @"D:\Donnees\Demonstrateur-data\fiches.db")]
    public void Chaque_environnement_fixe_son_chemin_de_base(string environnement, string attendu)
    {
        var configure = Lire($"appsettings.{environnement}.json")[CompositionFiches.CleBase];

        Assert.Equal(attendu, configure);
        Assert.Equal(attendu, CompositionFiches.CheminBase(configure));
    }

    [Fact]
    public void Configuration_commune_sans_chemin_de_base() =>
        Assert.Null(Lire("appsettings.json")[CompositionFiches.CleBase]);

    /// <summary>
    /// Ménage des démonstrations (lot E3, DEB-Q148) : permis sur le poste seulement ; aucun fichier serveur ni la
    /// configuration commune ne porte la clé (un oubli laisse le ménage refusé).
    /// </summary>
    [Theory]
    [InlineData("appsettings.Localhost.json", "True", true)]
    [InlineData("appsettings.Development.json", null, false)]
    [InlineData("appsettings.Staging.json", null, false)]
    [InlineData("appsettings.Production.json", null, false)]
    [InlineData("appsettings.json", null, false)]
    public void Menage_permis_sur_le_poste_seulement(string fichier, string? valeur, bool permis)
    {
        var configure = Lire(fichier)[CompositionFiches.CleMenage];

        Assert.Equal((valeur, permis), (configure, CompositionFiches.MenagePermis(configure)));
    }

    /// <summary>
    /// Dépôt des cas de sonde (lot E8, DEB-Q185) : dossier du poste seulement, à côté des sondes ; aucun fichier serveur
    /// ni la configuration commune ne porte la clé (dépôt indisponible).
    /// </summary>
    [Theory]
    [InlineData("appsettings.Localhost.json", @"C:\Dev\Sondes\Demonstrateur\Cas")]
    [InlineData("appsettings.Development.json", null)]
    [InlineData("appsettings.Staging.json", null)]
    [InlineData("appsettings.Production.json", null)]
    [InlineData("appsettings.json", null)]
    public void Depot_des_cas_sur_le_poste_seulement(string fichier, string? dossier)
    {
        var configure = Lire(fichier)[CompositionFiches.CleDossierCas];

        Assert.Equal(dossier, configure);
        Assert.Equal(dossier, CompositionFiches.DossierCas(configure));
    }

    /// <summary>
    /// Profil de l'IA par environnement (lot A6, DEB-Q126, révise DEB-Q86) : chaque environnement choisit le profil
    /// <c>Albert</c>, modèle <c>gemma-4-31b-it</c> figé par son nom exact (DEB-Q104) ; aucun fichier ne porte de clé.
    /// </summary>
    [Theory]
    [InlineData("Localhost")]
    [InlineData("Development")]
    [InlineData("Staging")]
    [InlineData("Production")]
    public void Chaque_environnement_choisit_son_profil(string environnement)
    {
        var seul = Lire($"appsettings.{environnement}.json");
        var configuration = Lire("appsettings.json", $"appsettings.{environnement}.json");

        Assert.Equal("Albert", seul[CompositionIA.CleProfil]);
        Assert.Empty(seul.GetSection(CompositionIA.CleProfils).GetChildren());
        Assert.Equal(((string?)null, (string?)null), (seul["ALBERT_API_KEY"], seul["ANTHROPIC_API_KEY"]));
        Assert.Equal("gemma-4-31b-it", Profil(configuration, configuration[CompositionIA.CleProfil]!)?.Modele);
    }

    /// <summary>
    /// Catalogue des profils, une seule fois dans <c>appsettings.json</c> (DEB-Q126) : Albert (température 0,1, DEB-Q84),
    /// Claude par la couche compatible OpenAI d'Anthropic (sans température : refusée sous 1 par Claude 4.7 et suivants ;
    /// plafond de jetons, DEB-Q105 à DEB-Q107, DEB-Q128), Scénarisé (hors réseau) ; clé lue dans la variable du profil.
    /// </summary>
    [Fact]
    public void Catalogue_des_profils()
    {
        var configuration = Lire("appsettings.json");

        var albert = Profil(configuration, "Albert");
        var claude = Profil(configuration, "Claude");

        Assert.NotNull(albert);
        Assert.NotNull(claude);
        Assert.Equal(
            (new Uri("https://albert.api.etalab.gouv.fr/v1"), "gemma-4-31b-it", "cle-albert", (float?)0.1f, (int?)null, "whisper-large-v3"),
            (albert.Point, albert.Modele, albert.Cle, albert.Temperature, albert.JetonsMax, albert.ModeleTranscription));
        Assert.Equal(
            (new Uri("https://api.anthropic.com/v1"), "claude-sonnet-5-5", "cle-claude", (float?)null, (int?)4096, (string?)null),
            (claude.Point, claude.Modele, claude.Cle, claude.Temperature, claude.JetonsMax, claude.ModeleTranscription));
        Assert.Null(Profil(configuration, CompositionIA.Scenarise));
    }

    /// <summary>Poste (lot G1, DEB-Q241) : proxy du système de la session du développeur, comme avant G1.</summary>
    [Fact]
    public void Poste_proxy_du_systeme() =>
        Assert.Same(ReglageProxy.Systeme, CompositionReseau.Reglage(Lire("appsettings.json", "appsettings.Localhost.json")));

    /// <summary>
    /// Serveurs (lot G1, DEB-Q241, DEB-Q245, DEB-Q248) : proxy explicite, identifiants de l'identité du pool ; le fichier ne
    /// porte pas l'adresse, posée par le fichier des secrets (lot W3, DEB-Q299) ou par la variable
    /// <c>Reseau__Proxy__Adresse</c> du pool : absente, le site ne démarre pas.
    /// </summary>
    [Theory]
    [InlineData("Development")]
    [InlineData("Staging")]
    [InlineData("Production")]
    public void Serveur_proxy_explicite_adresse_hors_fichier(string environnement)
    {
        var fichiers = new[] { "appsettings.json", $"appsettings.{environnement}.json" };
        var variable = new Dictionary<string, string?> { ["Reseau:Proxy:Adresse"] = UsineWeb.ProxyEssai };

        var sansVariable = Assert.Throws<InvalidOperationException>(() => CompositionReseau.Reglage(Lire(fichiers)));
        var reglage = CompositionReseau.Reglage(new ConfigurationBuilder().AddConfiguration(Lire(fichiers)).AddInMemoryCollection(variable).Build());

        Assert.Contains("fichier des secrets (Hebergement:FichierSecrets) ou par la variable d'environnement Reseau__Proxy__Adresse", sansVariable.Message);
        Assert.Equal(
            (ModeProxy.Explicite, (Uri?)new Uri(UsineWeb.ProxyEssai), 0, IdentifiantsProxy.Pool),
            (reglage.Mode, reglage.Adresse, reglage.Contournements.Count, reglage.Identifiants));
    }

    /// <summary>
    /// Aucun fichier ne porte d'adresse de proxy ni de contournement (dépôt public, DEB-D2, DEB-Q245) ; la configuration
    /// commune ne porte aucun réglage du proxy (comme <c>Fiches:Base</c>, DEB-Q55).
    /// </summary>
    [Theory]
    [InlineData("appsettings.json")]
    [InlineData("appsettings.Localhost.json")]
    [InlineData("appsettings.Development.json")]
    [InlineData("appsettings.Staging.json")]
    [InlineData("appsettings.Production.json")]
    public void Aucune_adresse_de_proxy_dans_un_fichier(string fichier)
    {
        var proxy = Lire(fichier).GetSection(CompositionReseau.CleSection);

        Assert.Equal(((string?)null, false), (proxy[CompositionReseau.Adresse], proxy.GetSection(CompositionReseau.Contournements).Exists()));
        Assert.Equal(fichier == "appsettings.json", !proxy.Exists());
    }

    /// <summary>
    /// Fichier des secrets (lot W3, DEB-Q299 ; chemin du serveur de développement donné par les administrateurs, lot W3c,
    /// DEB-Q301, DEB-Q302) : seul <c>Development</c> porte un chemin, celui du serveur, accepté tel quel par
    /// <see cref="FichierSecrets.Chemin"/> (absolu, fichier <c>.json</c>) ; le poste et les autres serveurs n'en portent
    /// aucun. Sur l'IIS local du poste, la variable du pool <c>Hebergement__FichierSecrets</c> l'emporte sur ce chemin.
    /// </summary>
    [Theory]
    [InlineData("appsettings.json", null)]
    [InlineData("appsettings.Localhost.json", null)]
    [InlineData("appsettings.Development.json", @"D:\SitesWeb\SiteRacine\Demonstrateur-maintenance\secrets\secrets.json")]
    [InlineData("appsettings.Staging.json", null)]
    [InlineData("appsettings.Production.json", null)]
    public void Chemin_du_fichier_des_secrets(string fichier, string? attendu)
    {
        var chemin = Lire(fichier)[FichierSecrets.Cle];
        var lu = FichierSecrets.Chemin(chemin);

        Assert.Equal(attendu, chemin);
        Assert.True(lu.EstSucces);
        Assert.Equal(attendu, lu.Match<string?>(c => c, refus => refus.Code));
    }

    [Fact]
    public void Configuration_commune_sans_profil_courant_ni_cle()
    {
        var configuration = Lire("appsettings.json");
        Assert.Equal(
            ((string?)null, (string?)null, (string?)null),
            (configuration[CompositionIA.CleProfil], configuration["ALBERT_API_KEY"], configuration["ANTHROPIC_API_KEY"]));
    }

    /// <summary>
    /// Options du profil <paramref name="profil"/> lues dans <paramref name="configuration"/>, avec de fausses clés
    /// (construites par concaténation, règles §13) dans les variables des deux profils réels.
    /// </summary>
    private static OptionsIA? Profil(IConfiguration configuration, string profil)
    {
        var essai = new Dictionary<string, string?>
        {
            [CompositionIA.CleProfil] = profil,
            ["ALBERT_API_KEY"] = "cle-" + "albert",
            ["ANTHROPIC_API_KEY"] = "cle-" + "claude",
        };
        return CompositionIA.Lire(cle => essai.TryGetValue(cle, out var valeur) ? valeur : configuration[cle]);
    }

    /// <summary>Fichiers lus dans l'ordre : le suivant remplace le précédent, comme au démarrage du site.</summary>
    private static IConfigurationRoot Lire(params string[] noms)
    {
        var constructeur = new ConfigurationBuilder().SetBasePath(DossierWeb());
        foreach (var nom in noms)
        {
            constructeur.AddJsonFile(nom, optional: false);
        }

        return constructeur.Build();
    }

    /// <summary>Dossier du projet Web dans les sources (aussi lu par <c>FichierSecretsTests</c>).</summary>
    internal static string DossierWeb()
    {
        var dossier = new DirectoryInfo(AppContext.BaseDirectory);
        while (dossier is not null && !File.Exists(Path.Combine(dossier.FullName, "ExpressionBesoin.slnx")))
        {
            dossier = dossier.Parent;
        }

        Assert.NotNull(dossier);
        return Path.Combine(dossier.FullName, "src", "ExpressionBesoin.Web");
    }
}
