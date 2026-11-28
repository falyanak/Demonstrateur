using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot A8 (DEB-A9, DEB-Q160) : la question « Résultat recherché » était reposée en boucle quand l'IA rangeait la réponse
/// de l'agent dans « Bénéfices attendus » (parcours « vélo » du 28/11/2026). La réponse est désormais proposée pour la
/// rubrique questionnée et le questionnement avance. Attendus écrits à la main.
/// </summary>
public sealed class BoucleQuestionTests
{
    private static readonly DateTimeOffset Debut = new(2026, 11, 28, 18, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 11, 28, 18, 0, 3, TimeSpan.Zero);

    private const string QuestionResultat = "Résultat recherché : Que souhaitez-vous obtenir précisément concernant ce vélo 2.0 ?";

    private const string MessageIA = "J'ai bien noté votre réponse. Je propose de l'ajouter aux bénéfices attendus car elle précise le gain de temps.";

    private const string ReponseVersBenefices = """
        {
          "message": "J'ai bien noté votre réponse. Je propose de l'ajouter aux bénéfices attendus car elle précise le gain de temps.",
          "propositions": [ { "rubrique": "beneficesAttendus", "valeur": "Gagner du temps", "justification": "« gagner du temps »" } ],
          "horsPerimetre": false
        }
        """;

    /// <summary>Brouillon dont les rubriques questionnées avant « Résultat recherché » sont saisies.</summary>
    private static FicheBesoin JusquAuResultat()
    {
        var fiche = Brouillon();
        foreach (var rubrique in new[] { Rubrique.Application, Rubrique.Intitule, Rubrique.SituationActuelle, Rubrique.Difficultes })
        {
            fiche = Saisir(fiche, rubrique, "valeur");
        }

        return fiche;
    }

    private static TourPrepare Preparer(FicheBesoin fiche, params Echange[] historique) =>
        Valeur(DecisionsFiches.PreparerTour(fiche, Historique(historique), Id, "gagner du temps"));

    private static Echange IA(string texte) => new(AuteurEchange.IA, texte, Debut);

    [Fact]
    public void Reponse_rangee_ailleurs_par_l_IA_proposee_pour_la_rubrique_questionnee_et_question_suivante_posee()
    {
        var tour = Preparer(JusquAuResultat(), IA("Je propose les premières informations.\n\n" + QuestionResultat));

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseVersBenefices, Debut, Fin));

        Assert.Equal(new Proposition("gagner du temps", "Réponse de l'agent à la question posée."), issue.Fiche.ChampDe(Rubrique.ResultatRecherche).PropositionEnAttente);
        Assert.Equal(new Proposition("Gagner du temps", "« gagner du temps »"), issue.Fiche.ChampDe(Rubrique.BeneficesAttendus).PropositionEnAttente);
        const string attendu = MessageIA + "\n\nCritères de réussite : À quoi verrez-vous que c'est réglé ?";
        Assert.Equal(attendu, issue.Tour.Message);
        Assert.Equal(attendu, issue.Echanges[1].Texte);
        Assert.Equal("criteresReussite", DecisionsFiches.ProchaineRubrique(issue.Fiche));
    }

    /// <summary>Avant A8, ce tour reposait « Résultat recherché » : non-régression du comportement changé.</summary>
    [Fact]
    public void Deux_tours_de_suite_ne_posent_jamais_la_meme_question()
    {
        var premier = Valeur(DecisionsFiches.ConclureTour(Preparer(JusquAuResultat(), IA(QuestionResultat)), ReponseVersBenefices, Debut, Fin));

        Assert.NotEqual(Rubrique.ResultatRecherche, Dialogue.RubriqueQuestionnee(premier.Tour.Message));
    }

    [Fact]
    public void Proposition_de_l_IA_pour_la_rubrique_questionnee_gardee()
    {
        const string reponse = """
            { "message": "C'est noté.", "propositions": [ { "rubrique": "resultatRecherche", "valeur": "Trajets plus courts", "justification": "« gagner du temps »" } ] }
            """;

        var issue = Valeur(DecisionsFiches.ConclureTour(Preparer(JusquAuResultat(), IA(QuestionResultat)), reponse, Debut, Fin));

        Assert.Equal(new Proposition("Trajets plus courts", "« gagner du temps »"), issue.Fiche.ChampDe(Rubrique.ResultatRecherche).PropositionEnAttente);
    }

    [Fact]
    public void Hors_perimetre_la_fiche_reste_inchangee()
    {
        const string reponse = """{ "message": "Cette demande ne relève pas du service informatique.", "propositions": [], "horsPerimetre": true }""";
        var tour = Preparer(JusquAuResultat(), IA(QuestionResultat));

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, reponse, Debut, Fin));

        Assert.Equal(tour.Fiche, issue.Fiche);
    }

    [Fact]
    public void Sans_question_dans_l_historique_rien_n_est_ajoute()
    {
        const string reponse = """{ "message": "Je comprends.", "propositions": [] }""";
        var tour = Preparer(JusquAuResultat(), IA("Bienvenue"));

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, reponse, Debut, Fin));

        Assert.Equal(tour.Fiche, issue.Fiche);
    }

    // --- Rubrique de la dernière question de l'application ---

    [Fact]
    public void Questionnee_sans_historique_ou_sans_message_de_l_IA_est_nulle()
    {
        Assert.Null(DecisionsFiches.Questionnee(Historique()));
        Assert.Null(DecisionsFiches.Questionnee(Historique(new Echange(AuteurEchange.Agent, QuestionResultat, Debut))));
        Assert.Null(DecisionsFiches.Questionnee(Historique(IA("Bienvenue"))));
    }

    [Fact]
    public void Questionnee_lit_le_dernier_message_de_l_IA()
    {
        var historique = Historique(
            IA("Situation actuelle : Que se passe-t-il aujourd'hui, concrètement ?"),
            new Echange(AuteurEchange.Agent, "sans vélo", Debut),
            IA(QuestionResultat),
            new Echange(AuteurEchange.Agent, "gagner du temps", Debut));

        Assert.Equal(Rubrique.ResultatRecherche, DecisionsFiches.Questionnee(historique));
    }
}
