using System.Net;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Web.Api;
using ExpressionBesoin.Web.Sante;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Accès à l'API (lot AC1, DEB-A33) : identité exigée sur toute route sauf <c>api/sante</c>, garde MÉCANIQUE sur la table
/// des routes de l'application composée (une route ajoutée sans identité échoue ici) ; requête d'un autre site refusée
/// avant l'authentification, rien d'écrit.
/// </summary>
public sealed class AccesApiTests(UsineWeb usine, UsineAnonyme anonyme) : IClassFixture<UsineWeb>, IClassFixture<UsineAnonyme>
{
    private const string Fiche = "/api/fiches/0193a1b2-0000-7000-8000-000000000000";

    [Fact]
    public void Toute_route_de_l_api_exige_l_identite_sauf_la_sante()
    {
        var routes = usine.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(route => ("/" + route.RoutePattern.RawText!.TrimStart('/')).StartsWith("/api/", StringComparison.Ordinal))
            .ToList();

        var ouvertes = routes
            .Where(route => route.Metadata.GetMetadata<IAuthorizeData>() is null || route.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Select(route => route.RoutePattern.RawText)
            .ToArray();

        Assert.Equal(new[] { PointsSante.Route }, ouvertes);
        Assert.True(routes.Count > 20, $"Garde aveugle : {routes.Count} route(s) lue(s).");
    }

    [Theory]
    [InlineData("GET", "/api/agents")]
    [InlineData("GET", "/api/categories")]
    [InlineData("GET", "/api/quota")]
    [InlineData("GET", "/api/documents/limites")]
    [InlineData("GET", "/api/fiches")]
    [InlineData("GET", "/api/fiches/statistiques")]
    [InlineData("GET", "/api/fiches/cas")]
    [InlineData("GET", Fiche)]
    [InlineData("GET", Fiche + "/document")]
    [InlineData("POST", "/api/dictee")]
    [InlineData("DELETE", "/api/fiches")]
    [InlineData("PUT", Fiche + "/champs/intitule")]
    [InlineData("POST", Fiche + "/messages")]
    [InlineData("POST", Fiche + "/soumettre")]
    [InlineData("POST", Fiche + "/decision")]
    [InlineData("POST", Fiche + "/reprendre")]
    public async Task Sans_identite_401_sans_corps(string methode, string chemin)
    {
        using var client = anonyme.CreateClient();
        using var requete = new HttpRequestMessage(new HttpMethod(methode), chemin);

        using var reponse = await client.SendAsync(requete, Annulation);

        Assert.Equal(HttpStatusCode.Unauthorized, reponse.StatusCode);
        Assert.Equal("", await reponse.Content.ReadAsStringAsync(Annulation));
    }

    [Fact]
    public async Task Sante_anonyme()
    {
        using var client = anonyme.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Get, PointsSante.Route)).Statut);
    }

    private static async Task<(HttpStatusCode Statut, string Corps)> CreerDepuis(HttpClient client, string enTete, string valeur)
    {
        using var requete = new HttpRequestMessage(HttpMethod.Post, "/api/fiches");
        requete.Headers.Add(PointsFiches.EnTeteAgent, "camille.martin");
        requete.Headers.Add(enTete, valeur);
        using var reponse = await client.SendAsync(requete, Annulation);
        return (reponse.StatusCode, await reponse.Content.ReadAsStringAsync(Annulation));
    }

    /// <summary>L'identité est reconnue, comme dans un navigateur que l'autre site ferait agir : rien n'est créé.</summary>
    [Theory]
    [InlineData(ControleOrigine.EnTeteSite, "cross-site")]
    [InlineData("Origin", "https://ailleurs.test")]
    public async Task Ecriture_d_un_autre_site_403_rien_de_cree(string enTete, string valeur)
    {
        using var client = usine.CreateClient();
        var depot = usine.Services.GetRequiredService<IDepotFiches>();
        var avant = (await depot.Lister(Annulation)).Length;

        var (statut, corps) = await CreerDepuis(client, enTete, valeur);

        Assert.Equal(HttpStatusCode.Forbidden, statut);
        Assert.Equal("{\"code\":\"origine.refusee\",\"message\":\"Requête venue d'un autre site : refusée.\"}", corps);
        Assert.Equal(avant, (await depot.Lister(Annulation)).Length);
    }

    [Fact]
    public async Task Ecriture_du_site_lui_meme_admise()
    {
        using var client = usine.CreateClient();

        Assert.Equal(HttpStatusCode.Created, (await CreerDepuis(client, ControleOrigine.EnTeteSite, "same-origin")).Statut);
        Assert.Equal(HttpStatusCode.Created, (await CreerDepuis(client, "Origin", client.BaseAddress!.GetLeftPart(UriPartial.Authority))).Statut);
    }

    /// <summary>L'origine est jugée avant l'identité : 403 et non 401, aucune négociation proposée à l'autre site.</summary>
    [Fact]
    public async Task Origine_jugee_avant_l_identite()
    {
        using var client = anonyme.CreateClient();
        Assert.Equal(HttpStatusCode.Forbidden, (await CreerDepuis(client, ControleOrigine.EnTeteSite, "cross-site")).Statut);
    }
}
