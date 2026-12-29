using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot HY17 : une fiche remplie de « je ne sais pas » devenait complète et se soumettait (constat du 29/12/2026). Parcours du
/// dialogue par les décisions pures, attendus écrits à la main.
/// </summary>
public sealed class NonReponseTests
{
    private static readonly DateTimeOffset Debut = new(2026, 12, 29, 18, 0, 0, TimeSpan.Zero);

    private const string SansProposition = """{ "message": "C'est noté.", "propositions": [] }""";

    private static IssueTour Tour(FicheBesoin fiche, ListeImmuable<Echange> historique, string message, string reponseIA) =>
        Valeur(DecisionsFiches.ConclureTour(Valeur(DecisionsFiches.PreparerTour(fiche, historique, Id, message)), reponseIA, Debut, Debut));

    [Theory]
    [InlineData(SansProposition)]
    [InlineData("""{ "message": "C'est noté.", "propositions": [ { "rubrique": "application", "valeur": "Je ne sais pas", "justification": "dit par l'agent" } ] }""")]
    public void Je_ne_sais_pas_jamais_propose_question_suivante_posee(string reponseIA)
    {
        var historique = Historique(new Echange(AuteurEchange.IA, "Application ou service concerné : Laquelle ?", Debut));

        var issue = Tour(Saisir(Brouillon(), Rubrique.Intitule, "Titre"), historique, "Je ne sais pas.", reponseIA);

        Assert.Equal(Champ.Initial, issue.Fiche.ChampDe(Rubrique.Application));
        Assert.True(issue.Fiche.Passees.Contient(Rubrique.Application));
        Assert.Equal("C'est noté.\n\nSituation actuelle : Que se passe-t-il aujourd'hui, concrètement ?", issue.Tour.Message);
    }

    /// <summary>Le constat : la fiche ne se soumet plus, et le dialogue ne pose jamais deux fois la même question.</summary>
    [Fact]
    public void Dialogue_entier_de_non_reponses_fiche_incomplete_sans_boucle()
    {
        var issue = Tour(Brouillon(), Historique(), "Un outil de réservation", SansProposition);
        var historique = issue.Echanges;
        var questions = new List<Rubrique?> { DecisionsFiches.Questionnee(historique) };
        // Borné : une question reposée sans fin échoue sur le compte, sans bloquer la suite.
        for (var tour = 0; tour < 20 && questions[^1] != Rubrique.Resume; tour++)
        {
            issue = Tour(issue.Fiche, historique, "je ne sais pas", SansProposition);
            historique = Historique([.. historique, .. issue.Echanges]);
            questions.Add(DecisionsFiches.Questionnee(historique));
        }

        // Huit rubriques questionnées (l'intitulé vient de la demande), puis ce qui reste à compléter.
        Assert.Equal(9, questions.Count);
        Assert.Equal(9, questions.Distinct().Count());
        Assert.EndsWith(Dialogue.FinACompleter, issue.Tour.Message, StringComparison.Ordinal);
        var acceptee = Valeur(Fiche.AccepterProposition(issue.Fiche, Rubrique.Intitule));
        Assert.Equal("soumission.incomplete", CodeRefus(Cycle.Soumettre(acceptee, true, "EB-2026-0001", Debut)));
    }

    [Fact]
    public void Resume_envoye_trop_tot_meme_question_reposee()
    {
        const string question = "Application ou service concerné : Quelle application ou quel équipement est concerné ?";
        var issue = Tour(Brouillon(), Historique(new Echange(AuteurEchange.IA, question, Debut)), "résumé", SansProposition);

        Assert.Equal(Brouillon(), issue.Fiche);
        Assert.EndsWith(question, issue.Tour.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Lot HY17b (DEB-A52), essai du 29/12/2026 avec gemma : la rubrique passée renseignée dans le dialogue faisait composer un
    /// résumé que l'agent n'avait pas demandé. Il est invité à le demander, et sa demande va à l'IA.
    /// </summary>
    [Fact]
    public void Rubrique_passee_renseignee_dans_le_dialogue_resume_propose_a_la_demande_seulement()
    {
        var passee = Dialogue.Passer(Saisir(Saisir(Complete(), Rubrique.Resume, null), Rubrique.Difficultes, null), Rubrique.Difficultes, "je ne sais pas", false);
        var historique = Historique(new Echange(AuteurEchange.IA, Dialogue.Relance(passee, ListeImmuable<QuestionCandidate>.Vide), Debut));

        var issue = Tour(passee, historique, "Il n'est plus possible d'imprimer.", """
            { "message": "C'est ajouté.", "propositions": [ { "rubrique": "difficultes", "valeur": "Plus d'impression", "justification": "dit par l'agent" } ] }
            """);

        Assert.Equal(Champ.Initial, issue.Fiche.ChampDe(Rubrique.Resume));
        Assert.Equal("C'est ajouté.\n\n" + Dialogue.RelanceResume, issue.Tour.Message);
        Assert.True(Valeur(DecisionsFiches.PreparerTour(issue.Fiche, Historique([.. historique, .. issue.Echanges]), Id, "résumé")).Contexte.ResumeDemande);
    }

    /// <summary>Fiche complétée à la main après la relance : « résumé » est l'appel dédié (DEB-Q457), sans détour.</summary>
    [Fact]
    public void Fiche_completee_apres_la_relance_resume_demande_aussitot()
    {
        var passee = Dialogue.Passer(Saisir(Saisir(Complete(), Rubrique.Resume, null), Rubrique.Difficultes, null), Rubrique.Difficultes, "je ne sais pas", false);
        var historique = Historique(new Echange(AuteurEchange.IA, Dialogue.Relance(passee, ListeImmuable<QuestionCandidate>.Vide), Debut));

        Assert.False(Valeur(DecisionsFiches.PreparerTour(passee, historique, Id, "résumé")).Contexte.ResumeDemande);
        Assert.True(Valeur(DecisionsFiches.PreparerTour(Saisir(passee, Rubrique.Difficultes, "retards"), historique, Id, "résumé")).Contexte.ResumeDemande);
    }
}
