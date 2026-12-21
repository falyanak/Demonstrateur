using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Web.Api;
using Microsoft.Extensions.DependencyInjection;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Lot PJ2 : <c>POST api/fiches/{id}/documents</c> et <c>GET api/documents/limites</c> par l'hôte de test (IA et
/// classement scénarisés) : envoi accepté (mention dans l'historique, métadonnées au contrat), refus 413, 415, 422 avec
/// fiche intacte, 404, 401 sans identité, panne 503 sans écriture (DEB-Q370, DEB-Q391, DEB-Q396, DEB-Q397, DEB-Q399).
/// Limites lues dans les services de l'hôte, jamais supposées (règles §6). L'envoi sans taille annoncée est testé sans
/// hôte (<c>EnvoiDocumentsTests</c>) : le client de l'hôte de test annonce la taille d'un flux même non déplaçable (PJ2b).
/// </summary>
public sealed class PointsDocumentsTests(UsineWeb usine, UsineAnonyme anonyme, UsinePanne panne)
    : IClassFixture<UsineWeb>, IClassFixture<UsineAnonyme>, IClassFixture<UsinePanne>
{
    private const string TexteBesoin = "Imprimante du 2e étage\nElle bourre souvent";

    private static HttpContent Multipart(byte[] corps)
    {
        var contenu = new ByteArrayContent(corps);
        contenu.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data; boundary=----limite7MA4YWxk");
        return contenu;
    }

    private static HttpContent Fichiers(params (string Nom, string Texte)[] fichiers) =>
        Multipart(EnvoiDocumentsTests.Corps(fichiers.Select(fichier => EnvoiDocumentsTests.Fichier(fichier.Nom, fichier.Texte))));

    private static async Task<(HttpStatusCode Statut, JsonElement Corps)> Envoyer(HttpClient client, string id, HttpContent contenu)
    {
        using (contenu)
        {
            using var reponse = await client.PostAsync($"/api/fiches/{id}/documents", contenu, Annulation);
            var texte = await reponse.Content.ReadAsStringAsync(Annulation);
            using var document = JsonDocument.Parse(texte.Length == 0 ? "null" : texte);
            return (reponse.StatusCode, document.RootElement.Clone());
        }
    }

    private static async Task FicheIntacte(HttpClient client, string id)
    {
        var (statut, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        Assert.Equal(HttpStatusCode.OK, statut);
        Assert.Equal(0, consultation.GetProperty("historique").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, consultation.GetProperty("fiche").GetProperty("documents").ValueKind);
    }

    [Fact]
    public async Task Envoi_accepte_tour_au_contrat_mention_dans_l_historique_metadonnees_sur_la_fiche()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);

        var (statut, tour) = await Envoyer(client, id, Fichiers(("besoin.txt", TexteBesoin)));

        Assert.Equal(HttpStatusCode.OK, statut);
        Assert.False(tour.GetProperty("horsPerimetre").GetBoolean());
        Assert.Equal(
            """[{"nom":"besoin.txt","format":"txt","octets":43,"caracteres":42}]""",
            tour.GetProperty("fiche").GetProperty("documents").GetRawText());
        var (_, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        var historique = consultation.GetProperty("historique");
        Assert.Equal(2, historique.GetArrayLength());
        Assert.Equal("Document joint : besoin.txt (42 caractères)", historique[0].GetProperty("texte").GetString());
        Assert.DoesNotContain("bourre", consultation.GetRawText(), StringComparison.Ordinal);
        Assert.Equal(1, consultation.GetProperty("fiche").GetProperty("documents").GetArrayLength());
    }

    [Fact]
    public async Task Deuxieme_envoi_refuse_fiche_deja_dialoguee()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);
        Assert.Equal(HttpStatusCode.OK, (await Envoyer(client, id, Fichiers(("a.txt", "Premier envoi")))).Statut);

        Refus(HttpStatusCode.UnprocessableEntity, "document.ficheDialoguee", await Envoyer(client, id, Fichiers(("b.txt", "Second envoi"))));
    }

    [Fact]
    public async Task Fiche_deja_dialoguee_par_un_message_422()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);
        Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Post, $"/api/fiches/{id}/messages", new { message = Demande })).Statut);

        Refus(HttpStatusCode.UnprocessableEntity, "document.ficheDialoguee", await Envoyer(client, id, Fichiers(("a.txt", "Texte"))));
    }

    [Fact]
    public async Task Envoi_annonce_au_dela_du_plafond_413_avant_lecture()
    {
        var limites = usine.Services.GetRequiredService<LimitesDocuments>();
        using var client = usine.CreateClient();
        var id = await Creer(client);

        var reponse = await Envoyer(client, id, Multipart(new byte[limites.OctetsMaxEnvoi + 1]));

        Refus(HttpStatusCode.RequestEntityTooLarge, "document.envoiTropLourd", reponse);
        Assert.Contains("refusé avant lecture", reponse.Corps.GetProperty("message").GetString(), StringComparison.Ordinal);
        await FicheIntacte(client, id);
    }

    [Fact]
    public async Task Pdf_refuse_415_fiche_intacte()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);

        Refus(HttpStatusCode.UnsupportedMediaType, "document.formatNonReconnu", await Envoyer(client, id, Fichiers(("note.txt", "%PDF-1.7 corps"))));
        await FicheIntacte(client, id);
    }

    [Fact]
    public async Task Envoi_invalide_ou_vide_422_fiche_intacte()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);
        var json = new StringContent("{}", Encoding.UTF8, "application/json");

        Refus(HttpStatusCode.UnprocessableEntity, "document.envoiInvalide", await Envoyer(client, id, json));
        Refus(HttpStatusCode.UnprocessableEntity, "document.aucunFichier", await Envoyer(client, id, Fichiers()));
        Refus(HttpStatusCode.UnprocessableEntity, "document.tropLong", await Envoyer(client, id, Fichiers(("long.txt", new string('a', 6001)))));
        await FicheIntacte(client, id);
    }

    [Fact]
    public async Task Fiche_inconnue_404()
    {
        using var client = usine.CreateClient();

        Refus(HttpStatusCode.NotFound, "fiche.introuvable", await Envoyer(client, "6f1c2b3a-0000-4000-8000-0000000000ff", Fichiers(("a.txt", "Texte"))));
    }

    [Fact]
    public async Task Sans_identite_401()
    {
        using var client = anonyme.CreateClient();
        using var contenu = Fichiers(("a.txt", "Texte"));

        using var reponse = await client.PostAsync("/api/fiches/6f1c2b3a-0000-4000-8000-0000000000ff/documents", contenu, Annulation);

        Assert.Equal(HttpStatusCode.Unauthorized, reponse.StatusCode);
    }

    [Fact]
    public async Task Panne_de_l_IA_503_rien_d_ecrit()
    {
        using var client = panne.CreateClient();
        var id = await Creer(client);

        var (statut, corps) = await Envoyer(client, id, Fichiers(("besoin.txt", TexteBesoin)));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, statut);
        Assert.Equal("panne.technique", corps.GetProperty("code").GetString());
        await FicheIntacte(client, id);
    }

    [Fact]
    public async Task Limites_rendues_au_contrat_depuis_les_reglages()
    {
        var limites = usine.Services.GetRequiredService<LimitesDocuments>();
        using var client = usine.CreateClient();

        using var reponse = await client.GetAsync("/api/documents/limites", Annulation);

        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
        Assert.Equal(
            JsonSerializer.Serialize(LimitesDocumentsVue.De(limites), ContratJson.Options),
            await reponse.Content.ReadAsStringAsync(Annulation));
    }
}
