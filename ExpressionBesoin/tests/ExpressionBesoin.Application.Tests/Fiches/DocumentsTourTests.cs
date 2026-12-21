using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Application.Tests.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot PJ2 : décisions PURES du tour d'un envoi de documents (DEB-Q391, DEB-Q393, DEB-Q394, DEB-Q395, DEB-Q396) :
/// recevabilité, préparation (mention enregistrée, textes lus à ce tour seulement), texte du classifieur, triage sans
/// arrêt sur « incertain », intitulé jamais tiré de la mention, métadonnées posées. Attendus écrits à la main.
/// </summary>
public sealed class DocumentsTourTests
{
    private static readonly DateTimeOffset Debut = new(2026, 12, 21, 21, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 12, 21, 21, 0, 5, TimeSpan.Zero);

    private static readonly EnvoiLu Envoi = EnvoiDocumentsTests.Envoi;

    private static readonly string Mention = DecisionsDocuments.Mention(Envoi);

    private static TourPrepare Documents(FicheBesoin fiche) => DecisionsFiches.PreparerDocuments(fiche, Envoi, GrilleT1, null);

    // --- Recevabilité (DEB-Q374, DEB-Q397) ---

    [Fact]
    public void Recevable_brouillon_sans_echange()
    {
        Assert.Equal(Brouillon(), Valeur(DecisionsFiches.Recevable(Brouillon(), ListeImmuable<Echange>.Vide, Id)));
    }

    [Fact]
    public void Non_recevable_fiche_absente_non_modifiable_ou_deja_dialoguee()
    {
        Assert.Equal("fiche.introuvable", CodeRefus(DecisionsFiches.Recevable(null, ListeImmuable<Echange>.Vide, Id)));
        Assert.Equal("fiche.nonModifiable", CodeRefus(DecisionsFiches.Recevable(Soumise(), ListeImmuable<Echange>.Vide, Id)));
        Assert.Equal(
            "document.ficheDialoguee",
            CodeRefus(DecisionsFiches.Recevable(Brouillon(), Historique(new Echange(AuteurEchange.Agent, "Bonjour", CreeeLe)), Id)));
    }

    // --- Préparation (DEB-Q370, DEB-Q391, DEB-Q395) ---

    [Fact]
    public void Preparer_message_mention_et_textes_au_contexte_du_seul_tour()
    {
        var tour = Documents(Brouillon());

        Assert.Equal(Mention, tour.Contexte.Message);
        Assert.Same(Envoi.Documents, tour.Contexte.Documents);
        Assert.Empty(tour.Contexte.Historique);
        Assert.Equal(10, tour.Contexte.Manquantes.Count);
        Assert.Null(tour.Contexte.Incident);
        Assert.Equal(Brouillon(), tour.Fiche);
    }

    [Fact]
    public void Tour_ordinaire_sans_documents()
    {
        Assert.Null(Valeur(DecisionsFiches.PreparerTour(Brouillon(), ListeImmuable<Echange>.Vide, Id, "Une souris", GrilleT1)).Contexte.Documents);
    }

    // --- Texte du classifieur (DEB-Q375, DEB-Q394, DEB-Q409) ---

    [Fact]
    public void Demande_initiale_d_un_envoi_les_documents_encadres()
    {
        Assert.Equal(EnvoiDocumentsTests.TexteEncadre, DecisionsFiches.DemandeInitiale(Documents(Brouillon())));
    }

    [Fact]
    public void Nouvel_essai_apres_un_envoi_la_mention_n_est_pas_une_demande()
    {
        var question = Triage.AvecClassementManquant("Application ou service concerné : Quelle application ?");
        var seulementLaMention = Valeur(DecisionsFiches.PreparerTour(
            Brouillon(),
            Historique(new Echange(AuteurEchange.Agent, Mention, CreeeLe), new Echange(AuteurEchange.IA, question, CreeeLe)),
            Id,
            "Le logiciel de paie",
            GrilleT1));
        var puisUneReponse = Valeur(DecisionsFiches.PreparerTour(
            Brouillon(),
            Historique(
                new Echange(AuteurEchange.Agent, Mention, CreeeLe),
                new Echange(AuteurEchange.IA, question, CreeeLe),
                new Echange(AuteurEchange.Agent, "Le logiciel de paie", CreeeLe),
                new Echange(AuteurEchange.IA, question, CreeeLe)),
            Id,
            "Tous les agents",
            GrilleT1));

        Assert.Equal("Le logiciel de paie", DecisionsFiches.DemandeInitiale(seulementLaMention));
        Assert.Equal("Le logiciel de paie", DecisionsFiches.DemandeInitiale(puisUneReponse));
    }

    // --- Triage (DEB-Q393) ---

    [Fact]
    public void Incertain_sur_un_envoi_poursuivi_classement_non_net_pose()
    {
        var (tour, arret, manquant) = DecisionsFiches.Trier(Documents(Brouillon()), new EssaiClassement(ClasseIncertain));

        Assert.Null(arret);
        Assert.False(manquant);
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, false), tour.Fiche.Classement);
        Assert.Same(Envoi.Documents, tour.Contexte.Documents);
        Assert.Equal(Mention, tour.Contexte.Message);
    }

    [Fact]
    public void Incertain_sans_categorie_sur_un_envoi_poursuivi_classement_manquant()
    {
        const string Incertain = """{ "categorie": "aucune", "perimetre": "incertain", "justification": "« ? »" }""";

        var (tour, arret, manquant) = DecisionsFiches.Trier(Documents(Brouillon()), new EssaiClassement(Incertain));

        Assert.Null(arret);
        Assert.True(manquant);
        Assert.Null(tour.Fiche.Classement);
        Assert.Same(Envoi.Documents, tour.Contexte.Documents);
    }

    [Fact]
    public void Incertain_sur_un_message_arret_sur_la_question_fixe_inchange()
    {
        var message = Valeur(DecisionsFiches.PreparerTour(Brouillon(), ListeImmuable<Echange>.Vide, Id, DemandeVisio, GrilleT1));

        var (_, arret, _) = DecisionsFiches.Trier(message, new EssaiClassement(ClasseIncertain));

        Assert.NotNull(arret);
        Assert.Equal(Triage.QuestionPerimetre, arret.Message);
    }

    [Fact]
    public void Hors_perimetre_sur_un_envoi_arret_sans_lecture()
    {
        var (_, arret, _) = DecisionsFiches.Trier(Documents(Brouillon()), new EssaiClassement(ClasseHorsPerimetre));

        Assert.NotNull(arret);
        Assert.True(arret.HorsPerimetre);
        Assert.Equal(Dialogue.HorsPerimetre, arret.Message);
    }

    [Fact]
    public void Oui_sur_un_envoi_classement_net_textes_gardes()
    {
        var (tour, arret, _) = DecisionsFiches.Trier(Documents(Brouillon()), new EssaiClassement(ClasseMateriel));

        Assert.Null(arret);
        Assert.Equal(new Classement(Categorie.Materiel, true), tour.Fiche.Classement);
        Assert.Equal(8, tour.Contexte.Manquantes.Count);
        Assert.Same(Envoi.Documents, tour.Contexte.Documents);
    }

    // --- Conclusion (DEB-Q391) et métadonnées (DEB-Q396) ---

    [Fact]
    public void Demande_de_l_agent_vraie_au_premier_message_seulement_jamais_pour_un_envoi()
    {
        Assert.False(DecisionsFiches.DemandeDeLAgent(Documents(Brouillon())));
        Assert.True(DecisionsFiches.DemandeDeLAgent(Valeur(DecisionsFiches.PreparerTour(Brouillon(), ListeImmuable<Echange>.Vide, Id, "Une souris", GrilleT1))));
    }

    /// <summary>La mention est courte et d'une ligne : sans la garde, elle deviendrait l'intitulé proposé (lot A8c).</summary>
    [Fact]
    public void Conclure_un_envoi_mention_enregistree_jamais_proposee_comme_intitule()
    {
        var court = new EnvoiLu(ListeImmuable<DocumentExtrait>.De([Envoi.Documents[1]]), 12);
        var tour = DecisionsFiches.PreparerDocuments(Brouillon(), court, GrilleT1, null);

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseSansProposition, Debut, Fin));

        Assert.Equal("Document joint : notes.md (12 caractères)", issue.Echanges[0].Texte);
        Assert.Equal(AuteurEchange.Agent, issue.Echanges[0].Auteur);
        Assert.Equal(Champ.Initial, issue.Fiche.ChampDe(Rubrique.Intitule));
        Assert.Equal(5000, issue.Tour.DureeMs);
    }

    [Fact]
    public void Joindre_metadonnees_sur_la_fiche_ecrite_et_sur_celle_du_tour()
    {
        var issue = Valeur(DecisionsFiches.ConclureTour(Documents(Brouillon()), ReponseAvecPropositions, Debut, Fin));

        var jointe = DecisionsFiches.Joindre(issue, Envoi);

        var attendus = new[]
        {
            new DocumentJoint("compte-rendu réunion.docx", "docx", 37008, "1111111111111111111111111111111111111111111111111111111111111111", 5822),
            new DocumentJoint("notes.md", "md", 120, "2222222222222222222222222222222222222222222222222222222222222222", 12),
        };
        Assert.Equal(attendus, jointe.Fiche.Documents!.ToArray());
        Assert.Same(jointe.Fiche, jointe.Tour.Fiche);
        Assert.Equal(issue.Fiche with { Documents = jointe.Fiche.Documents }, jointe.Fiche);
        Assert.Equal(issue.Echanges, jointe.Echanges);
        Assert.Equal(issue.Tour.Message, jointe.Tour.Message);
    }
}
