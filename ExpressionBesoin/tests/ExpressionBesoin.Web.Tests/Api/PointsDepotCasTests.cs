using System.Net;
using System.Text.Json;
using ExpressionBesoin.Web.Api;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Dépôt des cas de sonde dans leur dossier (lot E8, DEB-Q185) : route <c>POST api/fiches/cas/depot</c> et attribut
/// <c>data-depot</c> de l'accueil ; dossier temporaire de <see cref="UsineDepotCas"/> ; contrat figé à l'octet avec
/// Vitest. Horloge fixe (<see cref="UsineWeb.Maintenant"/>, 9 h UTC) : 10 h 00 min 00 s à Paris.
/// </summary>
public sealed class PointsDepotCasTests(UsineDepotCas depot, UsineMenage menage, UsineWeb usine)
    : IClassFixture<UsineDepotCas>, IClassFixture<UsineMenage>, IClassFixture<UsineWeb>
{
    private const string Fichier = "cas-sonde-20261121-100000.json";

    [Fact]
    public async Task Depot_offert_l_accueil_le_dit()
    {
        using var client = depot.CreateClient();
        var html = await client.GetStringAsync("/", Annulation);
        Assert.Contains("<div id=\"menage\" class=\"mt-3\" data-depot=\"oui\"></div>", html);
    }

    /// <summary>
    /// Un seul test dépose (l'horloge est fixe, le nom aussi) : fichier horodaté identique à l'octet au téléchargement de
    /// la même base, puis second dépôt dans la même seconde refusé par une panne, sans écraser le premier.
    /// </summary>
    [Fact]
    public async Task Depot_ecrit_le_fichier_horodate_puis_n_ecrase_jamais()
    {
        using var client = depot.CreateClient();
        await PointsMenageTests.Valider(client, Demande, "Les contrôles sont notés dans un tableur partagé.");
        await Creer(client);
        var validees = (await Appeler(client, HttpMethod.Get, "/api/fiches")).Corps.EnumerateArray()
            .Count(resume => resume.GetProperty("statut").GetString() == "Validee");
        var attendu = await client.GetByteArrayAsync("/api/fiches/cas", Annulation);
        Assert.False(Directory.Exists(depot.Dossier));

        using (var reponse = await client.PostAsync("/api/fiches/cas/depot", null, Annulation))
        {
            Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
            Assert.Equal("application/json", reponse.Content.Headers.ContentType?.MediaType);
            Assert.Equal($"{{\"cas\":{validees},\"fichier\":\"{Fichier}\"}}", await reponse.Content.ReadAsStringAsync(Annulation));
        }

        Assert.True(validees >= 1);
        var chemin = Path.Combine(depot.Dossier, Fichier);
        Assert.Equal(attendu, File.ReadAllBytes(chemin));
        Assert.Equal(new[] { chemin }, Directory.GetFiles(depot.Dossier));

        var (statut, corps) = await Appeler(client, HttpMethod.Post, "/api/fiches/cas/depot");
        Assert.Equal((HttpStatusCode.ServiceUnavailable, "panne.technique"), (statut, corps.GetProperty("code").GetString()));
        Assert.Equal(attendu, File.ReadAllBytes(chemin));
    }

    [Fact]
    public async Task Menage_permis_sans_dossier_l_accueil_garde_le_lien_et_la_route_refuse_422()
    {
        using var client = menage.CreateClient();
        Assert.Contains("data-depot=\"non\"", await client.GetStringAsync("/", Annulation));
        Refus(HttpStatusCode.UnprocessableEntity, "cas.depotIndisponible", await Appeler(client, HttpMethod.Post, "/api/fiches/cas/depot"));
    }

    [Fact]
    public async Task Sans_configuration_la_route_refuse_422()
    {
        using var client = usine.CreateClient();
        Refus(HttpStatusCode.UnprocessableEntity, "cas.depotIndisponible", await Appeler(client, HttpMethod.Post, "/api/fiches/cas/depot"));
    }

    /// <summary>Instant du nom vu à Paris, à la seconde (réplique Python, zoneinfo) : hiver, été, passages d'heure et d'année.</summary>
    [Theory]
    [InlineData("2026-11-21T09:00:00+00:00", "cas-sonde-20261121-100000.json")]
    [InlineData("2026-06-30T22:30:05+00:00", "cas-sonde-20260701-003005.json")]
    [InlineData("2026-12-31T23:30:00+00:00", "cas-sonde-20270101-003000.json")]
    [InlineData("2026-03-29T00:59:59+00:00", "cas-sonde-20260329-015959.json")]
    [InlineData("2026-03-29T01:00:00+00:00", "cas-sonde-20260329-030000.json")]
    [InlineData("2026-10-25T00:59:59+00:00", "cas-sonde-20261025-025959.json")]
    [InlineData("2026-10-25T01:00:00+00:00", "cas-sonde-20261025-020000.json")]
    public void Nom_horodate_a_la_seconde_a_Paris(string instant, string attendu) =>
        Assert.Equal(attendu, ExportCasVue.NomFichierHorodate(DateTimeOffset.Parse(instant, System.Globalization.CultureInfo.InvariantCulture), TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris")));

    [Fact]
    public void Depot_de_reference_serialise_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(FicheVueTests.CheminReference("depot-cas-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(DepotCasVue.De(2, Fichier), ContratJson.Options));
}
