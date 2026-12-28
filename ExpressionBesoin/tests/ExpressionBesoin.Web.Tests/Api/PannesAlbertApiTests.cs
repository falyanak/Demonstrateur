using System.Net;
using System.Text.Json;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Pannes d'Albert rendues par l'API (lot K5, DEB-Q327, DEB-Q331, DEB-Q332) sur un faux Albert : 503 avec un code par
/// classe, délai ou instant de remise à zéro, message choisi par le serveur ; tour non écrit, brouillon intact (comportement
/// figé ici) ; corps du quota du jour figé à l'octet par <c>panne-quota-reference.json</c> (partagé avec Vitest).
/// </summary>
public sealed class PannesAlbertApiTests
{
    /// <summary>
    /// 429 du jour à 09:00 UTC le 21/11/2026, remise dans 15 h : le 22/11 à 00:00 UTC, 01:00 à Paris (heure d'hiver).
    /// </summary>
    private static HttpResponseMessage QuotaDuJour(HttpRequestMessage _) =>
        UsineAlbertSimulee.Reponse(
            HttpStatusCode.TooManyRequests,
            "{\"detail\":\"500 requests per day exceeded (remaining: 0).\"}",
            null,
            ("x-ratelimit-limit-requests", "500"),
            ("x-ratelimit-remaining-requests", "0"),
            ("x-ratelimit-reset-requests", "15h0m0s"));

    /// <summary>Envoie un message sur un brouillon neuf ; rend la réponse brute et l'historique relu ensuite.</summary>
    private static async Task<(HttpStatusCode Statut, string Corps, int Historique)> Envoyer(UsineAlbertSimulee usine)
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);
        using var reponse = await client.PostAsync(
            $"/api/fiches/{id}/messages",
            System.Net.Http.Json.JsonContent.Create(new { message = Demande }),
            Annulation);
        var corps = await reponse.Content.ReadAsStringAsync(Annulation);
        var (_, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        return (reponse.StatusCode, corps, consultation.GetProperty("historique").GetArrayLength());
    }

    private static (string?, string?, JsonValueKind, JsonValueKind) Champs(string corps)
    {
        using var document = JsonDocument.Parse(corps);
        var racine = document.RootElement;
        return (
            racine.GetProperty("code").GetString(),
            racine.GetProperty("message").GetString(),
            racine.GetProperty("delaiSecondes").ValueKind,
            racine.GetProperty("remiseAZero").ValueKind);
    }

    [Fact]
    public async Task Quota_du_jour_503_heure_de_paris_tour_non_ecrit_a_l_octet()
    {
        using var usine = new UsineAlbertSimulee(QuotaDuJour);

        var (statut, corps, historique) = await Envoyer(usine);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, statut);
        Assert.Equal(File.ReadAllText(FicheVueTests.CheminReference("panne-quota-reference.json")), corps);
        Assert.Equal(0, historique);
        // Classement puis assistant, chacun UNE fois : aucun nouvel essai sur le quota du jour.
        Assert.Equal(new[] { "/v1/chat/completions", "/v1/chat/completions" }, usine.Chemins.ToArray());
    }

    [Fact]
    public async Task Modele_sature_503_delai_en_secondes()
    {
        using var usine = new UsineAlbertSimulee(_ =>
            UsineAlbertSimulee.Reponse(HttpStatusCode.ServiceUnavailable, "{\"detail\":\"Model is too busy\"}", TimeSpan.FromSeconds(20)));

        var (statut, corps, historique) = await Envoyer(usine);

        Assert.Equal((HttpStatusCode.ServiceUnavailable, 0), (statut, historique));
        Assert.Equal(
            "{\"code\":\"panne.saturation\",\"message\":\"Le modèle d'Albert est saturé ; réessayer dans 20 s.\",\"delaiSecondes\":20,\"remiseAZero\":null}",
            corps);
    }

    [Fact]
    public async Task Albert_injoignable_503_panne_reseau()
    {
        using var usine = new UsineAlbertSimulee(_ => throw new HttpRequestException("Aucun hôte connu (essai)."));

        var (statut, corps, historique) = await Envoyer(usine);

        Assert.Equal((HttpStatusCode.ServiceUnavailable, 0), (statut, historique));
        Assert.Equal(
            ("panne.reseau", "Albert est injoignable (réseau ou proxy) ; réessayer.", JsonValueKind.Null, JsonValueKind.Null),
            Champs(corps));
    }

    /// <summary>Statut non classé : <c>panne.technique</c> inchangé, mêmes quatre champs que toute panne.</summary>
    [Fact]
    public async Task Requete_refusee_par_albert_panne_technique_inchangee()
    {
        using var usine = new UsineAlbertSimulee(_ => UsineAlbertSimulee.Reponse(HttpStatusCode.BadRequest, "{\"detail\":\"erreur\"}"));

        var (statut, corps, historique) = await Envoyer(usine);

        Assert.Equal((HttpStatusCode.ServiceUnavailable, 0), (statut, historique));
        Assert.Equal(
            "{\"code\":\"panne.technique\",\"message\":\"Service momentanément indisponible ; réessayer.\",\"delaiSecondes\":null,\"remiseAZero\":null}",
            corps);
    }

    /// <summary>
    /// Albert en panne (DEB-A41, DEB-Q449) : cas relevé au poste le 28/12/2026, 502 de la façade avec la page d'erreur de
    /// nginx, 150 caractères ; tour non écrit, classement puis assistant appelés UNE fois chacun.
    /// </summary>
    [Fact]
    public async Task Albert_en_panne_503_panne_fournisseur_tour_non_ecrit()
    {
        const string Page = "<html>\r\n<head><title>502 Bad Gateway</title></head>\r\n<body>\r\n<center><h1>502 Bad Gateway</h1></center>\r\n"
            + "<hr><center>nginx</center>\r\n</body>\r\n</html>\r\n";
        Assert.Equal(150, Page.Length);
        using var usine = new UsineAlbertSimulee(_ => UsineAlbertSimulee.Reponse(HttpStatusCode.BadGateway, Page));

        var (statut, corps, historique) = await Envoyer(usine);

        Assert.Equal((HttpStatusCode.ServiceUnavailable, 0), (statut, historique));
        Assert.Equal(
            "{\"code\":\"panne.fournisseur\",\"message\":\"Albert est en panne ; votre message est conservé, réessayez plus tard.\",\"delaiSecondes\":null,\"remiseAZero\":null}",
            corps);
        Assert.Equal(new[] { "/v1/chat/completions", "/v1/chat/completions" }, usine.Chemins.ToArray());
    }

    /// <summary>La dictée passe par le même maillon : son quota épuisé est rendu de même.</summary>
    [Fact]
    public async Task Dictee_quota_du_jour_503()
    {
        using var usine = new UsineAlbertSimulee(QuotaDuJour);
        using var client = usine.CreateClient();
        using var contenu = new ByteArrayContent(Convert.FromHexString(PointsDicteeTests.ReferenceHex));

        using var reponse = await client.PostAsync("/api/dictee", contenu, Annulation);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, reponse.StatusCode);
        Assert.Equal(
            ("panne.quota", "Quota du jour d'Albert épuisé ; il sera rétabli vers 01:00 (heure de Paris).", JsonValueKind.Null, JsonValueKind.String),
            Champs(await reponse.Content.ReadAsStringAsync(Annulation)));
        Assert.Equal(new[] { "/v1/audio/transcriptions" }, usine.Chemins.ToArray());
    }
}
