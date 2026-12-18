using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot U3 : décisions pures du tour d'un incident. Qualification posée avec le classement (DEB-Q280), contexte du tour
/// (fait questionné, fait à demander, DEB-Q295), faits relevés fusionnés et question du prochain fait (DEB-Q285, DEB-Q290,
/// DEB-Q291) ; sans checklist, comportement d'avant U. Attendus écrits à la main d'après <c>checklist-U.json</c>.
/// </summary>
public sealed class IncidentTourTests
{
    private static readonly DateTimeOffset Debut = new(2026, 12, 6, 21, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 12, 6, 21, 0, 3, TimeSpan.Zero);

    private static readonly Qualification Vide = Qualification.Vide;

    private static readonly FaitAQuestionner FaitImpact = new("impact", "Personnes touchées", QuestionTypeImpact);

    private static readonly FaitAQuestionner FaitBloque =
        new("bloque", "Travail bloqué", "L'incident vous empêche-t-il, vous ou vos collègues, de faire votre travail ?");

    private static TourPrepare Preparer(FicheBesoin fiche, string message, params Echange[] historique) =>
        Valeur(DecisionsFiches.PreparerTour(fiche, Historique(historique), Id, message, GrilleT1, ChecklistU));

    /// <summary>Historique dont la dernière question de l'application portait sur l'impact.</summary>
    private static Echange[] ImpactDemande() =>
    [
        new(AuteurEchange.Agent, DemandeImprimante, CreeeLe),
        new(AuteurEchange.IA, "Je note la panne.\n\n" + QuestionImpact, CreeeLe),
    ];

    private const string ReponseAvecFaits = """
        {
          "message": "Merci.",
          "faits": { "impact": "service", "bloque": "inconnu", "contournement": "inconnu", "securite": "inconnu", "justification": "« mon service »" },
          "questionFait": "Pouvez-vous encore travailler ?"
        }
        """;

    private const string ReponseSansFait = """
        {
          "message": "Merci.",
          "faits": { "impact": "inconnu", "bloque": "inconnu", "contournement": "inconnu", "securite": "inconnu", "justification": "" },
          "questionFait": "Combien de collègues sont gênés ?"
        }
        """;

    // --- Contexte du tour ---

    [Fact]
    public void Demande_aucun_contexte_d_incident_la_checklist_suit_le_tour()
    {
        var tour = Preparer(Classee(Categorie.Materiel), "Il me faudrait une souris");

        Assert.Null(tour.Contexte.Incident);
        Assert.Same(ChecklistU, tour.Checklist);
    }

    [Fact]
    public void Incident_sans_checklist_aucun_contexte_d_incident()
    {
        var tour = Valeur(DecisionsFiches.PreparerTour(IncidentClasse(Faits.Aucun), Historique(), Id, "Bonjour", GrilleT1));

        Assert.Null(tour.Contexte.Incident);
        Assert.Null(tour.Checklist);
    }

    [Fact]
    public void Incident_contexte_avec_le_fait_a_demander()
    {
        var tour = Preparer(IncidentClasse(Faits.Aucun), DemandeImprimante);

        Assert.Equal(new ContexteIncident(null, FaitImpact), tour.Contexte.Incident);
    }

    [Fact]
    public void Incident_fait_questionne_relu_dans_le_dernier_message_et_fait_suivant()
    {
        var tour = Preparer(IncidentClasse(Faits.Aucun, FaitsDemandes.Impact), "Mon service, six personnes", ImpactDemande());

        Assert.Equal(new ContexteIncident("impact", FaitBloque), tour.Contexte.Incident);
    }

    [Fact]
    public void Incident_sans_fait_restant_ni_question_sur_un_fait()
    {
        var tour = Preparer(
            IncidentClasse(new Faits(Impact.Tous, true, false, null)),
            "réponse",
            new Echange(AuteurEchange.Agent, DemandeImprimante, CreeeLe),
            new Echange(AuteurEchange.IA, "Application ou service concerné : Quelle application ou quel équipement est concerné ?", CreeeLe));

        Assert.Equal(new ContexteIncident(null, null), tour.Contexte.Incident);
    }

    // --- Qualification posée avec le classement (DEB-Q280) ---

    [Fact]
    public void Premier_message_incident_qualifie_et_contexte_recalcule()
    {
        var suite = DecisionsFiches.Trier(Preparer(Brouillon(), DemandeImprimante), new EssaiClassement(ClasseIncident));

        Assert.Null(suite.Arret);
        Assert.False(suite.ClassementManquant);
        Assert.Equal(new Classement(Categorie.AssistancePoste, true), suite.Tour.Fiche.Classement);
        Assert.Equal(Vide, suite.Tour.Fiche.Qualification);
        Assert.Equal(new ContexteIncident(null, FaitImpact), suite.Tour.Contexte.Incident);
        Assert.Same(ChecklistU, suite.Tour.Checklist);
    }

    [Fact]
    public void Premier_message_incident_sans_checklist_jamais_qualifie()
    {
        var prepare = Valeur(DecisionsFiches.PreparerTour(Brouillon(), Historique(), Id, DemandeImprimante, GrilleT1));

        var suite = DecisionsFiches.Trier(prepare, new EssaiClassement(ClasseIncident));

        Assert.Equal(new Classement(Categorie.AssistancePoste, true), suite.Tour.Fiche.Classement);
        Assert.Null(suite.Tour.Fiche.Qualification);
        Assert.Null(suite.Tour.Contexte.Incident);
    }

    [Fact]
    public void Premier_message_demande_jamais_qualifie()
    {
        var suite = DecisionsFiches.Trier(Preparer(Brouillon(), "Il me faudrait une souris"), new EssaiClassement(ClasseMateriel));

        Assert.Equal(new Classement(Categorie.Materiel, true), suite.Tour.Fiche.Classement);
        Assert.Null(suite.Tour.Fiche.Qualification);
        Assert.Null(suite.Tour.Contexte.Incident);
    }

    [Fact]
    public void Incident_incertain_qualifie_avec_la_question_fixe()
    {
        var suite = DecisionsFiches.Trier(Preparer(Brouillon(), "Le téléphone est coupé"), new EssaiClassement(ClasseIncidentIncertain));

        Assert.NotNull(suite.Arret);
        Assert.Equal(Triage.QuestionPerimetre, suite.Arret.Message);
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, false), suite.Arret.Fiche.Classement);
        Assert.Equal(Vide, suite.Arret.Fiche.Qualification);
    }

    [Fact]
    public void Incident_hors_perimetre_jamais_qualifie()
    {
        var suite = DecisionsFiches.Trier(Preparer(Brouillon(), "Le réfrigérateur ne refroidit plus"), new EssaiClassement(ClasseIncidentHorsPerimetre));

        Assert.NotNull(suite.Arret);
        Assert.True(suite.Arret.HorsPerimetre);
        Assert.Null(suite.Arret.Fiche.Qualification);
    }

    [Fact]
    public void Classement_rattrape_d_un_incident_qualifie()
    {
        var historique = new[]
        {
            new Echange(AuteurEchange.Agent, DemandeImprimante, CreeeLe),
            new Echange(AuteurEchange.IA, Triage.AvecClassementManquant("Application ou service concerné : Quelle application ou quel équipement est concerné ?"), CreeeLe),
        };

        var suite = DecisionsFiches.Trier(Preparer(Brouillon(), "Mon imprimante", historique), new EssaiClassement(ClasseIncident));

        Assert.Null(suite.Arret);
        Assert.Equal(new Classement(Categorie.AssistancePoste, true), suite.Tour.Fiche.Classement);
        Assert.Equal(Vide, suite.Tour.Fiche.Qualification);
    }

    [Fact]
    public void Classement_illisible_aucune_qualification()
    {
        var suite = DecisionsFiches.Trier(Preparer(Brouillon(), DemandeImprimante), new EssaiClassement("pas du JSON"));

        Assert.True(suite.ClassementManquant);
        Assert.Null(suite.Tour.Fiche.Qualification);
    }

    // --- Conclusion du tour (DEB-Q285, DEB-Q290, DEB-Q291, DEB-Q295) ---

    [Fact]
    public void Faits_releves_fusionnes_puis_question_type_du_fait_suivant()
    {
        // Fait annoncé : bloque (l'impact a déjà été demandé). L'IA relève l'impact et rédige une question pour « bloque » :
        // « bloque » reste le prochain fait, la candidate est posée.
        var tour = Preparer(IncidentClasse(Faits.Aucun, FaitsDemandes.Impact), "Mon service, six personnes", ImpactDemande());

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseAvecFaits, Debut, Fin));

        Assert.Equal("Merci.\n\nTravail bloqué : Pouvez-vous encore travailler ?", issue.Tour.Message);
        Assert.Equal(
            new Qualification(new Faits(Impact.Service, null, null, null), FaitsDemandes.Impact | FaitsDemandes.Bloque),
            issue.Fiche.Qualification);
        Assert.Equal(issue.Fiche, issue.Tour.Fiche);
        Assert.Equal(issue.Tour.Message, issue.Echanges[1].Texte);
    }

    [Fact]
    public void Fait_annonce_releve_au_tour_meme_la_candidate_est_ignoree()
    {
        // Fait annoncé : impact ; l'IA le relève dans la demande : le prochain fait devient « bloque », question type.
        var tour = Preparer(IncidentClasse(Faits.Aucun), "Toute l'équipe est touchée");

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseAvecFaits, Debut, Fin));

        Assert.Equal("Merci.\n\n" + QuestionBloque, issue.Tour.Message);
        Assert.Equal(
            new Qualification(new Faits(Impact.Service, null, null, null), FaitsDemandes.Bloque),
            issue.Fiche.Qualification);
    }

    [Fact]
    public void Aucun_fait_releve_candidate_posee_pour_le_fait_annonce()
    {
        var tour = Preparer(IncidentClasse(Faits.Aucun), "Ça ne marche plus");

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseSansFait, Debut, Fin));

        Assert.Equal("Merci.\n\nPersonnes touchées : Combien de collègues sont gênés ?", issue.Tour.Message);
        Assert.Equal(new Qualification(Faits.Aucun, FaitsDemandes.Impact), issue.Fiche.Qualification);
    }

    [Fact]
    public void Hors_perimetre_faits_ignores_aucun_fait_demande()
    {
        var tour = Preparer(IncidentClasse(Faits.Aucun), "Ça ne marche plus");
        const string Reponse = """
            { "message": "Cela ne relève pas du service informatique.", "horsPerimetre": true,
              "faits": { "impact": "tous", "bloque": "oui", "contournement": "non", "securite": "non", "justification": "j" } }
            """;

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, Reponse, Debut, Fin));

        Assert.True(issue.Tour.HorsPerimetre);
        Assert.Equal("Cette demande ne relève pas du service informatique.\n\nCela ne relève pas du service informatique.", issue.Tour.Message);
        Assert.Equal(Vide, issue.Fiche.Qualification);
    }

    [Fact]
    public void Demande_meme_issue_avec_ou_sans_checklist()
    {
        var fiche = Classee(Categorie.Materiel);
        var avec = Preparer(fiche, "Il me faudrait une souris");
        var sans = Valeur(DecisionsFiches.PreparerTour(fiche, Historique(), Id, "Il me faudrait une souris", GrilleT1));

        var issueAvec = Valeur(DecisionsFiches.ConclureTour(avec, ReponseAvecFaits, Debut, Fin));
        var issueSans = Valeur(DecisionsFiches.ConclureTour(sans, ReponseAvecFaits, Debut, Fin));

        Assert.Equal(issueSans.Tour.Message, issueAvec.Tour.Message);
        Assert.Equal(issueSans.Fiche, issueAvec.Fiche);
        Assert.Null(issueAvec.Fiche.Qualification);
    }

    [Fact]
    public void Incident_sans_checklist_faits_ignores_relance_des_rubriques()
    {
        var fiche = IncidentClasse(Faits.Aucun);
        var tour = Valeur(DecisionsFiches.PreparerTour(fiche, Historique(), Id, "Ça ne marche plus", GrilleT1));

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseAvecFaits, Debut, Fin));

        Assert.Equal(Vide, issue.Fiche.Qualification);
        Assert.Equal("Merci.\n\nApplication ou service concerné : Quelle application ou quel équipement est concerné ?", issue.Tour.Message);
    }
}
