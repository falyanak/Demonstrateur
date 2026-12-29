using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot HY11 (DEB-A42, DEB-Q451) : « résumé » envoyé deux fois, l'IA l'écrivait dans son message sans le proposer et la même
/// relance revenait sans fin (gpt-oss-120b, 28/12/2026). Attendus écrits à la main.
/// </summary>
public sealed class BoucleResumeTests
{
    private static readonly DateTimeOffset Debut = new(2026, 12, 28, 14, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 12, 28, 14, 0, 4, TimeSpan.Zero);

    private const string ResumeDansLeMessage = """{ "message": "Voici le résumé : tout est dit.", "propositions": [], "horsPerimetre": false }""";

    private static readonly Echange Relance = new(AuteurEchange.IA, "Merci.\n\n" + Dialogue.RelanceResume, Debut);

    private static FicheBesoin SansResume() => Saisir(Complete(), Rubrique.Resume, null);

    private static IssueTour Demander(FicheBesoin fiche, string reponseIA, params Echange[] historique) =>
        Valeur(DecisionsFiches.ConclureTour(
            Valeur(DecisionsFiches.PreparerTour(fiche, Historique(historique), Id, "résumé")), reponseIA, Debut, Fin));

    [Fact]
    public void Resume_ecrit_dans_le_message_propose_par_l_application_et_relance_de_fin()
    {
        var issue = Demander(SansResume(), ResumeDansLeMessage, Relance);

        var proposition = issue.Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente;
        Assert.NotNull(proposition);
        Assert.StartsWith("Application ou service concerné : valeur de application\nIntitulé court : valeur de intitule\n", proposition.Valeur);
        Assert.Equal("Voici le résumé : tout est dit.\n\n" + Dialogue.RelanceFin, issue.Tour.Message);
        Assert.Equal(issue.Tour.Message, issue.Echanges[1].Texte);
    }

    /// <summary>Le cas constaté : deux « résumé » de suite ne ramènent plus la même relance.</summary>
    [Fact]
    public void Deux_demandes_de_suite_ne_relancent_jamais_le_resume_deux_fois()
    {
        var premier = Demander(SansResume(), ResumeDansLeMessage, Relance);
        var second = Demander(premier.Fiche, ResumeDansLeMessage, [Relance, .. premier.Echanges]);

        Assert.Null(Dialogue.RubriqueQuestionnee(premier.Tour.Message));
        Assert.Null(Dialogue.RubriqueQuestionnee(second.Tour.Message));
        Assert.Equal(premier.Fiche, second.Fiche);
    }

    [Fact]
    public void Resume_propose_par_l_IA_garde()
    {
        const string reponse = """{ "message": "Voici.", "propositions": [ { "rubrique": "resume", "valeur": "Résumé de l'IA", "justification": "synthèse" } ] }""";

        Assert.Equal(new Proposition("Résumé de l'IA", "synthèse"), Demander(SansResume(), reponse, Relance).Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente);
    }

    /// <summary>
    /// Lot HY14 (DEB-A44) : le cas constaté le 29/12/2026 avec gpt-oss-120b, « résumé » envoyé avant toute acceptation. Résumé
    /// proposé dès cette demande, propositions laissées en attente, plus aucune relance du résumé.
    /// </summary>
    [Fact]
    public void Rien_d_accepte_resume_propose_des_la_premiere_demande()
    {
        var fiche = Brouillon();
        foreach (var rubrique in Catalogue.OrdreQuestionnement.Where(rubrique => rubrique != Rubrique.Resume))
        {
            fiche = Proposer(fiche, rubrique, "proposition");
        }

        var issue = Demander(fiche, ResumeDansLeMessage, Relance);

        var proposition = issue.Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente;
        Assert.NotNull(proposition);
        Assert.StartsWith("Application ou service concerné : proposition\nIntitulé court : proposition\n", proposition.Valeur);
        Assert.Equal(fiche.ChampDe(Rubrique.Intitule), issue.Fiche.ChampDe(Rubrique.Intitule));
        Assert.Equal("Voici le résumé : tout est dit.\n\n" + Dialogue.RelanceFin, issue.Tour.Message);
    }

    /// <summary>La grille du tour décide : une panne de poste n'a ni critères de réussite, ni processus, ni bénéfices.</summary>
    [Fact]
    public void Grille_du_tour_suivie_pour_le_resume()
    {
        var fiche = SansResume() with { Classement = new Classement(Categorie.AssistancePoste, true) };
        var tour = Valeur(DecisionsFiches.PreparerTour(fiche, Historique(Relance), Id, "résumé")) with { Grille = EssaisTriage.GrilleT1 };

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ResumeDansLeMessage, Debut, Fin));

        Assert.Equal(
            "Application ou service concerné : valeur de application\nIntitulé court : valeur de intitule\n"
            + "Situation actuelle : valeur de situationActuelle\nDifficultés rencontrées : valeur de difficultes\n"
            + "Résultat recherché : valeur de resultatRecherche\nUtilisateurs ou services concernés : valeur de utilisateursConcernes",
            issue.Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente?.Valeur);
    }

    [Fact]
    public void Hors_perimetre_la_fiche_et_le_message_restent_inchanges()
    {
        var issue = Demander(SansResume(), """{ "message": "Non.", "propositions": [], "horsPerimetre": true }""", Relance);

        Assert.Equal(SansResume(), issue.Fiche);
        Assert.Equal(Dialogue.HorsPerimetre + "\n\nNon.", issue.Tour.Message);
    }
}
