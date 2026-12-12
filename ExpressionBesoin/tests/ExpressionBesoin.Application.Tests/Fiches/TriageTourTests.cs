using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot T2 : décisions pures du triage d'un tour (DEB-Q201 à DEB-Q205) et du contexte selon la grille (DEB-Q194).
/// Attendus écrits à la main d'après la grille T1 (réplique Python de l'ordre de questionnement). Lot K2 : essai du
/// classifieur, nouvel essai borné, classement rattrapé et classement manquant signalé (DEB-Q232 à DEB-Q237).
/// </summary>
public sealed class TriageTourTests
{
    private static readonly DateTimeOffset Debut = new(2026, 11, 29, 21, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 11, 29, 21, 0, 3, TimeSpan.Zero);

    private static TourPrepare Preparer(FicheBesoin fiche, string message, params Echange[] historique) =>
        Valeur(DecisionsFiches.PreparerTour(fiche, Historique(historique), Id, message, GrilleT1));

    private static EssaiClassement Essai(string? texte) => new(texte);

    private const string QuestionApplication = "Application ou service concerné : Quelle application ou quel équipement est concerné ?";

    /// <summary>Historique après <paramref name="echecs"/> essais manqués du classement (premier message, puis réponses de l'agent).</summary>
    private static Echange[] ApresEchecs(int echecs) =>
    [
        new(AuteurEchange.Agent, "Il me faudrait une souris", CreeeLe),
        .. Enumerable.Range(0, echecs).SelectMany(rang => new[]
        {
            new Echange(AuteurEchange.IA, Triage.AvecClassementManquant(QuestionApplication), CreeeLe),
            new Echange(AuteurEchange.Agent, "réponse " + rang, CreeeLe),
        }).SkipLast(1),
    ];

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

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    [InlineData(4, false)]
    public void Nouvel_essai_apres_un_essai_manque_borne_a_trois_essais(int echecs, bool attendu)
    {
        var tour = Preparer(Brouillon(), "Pour mon poste", ApresEchecs(echecs));

        Assert.Equal(echecs, DecisionsFiches.EchecsClassement(tour.Contexte.Historique));
        Assert.Equal(attendu, DecisionsFiches.AClasser(tour));
    }

    [Fact]
    public void Pas_de_nouvel_essai_pour_une_fiche_classee_ni_apres_un_arret_du_triage()
    {
        var horsPerimetre = new[]
        {
            new Echange(AuteurEchange.Agent, "Ma trottinette de service a un pneu crevé", CreeeLe),
            new Echange(AuteurEchange.IA, Dialogue.HorsPerimetre, CreeeLe),
        };

        Assert.False(DecisionsFiches.AClasser(Preparer(Classee(Categorie.Materiel, nette: false), "Pour mon poste", ApresEchecs(1))));
        Assert.False(DecisionsFiches.AClasser(Preparer(Brouillon(), "C'est urgent", horsPerimetre)));
    }

    [Fact]
    public void Echecs_comptes_sur_les_messages_de_l_application_seulement()
    {
        var historique = Historique(
            new Echange(AuteurEchange.Agent, Triage.AvecClassementManquant("recopié par l'agent"), CreeeLe),
            new Echange(AuteurEchange.IA, QuestionApplication, CreeeLe),
            new Echange(AuteurEchange.IA, Triage.AvecClassementManquant(QuestionApplication), CreeeLe));

        Assert.Equal(1, DecisionsFiches.EchecsClassement(historique));
        Assert.Equal(0, DecisionsFiches.EchecsClassement(Historique()));
    }

    [Fact]
    public void Demande_initiale_relue_dans_l_historique()
    {
        Assert.Equal("Il me faudrait une souris", DecisionsFiches.DemandeInitiale(Preparer(Brouillon(), "Il me faudrait une souris")));
        Assert.Equal("Il me faudrait une souris", DecisionsFiches.DemandeInitiale(Preparer(Brouillon(), "Pour mon poste", ApresEchecs(2))));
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
    public void Reponse_illisible_du_classifieur_mode_degrade_signale(string texte)
    {
        var tour = Preparer(Brouillon(), "Il me faudrait une souris");

        Assert.Equal(new SuiteTriage(tour, null, true), DecisionsFiches.Trier(tour, Essai(texte)));
    }

    [Fact]
    public void Panne_du_classifieur_mode_degrade_signale()
    {
        var tour = Preparer(Brouillon(), "Il me faudrait une souris");

        Assert.Equal(new SuiteTriage(tour, null, true), DecisionsFiches.Trier(tour, Essai(null)));
    }

    [Fact]
    public void Oui_classe_la_fiche_nette_et_recalcule_le_contexte()
    {
        var tour = Preparer(Brouillon(), "Il me faudrait une souris");

        var suite = DecisionsFiches.Trier(tour, Essai(ClasseMateriel));

        Assert.Null(suite.Arret);
        Assert.False(suite.ClassementManquant);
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
    public void Oui_sans_categorie_le_tour_continue_sans_classement_signale()
    {
        var tour = Preparer(Brouillon(), "Il me faudrait une souris");

        var suite = DecisionsFiches.Trier(tour, Essai("""{ "categorie": "aucune", "perimetre": "oui" }"""));

        Assert.Equal(new SuiteTriage(tour, null, true), suite);
    }

    [Fact]
    public void Non_arrete_le_tour_hors_perimetre_fiche_inchangee()
    {
        var tour = Preparer(Brouillon(), "Ma trottinette de service a un pneu crevé");

        var suite = DecisionsFiches.Trier(tour, Essai(ClasseHorsPerimetre));

        Assert.Equal(new SuiteTriage(tour, new ArretTriage(Brouillon(), "Cette demande ne relève pas du service informatique.", true)), suite);
    }

    [Fact]
    public void Incertain_arrete_le_tour_sur_la_question_fixe_classement_non_net()
    {
        var tour = Preparer(Brouillon(), DemandeVisio);

        var suite = DecisionsFiches.Trier(tour, Essai(ClasseIncertain));

        Assert.Same(tour, suite.Tour);
        Assert.False(suite.ClassementManquant);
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

        Assert.Equal(new SuiteTriage(tour, null), DecisionsFiches.Trier(tour, Essai(ClasseHorsPerimetre)));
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

    // --- Classement rattrapé après le premier message (lot K2, DEB-Q234) ---

    [Fact]
    public void Rattrape_oui_classe_net_et_applique_la_grille()
    {
        var tour = Preparer(Brouillon(), "Pour mon poste", ApresEchecs(1));

        var suite = DecisionsFiches.Trier(tour, Essai(ClasseMateriel));

        Assert.Equal(new SuiteTriage(suite.Tour, null), suite);
        Assert.Equal(new Classement(Categorie.Materiel, true), suite.Tour.Fiche.Classement);
        Assert.Equal("Pour mon poste", suite.Tour.Contexte.Message);
        Assert.Equal(tour.Contexte.Historique, suite.Tour.Contexte.Historique);
        Assert.Equal(8, suite.Tour.Contexte.Manquantes.Count);
    }

    [Theory]
    [InlineData("""{ "categorie": "reseauTelephonie", "perimetre": "incertain" }""")]
    [InlineData("""{ "categorie": "reseauTelephonie", "perimetre": "non" }""")]
    public void Rattrape_incertain_ou_non_sans_arret_classement_non_net_dix_rubriques(string texte)
    {
        var tour = Preparer(Brouillon(), "Pour la salle du conseil", ApresEchecs(2));

        var suite = DecisionsFiches.Trier(tour, Essai(texte));

        Assert.Null(suite.Arret);
        Assert.False(suite.ClassementManquant);
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, false), suite.Tour.Fiche.Classement);
        Assert.Equal(10, suite.Tour.Contexte.Manquantes.Count);
        Assert.Equal(tour.Fiche.Champs, suite.Tour.Fiche.Champs);
    }

    [Theory]
    [InlineData(ClasseHorsPerimetre)]
    [InlineData("""{ "categorie": "aucune", "perimetre": "incertain" }""")]
    [InlineData("pas du json")]
    public void Rattrape_sans_categorie_ou_illisible_sans_arret_signale(string texte)
    {
        var tour = Preparer(Brouillon(), "Pour mon poste", ApresEchecs(1));

        Assert.Equal(new SuiteTriage(tour, null, true), DecisionsFiches.Trier(tour, Essai(texte)));
    }

    // --- Classement manquant signalé (lot K2, DEB-Q232) ---

    [Fact]
    public void Signaler_place_la_phrase_en_tete_du_message_rendu_et_enregistre()
    {
        var issue = Valeur(DecisionsFiches.ConclureTour(Preparer(Brouillon(), "Il me faudrait une souris"), ReponseSansProposition, Debut, Fin));

        var signalee = DecisionsFiches.Signaler(issue);

        var attendu = "La catégorie de la demande n'a pas pu être déterminée : vous pouvez la choisir dans la fiche.\n\n" + issue.Tour.Message;
        Assert.Equal(attendu, signalee.Tour.Message);
        Assert.Equal(
            new[]
            {
                new Echange(AuteurEchange.Agent, "Il me faudrait une souris", Debut),
                new Echange(AuteurEchange.IA, attendu, Fin),
            },
            signalee.Echanges.ToArray());
        Assert.Equal(issue.Fiche, signalee.Fiche);
        Assert.Equal(issue.Tour with { Message = attendu }, signalee.Tour);
        Assert.Equal(1, DecisionsFiches.EchecsClassement(signalee.Echanges));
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
        // Lot Z1 (DEB-Q316) : un tour arrêté par le triage dure de l'échange de l'agent à celui de l'application (3 s).
        Assert.Equal(new TourDialogue(Triage.QuestionPerimetre, false, ListeImmuable<PropositionEcartee>.Vide, fiche, 3000), issue.Tour);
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
