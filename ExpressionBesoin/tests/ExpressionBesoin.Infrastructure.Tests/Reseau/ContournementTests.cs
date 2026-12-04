using ExpressionBesoin.Infrastructure.Reseau;

namespace ExpressionBesoin.Infrastructure.Tests.Reseau;

/// <summary>
/// Contournements du proxy explicite (lot G1, DEB-Q241) : table de vérité de <see cref="Contournement.Normaliser"/> et de
/// <see cref="Contournement.Contourne"/>. Attendus relevés par une réplique Python indépendante.
/// </summary>
public sealed class ContournementTests
{
    [Theory]
    [InlineData("intranet.interne.fr", "intranet.interne.fr")]
    [InlineData(" Intranet.Interne.FR ", "intranet.interne.fr")]
    [InlineData("*.interne.fr", "*.interne.fr")]
    [InlineData("*.Interne.fr", "*.interne.fr")]
    [InlineData("10.1.2.3", "10.1.2.3")]
    [InlineData("localhost", "localhost")]
    [InlineData("serveur-01", "serveur-01")]
    [InlineData("*.fr", "*.fr")]
    public void Motif_valide_normalise(string motif, string attendu) =>
        Assert.Equal(attendu, Contournement.Normaliser(motif));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("*")]
    [InlineData("*.")]
    [InlineData("*.*.fr")]
    [InlineData("x.*.fr")]
    [InlineData("*interne.fr")]
    [InlineData("a..b")]
    [InlineData(".fr")]
    [InlineData("fr.")]
    [InlineData("a_b.fr")]
    [InlineData("é.fr")]
    [InlineData("a b.fr")]
    [InlineData("http://x.fr")]
    [InlineData("x.fr:8080")]
    [InlineData("x.fr/")]
    public void Motif_invalide(string? motif) =>
        Assert.Null(Contournement.Normaliser(motif));

    /// <summary>Longueur maximale : 253 caractères, joker compris.</summary>
    [Fact]
    public void Longueur_bornee()
    {
        Assert.Equal(new string('a', 253), Contournement.Normaliser(new string('a', 253)));
        Assert.Equal("*." + new string('a', 251), Contournement.Normaliser("*." + new string('a', 251)));
        Assert.Null(Contournement.Normaliser(new string('a', 254)));
        Assert.Null(Contournement.Normaliser("*." + new string('a', 252)));
        Assert.Equal(253, Contournement.LongueurMax);
    }

    [Theory]
    [InlineData("intranet.interne.fr", true)]
    [InlineData("INTRANET.interne.fr", true)]
    [InlineData("autre.interne.fr", false)]
    [InlineData("a.local.fr", true)]
    [InlineData("a.b.local.fr", true)]
    [InlineData("A.LOCAL.FR", true)]
    [InlineData("local.fr", false)]
    [InlineData("xlocal.fr", false)]
    [InlineData("10.1.2.3", true)]
    [InlineData("10.1.2.30", false)]
    [InlineData("albert.api.etalab.gouv.fr", false)]
    public void Hote_contourne_selon_les_motifs(string hote, bool attendu) =>
        Assert.Equal(attendu, Contournement.Contourne(hote, ["intranet.interne.fr", "*.local.fr", "10.1.2.3"]));

    [Fact]
    public void Sans_motif_rien_n_est_contourne() =>
        Assert.False(Contournement.Contourne("intranet.interne.fr", []));
}
