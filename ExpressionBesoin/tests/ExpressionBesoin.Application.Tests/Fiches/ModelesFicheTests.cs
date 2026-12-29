using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot HY13 (DEB-Q453) : modèle d'IA enregistré avec chaque réponse et modèles distincts d'une fiche. Table de vérité des
/// décisions pures (<see cref="ModelesFiche"/>, <see cref="DecisionsFiches.ModeleDuTour"/>,
/// <see cref="DecisionsFiches.Attribuer"/>), puis la coquille : ce qui est écrit selon que l'IA a contribué ou non.
/// </summary>
public sealed class ModelesFicheTests
{
    private const string Gemma = "gemma-4-31b-it";

    private const string Gpt = "gpt-oss-120b";

    private static Guid IdFiche(char chiffre) => new($"6f1c2b3a-0000-4000-8000-00000000000{chiffre}");

    // --- Modèles distincts par fiche ---

    /// <summary>Échanges décrits par « fiche:modèle » (« - » : aucun modèle), résultat rendu en « fiche=modèle,modèle ».</summary>
    [Theory]
    [InlineData("", "")]
    [InlineData("1:-", "")]
    [InlineData("1:- 1:a", "1=a")]
    [InlineData("1:a 1:- 1:a", "1=a")]
    [InlineData("1:b 1:a 1:b", "1=b,a")]
    [InlineData("1:a 1:A", "1=a,A")]
    [InlineData("1:a 1:b 1:c 1:b", "1=a,b,c")]
    [InlineData("1:a 2:b 3:-", "1=a 2=b")]
    [InlineData("2:a 1:a 1:b", "1=a,b 2=a")]
    public void Des_rend_les_modeles_distincts_dans_l_ordre_de_leur_premiere_reponse(string description, string attendu)
    {
        var instants = description
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(element => new InstantEchange(IdFiche(element[0]), AuteurEchange.IA, Maintenant) { Modele = element[2..] == "-" ? null : element[2..] });

        var modeles = ModelesFiche.Des(instants);

        Assert.Equal(attendu, string.Join(' ', "123".Where(chiffre => modeles.ContainsKey(IdFiche(chiffre))).Select(chiffre => $"{chiffre}={string.Join(',', modeles[IdFiche(chiffre)])}")));
    }

    // --- Modèle d'un tour ---

    /// <summary><paramref name="texte"/> : réponse du classifieur, « panne », ou nul quand il n'a pas été appelé.</summary>
    [Theory]
    [InlineData(false, null, true)]
    [InlineData(false, "panne", true)]
    [InlineData(false, "réponse", true)]
    [InlineData(true, null, false)]
    [InlineData(true, "panne", false)]
    [InlineData(true, "réponse", true)]
    public void ModeleDuTour_seulement_si_l_IA_a_contribue(bool arret, string? texte, bool attribue)
    {
        var tour = Valeur(DecisionsFiches.PreparerTour(Brouillon(), ListeImmuable<Echange>.Vide, Id, "Bonjour"));
        var suite = new SuiteTriage(tour, arret ? new ArretTriage(tour.Fiche, "arrêt", false) : null);
        var essai = texte is null ? null : new EssaiClassement(texte == "panne" ? null : texte);

        Assert.Equal(attribue ? Gemma : null, DecisionsFiches.ModeleDuTour(suite, essai, Gemma));
        Assert.Null(DecisionsFiches.ModeleDuTour(suite, essai, null));
    }

    [Theory]
    [InlineData(Gemma)]
    [InlineData(null)]
    public void Attribuer_ne_change_que_la_reponse_de_l_application(string? modele)
    {
        var tour = Valeur(DecisionsFiches.PreparerTour(Brouillon(), ListeImmuable<Echange>.Vide, Id, "Bonjour"));
        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseSansProposition, CreeeLe, Maintenant));

        var attribuee = DecisionsFiches.Attribuer(issue, modele);

        Assert.Equal(new[] { issue.Echanges[0], issue.Echanges[1] with { Modele = modele } }, attribuee.Echanges.ToArray());
        Assert.Equal((issue.Fiche, issue.Tour), (attribuee.Fiche, attribuee.Tour));
    }

    // --- Coquille ---

    private static (DepotEnMemoire Depot, AssistantScenarise Assistant, ServiceFiches Service) Monter(string? classement, params string[] reponses)
    {
        var depot = new DepotEnMemoire().Placer(Brouillon());
        var assistant = new AssistantScenarise(false, reponses) { Modele = Gemma };
        var service = new ServiceFiches(
            depot,
            assistant,
            new GenerateurFactice(),
            new ReferentielFictif(),
            new HorlogeReglee(Maintenant),
            FuseauPlusUneHeure,
            () => Id,
            classement is null ? null : new ClassifieurScenarise(false, classement),
            GrilleT1);
        return (depot, assistant, service);
    }

    private static string?[] Modeles(DepotEnMemoire depot) => [.. depot.HistoriqueDe(Id).Select(echange => echange.Modele)];

    [Fact]
    public async Task Modele_change_en_cours_de_dialogue_les_deux_dans_la_liste()
    {
        var (depot, assistant, service) = Monter(null, ReponseSansProposition, ReponseSansProposition, ReponseSansProposition);
        depot.Placer(Brouillon() with { Id = IdAbsent });

        Valeur(await service.EnvoyerMessage(Id, Testeur, "un", Annulation));
        assistant.Modele = Gpt;
        Valeur(await service.EnvoyerMessage(Id, Testeur, "deux", Annulation));
        assistant.Modele = Gemma;
        Valeur(await service.EnvoyerMessage(Id, Testeur, "trois", Annulation));

        Assert.Equal(new[] { null, Gemma, null, Gpt, null, Gemma }, Modeles(depot));
        var lignes = (await service.Lister(Annulation)).ToDictionary(ligne => ligne.Resume.Id, ligne => ligne.Modeles);
        Assert.Equal(ListeImmuable<string>.De([Gemma, Gpt]), lignes[Id]);
        Assert.Empty(lignes[IdAbsent]);
    }

    [Fact]
    public async Task Classifieur_qui_arrete_le_tour_porte_le_modele_puis_la_reponse_a_la_question_fixe_n_en_porte_pas()
    {
        var (depot, assistant, service) = Monter(ClasseIncertain);

        Valeur(await service.EnvoyerMessage(Id, Testeur, DemandeVisio, Annulation));
        Valeur(await service.EnvoyerMessage(Id, Testeur, "non", Annulation));

        Assert.Empty(assistant.Recus);
        Assert.Equal(Dialogue.HorsPerimetre, depot.HistoriqueDe(Id)[3].Texte);
        Assert.Equal(new[] { null, Gemma, null, null }, Modeles(depot));
    }

    [Fact]
    public async Task Disjoncteur_sans_modele()
    {
        var (depot, assistant, service) = Monter(null, ReponseHorsPerimetre, ReponseHorsPerimetre);

        Valeur(await service.EnvoyerMessage(Id, Testeur, "Une recette.", Annulation));
        Valeur(await service.EnvoyerMessage(Id, Testeur, "Une recette !", Annulation));
        Valeur(await service.EnvoyerMessage(Id, Testeur, "Encore une.", Annulation));

        Assert.Equal(2, assistant.Recus.Count);
        Assert.Equal(ToursHorsPerimetre.ReponseFixe, depot.HistoriqueDe(Id)[5].Texte);
        Assert.Equal(new[] { null, Gemma, null, Gemma, null, null }, Modeles(depot));
    }

    [Fact]
    public async Task Classement_manquant_signale_la_reponse_garde_son_modele()
    {
        var (depot, _, service) = Monter("illisible", ReponseSansProposition);

        Valeur(await service.EnvoyerMessage(Id, Testeur, "Il me faudrait une souris", Annulation));

        Assert.StartsWith(Triage.ClassementManquant, depot.HistoriqueDe(Id)[1].Texte, StringComparison.Ordinal);
        Assert.Equal(new[] { null, Gemma }, Modeles(depot));
    }
}
