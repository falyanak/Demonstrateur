using System.Net;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Lot HY13 (DEB-Q453) : de la configuration à la liste, par l'API et la vraie base. Le modèle du profil est enregistré avec la
/// réponse de l'IA réelle (faux Albert) ; l'IA scénarisée n'en laisse aucun.
/// </summary>
public sealed class ModeleListeApiTests
{
    /// <summary>Réponse au format de l'assistant : illisible pour le classifieur, qui passe en mode dégradé (DEB-Q199).</summary>
    private const string Completion =
        "{\"id\":\"c\",\"object\":\"chat.completion\",\"created\":1,\"model\":\"nom-annonce\",\"choices\":[{\"index\":0,\"finish_reason\":\"stop\","
        + "\"message\":{\"role\":\"assistant\",\"content\":\"{\\\"message\\\":\\\"Noté.\\\"}\"}}],\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1,\"total_tokens\":2}}";

    private static async Task<string[]> ModelesApresUnTour(UsineWeb usine)
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);
        var (statut, _) = await Appeler(client, HttpMethod.Post, $"/api/fiches/{id}/messages", new { message = Demande });
        Assert.Equal(HttpStatusCode.OK, statut);
        var (_, liste) = await Appeler(client, HttpMethod.Get, "/api/fiches");
        return [.. Assert.Single(liste.EnumerateArray()).GetProperty("modeles").EnumerateArray().Select(modele => modele.GetString()!)];
    }

    [Fact]
    public async Task IA_reelle_modele_configure_jamais_celui_que_la_reponse_annonce()
    {
        using var usine = new UsineAlbertSimulee(_ => UsineAlbertSimulee.Reponse(HttpStatusCode.OK, Completion));

        Assert.Equal(new[] { "modele-essai" }, await ModelesApresUnTour(usine));
    }

    [Fact]
    public async Task IA_scenarisee_aucun_modele()
    {
        using var usine = new UsineWeb();

        Assert.Empty(await ModelesApresUnTour(usine));
    }
}
