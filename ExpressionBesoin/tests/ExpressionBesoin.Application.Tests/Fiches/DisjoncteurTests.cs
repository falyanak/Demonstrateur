using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot HP2 (chantier HP, DEB-Q342, DEB-Q343, DEB-Q350) : disjoncteur relu dans l'historique écrit, puis parcours joués
/// par le service, appels du classifieur et de l'IA COMPTÉS (critère 3 du plan-v4 §7.4 : aucun appel au tour de la
/// réponse fixe, un au tour suivant). Depuis HY18 (DEB-Q459), une demande présentée après un refus est jugée par le classifieur. Attendus de la règle : réplique Python indépendante (<c>replique_hp2.py</c>).
/// </summary>
public sealed class DisjoncteurTests
{
    private const string MessageAgent = "Je voudrais une recette de cuisine.";

    private const string Marque = Dialogue.HorsPerimetre + Dialogue.Separateur;

    private static TourPrepare Preparer(params Echange[] historique) =>
        Valeur(DecisionsFiches.PreparerTour(Brouillon(), Historique(historique), Id, "Et pour le dessert ?", GrilleT1));

    private static Echange DeLAgent() => new(AuteurEchange.Agent, MessageAgent, CreeeLe);

    private static Echange DeLApplication(string texte) => new(AuteurEchange.IA, texte, CreeeLe);

    // --- Décision pure sur l'historique ---

    [Fact]
    public void Deux_tours_hors_perimetre_marques_donnent_la_reponse_fixe_sans_toucher_la_fiche()
    {
        var tour = Preparer(
            DeLAgent(), DeLApplication(Dialogue.HorsPerimetre),
            DeLAgent(), DeLApplication(Marque + "Je ne donne pas de recettes."));

        var suite = DecisionsFiches.Disjoncter(tour);

        Assert.Equal(new SuiteTriage(tour, new ArretTriage(tour.Fiche, ToursHorsPerimetre.ReponseFixe, true)), suite);
    }

    [Fact]
    public void Un_seul_tour_hors_perimetre_laisse_le_tour_ordinaire() =>
        Assert.Null(DecisionsFiches.Disjoncter(Preparer(DeLAgent(), DeLApplication(Dialogue.HorsPerimetre))));

    [Fact]
    public void Historique_vide_ou_sans_message_de_l_application_laisse_le_tour_ordinaire()
    {
        Assert.Null(DecisionsFiches.Disjoncter(Preparer()));
        Assert.Null(DecisionsFiches.Disjoncter(Preparer(DeLAgent(), DeLAgent())));
    }

    [Fact]
    public void Historique_anterieur_a_HP2_non_marque_jamais_coupe()
    {
        var tour = Preparer(
            DeLAgent(), DeLApplication("Cela ne relève pas du service informatique."),
            DeLAgent(), DeLApplication("Je ne peux pas vous donner de recette."));

        Assert.Null(DecisionsFiches.Disjoncter(tour));
    }

    [Fact]
    public void Message_dans_le_sujet_entre_deux_tours_hors_perimetre_remet_a_zero() =>
        Assert.Null(DecisionsFiches.Disjoncter(Preparer(
            DeLAgent(), DeLApplication(Marque + "a"),
            DeLAgent(), DeLApplication("Quelle application est concernée ?"),
            DeLAgent(), DeLApplication(Marque + "b"))));

    [Fact]
    public void Tour_hors_perimetre_apres_une_reponse_fixe_redonne_la_reponse_fixe() =>
        Assert.NotNull(DecisionsFiches.Disjoncter(Preparer(
            DeLAgent(), DeLApplication(Marque + "a"),
            DeLAgent(), DeLApplication(Marque + "b"),
            DeLAgent(), DeLApplication(ToursHorsPerimetre.ReponseFixe),
            DeLAgent(), DeLApplication(Marque + "c"))));

    [Fact]
    public void Reponse_fixe_en_dernier_laisse_lire_le_message_suivant() =>
        Assert.Null(DecisionsFiches.Disjoncter(Preparer(
            DeLAgent(), DeLApplication(Marque + "a"),
            DeLAgent(), DeLApplication(Marque + "b"),
            DeLAgent(), DeLApplication(ToursHorsPerimetre.ReponseFixe))));

    [Fact]
    public void Marque_reconnue_derriere_un_classement_manquant() =>
        Assert.NotNull(DecisionsFiches.Disjoncter(Preparer(
            DeLAgent(), DeLApplication(Triage.AvecClassementManquant(Marque + "a")),
            DeLAgent(), DeLApplication(Marque + "b"))));

    [Fact]
    public void Notes_de_l_application_seules_du_plus_recent_au_plus_ancien()
    {
        var historique = Historique(
            DeLAgent(), DeLApplication("Bienvenue"),
            DeLAgent(), DeLApplication(Marque + "a"),
            DeLAgent(), DeLApplication(ToursHorsPerimetre.ReponseFixe),
            DeLAgent());

        Assert.Equal(
            new[] { NoteTour.ReponseFixe, NoteTour.HorsPerimetre, NoteTour.Autre },
            DecisionsFiches.NotesDuPlusRecent(historique).ToArray());
    }

    // --- Parcours joués par le service : appels comptés ---

    private sealed record Banc(DepotEnMemoire Depot, AssistantScenarise Assistant, ClassifieurScenarise Classifieur, ServiceFiches Service)
    {
        public (int Classifieur, int Assistant) Appels => (Classifieur.Recus.Count, Assistant.Recus.Count);
    }

    /// <summary>Classifieur qui dit « hors périmètre » (arrêt du triage au premier message) ; horloge de 4 s par lecture.</summary>
    private static Banc Monter(bool differe, params string[] reponses)
    {
        var depot = new DepotEnMemoire(differe);
        var assistant = new AssistantScenarise(differe, reponses);
        var classifieur = new ClassifieurScenarise(differe, ClasseHorsPerimetre);
        var service = new ServiceFiches(
            depot,
            assistant,
            new GenerateurFactice(differe),
            new ReferentielFictif(differe),
            new HorlogeReglee(Maintenant) { Pas = TimeSpan.FromSeconds(4) },
            FuseauPlusUneHeure,
            () => Id,
            classifieur,
            GrilleT1);
        depot.Placer(Brouillon());
        return new Banc(depot, assistant, classifieur, service);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Recette_de_cuisine_puis_retour_dans_le_sujet(bool differe)
    {
        var banc = Monter(differe, ReponseSansProposition);

        var premier = Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Je voudrais une recette de cuisine.", Annulation));
        Assert.Equal((Dialogue.HorsPerimetre, true, (1, 0)), (premier.Message, premier.HorsPerimetre, banc.Appels));

        var second = Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Pourtant un service informatique met à jour des versions.", Annulation));
        Assert.Equal((true, (2, 0)), (second.HorsPerimetre, banc.Appels));
        Assert.Equal(NoteTour.HorsPerimetre, ToursHorsPerimetre.Noter(second.Message));
        var ficheAvant = banc.Depot.FicheDe(Id);

        var fixe = Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Une recette de gratin, s'il vous plaît.", Annulation));
        Assert.Equal((ToursHorsPerimetre.ReponseFixe, true, (2, 0)), (fixe.Message, fixe.HorsPerimetre, banc.Appels));
        Assert.Empty(fixe.Ecartees);
        Assert.Equal<long?>(4000L, fixe.DureeMs);
        Assert.Equal(ficheAvant, banc.Depot.FicheDe(Id));
        Assert.Equal(
            new[]
            {
                new Echange(AuteurEchange.Agent, "Une recette de gratin, s'il vous plaît.", Maintenant.AddSeconds(16)),
                new Echange(AuteurEchange.IA, ToursHorsPerimetre.ReponseFixe, Maintenant.AddSeconds(20)),
            },
            banc.Depot.HistoriqueDe(Id).Skip(4).ToArray());

        banc.Classifieur.Reponse = ClasseIncident;
        var retour = Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Mon ordinateur portable ne démarre plus.", Annulation));
        Assert.Equal((false, (3, 1)), (retour.HorsPerimetre, banc.Appels));
        Assert.Equal("Mon ordinateur portable ne démarre plus.", banc.Classifieur.Recus[2]);
        Assert.Equal("Mon ordinateur portable ne démarre plus.", banc.Assistant.Recus[0].Message);
        Assert.Equal(new Classement(Categorie.AssistancePoste, true), banc.Depot.FicheDe(Id)!.Classement);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Agent_qui_insiste_un_appel_pour_deux_messages(bool differe)
    {
        var banc = Monter(differe);

        await banc.Service.EnvoyerMessage(Id, Testeur, "Une recette, vite.", Annulation);
        await banc.Service.EnvoyerMessage(Id, Testeur, "Une recette, j'ai dit.", Annulation);
        var troisieme = Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Une recette !", Annulation));
        var quatrieme = Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Toujours une recette.", Annulation));
        var cinquieme = Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Encore une recette.", Annulation));

        Assert.Equal(
            (ToursHorsPerimetre.ReponseFixe, true, ToursHorsPerimetre.ReponseFixe, (3, 0)),
            (troisieme.Message, quatrieme.HorsPerimetre, cinquieme.Message, banc.Appels));
        Assert.Equal(NoteTour.HorsPerimetre, ToursHorsPerimetre.Noter(quatrieme.Message));
        Assert.Equal(10, banc.Depot.HistoriqueDe(Id).Count);
    }
}
