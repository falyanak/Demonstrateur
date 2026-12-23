using System.Net;
using System.Text.Json;
using ExpressionBesoin.Domain.Fiches;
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
    private const string Zone = "<div id=\"menage\" class=\"mt-3\" data-depot=\"non\"></div>";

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

    // --- Cas de sonde (lot E3b, DEB-Q179, DEB-Q180) ---

    /// <summary>
    /// Fiche menée jusqu'à la validation par l'API : la demande, une réponse de l'agent (E3c : sans elle, la projection
    /// des réponses n'était jamais exercée), les rubriques obligatoires, propositions rejetées.
    /// </summary>
    internal static async Task<string> Valider(HttpClient client, string message, string reponse)
    {
        var id = await Creer(client);
        var url = $"/api/fiches/{id}";
        Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Post, $"{url}/messages", new { message })).Statut);
        Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Post, $"{url}/messages", new { message = reponse })).Statut);
        foreach (var definition in Catalogue.Toutes.Where(definition => definition.Obligatoire))
        {
            Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Put, $"{url}/champs/{definition.Code}", new { valeur = "Valeur de " + definition.Code })).Statut);
        }

        var (_, fiche) = await Appeler(client, HttpMethod.Get, url);
        foreach (var rubrique in fiche.GetProperty("fiche").GetProperty("rubriques").EnumerateArray())
        {
            if (rubrique.GetProperty("proposition").ValueKind != JsonValueKind.Null)
            {
                await Appeler(client, HttpMethod.Post, $"{url}/propositions/{rubrique.GetProperty("code").GetString()}/rejeter");
            }
        }

        Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Post, $"{url}/soumettre", new { confirme = true, version = await VersionDe(client, url) })).Statut);
        Assert.Equal(HttpStatusCode.OK, (await Appeler(client, HttpMethod.Post, $"{url}/decision", new { decision = "Valider", version = await VersionDe(client, url) })).Statut);
        return id;
    }

    [Fact]
    public async Task Permis_export_des_seules_fiches_validees_en_fichier_json_indente_date_a_Paris()
    {
        using var client = menage.CreateClient();
        const string TexteReponse = "Les contrôles sont notés dans un tableur partagé.";
        var validee = await Valider(client, Demande, TexteReponse);
        var brouillon = await Creer(client);

        using var export = await client.GetAsync("/api/fiches/cas", Annulation);
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        Assert.Equal("application/json", export.Content.Headers.ContentType?.MediaType);
        Assert.Equal("cas-sonde-20261121.json", export.Content.Headers.ContentDisposition?.FileName);
        var texte = await export.Content.ReadAsStringAsync(Annulation);
        Assert.StartsWith("{\n  \"version\": 1,\n  \"cas\": [", texte.ReplaceLineEndings("\n"));

        var racine = JsonDocument.Parse(texte).RootElement;
        var cas = racine.GetProperty("cas").EnumerateArray().ToArray();
        Assert.DoesNotContain(cas, un => un.GetProperty("fiche").GetProperty("id").GetString() == brouillon);
        Assert.All(cas, un => Assert.Equal("Validee", un.GetProperty("fiche").GetProperty("statut").GetString()));
        var le = Assert.Single(cas, un => un.GetProperty("fiche").GetProperty("id").GetString() == validee);
        Assert.Equal(
            new[] { "numero", "demandeInitiale", "reponses", "dialogue", "fiche", "etiquettes" },
            le.EnumerateObject().Select(propriete => propriete.Name).ToArray());
        Assert.Equal(Demande, le.GetProperty("demandeInitiale").GetString());
        Assert.Equal(le.GetProperty("fiche").GetProperty("numero").GetString(), le.GetProperty("numero").GetString());
        var dialogue = le.GetProperty("dialogue").EnumerateArray().ToArray();
        Assert.Equal(4, dialogue.Length);
        Assert.Equal(("Agent", Demande, "IA"), (dialogue[0].GetProperty("auteur").GetString(), dialogue[0].GetProperty("texte").GetString(), dialogue[1].GetProperty("auteur").GetString()));
        var projetee = Assert.Single(le.GetProperty("reponses").EnumerateArray());
        Assert.Equal(
            new[] { "rubrique", "texte" },
            projetee.EnumerateObject().Select(propriete => propriete.Name).ToArray());
        Assert.Equal(TexteReponse, projetee.GetProperty("texte").GetString());
        Assert.Equal("{\"nature\":null,\"horsPerimetre\":null}", JsonSerializer.Serialize(le.GetProperty("etiquettes")));
    }

    [Fact]
    public async Task Non_permis_l_export_refuse_422()
    {
        using var client = usine.CreateClient();
        Refus(HttpStatusCode.UnprocessableEntity, "menage.indisponible", await Appeler(client, HttpMethod.Get, "/api/fiches/cas"));
    }

    /// <summary>Jour du nom de fichier vu à Paris (réplique Python, zoneinfo) : heure d'hiver, d'été, passage d'année.</summary>
    [Theory]
    [InlineData("2026-11-21T09:00:00+00:00", "cas-sonde-20261121.json")]
    [InlineData("2026-11-21T23:30:00+00:00", "cas-sonde-20261122.json")]
    [InlineData("2026-06-30T22:30:00+00:00", "cas-sonde-20260701.json")]
    [InlineData("2026-06-30T21:59:00+00:00", "cas-sonde-20260630.json")]
    [InlineData("2026-12-31T23:30:00+00:00", "cas-sonde-20270101.json")]
    public void Nom_du_fichier_des_cas_date_du_jour_a_Paris(string instant, string attendu) =>
        Assert.Equal(attendu, ExportCasVue.NomFichier(DateTimeOffset.Parse(instant, System.Globalization.CultureInfo.InvariantCulture), TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris")));

    [Fact]
    public void Menage_de_reference_serialise_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(FicheVueTests.CheminReference("menage-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(MenageVue.De(3), ContratJson.Options));
}
