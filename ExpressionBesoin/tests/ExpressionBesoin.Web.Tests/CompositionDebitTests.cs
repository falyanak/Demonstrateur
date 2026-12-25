using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.Extensions.Configuration;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Limites de débit (lot AC3, DEB-Q437) : table de vérité de la lecture PURE et STRICTE <see cref="CompositionDebit.Lire"/>,
/// puis valeurs des fichiers de réglages et arrêt au démarrage (<see cref="CompositionDebit.Limites"/>).
/// </summary>
public sealed class CompositionDebitTests
{
    private static readonly (string Cle, string? Valeur)[] Completes =
        [("Tours", null), ("Tours:ParMinute", "6"), ("Tours:ParJour", "60"), ("Dictees", null), ("Dictees:ParMinute", "10")];

    private static LimitesDebit Attendues(int toursParMinute, int toursParJour, int dicteesParMinute) =>
        new(
            ListeImmuable<FenetreDebit>.De([
                new FenetreDebit(TimeSpan.FromSeconds(60), toursParMinute),
                new FenetreDebit(TimeSpan.FromSeconds(86_400), toursParJour),
            ]),
            ListeImmuable<FenetreDebit>.De([new FenetreDebit(TimeSpan.FromSeconds(60), dicteesParMinute)]));

    private static Resultat<LimitesDebit> Lire(IEnumerable<(string Cle, string? Valeur)> cles) =>
        CompositionDebit.Lire(cles.Select(cle => KeyValuePair.Create(cle.Cle, cle.Valeur)));

    private static (string Cle, string? Valeur)[] Avec(string cle, string? valeur) =>
        [.. Completes.Where(paire => paire.Cle != cle), (cle, valeur)];

    private static Refus Refuse(IEnumerable<(string Cle, string? Valeur)> cles) =>
        Lire(cles).Match(_ => throw new InvalidOperationException("Refus attendu."), refus => refus);

    private static LimitesDebit Admise(IEnumerable<(string Cle, string? Valeur)> cles) =>
        Lire(cles).Match(limites => limites, refus => throw new InvalidOperationException(refus.Message));

    [Fact]
    public void Limites_completes_casse_des_cles_et_espaces_de_bord()
    {
        Assert.Equal(Attendues(6, 60, 10), Admise(Completes));
        Assert.Equal(Attendues(6, 80, 10), Admise(Avec("Tours:ParJour", null).Append(("tours:parjour", " 80 "))));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("")]
    [InlineData("6.5")]
    [InlineData("1 000")]
    [InlineData("six")]
    [InlineData("2147483648")]
    public void Valeur_invalide(string valeur) =>
        Assert.Equal(
            new Refus("debit.valeurInvalide", $"Configuration Debit:Tours:ParJour : entier strictement positif attendu (reçu « {valeur} »)."),
            Refuse(Avec("Tours:ParJour", valeur)));

    [Theory]
    [InlineData("Tours:ParMinute")]
    [InlineData("Tours:ParJour")]
    [InlineData("Dictees:ParMinute")]
    public void Cle_absente(string cle) =>
        Assert.Equal(
            new Refus("debit.cleAbsente", $"Configuration Debit:{cle} : clé obligatoire absente (voir appsettings.json, DEB-Q437)."),
            Refuse(Completes.Where(paire => paire.Cle != cle)));

    [Fact]
    public void Cle_inconnue() =>
        Assert.Equal(
            new Refus(
                "debit.cleInconnue",
                "Configuration Debit:Dictees:ParJour : clé inconnue ; clés attendues : Tours:ParMinute, Tours:ParJour, Dictees:ParMinute."),
            Refuse(Avec("Dictees:ParJour", "100")));

    /// <summary>Valeurs de DEB-Q437 sur les serveurs ; plus larges sur le poste, pour une passe de sondes.</summary>
    [Theory]
    [InlineData("Localhost", 60, 2000, 60)]
    [InlineData("Development", 6, 60, 10)]
    [InlineData("Staging", 6, 60, 10)]
    [InlineData("Production", 6, 60, 10)]
    public void Valeurs_des_reglages(string environnement, int toursParMinute, int toursParJour, int dicteesParMinute)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(ConfigurationEnvironnementsTests.DossierWeb())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environnement}.json", optional: false)
            .Build();

        Assert.Equal(Attendues(toursParMinute, toursParJour, dicteesParMinute), CompositionDebit.Limites(configuration));
    }

    [Fact]
    public void Section_absente_arrete_le_demarrage()
    {
        var erreur = Assert.Throws<InvalidOperationException>(() => CompositionDebit.Limites(new ConfigurationBuilder().Build()));
        Assert.Equal("Configuration Debit:Tours:ParMinute : clé obligatoire absente (voir appsettings.json, DEB-Q437).", erreur.Message);
    }
}
