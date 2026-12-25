using ExpressionBesoin.Web.Api;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>Contrôle d'origine (lot AC1, DEB-Q433) : table de vérité de la décision pure.</summary>
public sealed class ControleOrigineTests
{
    private const string Hote = "serveur.intra";

    [Theory]
    [InlineData("GET")]
    [InlineData("HEAD")]
    [InlineData("OPTIONS")]
    [InlineData("get")]
    public void Lecture_admise_d_ou_qu_elle_vienne(string methode) =>
        Assert.True(ControleOrigine.Admise(methode, "cross-site", "https://ailleurs.test", Hote));

    [Theory]
    [InlineData("same-origin", true)]
    [InlineData("none", true)]
    [InlineData("same-site", false)]
    [InlineData("cross-site", false)]
    [InlineData("Same-Origin", false)]
    [InlineData("same-origin,cross-site", false)]
    public void Ecriture_jugee_sur_le_site_annonce_seul(string site, bool admise)
    {
        // L'Origin contredit le site : il n'est pas lu.
        Assert.Equal(admise, ControleOrigine.Admise("POST", site, admise ? "https://ailleurs.test" : "https://serveur.intra", Hote));
    }

    [Theory]
    [InlineData("https://serveur.intra", Hote, true)]
    [InlineData("http://serveur.intra", Hote, true)]
    [InlineData("https://SERVEUR.intra", Hote, true)]
    [InlineData("http://localhost:5080", "localhost:5080", true)]
    [InlineData("http://localhost:5173", "localhost:5080", false)]
    [InlineData("https://serveur.intra:8443", Hote, false)]
    [InlineData("https://serveur.intra.ailleurs.test", Hote, false)]
    [InlineData("https://autre.intra", Hote, false)]
    [InlineData("null", Hote, false)]
    [InlineData("serveur.intra", Hote, false)]
    [InlineData("https://serveur.intra", null, false)]
    public void Ecriture_sans_site_annonce_jugee_sur_l_origine(string origine, string? hote, bool admise)
    {
        Assert.Equal(admise, ControleOrigine.Admise("PUT", null, origine, hote));
        Assert.Equal(admise, ControleOrigine.Admise("PUT", "", origine, hote));
    }

    [Theory]
    [InlineData("POST", null)]
    [InlineData("PUT", "")]
    [InlineData("DELETE", null)]
    public void Ecriture_sans_aucun_en_tete_de_navigateur_admise(string methode, string? origine) =>
        Assert.True(ControleOrigine.Admise(methode, null, origine, Hote));
}
