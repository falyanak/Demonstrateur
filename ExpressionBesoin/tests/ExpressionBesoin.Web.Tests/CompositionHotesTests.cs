using System.Net;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Web.Hebergement;
using ExpressionBesoin.Web.Sante;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Hôtes admis (lot AC3b, DEB-Q440, DEB-Q444) : table de vérité de la lecture PURE et STRICTE
/// <see cref="CompositionHotes.Lire"/>, valeur des fichiers de réglages, puis filtre de l'application composée.
/// </summary>
public sealed class CompositionHotesTests(UsineHotes usine) : IClassFixture<UsineHotes>
{
    private const string Suite = " Serveur : nom du site dans le fichier des secrets (Hebergement:FichierSecrets), DEB-Q440.";

    private static CancellationToken Annulation => TestContext.Current.CancellationToken;

    private static string[] Admis(string? valeur) =>
        CompositionHotes.Lire(valeur, false).Match(admis => admis.Noms.ToArray(), refus => throw new InvalidOperationException(refus.Message));

    private static Refus Refuse(string? valeur, bool liste = false) =>
        CompositionHotes.Lire(valeur, liste).Match(_ => throw new InvalidOperationException("Refus attendu."), refus => refus);

    [Fact]
    public void Noms_separes_par_un_point_virgule_bords_et_casse_normalises()
    {
        Assert.Equal(new[] { "localhost" }, Admis("localhost"));
        Assert.Equal(new[] { "site.interne.fr", "site", "*.essai.fr", "127.0.0.1" }, Admis(" Site.Interne.fr ;site;; *.essai.fr;127.0.0.1; "));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(" ; ;")]
    public void Valeur_vide_refusee_au_lieu_de_tout_admettre(string? valeur) =>
        Assert.Equal(
            new Refus("hotes.absents", "Configuration AllowedHosts : au moins un nom d'hôte attendu (vide, tous les hôtes seraient admis)." + Suite),
            Refuse(valeur));

    [Theory]
    [InlineData("*")]
    [InlineData("0.0.0.0")]
    [InlineData("[::]")]
    [InlineData("site.interne.fr:443")]
    [InlineData("https://site.interne.fr")]
    [InlineData("site interne")]
    [InlineData("site.interne.fr,site")]
    public void Nom_invalide_nomme_son_rang_sans_citer_la_valeur(string nom) =>
        Assert.Equal(
            new Refus("hotes.nomInvalide", "Configuration AllowedHosts : nom 2 invalide (valeur non citée) : nom d'hôte sans schéma ni port attendu, jamais « * » seul." + Suite),
            Refuse("localhost;" + nom));

    [Fact]
    public void Tableau_refuse_meme_si_un_texte_reste_dessous() =>
        Assert.Equal(
            new Refus("hotes.liste", "Configuration AllowedHosts : texte attendu, noms séparés par « ; », et non un tableau." + Suite),
            Refuse("localhost", liste: true));

    /// <summary>Aucun fichier versionné ne nomme un serveur (dépôt public) ; tous les environnements partent de localhost.</summary>
    [Theory]
    [InlineData("Localhost")]
    [InlineData("Development")]
    [InlineData("Staging")]
    [InlineData("Production")]
    public void Reglages_versionnes_localhost_seul(string environnement)
    {
        var propre = Fichiers($"appsettings.{environnement}.json").Build();
        var configuration = Fichiers("appsettings.json", $"appsettings.{environnement}.json").Build();

        Assert.False(propre.GetSection(CompositionHotes.Cle).Exists());
        Assert.Equal(new[] { "localhost" }, CompositionHotes.Hotes(configuration).Noms.ToArray());
    }

    /// <summary>Tableau écrit dans le fichier des secrets : « localhost » reste lisible dessous, le serveur répondrait 400 à tous.</summary>
    [Fact]
    public void Fichier_des_secrets_nom_retenu_tableau_arrete_le_demarrage()
    {
        IConfiguration Avec(string cle) => Fichiers("appsettings.json")
            .AddInMemoryCollection(new Dictionary<string, string?> { [cle] = "site.interne.fr" }).Build();

        Assert.Equal(new[] { "site.interne.fr" }, CompositionHotes.Hotes(Avec("AllowedHosts")).Noms.ToArray());
        var erreur = Assert.Throws<InvalidOperationException>(() => CompositionHotes.Hotes(Avec("AllowedHosts:0")));
        Assert.StartsWith("Configuration AllowedHosts : texte attendu", erreur.Message);
    }

    [Theory]
    [InlineData("site.essai", HttpStatusCode.OK)]
    [InlineData("SITE.essai:8443", HttpStatusCode.OK)]
    [InlineData("autre.essai", HttpStatusCode.OK)]
    [InlineData("localhost", HttpStatusCode.BadRequest)]
    [InlineData("ailleurs.test", HttpStatusCode.BadRequest)]
    [InlineData("site.essai.ailleurs.test", HttpStatusCode.BadRequest)]
    public async Task Filtre_de_l_application_sante_comprise(string hote, HttpStatusCode attendu)
    {
        using var client = usine.CreateClient();
        using var requete = new HttpRequestMessage(HttpMethod.Get, PointsSante.Route);
        requete.Headers.Host = hote;

        using var reponse = await client.SendAsync(requete, Annulation);

        Assert.Equal(attendu, reponse.StatusCode);
    }

    /// <summary>L'arrêt précède l'ouverture de la base : une migration, sans retour, n'a pas commencé.</summary>
    [Fact]
    public void Valeur_vide_arrete_le_demarrage_avant_d_ouvrir_la_base()
    {
        using var vide = new UsineHotesVides();
        var erreur = Assert.Throws<InvalidOperationException>(() => vide.CreateClient());
        Assert.StartsWith("Configuration AllowedHosts : au moins un nom d'hôte attendu", erreur.Message);
        Assert.False(vide.BaseCreee, "La base a été ouverte avant l'arrêt.");
    }

    private static IConfigurationBuilder Fichiers(params string[] noms) =>
        noms.Aggregate(
            new ConfigurationBuilder().SetBasePath(ConfigurationEnvironnementsTests.DossierWeb()),
            (constructeur, nom) => constructeur.AddJsonFile(nom, optional: false));
}

/// <summary>Site d'un serveur : deux noms admis, écrits avec des espaces, <c>localhost</c> n'en est pas.</summary>
public class UsineHotes : UsineWeb
{
    protected virtual string Hotes => " autre.essai ; Site.essai ";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?> { [CompositionHotes.Cle] = Hotes }));
    }
}

/// <summary>Valeur blanche, comme un nom oublié dans le fichier des secrets : le démarrage doit s'arrêter.</summary>
public sealed class UsineHotesVides : UsineHotes
{
    public bool BaseCreee => File.Exists(Base);

    protected override string Hotes => " ";
}
