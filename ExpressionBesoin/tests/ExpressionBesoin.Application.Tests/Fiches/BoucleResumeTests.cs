using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot HY11 (DEB-A42, DEB-Q451) : « résumé » envoyé deux fois, l'IA l'écrivait dans son message sans le proposer et la même
/// relance revenait sans fin (gpt-oss-120b, 28/12/2026). Lot HY15 (DEB-Q457) : « résumé » ne demande plus que lui à l'IA ; message
/// et emplacement ne dépendent plus du modèle. Attendus écrits à la main.
/// </summary>
public sealed class BoucleResumeTests
{
    private static readonly DateTimeOffset Debut = new(2026, 12, 28, 14, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 12, 28, 14, 0, 4, TimeSpan.Zero);

    /// <summary>Le résumé manque, malgré le schéma qui l'exige.</summary>
    private const string SansLeResume = """{ "resume": "" }""";

    private const string MessageAttendu =
        "Voici le résumé de votre demande : relisez-le, acceptez-le ou corrigez-le.\n\n" + Dialogue.RelanceFin;

    private static readonly Echange Relance = new(AuteurEchange.IA, "Merci.\n\n" + Dialogue.RelanceResume, Debut);

    private static FicheBesoin SansResume() => Saisir(Complete(), Rubrique.Resume, null);

    private static IssueTour Demander(FicheBesoin fiche, string reponseIA, params Echange[] historique) =>
        Valeur(DecisionsFiches.ConclureTour(
            Valeur(DecisionsFiches.PreparerTour(fiche, Historique(historique), Id, "résumé")), reponseIA, Debut, Fin));

    [Fact]
    public void Resume_oublie_propose_par_l_application_et_relance_de_fin()
    {
        var issue = Demander(SansResume(), SansLeResume, Relance);

        var proposition = issue.Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente;
        Assert.NotNull(proposition);
        Assert.StartsWith("Application ou service concerné : valeur de application\nIntitulé court : valeur de intitule\n", proposition.Valeur);
        Assert.Equal(MessageAttendu, issue.Tour.Message);
        Assert.Equal(issue.Tour.Message, issue.Echanges[1].Texte);
    }

    /// <summary>Le cas constaté : deux « résumé » de suite ne ramènent plus la même relance.</summary>
    [Fact]
    public void Deux_demandes_de_suite_ne_relancent_jamais_le_resume_deux_fois()
    {
        var premier = Demander(SansResume(), SansLeResume, Relance);
        // Résumé déjà proposé : la seconde demande suit le dialogue ordinaire.
        var second = Demander(premier.Fiche, """{ "message": "Il est proposé.", "propositions": [] }""", [Relance, .. premier.Echanges]);

        Assert.Null(Dialogue.RubriqueQuestionnee(premier.Tour.Message));
        Assert.Null(Dialogue.RubriqueQuestionnee(second.Tour.Message));
        Assert.Equal(premier.Fiche, second.Fiche);
    }

    [Fact]
    public void Resume_propose_par_l_IA_garde()
    {
        var issue = Demander(SansResume(), """{ "resume": "Résumé rédigé." }""", Relance);

        Assert.Equal(new Proposition("Résumé rédigé.", Dialogue.JustificationResume), issue.Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente);
        Assert.Equal(MessageAttendu, issue.Tour.Message);
    }

    /// <summary>
    /// Relance du résumé, résumé encore vide, mot seul : les trois ensemble. Rubrique vidée, résumé déjà proposé, autre message
    /// ou autre question → tour ordinaire, réponse au contrat ordinaire.
    /// </summary>
    [Fact]
    public void Resume_demande_seulement_apres_sa_relance_et_s_il_manque()
    {
        static bool Demande(FicheBesoin fiche, string message, params Echange[] historique) =>
            Valeur(DecisionsFiches.PreparerTour(fiche, Historique(historique), Id, message)).Contexte.ResumeDemande;

        Assert.True(Demande(SansResume(), "Résumé", Relance));
        Assert.False(Demande(SansResume(), "Plutôt 400 agents.", Relance));
        Assert.False(Demande(SansResume(), "résumé"));
        Assert.False(Demande(SansResume(), "résumé", Relance with { Texte = Dialogue.RelanceFin }));
        Assert.False(Demande(Saisir(SansResume(), Rubrique.Difficultes, null), "résumé", Relance));
        Assert.False(Demande(Proposer(SansResume(), Rubrique.Resume, "déjà proposé"), "résumé", Relance));
    }

    [Fact]
    public void Autre_message_apres_la_relance_reponse_ordinaire()
    {
        var tour = Valeur(DecisionsFiches.PreparerTour(SansResume(), Historique(Relance), Id, "Plutôt 400 agents."));

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, """{ "message": "C'est noté.", "propositions": [] }""", Debut, Fin));

        Assert.StartsWith("C'est noté.\n\n", issue.Tour.Message, StringComparison.Ordinal);
    }

    /// <summary>Tour rejoué après un conflit (lot CE1) : la réponse reste lue comme un résumé, sans rappeler l'IA.</summary>
    [Fact]
    public void Resume_relu_au_meme_contrat_apres_un_conflit()
    {
        var avant = SansResume();
        var tour = Valeur(DecisionsFiches.PreparerTour(avant, Historique(Relance), Id, "résumé"));
        var deroule = new TourDeroule(new SuiteTriage(tour, null), """{ "resume": "Résumé rédigé." }""", Debut, Fin, null);
        var courante = Saisir(avant, Rubrique.Echeance, "fin janvier");

        var issue = Valeur(DecisionsFiches.Rejouer(deroule, avant, courante, Id, Historique(Relance)).Bind(DecisionsFiches.Conclure));

        Assert.Equal("Résumé rédigé.", issue.Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente?.Valeur);
        Assert.Equal("fin janvier", issue.Fiche.ChampDe(Rubrique.Echeance).Valeur);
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

        var issue = Demander(fiche, SansLeResume, Relance);

        var proposition = issue.Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente;
        Assert.NotNull(proposition);
        Assert.StartsWith("Application ou service concerné : proposition\nIntitulé court : proposition\n", proposition.Valeur);
        Assert.Equal(fiche.ChampDe(Rubrique.Intitule), issue.Fiche.ChampDe(Rubrique.Intitule));
        Assert.Equal(MessageAttendu, issue.Tour.Message);
    }

    /// <summary>La grille du tour décide : une panne de poste n'a ni critères de réussite, ni processus, ni bénéfices.</summary>
    [Fact]
    public void Grille_du_tour_suivie_pour_le_resume()
    {
        var fiche = SansResume() with { Classement = new Classement(Categorie.AssistancePoste, true) };
        var tour = Valeur(DecisionsFiches.PreparerTour(fiche, Historique(Relance), Id, "résumé")) with { Grille = EssaisTriage.GrilleT1 };

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, SansLeResume, Debut, Fin));

        Assert.Equal(
            "Application ou service concerné : valeur de application\nIntitulé court : valeur de intitule\n"
            + "Situation actuelle : valeur de situationActuelle\nDifficultés rencontrées : valeur de difficultes\n"
            + "Résultat recherché : valeur de resultatRecherche\nUtilisateurs ou services concernés : valeur de utilisateursConcernes",
            issue.Fiche.ChampDe(Rubrique.Resume).PropositionEnAttente?.Valeur);
    }

    /// <summary>Un résumé demandé ne peut plus être dit hors périmètre : la demande a déjà été admise.</summary>
    [Fact]
    public void Champ_horsPerimetre_ignore_pour_un_resume()
    {
        var issue = Demander(SansResume(), """{ "resume": "Résumé rédigé.", "horsPerimetre": true }""", Relance);

        Assert.False(issue.Tour.HorsPerimetre);
        Assert.Equal(MessageAttendu, issue.Tour.Message);
    }
}
