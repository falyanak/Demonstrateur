using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;
using static ExpressionBesoin.Domain.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot T2 : grille catégorie × rubriques obligatoires en données (DEB-Q194), lecture et contrôle (DEB-Q206), mode dégradé
/// (DEB-Q199, DEB-Q202). Attendus de la grille T1 recalculés par une réplique Python sur le fichier versionné.
/// </summary>
public sealed class GrilleObligatoiresTests
{
    private static readonly Rubrique[] DixObligatoires =
    [
        Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.Difficultes,
        Rubrique.ResultatRecherche, Rubrique.CriteresReussite, Rubrique.UtilisateursConcernes, Rubrique.ProcessusMetier,
        Rubrique.BeneficesAttendus,
    ];

    private static Rubrique[] ObligatoiresSelon(GrilleObligatoires grille, Classement? classement) =>
        Catalogue.Toutes.Select(definition => definition.Rubrique).Where(rubrique => grille.EstObligatoire(classement, rubrique)).ToArray();

    /// <summary>Grille T1 où la liste de <paramref name="categorie"/> est remplacée par <paramref name="liste"/> (texte JSON).</summary>
    private static string GrilleAvec(string categorie, string liste) =>
        "{ \"categories\": { " + string.Join(", ", Categories.Toutes.Select(definition => "\"" + definition.Code + "\": "
            + (definition.Code == categorie ? liste : "[\"resume\"]"))) + " } }";

    // --- Grille T1 ---

    [Theory]
    [InlineData(Categorie.AssistancePoste, new[] { Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.Difficultes, Rubrique.ResultatRecherche, Rubrique.UtilisateursConcernes })]
    [InlineData(Categorie.ReseauTelephonie, new[] { Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.Difficultes, Rubrique.ResultatRecherche, Rubrique.UtilisateursConcernes })]
    [InlineData(Categorie.ComptesAcces, new[] { Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.ResultatRecherche, Rubrique.UtilisateursConcernes, Rubrique.ProcessusMetier })]
    [InlineData(Categorie.Materiel, new[] { Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.Difficultes, Rubrique.ResultatRecherche, Rubrique.UtilisateursConcernes, Rubrique.ProcessusMetier })]
    [InlineData(Categorie.Exploitation, new[] { Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.Difficultes, Rubrique.ResultatRecherche, Rubrique.CriteresReussite, Rubrique.UtilisateursConcernes })]
    public void Grille_T1_retire_des_rubriques_pour_un_classement_net(Categorie categorie, Rubrique[] attendues)
    {
        Assert.Equal(attendues, ObligatoiresSelon(GrilleT1, new Classement(categorie, true)));
    }

    [Theory]
    [InlineData(Categorie.Applications)]
    [InlineData(Categorie.Developpement)]
    public void Grille_T1_garde_les_dix_rubriques_pour_applications_et_developpement(Categorie categorie)
    {
        Assert.Equal(DixObligatoires, ObligatoiresSelon(GrilleT1, new Classement(categorie, true)));
    }

    // --- Mode dégradé (DEB-Q199, DEB-Q202) ---

    [Fact]
    public void Sans_classement_les_dix_rubriques_du_catalogue()
    {
        Assert.Equal(DixObligatoires, ObligatoiresSelon(GrilleT1, null));
    }

    [Fact]
    public void Classement_non_net_les_dix_rubriques_du_catalogue()
    {
        Assert.Equal(DixObligatoires, ObligatoiresSelon(GrilleT1, new Classement(Categorie.AssistancePoste, false)));
    }

    [Fact]
    public void Grille_aucune_les_dix_rubriques_meme_pour_un_classement_net()
    {
        Assert.Equal(DixObligatoires, ObligatoiresSelon(GrilleObligatoires.Aucune, new Classement(Categorie.AssistancePoste, true)));
    }

    // --- Lecture et contrôle (DEB-Q206) ---

    [Fact]
    public void Codes_a_la_casse_ignoree_et_cles_inconnues_ignorees()
    {
        var json = GrilleAvec("materiel", "[\"RESUME\", \"Application\"]").Replace("\"materiel\"", "\"MATERIEL\"", StringComparison.Ordinal)
            .Replace("{ \"categories\"", "{ \"version\": 1, \"categories\"", StringComparison.Ordinal);

        var grille = Valeur(GrilleObligatoires.Lire(json));

        Assert.Equal(new[] { Rubrique.Application, Rubrique.Resume }, ObligatoiresSelon(grille, new Classement(Categorie.Materiel, true)));
        Assert.Equal(new[] { Rubrique.Resume }, ObligatoiresSelon(grille, new Classement(Categorie.Exploitation, true)));
    }

    [Fact]
    public void Texte_qui_n_est_pas_du_JSON_refuse()
    {
        var resultat = GrilleObligatoires.Lire("{ categories");

        Assert.Equal("grille.jsonInvalide", CodeRefus(resultat));
        Assert.StartsWith("La grille des rubriques obligatoires n'est pas un JSON valide : ", MessageRefus(resultat), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("""{ "description": "sans catégories" }""")]
    [InlineData("""{ "categories": [] }""")]
    public void Racine_sans_objet_categories_refusee(string json)
    {
        var resultat = GrilleObligatoires.Lire(json);

        Assert.Equal("grille.invalide", CodeRefus(resultat));
        Assert.Equal(
            "Grille des rubriques obligatoires invalide : la racine doit être un objet dont « categories » est un objet.",
            MessageRefus(resultat));
    }

    [Fact]
    public void Categorie_inconnue_refusee()
    {
        var json = GrilleAvec("materiel", "[\"resume\"]").Replace("\"materiel\"", "\"mobilier\"", StringComparison.Ordinal);

        Assert.Equal("Grille des rubriques obligatoires invalide : catégorie inconnue « mobilier ».", MessageRefus(GrilleObligatoires.Lire(json)));
    }

    [Fact]
    public void Categorie_en_double_refusee()
    {
        var json = GrilleAvec("materiel", "[\"resume\"]").Replace(" } }", ", \"Materiel\": [\"resume\"] } }", StringComparison.Ordinal);

        Assert.Equal("Grille des rubriques obligatoires invalide : catégorie « Materiel » en double.", MessageRefus(GrilleObligatoires.Lire(json)));
    }

    [Fact]
    public void Categories_absentes_refusees_et_nommees()
    {
        const string json = """{ "categories": { "materiel": ["resume"], "assistancePoste": ["resume"] } }""";

        var resultat = GrilleObligatoires.Lire(json);

        Assert.Equal("grille.invalide", CodeRefus(resultat));
        Assert.Equal(
            "Grille des rubriques obligatoires invalide : catégories absentes : comptesAcces, applications, reseauTelephonie, exploitation, developpement.",
            MessageRefus(resultat));
    }

    [Theory]
    [InlineData("\"resume\"", "les rubriques doivent former un tableau")]
    [InlineData("[\"resume\", \"inconnue\"]", "rubrique inconnue « inconnue »")]
    [InlineData("[\"resume\", 42]", "rubrique inconnue « 42 »")]
    [InlineData("[\"resume\", \"intitule\", \"Intitule\"]", "rubrique « Intitule » en double")]
    [InlineData("[\"resume\", \"liens\"]", "rubrique « liens » facultative au catalogue (la grille ne fait que retirer des rubriques obligatoires)")]
    [InlineData("[\"application\"]", "le résumé (« resume ») manque")]
    [InlineData("[]", "le résumé (« resume ») manque")]
    public void Liste_de_rubriques_fautive_refusee(string liste, string detail)
    {
        var resultat = GrilleObligatoires.Lire(GrilleAvec("exploitation", liste));

        Assert.Equal("grille.invalide", CodeRefus(resultat));
        Assert.Equal("Grille des rubriques obligatoires invalide : catégorie « exploitation » : " + detail + ".", MessageRefus(resultat));
    }
}
