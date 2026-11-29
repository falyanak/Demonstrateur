using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot T2 : décisions pures du triage d'un tour (DEB-Q201 à DEB-Q205) et du contexte selon la grille (DEB-Q194).
/// Attendus écrits à la main d'après la grille T1 (réplique Python de l'ordre de questionnement).
/// </summary>
public sealed class TriageTourTests
{
    private static readonly DateTimeOffset Debut = new(2026, 11, 29, 21, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 11, 29, 21, 0, 3, TimeSpan.Zero);

    private static TourPrepare Preparer(FicheBesoin fiche, string message, params Echange[] historique) =>
        Valeur(DecisionsFiches.PreparerTour(fiche, Historique(historique), Id, message, GrilleT1));

    private static FicheBesoin Remplir(FicheBesoin fiche, params Rubrique[] rubriques) =>
        rubriques.Aggregate(fiche, (courante, rubrique) => Saisir(courante, rubrique, "valeur de " + Catalogue.Definition(rubrique).Code));

    // --- Contexte selon la grille ---

    [Fact]
    public void Contexte_d_une_fiche_classee_suit_la_grille()
    {
        var contexte = Preparer(Classee(Categorie.ComptesAcces), "Mon mot de passe a expiré").Contexte;

        Assert.Equal(
            new[] { "application", "intitule", "resume", "situationActuelle", "resultatRecherche", "utilisateursConcernes", "processusMetier" },
            contexte.Manquantes.ToArray());
        Assert.Equal("application", contexte.ProchaineRubrique);
        Assert.Equal(
            new[] { "application", "intitule", "situationActuelle", "resultatRecherche", "utilisateursConcernes", "processusMetier" },
            contexte.AQuestionner.ToArray());
        Assert.Equal(7, contexte.Rubriques.Count(etat => etat.Obligatoire));
        Assert.False(contexte.Rubriques.Single(etat => etat.Code == "difficultes").Obligatoire);
    }

    [Fact]
    public void Contexte_sans_classement_identique_avec_ou_sans_grille()
    {
        var avecGrille = Preparer(Brouillon(), "Bonjour").Contexte;
        var sansGrille = Valeur(DecisionsFiches.PreparerTour(Brouillon(), Historique(), Id, "Bonjour")).Contexte;

        Assert.Equal(sansGrille, avecGrille);
        Assert.Equal(10, avecGrille.Manquantes.Count);
    }

    // --- Faut-il classer ? (DEB-Q195, DEB-Q203) ---

    [Fact]
    public void Classer_au_premier_message_d_une_fiche_sans_classement()
    {
        Assert.True(DecisionsFiches.AClasser(Preparer(Brouillon(), "Il me faudrait une souris")));
    }

    [Fact]
    public void Ne_pas_classer_apres_un_premier_message_ni_une_fiche_classee()
    {
        Assert.False(DecisionsFiches.AClasser(Preparer(Brouillon(), "oui", QuestionPosee())));
        Assert.False(DecisionsFiches.AClasser(Preparer(Classee(Categorie.Materiel), "Il me faudrait une souris")));
    }

    // --- Triage ---

    [Fact]
    public void Sans_reponse_du_classifieur_le_tour_continue_tel_quel()
    {
        var tour = Preparer(Brouillon(), "Il me faudrait une souris");

        Assert.Equal(new SuiteTriage(tour, null), DecisionsFiches.Trier(tour, null));
    }

    [Theory]
    [InlineData("pas du json")]
    [InlineData("""{ "categorie": "materiel", "perimetre": "peut-être" }""")]
    public void Reponse_illisible_du_classifieur_mode_degrade(string texte)
    {
        var tour = Preparer(Brouillon(), "Il me faudrait une souris");

        Assert.Equal(new SuiteTriage(tour, null), DecisionsFiches.Trier(tour, texte));
    }

    [Fact]
    public void Oui_classe_la_fiche_nette_et_recalcule_le_contexte()
    {
        var tour = Preparer(Brouillon(), "Il me faudrait une souris");

        var suite = DecisionsFiches.Trier(tour, ClasseMateriel);

        Assert.Null(suite.Arret);
        Assert.Equal(new Classement(Categorie.Materiel, true), suite.Tour.Fiche.Classement);
        Assert.Equal(tour.Fiche.Champs, suite.Tour.Fiche.Champs);
        Assert.Same(GrilleT1, suite.Tour.Grille);
        Assert.Equal("Il me faudrait une souris", suite.Tour.Contexte.Message);
        Assert.Equal(
            new[] { "application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "utilisateursConcernes", "processusMetier" },
            suite.Tour.Contexte.Manquantes.ToArray());
        Assert.Equal(
            new[] { "application", "intitule", "situationActuelle", "difficultes", "resultatRecherche", "utilisateursConcernes", "processusMetier" },
            suite.Tour.Contexte.AQuestionner.ToArray());
    }

    [Fact]
    public void Oui_sans_categorie_le_tour_continue_sans_classement()
    {
        var tour = Preparer(Brouillon(), "Il me faudrait une souris");

        var suite = DecisionsFiches.Trier(tour, """{ "categorie": "aucune", "perimetre": "oui" }""");

        Assert.Equal(new SuiteTriage(tour, null), suite);
    }

    [Fact]
    public void Non_arrete_le_tour_hors_perimetre_fiche_inchangee()
    {
        var tour = Preparer(Brouillon(), "Ma trottinette de service a un pneu crevé");

        var suite = DecisionsFiches.Trier(tour, ClasseHorsPerimetre);

        Assert.Equal(new SuiteTriage(tour, new ArretTriage(Brouillon(), "Cette demande ne relève pas du service informatique.", true)), suite);
    }

    [Fact]
    public void Incertain_arrete_le_tour_sur_la_question_fixe_classement_non_net()
    {
        var tour = Preparer(Brouillon(), DemandeVisio);

        var suite = DecisionsFiches.Trier(tour, ClasseIncertain);

        Assert.Same(tour, suite.Tour);
        var arret = Assert.IsType<ArretTriage>(suite.Arret);
        Assert.Equal(Triage.QuestionPerimetre, arret.Message);
        Assert.False(arret.HorsPerimetre);
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, false), arret.Fiche.Classement);
        Assert.Equal(Brouillon().Champs, arret.Fiche.Champs);
    }

    [Theory]
    [InlineData("non")]
    [InlineData("Non, c'est pour le mobilier de la salle")]
    public void Reponse_non_a_la_question_fixe_arrete_hors_perimetre(string reponse)
    {
        var fiche = Classee(Categorie.ReseauTelephonie, nette: false);
        var tour = Preparer(fiche, reponse, QuestionPosee());

        Assert.Equal(new SuiteTriage(tour, new ArretTriage(fiche, Dialogue.HorsPerimetre, true)), DecisionsFiches.Trier(tour, null));
    }

    [Fact]
    public void Autre_reponse_a_la_question_fixe_le_tour_continue_sans_relire_de_classement()
    {
        var tour = Preparer(Classee(Categorie.ReseauTelephonie, nette: false), "oui, l'écran et la caméra", QuestionPosee());

        Assert.Equal(new SuiteTriage(tour, null), DecisionsFiches.Trier(tour, ClasseHorsPerimetre));
    }

    [Fact]
    public void Question_fixe_reconnue_dans_le_dernier_message_de_l_application_seulement()
    {
        var ancienne = new Echange(AuteurEchange.IA, Triage.QuestionPerimetre, CreeeLe);
        var reponse = new Echange(AuteurEchange.Agent, "oui", CreeeLe);
        var relance = new Echange(AuteurEchange.IA, "Situation actuelle : Que se passe-t-il aujourd'hui, concrètement ?", CreeeLe);

        Assert.True(DecisionsFiches.AttendReponse(Historique(QuestionPosee())));
        Assert.False(DecisionsFiches.AttendReponse(Historique([.. QuestionPosee(), reponse, relance])));
        Assert.False(DecisionsFiches.AttendReponse(Historique(new Echange(AuteurEchange.Agent, Triage.QuestionPerimetre, CreeeLe))));
        Assert.False(DecisionsFiches.AttendReponse(Historique()));
        Assert.True(DecisionsFiches.AttendReponse(Historique(reponse, ancienne)));
    }

    // --- Arrêt ---

    [Fact]
    public void Arreter_rend_deux_echanges_et_le_message_de_l_application()
    {
        var tour = Preparer(Brouillon(), DemandeVisio);
        var fiche = Classee(Categorie.ReseauTelephonie, nette: false);

        var issue = DecisionsFiches.Arreter(tour, new ArretTriage(fiche, Triage.QuestionPerimetre, false), Debut, Fin);

        Assert.Equal(fiche, issue.Fiche);
        Assert.Equal(
            new[]
            {
                new Echange(AuteurEchange.Agent, DemandeVisio, Debut),
                new Echange(AuteurEchange.IA, Triage.QuestionPerimetre, Fin),
            },
            issue.Echanges.ToArray());
        Assert.Equal(new TourDialogue(Triage.QuestionPerimetre, false, ListeImmuable<PropositionEcartee>.Vide, fiche), issue.Tour);
    }

    // --- Conclusion selon la grille ---

    [Fact]
    public void ConclureTour_questionne_selon_la_grille()
    {
        var fiche = Remplir(
            Classee(Categorie.Materiel),
            Rubrique.Application, Rubrique.Intitule, Rubrique.SituationActuelle, Rubrique.Difficultes, Rubrique.ResultatRecherche);

        var avecGrille = Valeur(DecisionsFiches.ConclureTour(Preparer(fiche, "Bonjour"), ReponseSansProposition, Debut, Fin));
        var sansGrille = Valeur(DecisionsFiches.ConclureTour(
            Valeur(DecisionsFiches.PreparerTour(fiche, Historique(), Id, "Bonjour")),
            ReponseSansProposition,
            Debut,
            Fin));

        Assert.Equal("Utilisateurs ou services concernés : Qui est concerné : vous seul, votre bureau, d'autres services ?", avecGrille.Tour.Message);
        Assert.Equal("Critères de réussite : À quoi verrez-vous que c'est réglé ?", sansGrille.Tour.Message);
    }

    // --- Soumission, catégorie ---

    [Fact]
    public void Soumettre_selon_la_grille()
    {
        var fiche = Remplir(
            Classee(Categorie.ComptesAcces),
            Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.ResultatRecherche,
            Rubrique.UtilisateursConcernes, Rubrique.ProcessusMetier);

        var soumise = Valeur(DecisionsFiches.Soumettre(fiche, true, null, Maintenant, FuseauPlusUneHeure, GrilleT1));

        Assert.Equal("EB-2026-0001", soumise.Numero);
        Assert.Equal(Statut.Soumise, soumise.Statut);
        Assert.Equal("soumission.incomplete", CodeRefus(DecisionsFiches.Soumettre(fiche, true, null, Maintenant, FuseauPlusUneHeure)));
    }

    [Fact]
    public void TrouverCategorie_casse_ignoree()
    {
        Assert.Equal(Categorie.Exploitation, Valeur(DecisionsFiches.TrouverCategorie("EXPLOITATION")));
    }

    [Theory]
    [InlineData("aucune")]
    [InlineData("mobilier")]
    public void TrouverCategorie_hors_liste_refuse(string code)
    {
        var resultat = DecisionsFiches.TrouverCategorie(code);

        Assert.Equal("categorie.inconnue", CodeRefus(resultat));
        Assert.Equal($"Catégorie inconnue : « {code} ».", MessageRefus(resultat));
    }
}
