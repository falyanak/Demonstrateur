using ExpressionBesoin.Web.Hebergement;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace ExpressionBesoin.Web.Tests;

public sealed class EnvironnementExtensionsTests
{
    [Theory]
    [InlineData("Localhost", true)]
    [InlineData("localhost", true)]
    [InlineData("LOCALHOST", true)]
    [InlineData("Development", false)]
    [InlineData("Production", false)]
    [InlineData("Localhost2", false)]
    [InlineData(" Localhost", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void EstLocalhost_insensible_a_la_casse_et_exact(string? nom, bool attendu) =>
        Assert.Equal(attendu, EnvironnementExtensions.EstLocalhost(nom));

    [Theory]
    [InlineData("localhost", true)]
    [InlineData("Staging", false)]
    public void IsLocalhost_lit_le_nom_de_l_environnement(string nom, bool attendu) =>
        Assert.Equal(attendu, new EnvironnementEssai(nom).IsLocalhost());

    /// <summary>Page d'erreur générique (DEB-A16) : partout sauf sur le poste, Development compris (serveur, DEB-Q248).</summary>
    [Theory]
    [InlineData("Localhost", false)]
    [InlineData("localhost", false)]
    [InlineData("Development", true)]
    [InlineData("Staging", true)]
    [InlineData("Production", true)]
    [InlineData("", true)]
    [InlineData(null, true)]
    public void PageErreurExigee_partout_sauf_sur_le_poste(string? nom, bool attendu) =>
        Assert.Equal(attendu, EnvironnementExtensions.PageErreurExigee(nom));

    [Theory]
    [InlineData("Development", true)]
    [InlineData("LOCALHOST", false)]
    public void ExigePageErreur_lit_le_nom_de_l_environnement(string nom, bool attendu) =>
        Assert.Equal(attendu, new EnvironnementEssai(nom).ExigePageErreur());

    private sealed class EnvironnementEssai(string nom) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = nom;
        public string ApplicationName { get; set; } = "Essai";
        public string ContentRootPath { get; set; } = "";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
