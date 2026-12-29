using System.Net;
using ExpressionBesoin.Infrastructure.IA;
using ExpressionBesoin.Web.Api;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Route <c>GET api/quota</c> (lot K5, DEB-Q329, DEB-Q330) : reste du jour lu sur un faux Albert, figé à l'octet par
/// <c>quota-reference.json</c> (partagé avec Vitest) ; au plus une lecture par minute ; panne → « indisponible », jamais
/// une panne de la page ; IA scénarisée → « sansQuota », sans réseau.
/// </summary>
public sealed class PointsQuotaTests
{
    /// <summary>Corps de <c>GET /v1/limits</c> pour le modèle du profil d'essai, valeurs de la sonde K4.</summary>
    private static string Limites(long resteRequetes) =>
        "{\"object\":\"list\",\"data\":[{\"object\":\"model_limits\",\"router_id\":1,\"model\":\"modele-essai\",\"limits\":["
        + "{\"type\":\"rpm\",\"value\":25,\"remaining\":24},{\"type\":\"rpd\",\"value\":500,\"remaining\":" + resteRequetes + "},"
        + "{\"type\":\"tpm\",\"value\":128000,\"remaining\":127994},{\"type\":\"tpd\",\"value\":2460000,\"remaining\":2235695}]}]}";

    private static async Task<(HttpStatusCode Statut, string? Type, byte[] Corps)> Lire(UsineWeb usine)
    {
        using var client = usine.CreateClient();
        using var reponse = await client.GetAsync(PointsQuota.Route, Annulation);
        return (reponse.StatusCode, reponse.Content.Headers.ContentType?.MediaType, await reponse.Content.ReadAsByteArrayAsync(Annulation));
    }

    private static string Texte(byte[] octets) => System.Text.Encoding.UTF8.GetString(octets);

    [Fact]
    public async Task Reste_du_jour_a_l_octet_comme_le_fichier_partage_avec_Vitest()
    {
        using var usine = new UsineAlbertSimulee(_ => UsineAlbertSimulee.Reponse(HttpStatusCode.OK, Limites(328)));

        var (statut, type, corps) = await Lire(usine);

        Assert.Equal((HttpStatusCode.OK, "application/json"), (statut, type));
        Assert.Equal(File.ReadAllBytes(FicheVueTests.CheminReference("quota-reference.json")), corps);
        Assert.Equal(new[] { "/v1/limits" }, usine.Chemins.ToArray());
    }

    [Fact]
    public async Task Au_plus_une_lecture_par_minute()
    {
        using var usine = new UsineAlbertSimulee(_ => UsineAlbertSimulee.Reponse(HttpStatusCode.OK, Limites(328)));

        await Lire(usine);
        await Lire(usine);

        Assert.Single(usine.Chemins);
    }

    [Fact]
    public async Task Alerte_sous_dix_pour_cent()
    {
        using var usine = new UsineAlbertSimulee(_ => UsineAlbertSimulee.Reponse(HttpStatusCode.OK, Limites(49)));

        var (_, _, corps) = await Lire(usine);

        Assert.Equal(
            "{\"etat\":\"ok\",\"requetes\":{\"limite\":500,\"reste\":49},\"tokens\":{\"limite\":2460000,\"reste\":2235695},\"alerte\":true,\"modele\":\"modele-essai\"}",
            Texte(corps));
    }

    [Fact]
    public async Task Limites_en_panne_indisponible_jamais_une_panne_de_la_page()
    {
        using var usine = new UsineAlbertSimulee(_ => UsineAlbertSimulee.Reponse(HttpStatusCode.BadGateway, "<html>Bad Gateway</html>"));

        var (statut, _, corps) = await Lire(usine);

        Assert.Equal(
            (HttpStatusCode.OK, "{\"etat\":\"indisponible\",\"requetes\":null,\"tokens\":null,\"alerte\":false,\"modele\":\"modele-essai\"}"),
            (statut, Texte(corps)));
    }

    [Fact]
    public async Task Ia_scenarisee_sans_quota_sans_reseau()
    {
        using var usine = new UsineWeb();

        var (statut, _, corps) = await Lire(usine);

        Assert.Equal(
            (HttpStatusCode.OK, "{\"etat\":\"sansQuota\",\"requetes\":null,\"tokens\":null,\"alerte\":false,\"modele\":null}"),
            (statut, Texte(corps)));
    }

    /// <summary>État « disponible » sans reste : impossible par construction, rendu « indisponible » plutôt qu'inventé.</summary>
    [Fact]
    public void Disponible_sans_reste_indisponible()
    {
        var vue = QuotaVue.De(new QuotaDuJour(EtatQuota.Disponible, null), "m");

        Assert.Equal((QuotaVue.Indisponible, (AxeQuotaVue?)null, (AxeQuotaVue?)null, false, "m"), (vue.Etat, vue.Requetes, vue.Tokens, vue.Alerte, vue.Modele));
    }

    [Fact]
    public void Etats_et_route() =>
        Assert.Equal(("ok", "indisponible", "sansQuota", "/api/quota"), (QuotaVue.Disponible, QuotaVue.Indisponible, QuotaVue.SansQuota, PointsQuota.Route));
}
