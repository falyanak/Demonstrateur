using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Droits à travers l'API (lot AC2, DEB-Q435), en contournant la page : garde MÉCANIQUE sur la table des routes, toute
/// route qui écrit une fiche existante refuse celle d'une autre personne (une route ajoutée sans droit échoue ici).
/// </summary>
public sealed class DroitsApiTests(UsineWeb usine) : IClassFixture<UsineWeb>
{
    private const string AutreLogin = @"ESSAI\autre.personne";

    /// <summary>Corps accepté par toutes les routes : chacune y lit ce qui la concerne.</summary>
    private static readonly object Corps = new
    {
        message = "Bonjour",
        valeur = "détournée",
        categorie = "materiel",
        confirme = true,
        decision = "Valider",
        version = 1,
    };

    private async Task<Guid> Placer(string? login)
    {
        var fiche = Fiche.Creer(Guid.NewGuid(), new EnTete("Camille Martin", "Bureau 1A", "Dominique Bernard", UsineWeb.Maintenant) { CreePar = login });
        await usine.Services.GetRequiredService<IDepotFiches>().Creer(fiche, null, Annulation);
        return fiche.Id;
    }

    private static HttpContent Contenu(string modele)
    {
        if (!modele.EndsWith("/documents", StringComparison.Ordinal))
        {
            return JsonContent.Create(Corps);
        }

        var envoi = new MultipartFormDataContent();
        envoi.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("Un besoin.")), "documents", "besoin.txt");
        return envoi;
    }

    [Fact]
    public async Task Toute_ecriture_de_la_fiche_d_une_autre_personne_403_rien_d_ecrit()
    {
        using var client = usine.CreateClient();
        var depot = usine.Services.GetRequiredService<IDepotFiches>();
        var id = await Placer(AutreLogin);
        var avant = await depot.LireVersionnee(id, Annulation);
        var ecritures = usine.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(route => route.RoutePattern.RawText!.Contains("{id", StringComparison.Ordinal))
            .SelectMany(route => (route.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? []).Select(methode => (Methode: methode, Modele: route.RoutePattern.RawText!)))
            .Where(route => route.Methode is not ("GET" or "HEAD"))
            .ToArray();

        foreach (var (methode, modele) in ecritures)
        {
            using var requete = new HttpRequestMessage(
                new HttpMethod(methode),
                "/" + modele.TrimStart('/').Replace("{id:guid}", id.ToString(), StringComparison.Ordinal).Replace("{rubrique}", "intitule", StringComparison.Ordinal))
            {
                Content = Contenu(modele),
            };
            using var reponse = await client.SendAsync(requete, Annulation);
            var corps = await reponse.Content.ReadAsStringAsync(Annulation);

            Assert.True(reponse.StatusCode == HttpStatusCode.Forbidden, $"{methode} {modele} : {(int)reponse.StatusCode} {corps}");
            Assert.Equal("{\"code\":\"fiche.autreAuteur\",\"message\":\"Cette fiche a été créée par une autre personne : elle est en lecture seule.\"}", corps);
        }

        Assert.True(ecritures.Length >= 9, $"Garde aveugle : {ecritures.Length} écriture(s) lue(s).");
        Assert.Equal(avant, await depot.LireVersionnee(id, Annulation));
        Assert.Empty(await depot.LireHistorique(id, Annulation));
    }

    [Theory]
    [InlineData(AutreLogin, false)]
    [InlineData(@"essai\AGENT.essai", true)]
    [InlineData(null, true)]
    public async Task Consultation_ouverte_a_tous_avec_les_droits_de_la_personne(string? login, bool modifier)
    {
        using var client = usine.CreateClient();
        var id = await Placer(login);

        var (statut, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        var droits = consultation.GetProperty("droits");
        var (ecriture, _) = await Appeler(client, HttpMethod.Put, $"/api/fiches/{id}/champs/intitule", new { valeur = "Titre" });

        Assert.Equal(HttpStatusCode.OK, statut);
        Assert.Equal((modifier, login), (droits.GetProperty("modifier").GetBoolean(), droits.GetProperty("creePar").GetString()));
        Assert.Equal(modifier ? HttpStatusCode.OK : HttpStatusCode.Forbidden, ecriture);
    }

    /// <summary>L'agent fictif de l'en-tête n'autorise rien : seule compte l'identité reconnue.</summary>
    [Fact]
    public async Task L_en_tete_X_Agent_ne_donne_aucun_droit()
    {
        using var client = usine.CreateClient();
        var id = await Placer(AutreLogin);
        Refus(HttpStatusCode.Forbidden, "fiche.autreAuteur", await Appeler(client, HttpMethod.Put, $"/api/fiches/{id}/champs/intitule", new { valeur = "x" }, "camille.martin"));
    }
}
