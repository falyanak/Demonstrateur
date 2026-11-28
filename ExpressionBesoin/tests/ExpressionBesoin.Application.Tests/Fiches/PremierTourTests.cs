using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot A8c (DEB-A11, DEB-Q162) : « Je souhaite obtenir un prêt d'un disque dur » ; gemma propose l'application sans
/// l'intitulé, et l'application demandait un titre (constat du 28/11/2026). La demande est désormais proposée comme
/// intitulé et la question passe à la rubrique suivante. Attendus écrits à la main.
/// </summary>
public sealed class PremierTourTests
{
    private static readonly DateTimeOffset Debut = new(2026, 11, 28, 19, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 11, 28, 19, 0, 2, TimeSpan.Zero);

    private const string Demande = "je souhaite obtenir un prêt d'un disque dur";

    private const string MessageIA = "J'ai bien pris en compte votre demande. Je propose d'en préciser les détails.";

    private const string ReponseSansIntitule = """
        {
          "message": "J'ai bien pris en compte votre demande. Je propose d'en préciser les détails.",
          "propositions": [ { "rubrique": "application", "valeur": "Disque dur externe", "justification": "« disque dur »" } ],
          "questions": [ { "rubrique": "intitule", "question": "Quel titre court souhaitez-vous donner à votre demande de prêt de disque dur ?" } ],
          "horsPerimetre": false
        }
        """;

    private static TourPrepare Preparer(string message, params Echange[] historique) =>
        Valeur(DecisionsFiches.PreparerTour(Brouillon(), Historique(historique), Id, message));

    [Fact]
    public void Premiere_demande_courte_proposee_comme_intitule_et_question_suivante_posee()
    {
        var issue = Valeur(DecisionsFiches.ConclureTour(Preparer(Demande), ReponseSansIntitule, Debut, Fin));

        Assert.Equal(new Proposition(Demande, "Reprend la demande de l'agent."), issue.Fiche.ChampDe(Rubrique.Intitule).PropositionEnAttente);
        Assert.Equal(new Proposition("Disque dur externe", "« disque dur »"), issue.Fiche.ChampDe(Rubrique.Application).PropositionEnAttente);
        const string attendu = MessageIA + "\n\nSituation actuelle : Que se passe-t-il aujourd'hui, concrètement ?";
        Assert.Equal(attendu, issue.Tour.Message);
        Assert.Equal(attendu, issue.Echanges[1].Texte);
    }

    [Fact]
    public void Apres_un_premier_message_de_l_agent_l_intitule_n_est_pas_repris()
    {
        var tour = Preparer(Demande, new Echange(AuteurEchange.Agent, "Bonjour", Debut), new Echange(AuteurEchange.IA, "Bienvenue", Debut));

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseSansIntitule, Debut, Fin));

        Assert.Null(issue.Fiche.ChampDe(Rubrique.Intitule).PropositionEnAttente);
        Assert.Equal(
            MessageIA + "\n\nIntitulé court : Quel titre court souhaitez-vous donner à votre demande de prêt de disque dur ?",
            issue.Tour.Message);
    }

    [Fact]
    public void Intitule_propose_par_l_IA_garde()
    {
        const string reponse = """
            { "message": "C'est noté.", "propositions": [ { "rubrique": "intitule", "valeur": "Prêt d'un disque dur", "justification": "« prêt d'un disque dur »" } ] }
            """;

        var issue = Valeur(DecisionsFiches.ConclureTour(Preparer(Demande), reponse, Debut, Fin));

        Assert.Equal(new Proposition("Prêt d'un disque dur", "« prêt d'un disque dur »"), issue.Fiche.ChampDe(Rubrique.Intitule).PropositionEnAttente);
    }

    [Fact]
    public void Hors_perimetre_la_fiche_reste_inchangee()
    {
        const string reponse = """{ "message": "Votre demande ne relève pas du service informatique.", "propositions": [], "horsPerimetre": true }""";
        var tour = Preparer("je demande un prêt d'un vélo 2.0");

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, reponse, Debut, Fin));

        Assert.Equal(tour.Fiche, issue.Fiche);
    }

    [Fact]
    public void PremierMessage_selon_les_messages_de_l_agent_de_l_historique()
    {
        Assert.True(DecisionsFiches.PremierMessage(Historique()));
        Assert.True(DecisionsFiches.PremierMessage(Historique(new Echange(AuteurEchange.IA, "Bienvenue", Debut))));
        Assert.False(DecisionsFiches.PremierMessage(Historique(new Echange(AuteurEchange.Agent, "Bonjour", Debut))));
        Assert.False(DecisionsFiches.PremierMessage(Historique(new Echange(AuteurEchange.IA, "Bienvenue", Debut), new Echange(AuteurEchange.Agent, "Bonjour", Debut))));
    }
}
