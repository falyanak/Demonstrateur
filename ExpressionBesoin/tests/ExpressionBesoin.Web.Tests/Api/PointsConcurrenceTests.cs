using System.Net;
using System.Text.Json;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Version de la fiche à travers l'API (lot CE1, DEB-Q424) : rendue par chaque réponse, renvoyée par la page pour soumettre,
/// décider, reprendre ; dépassée → 409 <c>fiche.modifiee</c> ; absente → 422 <c>version.absente</c> (lot CE2) ; rien d'écrit.
/// </summary>
public sealed class PointsConcurrenceTests(UsineWeb usine) : IClassFixture<UsineWeb>
{
    private static long Version(JsonElement fiche) => fiche.GetProperty("version").GetInt64();

    [Fact]
    public async Task Version_rendue_a_chaque_ecriture_et_depassee_409_sans_rien_ecrire()
    {
        using var client = usine.CreateClient();
        var (_, fiche) = await Appeler(client, HttpMethod.Post, "/api/fiches", agent: "camille.martin");
        Assert.Equal(1L, Version(fiche));
        var url = "/api/fiches/" + fiche.GetProperty("id").GetString();
        foreach (var definition in Catalogue.Toutes.Where(definition => definition.Obligatoire))
        {
            (_, fiche) = await Appeler(client, HttpMethod.Put, $"{url}/champs/{definition.Code}", new { valeur = "v" });
        }

        var affichee = Version(fiche);
        Assert.Equal(1L + Catalogue.Toutes.Count(definition => definition.Obligatoire), affichee);
        var (_, tour) = await Appeler(client, HttpMethod.Post, $"{url}/messages", new { message = "Merci" });
        Assert.Equal(affichee + 1, Version(tour.GetProperty("fiche")));
        foreach (var rubrique in tour.GetProperty("fiche").GetProperty("rubriques").EnumerateArray().Where(rubrique => rubrique.GetProperty("proposition").ValueKind == JsonValueKind.Object))
        {
            await Appeler(client, HttpMethod.Post, $"{url}/propositions/{rubrique.GetProperty("code").GetString()}/rejeter");
        }

        var (_, consultation) = await Appeler(client, HttpMethod.Get, url);
        var courante = Version(consultation.GetProperty("fiche"));

        Refus(HttpStatusCode.Conflict, "fiche.modifiee", await Appeler(client, HttpMethod.Post, $"{url}/soumettre", new { confirme = true, version = affichee }));
        var (statut, soumise) = await Appeler(client, HttpMethod.Post, $"{url}/soumettre", new { confirme = true, version = courante });
        Assert.Equal((HttpStatusCode.OK, "Soumise", courante + 1), (statut, soumise.GetProperty("statut").GetString(), Version(soumise)));

        Refus(HttpStatusCode.Conflict, "fiche.modifiee", await Appeler(client, HttpMethod.Post, $"{url}/decision", new { decision = "Valider", version = courante }));
        (_, fiche) = await Appeler(client, HttpMethod.Post, $"{url}/decision", new { decision = "DemanderComplements", commentaire = "Préciser", version = courante + 1 });
        Assert.Equal("ACompleter", fiche.GetProperty("statut").GetString());

        Refus(HttpStatusCode.Conflict, "fiche.modifiee", await Appeler(client, HttpMethod.Post, $"{url}/reprendre", new { version = courante }));
        (statut, fiche) = await Appeler(client, HttpMethod.Post, $"{url}/reprendre", new { version = Version(fiche) });
        Assert.Equal((HttpStatusCode.OK, "Brouillon"), (statut, fiche.GetProperty("statut").GetString()));
    }

    [Fact]
    public async Task Version_absente_422_sur_les_trois_actions_qui_engagent()
    {
        using var client = usine.CreateClient();
        var url = "/api/fiches/" + await Creer(client);

        Refus(HttpStatusCode.UnprocessableEntity, "version.absente", await Appeler(client, HttpMethod.Post, $"{url}/soumettre", new { confirme = true }));
        Refus(HttpStatusCode.UnprocessableEntity, "version.absente", await Appeler(client, HttpMethod.Post, $"{url}/decision", new { decision = "Valider" }));
        Refus(HttpStatusCode.UnprocessableEntity, "version.absente", await Appeler(client, HttpMethod.Post, $"{url}/reprendre"));
        Refus(HttpStatusCode.UnprocessableEntity, "version.absente", await Appeler(client, HttpMethod.Post, $"{url}/reprendre", new { }));
        Assert.Equal(1L, await VersionDe(client, url));
    }
}
