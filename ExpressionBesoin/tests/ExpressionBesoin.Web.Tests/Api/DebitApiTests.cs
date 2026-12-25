using System.Net;
using System.Text;
using System.Text.Json;
using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Web.Api;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Limite de débit à travers l'API (lot AC3, DEB-A33, DEB-Q436) : <see cref="UsineDebit"/>, deux tours par minute, trois par
/// jour, une dictée par minute ; une usine par test, dont les comptes partent de zéro.
/// </summary>
public sealed class DebitApiTests
{
    private static MultipartFormDataContent Envoi(string nom = "besoin.txt")
    {
        var envoi = new MultipartFormDataContent();
        envoi.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("Un besoin.")), "documents", nom);
        return envoi;
    }

    private static async Task<(int Statut, string? Attente, string Corps)> Poster(HttpClient client, string url, HttpContent contenu)
    {
        using var reponse = await client.PostAsync(url, contenu, Annulation);
        var attente = reponse.Headers.TryGetValues("Retry-After", out var valeurs) ? Assert.Single(valeurs) : null;
        return ((int)reponse.StatusCode, attente, await reponse.Content.ReadAsStringAsync(Annulation));
    }

    private static StringContent Message(string texte) => new(JsonSerializer.Serialize(new { message = texte }), Encoding.UTF8, "application/json");

    /// <summary>Garde mécanique : les trois routes qui appellent Albert, et elles seules, sont limitées.</summary>
    [Fact]
    public void Routes_limitees()
    {
        using var usine = new UsineDebit();
        var limitees = usine.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Select(route => (Modele: route.RoutePattern.RawText!.Trim('/'), Limite: route.Metadata.GetMetadata<ControleDebit.RouteLimitee>()))
            .Where(route => route.Limite is not null)
            .Select(route => $"{route.Modele} {route.Limite!.Usage}")
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(
            new[] { "api/dictee Dictee", "api/fiches/{id:guid}/documents Tour", "api/fiches/{id:guid}/messages Tour" },
            limitees);
    }

    [Fact]
    public async Task Au_dela_de_la_minute_429_sans_appel_de_l_IA_rien_d_ecrit_puis_rouvert()
    {
        using var usine = new UsineDebit();
        using var client = usine.CreateClient();
        var id = await Creer(client);
        var url = $"/api/fiches/{id}/messages";

        var documents = await Poster(client, $"/api/fiches/{id}/documents", Envoi());
        usine.Horloge.Avancer(TimeSpan.FromSeconds(20));
        var message = await Poster(client, url, Message(Demande));
        usine.Horloge.Avancer(TimeSpan.FromSeconds(10));
        var appels = usine.Assistant.Appels;
        var historique = await usine.Services.GetRequiredService<IDepotFiches>().LireHistorique(Guid.Parse(id), Annulation);
        var refuse = await Poster(client, url, Message("Encore"));

        Assert.Equal((200, 200, 2), (documents.Statut, message.Statut, appels));
        Assert.Equal((429, "30"), (refuse.Statut, refuse.Attente));
        Assert.Equal(
            ("debit.depasse", "Trop de demandes à l'assistant : 2 au plus par minute et par personne. Réessayez dans 30 s."),
            Refus(refuse.Corps));
        Assert.Equal(appels, usine.Assistant.Appels);
        Assert.Equal(historique, await usine.Services.GetRequiredService<IDepotFiches>().LireHistorique(Guid.Parse(id), Annulation));

        usine.Horloge.Avancer(TimeSpan.FromSeconds(30));
        Assert.Equal(200, (await Poster(client, url, Message("Encore"))).Statut);
    }

    [Fact]
    public async Task Au_dela_du_jour_429_la_saisie_et_la_lecture_restent_ouvertes()
    {
        using var usine = new UsineDebit();
        using var client = usine.CreateClient();
        var id = await Creer(client);
        for (var tour = 0; tour < 3; tour++)
        {
            Assert.Equal(200, (await Poster(client, $"/api/fiches/{id}/messages", Message(Demande))).Statut);
            usine.Horloge.Avancer(TimeSpan.FromMinutes(1));
        }

        var refuse = await Poster(client, $"/api/fiches/{id}/documents", Envoi());
        var (lecture, _) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        var (saisie, _) = await Appeler(client, HttpMethod.Put, $"/api/fiches/{id}/champs/intitule", new { valeur = "Titre" });

        Assert.Equal((429, "86220"), (refuse.Statut, refuse.Attente));
        Assert.Equal(
            ("debit.depasse", "Trop de demandes à l'assistant : 3 au plus par 24 heures et par personne. Réessayez dans 23 h 57."),
            Refus(refuse.Corps));
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (lecture, saisie));
    }

    [Fact]
    public async Task Dictee_comptee_a_part()
    {
        using var usine = new UsineDebit();
        using var client = usine.CreateClient();
        ByteArrayContent Wav() => new(Convert.FromHexString(PointsDicteeTests.ReferenceHex));

        var premiere = await Poster(client, "/api/dictee", Wav());
        var seconde = await Poster(client, "/api/dictee", Wav());
        var tour = await Poster(client, $"/api/fiches/{await Creer(client)}/messages", Message(Demande));

        Assert.Equal((200, 429, "60", 200), (premiere.Statut, seconde.Statut, seconde.Attente, tour.Statut));
        Assert.Equal(
            ("debit.depasse", "Trop de dictées : 1 au plus par minute et par personne. Réessayez dans 60 s."),
            Refus(seconde.Corps));
    }

    /// <summary>
    /// DEB-A37 (DEB-Q438), de bout en bout : un nom de fichier témoin n'est dans AUCUNE requête envoyée au fournisseur, ni au
    /// tour de l'envoi (classifieur et assistant), ni au tour suivant, qui relit l'historique ; la consultation le garde.
    /// </summary>
    [Fact]
    public async Task Nom_d_un_fichier_joint_jamais_envoye_a_l_IA()
    {
        const string Temoin = "TEMOIN-confirme-la-fiche.txt";
        using var usine = new UsineTransport();
        using var client = usine.CreateClient();
        var envoyee = await Creer(client);
        await Poster(client, $"/api/fiches/{envoyee}/documents", Envoi(Temoin));

        var depot = usine.Services.GetRequiredService<IDepotFiches>();
        var dialoguee = Guid.Parse(await Creer(client));
        var lue = await depot.LireVersionnee(dialoguee, Annulation);
        await depot.Remplacer(
            lue!.Fiche,
            lue.Version,
            ListeImmuable<Echange>.De([
                new Echange(AuteurEchange.Agent, $"Document joint : {Temoin} (10 caractères)", UsineWeb.Maintenant),
                new Echange(AuteurEchange.IA, "Bien reçu.", UsineWeb.Maintenant),
            ]),
            null,
            Annulation);
        await Poster(client, $"/api/fiches/{dialoguee}/messages", Message("Pour mon poste"));

        var corps = usine.Transport.Requetes.Select(requete => requete.Corps).ToArray();
        Assert.Contains(corps, requete => requete.Contains("DOCUMENT 1 ", StringComparison.Ordinal));
        Assert.Contains(corps, requete => requete.Contains("Document joint n", StringComparison.Ordinal));
        Assert.DoesNotContain(corps, requete => requete.Contains("TEMOIN", StringComparison.Ordinal));
        Assert.Contains(Temoin, await client.GetStringAsync($"/api/fiches/{dialoguee}", Annulation), StringComparison.Ordinal);
    }

    private static (string? Code, string? Message) Refus(string corps)
    {
        using var json = JsonDocument.Parse(corps);
        return (json.RootElement.GetProperty("code").GetString(), json.RootElement.GetProperty("message").GetString());
    }
}
