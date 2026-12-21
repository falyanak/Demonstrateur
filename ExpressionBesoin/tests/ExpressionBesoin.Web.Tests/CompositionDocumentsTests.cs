using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.Extensions.Configuration;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Limites des documents joints (lot PJ1b, DEB-Q378 ; sans PDF, DEB-Q390) : table de vérité de la lecture PURE et STRICTE
/// <see cref="CompositionDocuments.Lire"/> sur des paires (clé relative à <c>Documents</c>, valeur), puis valeurs
/// d'<c>appsettings.json</c> et arrêt au démarrage (<see cref="CompositionDocuments.Limites"/>).
/// </summary>
public sealed class CompositionDocumentsTests
{
    private static readonly (string Cle, string? Valeur)[] Completes =
    [
        ("OctetsMaxEnvoi", "1048576"), ("CaracteresMax", "6000"), ("FichiersMax", "3"), ("OctetsMaxParFormat", null),
        ("OctetsMaxParFormat:txt", "16384"), ("OctetsMaxParFormat:md", "16384"), ("OctetsMaxParFormat:docx", "131072"),
    ];

    private static readonly LimitesDocuments Attendues = new(1_048_576, 6_000, 3, 16_384, 16_384, 131_072);

    private static Resultat<LimitesDocuments> Lire(IEnumerable<(string Cle, string? Valeur)> cles) =>
        CompositionDocuments.Lire(cles.Select(cle => KeyValuePair.Create(cle.Cle, cle.Valeur)));

    /// <summary>Paires complètes, <paramref name="cle"/> remplacée par <paramref name="valeur"/> (ajoutée si absente).</summary>
    private static (string Cle, string? Valeur)[] Avec(string cle, string? valeur) =>
        [.. Completes.Where(paire => paire.Cle != cle), (cle, valeur)];

    private static Refus Refuse(IEnumerable<(string Cle, string? Valeur)> cles) =>
        Lire(cles).Match(_ => throw new InvalidOperationException("Refus attendu."), refus => refus);

    [Fact]
    public void Limites_completes() =>
        Assert.Equal(Attendues, Lire(Completes).Match(limites => limites, refus => throw new InvalidOperationException(refus.Message)));

    [Fact]
    public void Casse_des_cles_et_espaces_de_bord() =>
        Assert.Equal(
            Attendues with { CaracteresMax = 9_000 },
            Lire(Avec("CaracteresMax", null).Append(("caracteresmax", " 9000 "))).Match(limites => limites, refus => throw new InvalidOperationException(refus.Message)));

    [Theory]
    [InlineData("CaracteresMax", "0")]
    [InlineData("CaracteresMax", "000")]
    [InlineData("CaracteresMax", "-1")]
    [InlineData("CaracteresMax", "6 000")]
    [InlineData("CaracteresMax", "6000.5")]
    [InlineData("CaracteresMax", "  ")]
    [InlineData("FichiersMax", "trois")]
    [InlineData("OctetsMaxEnvoi", "99999999999999999999")]
    [InlineData("OctetsMaxParFormat:docx", "+5")]
    public void Valeur_invalide(string cle, string valeur)
    {
        var refus = Refuse(Avec(cle, valeur));
        Assert.Equal(
            ("documents.valeurInvalide", $"Configuration Documents:{cle} : entier strictement positif attendu (reçu « {valeur} »)."),
            (refus.Code, refus.Message));
    }

    [Theory]
    [InlineData("CaracteresMax")]
    [InlineData("FichiersMax")]
    public void Entier_32_bits_depasse(string cle) =>
        Assert.Equal(
            new Refus("documents.valeurInvalide", $"Configuration Documents:{cle} : entier de 2147483647 au plus attendu."),
            Refuse(Avec(cle, "2147483648")));

    [Fact]
    public void Entier_32_bits_maximal_accepte() =>
        Assert.Equal(int.MaxValue, Lire(Avec("CaracteresMax", "2147483647")).Match(limites => limites.CaracteresMax, refus => throw new InvalidOperationException(refus.Message)));

    [Theory]
    [InlineData("OctetsMaxEnvoi")]
    [InlineData("CaracteresMax")]
    [InlineData("FichiersMax")]
    [InlineData("OctetsMaxParFormat:txt")]
    [InlineData("OctetsMaxParFormat:md")]
    [InlineData("OctetsMaxParFormat:docx")]
    public void Cle_absente(string cle)
    {
        var refus = Refuse(Completes.Where(paire => paire.Cle != cle));
        Assert.Equal(
            ("documents.cleAbsente", $"Configuration Documents:{cle} : clé obligatoire absente (voir appsettings.json, DEB-Q378)."),
            (refus.Code, refus.Message));
    }

    /// <summary>Le plafond du PDF n'est plus une clé (DEB-Q390) : un réglage oublié dans un environnement est signalé.</summary>
    [Theory]
    [InlineData("OctetsMaxParFormat:pdf")]
    [InlineData("OctetsMaxParFormat:odt")]
    public void Cle_inconnue(string cle)
    {
        var refus = Refuse(Avec(cle, "1000"));
        Assert.Equal(
            ("documents.cleInconnue", $"Configuration Documents:{cle} : clé inconnue ; clés attendues : OctetsMaxEnvoi, CaracteresMax, FichiersMax, OctetsMaxParFormat:txt, OctetsMaxParFormat:md, OctetsMaxParFormat:docx."),
            (refus.Code, refus.Message));
    }

    [Theory]
    [InlineData("OctetsMaxParFormat:txt")]
    [InlineData("OctetsMaxParFormat:md")]
    [InlineData("OctetsMaxParFormat:docx")]
    public void Plafond_d_un_format_au_dela_de_l_envoi(string cle)
    {
        Assert.Equal("aucun", Lire(Avec(cle, "1048576")).Match(_ => "aucun", refus => refus.Code));
        var refus = Refuse(Avec(cle, "1048577"));
        Assert.Equal(
            ("documents.incoherent", $"Configuration Documents:{cle} : plafond d'un fichier au-delà de OctetsMaxEnvoi : aucun fichier de ce format ne passerait."),
            (refus.Code, refus.Message));
    }

    /// <summary>Valeurs de DEB-Q378, lues dans <c>appsettings.json</c> des sources, aucun environnement ne les remplace.</summary>
    [Theory]
    [InlineData("Localhost")]
    [InlineData("Development")]
    [InlineData("Staging")]
    [InlineData("Production")]
    public void Valeurs_d_appsettings(string environnement)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(ConfigurationEnvironnementsTests.DossierWeb())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environnement}.json", optional: false)
            .Build();
        Assert.Equal(Attendues, CompositionDocuments.Limites(configuration));
    }

    [Fact]
    public void Section_absente_arrete_le_demarrage()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();
        var erreur = Assert.Throws<InvalidOperationException>(() => CompositionDocuments.Limites(configuration));
        Assert.Equal("Configuration Documents:OctetsMaxEnvoi : clé obligatoire absente (voir appsettings.json, DEB-Q378).", erreur.Message);
    }

    /// <summary>Variable d'environnement <c>Documents__CaracteresMax</c> : forme .NET de la clé, prioritaire.</summary>
    [Fact]
    public void Surcharge_par_une_cle_de_priorite_superieure()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(ConfigurationEnvironnementsTests.DossierWeb())
            .AddJsonFile("appsettings.json", optional: false)
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Documents:CaracteresMax"] = "9000" })
            .Build();
        Assert.Equal(Attendues with { CaracteresMax = 9_000 }, CompositionDocuments.Limites(configuration));
    }
}
