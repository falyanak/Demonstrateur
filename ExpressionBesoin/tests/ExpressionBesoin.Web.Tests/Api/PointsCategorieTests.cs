using System.Net;
using System.Text.Json;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Triage de la demande dans le Web (lot T3, DEB-Q209 à DEB-Q213) : classement au premier message par le classifieur
/// scénarisé des tests (« oui », développement : dix rubriques), classement persisté et projeté (dans la liste aussi,
/// lot X1), liste des catégories, choix de la catégorie par l'agent ; refus de la route.
/// </summary>
public sealed class PointsCategorieTests(UsineWeb usine, UsineMenage menage) : IClassFixture<UsineWeb>, IClassFixture<UsineMenage>
{
    private static (string Categorie, string Libelle, bool Nette) Classement(JsonElement fiche)
    {
        var classement = fiche.GetProperty("classement");
        return (classement.GetProperty("categorie").GetString()!, classement.GetProperty("libelle").GetString()!, classement.GetProperty("nette").GetBoolean());
    }

    private static string[] Obligatoires(JsonElement fiche) =>
        fiche.GetProperty("rubriques").EnumerateArray()
            .Where(rubrique => rubrique.GetProperty("obligatoire").GetBoolean())
            .Select(rubrique => rubrique.GetProperty("code").GetString()!)
            .ToArray();

    [Fact]
    public async Task Liste_des_categories_a_l_octet_comme_le_fichier_partage_avec_Vitest()
    {
        using var client = usine.CreateClient();
        using var reponse = await client.GetAsync("/api/categories", Annulation);

        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
        Assert.Equal("application/json", reponse.Content.Headers.ContentType?.MediaType);
        Assert.Equal(
            File.ReadAllBytes(FicheVueTests.CheminReference("categories-reference.json")),
            await reponse.Content.ReadAsByteArrayAsync(Annulation));
    }

    [Fact]
    public async Task Brouillon_cree_sans_classement()
    {
        using var client = usine.CreateClient();
        var (_, fiche) = await Appeler(client, HttpMethod.Post, "/api/fiches", agent: "camille.martin");

        Assert.Equal(JsonValueKind.Null, fiche.GetProperty("classement").ValueKind);
        Assert.Equal(10, fiche.GetProperty("obligatoires").GetInt32());
    }

    /// <summary>Premier message : classé « développement », net, par le classifieur scénarisé ; relu après écriture en base.</summary>
    [Fact]
    public async Task Premier_message_classe_et_classement_persiste()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);

        var (statut, tour) = await Appeler(client, HttpMethod.Post, $"/api/fiches/{id}/messages", new { message = Demande });

        Assert.Equal(HttpStatusCode.OK, statut);
        Assert.Equal(("developpement", "Développement", true), Classement(tour.GetProperty("fiche")));
        Assert.Equal(10, tour.GetProperty("fiche").GetProperty("obligatoires").GetInt32());
        var (_, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        Assert.Equal(("developpement", "Développement", true), Classement(consultation.GetProperty("fiche")));
        var (_, liste) = await Appeler(client, HttpMethod.Get, "/api/fiches");
        var ligne = Assert.Single(liste.EnumerateArray(), resume => resume.GetProperty("id").GetString() == id);
        Assert.Equal(("developpement", "Développement", true), Classement(ligne));
    }

    /// <summary>
    /// Choix de l'agent : classement net, rubriques obligatoires et compteurs selon la grille (« matériel » : huit
    /// rubriques), casse du code ignorée ; relu après écriture en base.
    /// </summary>
    [Theory]
    [InlineData("materiel")]
    [InlineData("MATERIEL")]
    public async Task Categorie_choisie_par_l_agent_rubriques_selon_la_grille(string code)
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);

        var (statut, fiche) = await Appeler(client, HttpMethod.Put, $"/api/fiches/{id}/categorie", new { categorie = code });

        Assert.Equal(HttpStatusCode.OK, statut);
        Assert.Equal(("materiel", "Matériel numérique", true), Classement(fiche));
        Assert.Equal((8, 0, false), (fiche.GetProperty("obligatoires").GetInt32(), fiche.GetProperty("remplies").GetInt32(), fiche.GetProperty("complete").GetBoolean()));
        Assert.Equal(
            new[] { "application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "utilisateursConcernes", "processusMetier" },
            Obligatoires(fiche));
        var (_, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        Assert.Equal(("materiel", "Matériel numérique", true), Classement(consultation.GetProperty("fiche")));
    }

    [Theory]
    [InlineData("inconnue")]
    [InlineData("aucune")]
    [InlineData(null)]
    public async Task Categorie_inconnue_refusee_422(string? code)
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);

        Refus(HttpStatusCode.UnprocessableEntity, "categorie.inconnue", await Appeler(client, HttpMethod.Put, $"/api/fiches/{id}/categorie", new { categorie = code }));
        var (_, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        Assert.Equal(JsonValueKind.Null, consultation.GetProperty("fiche").GetProperty("classement").ValueKind);
    }

    [Fact]
    public async Task Fiche_inconnue_refusee_404()
    {
        using var client = usine.CreateClient();
        Refus(
            HttpStatusCode.NotFound,
            "fiche.introuvable",
            await Appeler(client, HttpMethod.Put, $"/api/fiches/{Guid.NewGuid()}/categorie", new { categorie = "materiel" }));
    }

    [Fact]
    public async Task Fiche_validee_non_modifiable_refusee_422()
    {
        using var client = usine.CreateClient();
        var id = await PointsMenageTests.Valider(client, Demande, "Les contrôles sont notés dans un tableur partagé.");

        Refus(HttpStatusCode.UnprocessableEntity, "fiche.nonModifiable", await Appeler(client, HttpMethod.Put, $"/api/fiches/{id}/categorie", new { categorie = "materiel" }));
    }

    /// <summary>Les cas de sonde exportés portent le classement de leur fiche (lot T3).</summary>
    [Fact]
    public async Task Export_des_cas_avec_le_classement()
    {
        using var client = menage.CreateClient();
        var id = await PointsMenageTests.Valider(client, Demande, "Les contrôles sont notés dans un tableur partagé.");

        using var export = await client.GetAsync("/api/fiches/cas", Annulation);
        var racine = JsonDocument.Parse(await export.Content.ReadAsStringAsync(Annulation)).RootElement;
        var cas = Assert.Single(racine.GetProperty("cas").EnumerateArray(), un => un.GetProperty("fiche").GetProperty("id").GetString() == id);
        Assert.Equal(("developpement", "Développement", true), Classement(cas.GetProperty("fiche")));
    }
}

/// <summary>
/// Classement en panne, de bout en bout par l'API (lot K2, DEB-Q232, DEB-Q235) : chaque tour répond (200), sans
/// classement ; les trois premiers messages portent la phrase du classement manquant en tête, le quatrième non (plus
/// d'essai). La phrase est enregistrée avec le tour et relue à la consultation.
/// </summary>
public sealed class ClassementEnPanneApiTests(UsineClassementEnPanne usine) : IClassFixture<UsineClassementEnPanne>
{
    [Fact]
    public async Task Classement_manquant_signale_trois_fois_puis_plus_d_essai()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);
        var signales = new List<bool>();

        foreach (var message in new[] { Demande, "Pour tout le bureau", "Dès que possible", "Rien d'autre" })
        {
            var (statut, tour) = await Appeler(client, HttpMethod.Post, $"/api/fiches/{id}/messages", new { message });
            Assert.Equal(HttpStatusCode.OK, statut);
            Assert.Equal(JsonValueKind.Null, tour.GetProperty("fiche").GetProperty("classement").ValueKind);
            signales.Add(tour.GetProperty("message").GetString()!.StartsWith(
                "La catégorie de la demande n'a pas pu être déterminée : vous pouvez la choisir dans la fiche.\n\n",
                StringComparison.Ordinal));
        }

        Assert.Equal(new[] { true, true, true, false }, signales.ToArray());
        var (_, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");
        Assert.StartsWith(
            "La catégorie de la demande n'a pas pu être déterminée",
            consultation.GetProperty("historique")[1].GetProperty("texte").GetString());
    }
}
