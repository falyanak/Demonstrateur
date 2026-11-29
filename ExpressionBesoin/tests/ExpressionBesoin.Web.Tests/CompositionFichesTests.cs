using ExpressionBesoin.Web.Hebergement;

namespace ExpressionBesoin.Web.Tests;

public sealed class CompositionFichesTests
{
    [Fact]
    public void Chemin_absolu_garde()
    {
        var chemin = Path.Combine(Path.GetTempPath(), "DEB", "fiches.db");
        Assert.Equal(chemin, CompositionFiches.CheminBase(chemin));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("fiches.db")]
    [InlineData("donnees/fiches.db")]
    public void Chemin_absent_ou_relatif_arret_explicite(string? configure)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => CompositionFiches.CheminBase(configure));
        Assert.Equal(
            $"Configuration Fiches:Base : chemin ABSOLU du fichier SQLite attendu (reçu « {configure} ») ; voir appsettings.{{environnement}}.json (Localhost, Staging, Production) ou la variable Fiches__Base.",
            exception.Message);
    }

    [Fact]
    public void Demarrage_sans_base_configuree_s_arrete()
    {
        using var usine = new UsineSansBase();
        var exception = Record.Exception(() => usine.CreateClient());
        Assert.NotNull(exception);
        Assert.Contains("Configuration Fiches:Base", exception.ToString());
    }

    [Fact]
    public void Fuseau_et_cles_de_configuration() =>
        Assert.Equal(
            ("Europe/Paris", "Fiches:Base", "Demonstration:Menage"),
            (CompositionFiches.Fuseau, CompositionFiches.CleBase, CompositionFiches.CleMenage));

    /// <summary>Ménage (lot E3) : permis pour « true » seulement, casse ignorée ; tout le reste le refuse, sans arrêt.</summary>
    [Theory]
    [InlineData("true", true)]
    [InlineData("True", true)]
    [InlineData("TRUE", true)]
    [InlineData("false", false)]
    [InlineData("False", false)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("1", false)]
    [InlineData("oui", false)]
    public void Menage_permis_pour_true_seulement(string? configure, bool attendu) =>
        Assert.Equal(attendu, CompositionFiches.MenagePermis(configure));
}
