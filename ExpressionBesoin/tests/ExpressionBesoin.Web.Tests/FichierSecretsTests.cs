using ExpressionBesoin.Domain;
using ExpressionBesoin.Infrastructure.Reseau;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Fichier des secrets d'un serveur (lot W3, DEB-Q299) : chemin lu par une fonction pure, fichier ajouté à la
/// configuration, variables d'environnement prioritaires. Fausses valeurs construites par concaténation (règles §13) ;
/// fichiers d'essai dans un dossier temporaire propre à chaque test, supprimé ensuite. La clé d'essai est
/// <see cref="UsineWeb.VariableCleEssai"/>, absente du poste : <see cref="FichierSecrets.Ajouter"/> réajoute les variables
/// d'environnement, et la vraie <c>ALBERT_API_KEY</c> du poste l'emporterait sur le fichier. Ces tests modifient
/// l'environnement du PROCESSUS et démarrent un site : collection non parallélisée, exécutée seule après les autres (lot
/// W3b : échec intermittent mesuré sous <c>Appliquer-Lot W3</c>, test vert seul et dans une seconde suite).
/// </summary>
[Collection(nameof(EnvironnementDuProcessus))]
public sealed class FichierSecretsTests : IDisposable
{
    private readonly string dossier = Directory.CreateTempSubdirectory("deb-secrets-").FullName;

    public void Dispose() => Directory.Delete(dossier, recursive: true);

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData(@"D:\Secrets\Demonstrateur\secrets.json", @"D:\Secrets\Demonstrateur\secrets.json")]
    [InlineData(@"  D:\Secrets\Demonstrateur\secrets.JSON ", @"D:\Secrets\Demonstrateur\secrets.JSON")]
    [InlineData(@"\\serveur\partage\secrets.json", @"\\serveur\partage\secrets.json")]
    public void Chemin_absent_ou_absolu(string? valeur, string? attendu) =>
        Assert.Equal(attendu, FichierSecrets.Chemin(valeur).Match(c => c, refus => throw new InvalidOperationException(refus.Message)));

    [Theory]
    [InlineData("secrets.json")]
    [InlineData(@"Secrets\secrets.json")]
    [InlineData(@"D:secrets.json")]
    [InlineData(@"D:\Secrets\secrets.txt")]
    [InlineData(@"D:\Secrets\")]
    public void Chemin_relatif_ou_autre_que_json_refuse(string valeur)
    {
        var refus = FichierSecrets.Chemin(valeur).Match<Refus?>(_ => null, r => r);

        Assert.NotNull(refus);
        Assert.Equal(
            ("secrets.cheminInvalide", $"Configuration Hebergement:FichierSecrets : chemin absolu d'un fichier .json attendu (reçu « {valeur.Trim()} »)."),
            (refus.Code, refus.Message));
    }

    [Fact]
    public void Fichier_lu_adresse_et_cle_disponibles()
    {
        var cle = "cle-" + "essai-serveur";
        var chemin = Ecrire("secrets.json", $$"""{ "Reseau": { "Proxy": { "Adresse": "{{UsineWeb.ProxyEssai}}" } }, "{{UsineWeb.VariableCleEssai}}": "{{cle}}" }""");

        var configuration = Construire(chemin);

        Assert.Equal((UsineWeb.ProxyEssai, cle), (configuration["Reseau:Proxy:Adresse"], configuration[UsineWeb.VariableCleEssai]));
    }

    [Fact]
    public void Sans_chemin_aucune_source_ajoutee()
    {
        var constructeur = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Autre"] = "x" });
        var avant = constructeur.Sources.Count;

        FichierSecrets.Ajouter(constructeur, constructeur.Build());

        Assert.Equal(avant, constructeur.Sources.Count);
    }

    [Fact]
    public void Fichier_absent_rien_de_lu_sans_exception()
    {
        var configuration = Construire(Path.Combine(dossier, "absent", "secrets.json"));

        Assert.Equal(((string?)null, (string?)null), (configuration["Reseau:Proxy:Adresse"], configuration[UsineWeb.VariableCleEssai]));
    }

    [Fact]
    public void Chemin_fautif_arret_explicite()
    {
        var constructeur = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { [FichierSecrets.Cle] = "secrets.json" });

        var exception = Assert.Throws<InvalidOperationException>(() => FichierSecrets.Ajouter(constructeur, constructeur.Build()));

        Assert.Equal("Configuration Hebergement:FichierSecrets : chemin absolu d'un fichier .json attendu (reçu « secrets.json »).", exception.Message);
    }

    /// <summary>Variable d'environnement prioritaire sur le fichier (IIS local, variables du pool) ; nom unique par essai.</summary>
    [Fact]
    public void Variable_d_environnement_prioritaire_sur_le_fichier()
    {
        var nom = "EssaiSecrets" + Guid.NewGuid().ToString("N");
        var chemin = Ecrire("secrets.json", $$"""{ "{{nom}}": { "Valeur": "fichier" } }""");
        Environment.SetEnvironmentVariable($"{nom}__Valeur", "variable");
        try
        {
            Assert.Equal("variable", Construire(chemin)[$"{nom}:Valeur"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable($"{nom}__Valeur", null);
        }
    }

    /// <summary>Serveur (DEB-Q299) : fichiers de Development, puis le fichier des secrets → proxy explicite à son adresse.</summary>
    [Fact]
    public void Serveur_proxy_explicite_par_le_fichier_des_secrets()
    {
        var chemin = Ecrire("secrets.json", $$"""{ "Reseau": { "Proxy": { "Adresse": "{{UsineWeb.ProxyEssai}}" } } }""");
        var web = ConfigurationEnvironnementsTests.DossierWeb();
        var constructeur = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(web, "appsettings.json"), optional: false)
            .AddJsonFile(Path.Combine(web, "appsettings.Development.json"), optional: false)
            .AddInMemoryCollection(new Dictionary<string, string?> { [FichierSecrets.Cle] = chemin });

        FichierSecrets.Ajouter(constructeur, constructeur.Build());
        var reglage = CompositionReseau.Reglage(constructeur.Build());

        Assert.Equal(
            (ModeProxy.Explicite, (Uri?)new Uri(UsineWeb.ProxyEssai), IdentifiantsProxy.Pool),
            (reglage.Mode, reglage.Adresse, reglage.Identifiants));
    }

    /// <summary>
    /// Démarrage réel (<c>Program</c>) : le chemin donné par la variable <c>Hebergement__FichierSecrets</c> du processus,
    /// lue par <c>WebApplication.CreateBuilder</c>, fait lire le fichier ; seule une clé témoin y figure (une autre usine
    /// démarrée pendant l'essai la lirait sans effet).
    /// </summary>
    [Fact]
    public void Program_lit_le_fichier_des_secrets()
    {
        var chemin = Ecrire("temoin.json", """{ "EssaiFichierSecrets": { "Lu": "oui" } }""");
        Environment.SetEnvironmentVariable("Hebergement__FichierSecrets", chemin);
        try
        {
            using var usine = new UsineWeb();
            Assert.Equal("oui", usine.Services.GetRequiredService<IConfiguration>()["EssaiFichierSecrets:Lu"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable("Hebergement__FichierSecrets", null);
        }
    }

    private string Ecrire(string nom, string texte)
    {
        var chemin = Path.Combine(dossier, nom);
        File.WriteAllText(chemin, texte);
        return chemin;
    }

    private static IConfigurationRoot Construire(string chemin)
    {
        var constructeur = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { [FichierSecrets.Cle] = chemin });
        FichierSecrets.Ajouter(constructeur, constructeur.Build());
        return constructeur.Build();
    }
}

/// <summary>
/// Collection des tests qui modifient l'environnement du processus (lot W3b) : xUnit l'exécute seule, après les
/// collections parallèles ; aucune autre usine ni lecture des variables ne tourne en même temps.
/// </summary>
[CollectionDefinition(nameof(EnvironnementDuProcessus), DisableParallelization = true)]
public sealed class EnvironnementDuProcessus;
