using System.Net;
using System.Text.Json;
using ExpressionBesoin.Web.Api;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Ménage des démonstrations (lot E3, DEB-Q148) : route <c>DELETE api/fiches</c> et bouton de l'accueil, permis par
/// <see cref="UsineMenage"/>, refusés par la configuration par défaut de <see cref="UsineWeb"/> ; contrat figé à l'octet
/// avec Vitest.
/// </summary>
public sealed class PointsMenageTests(UsineMenage menage, UsineWeb usine) : IClassFixture<UsineMenage>, IClassFixture<UsineWeb>
{
    private const string Zone = "<div id=\"menage\" class=\"mt-3\"></div>";

    [Fact]
    public async Task Permis_l_accueil_rend_la_zone_du_menage()
    {
        using var client = menage.CreateClient();
        var html = await client.GetStringAsync("/", Annulation);
        Assert.Contains(Zone, html);
    }

    [Fact]
    public async Task Permis_toutes_les_fiches_supprimees_puis_liste_vide_et_second_menage_a_zero()
    {
        using var client = menage.CreateClient();
        await Creer(client);
        await Creer(client);
        var avant = (await Appeler(client, HttpMethod.Get, "/api/fiches")).Corps.GetArrayLength();

        using (var reponse = await client.DeleteAsync("/api/fiches", Annulation))
        {
            Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
            Assert.Equal("application/json", reponse.Content.Headers.ContentType?.MediaType);
            Assert.Equal($"{{\"supprimees\":{avant}}}", await reponse.Content.ReadAsStringAsync(Annulation));
        }

        Assert.True(avant >= 2);
        Assert.Equal(0, (await Appeler(client, HttpMethod.Get, "/api/fiches")).Corps.GetArrayLength());
        var (statut, corps) = await Appeler(client, HttpMethod.Delete, "/api/fiches");
        Assert.Equal((HttpStatusCode.OK, 0), (statut, corps.GetProperty("supprimees").GetInt32()));
    }

    [Fact]
    public async Task Non_permis_l_accueil_sans_zone_du_menage()
    {
        using var client = usine.CreateClient();
        var html = await client.GetStringAsync("/", Annulation);
        Assert.DoesNotContain("id=\"menage\"", html);
        Assert.Contains("id=\"nouvelle-fiche\"", html);
    }

    [Fact]
    public async Task Non_permis_la_route_refuse_422_et_les_fiches_restent()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);

        Refus(HttpStatusCode.UnprocessableEntity, "menage.indisponible", await Appeler(client, HttpMethod.Delete, "/api/fiches"));
        Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}")).Statut);
    }

    [Fact]
    public void Menage_de_reference_serialise_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(FicheVueTests.CheminReference("menage-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(MenageVue.De(3), ContratJson.Options));
}
