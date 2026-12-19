using System.Net;
using System.Security.Claims;
using System.Text.Json;
using ExpressionBesoin.Web.Api;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Login Windows du créateur (chantier Y, lot Y1) : <c>POST api/fiches</c> seule exige l'identité (DEB-Q305) ; sans elle,
/// 401 et rien de créé ; avec elle, le login est consigné et rendu par la liste (<c>creePar</c>, DEB-Q306), jamais par
/// l'API de la fiche, inchangée ; les autres routes restent anonymes (DEB-Q166).
/// </summary>
public sealed class PointsCreateurTests(UsineWeb usine, UsineAnonyme anonyme) : IClassFixture<UsineWeb>, IClassFixture<UsineAnonyme>
{
    private static async Task<JsonElement> Resume(HttpClient client, string id)
    {
        var (statut, liste) = await Appeler(client, HttpMethod.Get, "/api/fiches");
        Assert.Equal(HttpStatusCode.OK, statut);
        return liste.EnumerateArray().Single(resume => resume.GetProperty("id").GetString() == id);
    }

    [Fact]
    public async Task Creation_consigne_le_login_de_l_identite_rendu_par_la_liste_seule()
    {
        using var client = usine.CreateClient();

        var (statut, fiche) = await Appeler(client, HttpMethod.Post, "/api/fiches", agent: "sarah.durand");

        Assert.Equal(HttpStatusCode.Created, statut);
        Assert.False(fiche.GetProperty("enTete").TryGetProperty("creePar", out _), "API de la fiche inchangée (DEB-Q306).");
        var resume = await Resume(client, fiche.GetProperty("id").GetString()!);
        Assert.Equal(UsineWeb.UtilisateurEssai, resume.GetProperty("creePar").GetString());
        Assert.Equal("Sarah Durand", resume.GetProperty("demandeur").GetString());
        // Chantier TC (DEB-Q355) : tempsCumuleMs passe après creePar, en dernier ; aucun dialogue, donc nul (écrit, jamais omis).
        Assert.Equal(new[] { "creePar", "tempsCumuleMs" }, resume.EnumerateObject().Select(propriete => propriete.Name).TakeLast(2).ToArray());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, resume.GetProperty("tempsCumuleMs").ValueKind);
    }

    [Fact]
    public async Task Le_login_reste_celui_de_la_creation_quand_le_dialogue_se_poursuit()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);

        var (statut, _) = await Appeler(client, HttpMethod.Post, $"/api/fiches/{id}/messages", new { message = Demande });

        Assert.Equal(HttpStatusCode.OK, statut);
        Assert.Equal(UsineWeb.UtilisateurEssai, (await Resume(client, id)).GetProperty("creePar").GetString());
    }

    [Fact]
    public async Task Creation_sans_identite_401_et_rien_de_cree()
    {
        using var client = anonyme.CreateClient();
        using var requete = new HttpRequestMessage(HttpMethod.Post, "/api/fiches");
        requete.Headers.Add("X-Agent", "camille.martin");

        using var reponse = await client.SendAsync(requete, Annulation);

        Assert.Equal(HttpStatusCode.Unauthorized, reponse.StatusCode);
        var (statut, liste) = await Appeler(client, HttpMethod.Get, "/api/fiches");
        Assert.Equal(HttpStatusCode.OK, statut);
        Assert.Equal(0, liste.GetArrayLength());
    }

    // --- Lecture du login (pure, lot Y1b) ---

    [Fact]
    public void LoginDe_sans_identite_rend_null() =>
        Assert.Null(PointsFiches.LoginDe(new ClaimsPrincipal()));

    [Fact]
    public void LoginDe_identite_sans_nom_rend_null() =>
        Assert.Null(PointsFiches.LoginDe(new ClaimsPrincipal(new ClaimsIdentity())));

    [Fact]
    public void LoginDe_rend_le_nom_de_l_identite_tel_quel() =>
        Assert.Equal(
            @"ESSAI\agent.essai",
            PointsFiches.LoginDe(new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, @"ESSAI\agent.essai") }, "Essai"))));

    [Fact]
    public async Task Les_autres_routes_de_l_api_restent_anonymes()
    {
        using var client = anonyme.CreateClient();
        const string id = "/api/fiches/0193a1b2-0000-7000-8000-000000000000";

        Refus(HttpStatusCode.NotFound, "fiche.introuvable", await Appeler(client, HttpMethod.Get, id));
        Refus(HttpStatusCode.NotFound, "fiche.introuvable", await Appeler(client, HttpMethod.Post, id + "/messages", new { message = "x" }));
        Refus(HttpStatusCode.NotFound, "fiche.introuvable", await Appeler(client, HttpMethod.Put, id + "/champs/intitule", new { valeur = "x" }));
        Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Get, "/api/categories")).Statut);
    }
}
