using System.Net;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Utilisateur Windows dans la barre d'application (lot E5, DEB-Q158, DEB-Q159, DEB-Q166) : les pages MVC demandent
/// l'identité, l'API et la page d'erreur restent anonymes ; le nom est affiché, encodé, dans la zone droite de la barre.
/// </summary>
public sealed class AuthentificationTests(UsineWeb usine, UsineAnonyme anonyme, UsineNomBalise balise, UsineNegotiate negotiate)
    : IClassFixture<UsineWeb>, IClassFixture<UsineAnonyme>, IClassFixture<UsineNomBalise>, IClassFixture<UsineNegotiate>
{
    private const string PageDialogue = "/Home/Dialogue/6f1c2b3a-0000-4000-8000-0000000000c1";

    private static CancellationToken Annulation => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/")]
    [InlineData(PageDialogue)]
    public async Task Pages_avec_identite_barre_en_trois_zones_et_utilisateur_a_droite(string chemin)
    {
        using var client = usine.CreateClient();
        var html = await client.GetStringAsync(chemin, Annulation);

        // Ordre des zones dans la barre : titre, centre (maquette, agent), droite (utilisateur).
        var reperes = new[]
        {
            "class=\"barre-zone-titre\"", "class=\"navbar-brand\"",
            "class=\"barre-zone-centre ", "id=\"maquette-courante\"", "id=\"agent-courant\"",
            "class=\"barre-zone-droite ", "id=\"utilisateur-courant\"", "<main ",
        };
        var precedent = -1;
        foreach (var repere in reperes)
        {
            var position = html.IndexOf(repere, StringComparison.Ordinal);
            Assert.True(position > precedent, $"« {repere} » absent ou hors de son ordre (position {position}, précédent {precedent}).");
            precedent = position;
        }
        Assert.Contains(">" + HtmlEncoder.Default.Encode(UsineWeb.UtilisateurEssai) + "</span>", html);
    }

    [Theory]
    [InlineData("/")]
    [InlineData(PageDialogue)]
    public async Task Pages_sans_identite_401(string chemin)
    {
        using var client = anonyme.CreateClient();
        using var reponse = await client.GetAsync(chemin, Annulation);
        Assert.Equal(HttpStatusCode.Unauthorized, reponse.StatusCode);
    }

    [Theory]
    [InlineData("/api/sante")]
    [InlineData("/api/fiches")]
    [InlineData("/api/fiches/statistiques")]
    [InlineData("/api/agents")]
    [InlineData("/api/documents/limites")]
    public async Task Api_anonyme_200_sans_identite(string chemin)
    {
        using var client = anonyme.CreateClient();
        using var reponse = await client.GetAsync(chemin, Annulation);
        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
    }

    [Fact]
    public async Task Page_d_erreur_anonyme_sans_utilisateur_affiche()
    {
        using var client = anonyme.CreateClient();
        using var reponse = await client.GetAsync("/Home/Error", Annulation);
        var html = await reponse.Content.ReadAsStringAsync(Annulation);

        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
        Assert.Contains("class=\"barre-zone-droite ", html);
        Assert.DoesNotContain("id=\"utilisateur-courant\"", html);
    }

    [Fact]
    public async Task Nom_porteur_de_caracteres_html_encode_jamais_interprete()
    {
        using var client = balise.CreateClient();
        var html = await client.GetStringAsync("/", Annulation);

        Assert.DoesNotContain("agent<b>", html);
        Assert.Contains(">" + HtmlEncoder.Default.Encode(UsineNomBalise.Nom) + "</span>", html);
    }

    /// <summary>Composition réelle : Negotiate est le schéma par défaut, pour lire l'identité comme pour la demander.</summary>
    [Fact]
    public async Task Composition_Negotiate_schema_par_defaut_sans_schema_d_essai()
    {
        var schemas = negotiate.Services.GetRequiredService<IAuthenticationSchemeProvider>();

        Assert.Equal(NegotiateDefaults.AuthenticationScheme, (await schemas.GetDefaultAuthenticateSchemeAsync())?.Name);
        Assert.Equal(NegotiateDefaults.AuthenticationScheme, (await schemas.GetDefaultChallengeSchemeAsync())?.Name);
        Assert.Null(await schemas.GetSchemeAsync(SchemaEssai.Nom));
    }
}
