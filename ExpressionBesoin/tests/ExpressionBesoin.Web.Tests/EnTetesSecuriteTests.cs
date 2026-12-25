using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ExpressionBesoin.Web.Hebergement;
using ExpressionBesoin.Web.Sante;
using Microsoft.AspNetCore.Hosting;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// En-têtes de sécurité (lot AC3b, DEB-A36) : politique PURE des deux environnements, en-têtes de chaque sorte de réponse
/// (page, API, refus, page d'erreur après une exception), et garde MÉCANIQUE du HTML rendu : tout script en ligne doit avoir
/// son empreinte dans la politique, aucun style ni gestionnaire d'événement en ligne.
/// </summary>
public sealed class EnTetesSecuriteTests(UsineWeb usine, UsineAnonyme anonyme, UsinePageErreurProduction erreur, UsineLocalhost poste)
    : IClassFixture<UsineWeb>, IClassFixture<UsineAnonyme>, IClassFixture<UsinePageErreurProduction>, IClassFixture<UsineLocalhost>
{
    private const string Serveur =
        "default-src 'none'; script-src 'self' '" + EnTetesSecurite.EmpreinteTheme + "'; style-src 'self'; img-src 'self' data:; "
        + "font-src 'self'; connect-src 'self'; form-action 'self'; base-uri 'none'; frame-ancestors 'none'";

    private const string Poste =
        "default-src 'none'; script-src 'self' '" + EnTetesSecurite.EmpreinteTheme + "' http://localhost:5173; "
        + "style-src 'self' 'unsafe-inline' http://localhost:5173; img-src 'self' data: http://localhost:5173; "
        + "font-src 'self' http://localhost:5173; connect-src 'self' http://localhost:5173 ws://localhost:5173; "
        + "form-action 'self'; base-uri 'none'; frame-ancestors 'none'";

    private static CancellationToken Annulation => TestContext.Current.CancellationToken;

    [Fact]
    public void Politique_du_serveur_et_du_poste()
    {
        Assert.Equal(Serveur, EnTetesSecurite.Politique(localhost: false));
        Assert.Equal(Poste, EnTetesSecurite.Politique(localhost: true));
    }

    [Theory]
    [InlineData("/", HttpStatusCode.OK)]
    [InlineData("/api/agents", HttpStatusCode.OK)]
    [InlineData("/api/fiches/0193a1b2-0000-7000-8000-000000000000", HttpStatusCode.NotFound)]
    [InlineData("/inconnue/inconnue", HttpStatusCode.NotFound)]
    public Task Serveur_en_tetes_de_toute_reponse(string chemin, HttpStatusCode statut) => Verifier(usine, chemin, statut, Serveur);

    [Theory]
    [InlineData("/", HttpStatusCode.Unauthorized)]
    [InlineData(PointsSante.Route, HttpStatusCode.OK)]
    [InlineData("/Home/Error", HttpStatusCode.OK)]
    public Task Sans_identite_en_tetes_presents(string chemin, HttpStatusCode statut) => Verifier(anonyme, chemin, statut, Serveur);

    /// <summary>La page d'erreur efface les en-têtes déjà posés : ils doivent l'être de nouveau.</summary>
    [Fact]
    public Task Page_d_erreur_apres_une_exception_garde_les_en_tetes() =>
        Verifier(erreur, UsinePageErreur.Chemin, HttpStatusCode.InternalServerError, Serveur);

    [Fact]
    public Task Poste_politique_elargie_a_vite() => Verifier(poste, "/", HttpStatusCode.OK, Poste);

    [Theory]
    [InlineData("/")]
    [InlineData("/Home/Dialogue/0193a1b2-0000-7000-8000-000000000000")]
    [InlineData("/Home/Error")]
    public async Task Html_rendu_compatible_avec_la_politique(string chemin)
    {
        using var client = usine.CreateClient();
        var html = (await client.GetStringAsync(chemin, Annulation)).ReplaceLineEndings("\n");

        var empreintes = Regex.Matches(html, "<script(?![^>]*\\ssrc=)[^>]*>(.*?)</script>", RegexOptions.Singleline)
            .Select(script => "sha256-" + Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(script.Groups[1].Value))))
            .ToArray();

        Assert.Equal(new[] { EnTetesSecurite.EmpreinteTheme }, empreintes);
        Assert.Empty(Regex.Matches(html, "<style|<[^>]+\\s(style|on[a-z]+)=", RegexOptions.IgnoreCase).Select(trouve => trouve.Value));
    }

    private static async Task Verifier(UsineWeb site, string chemin, HttpStatusCode statut, string politique)
    {
        using var client = site.CreateClient();
        using var reponse = await client.GetAsync(chemin, Annulation);

        Assert.Equal(statut, reponse.StatusCode);
        Assert.Equal(politique, Assert.Single(reponse.Headers.GetValues("Content-Security-Policy")));
        Assert.Equal("nosniff", Assert.Single(reponse.Headers.GetValues("X-Content-Type-Options")));
        Assert.False(reponse.Headers.Contains("Strict-Transport-Security"), "HSTS relève du serveur (DEB-Q439).");
    }
}

/// <summary>Environnement du poste : balises et politique de Vite.</summary>
public sealed class UsineLocalhost : UsineWeb
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseEnvironment(EnvironnementExtensions.Localhost);
    }
}
