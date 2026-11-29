using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot T2 : coquille du tour avec classifieur et grille (DEB-Q201, DEB-Q203 à DEB-Q205) : ce qui est appelé, écrit ou
/// non. Chaque parcours est joué en réponses immédiates et différées (branches des machines asynchrones).
/// </summary>
public sealed class ServiceFichesTriageTests
{
    private sealed record Banc(
        DepotEnMemoire Depot,
        AssistantScenarise Assistant,
        ClassifieurScenarise Classifieur,
        HorlogeReglee Horloge,
        ServiceFiches Service);

    /// <summary>Banc avec classifieur et grille T1 ; l'horloge avance de 4 s à chaque lecture.</summary>
    private static Banc Monter(bool differe, string classement, params string[] reponses)
    {
        var depot = new DepotEnMemoire(differe);
        var assistant = new AssistantScenarise(differe, reponses);
        var classifieur = new ClassifieurScenarise(differe, classement);
        var horloge = new HorlogeReglee(Maintenant) { Pas = TimeSpan.FromSeconds(4) };
        var service = new ServiceFiches(
            depot,
            assistant,
            new GenerateurFactice(differe),
            new ReferentielFictif(differe),
            horloge,
            FuseauPlusUneHeure,
            () => Id,
            classifieur,
            GrilleT1);
        return new Banc(depot, assistant, classifieur, horloge, service);
    }

    // --- Premier message ---

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Oui_classe_la_fiche_et_l_IA_questionne_selon_la_grille(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel, ReponseSansProposition);
        banc.Depot.Placer(Brouillon());

        var tour = Valeur(await banc.Service.EnvoyerMessage(Id, " Il me faudrait une souris ", Annulation));

        Assert.Equal(new[] { "Il me faudrait une souris" }, banc.Classifieur.Recus.ToArray());
        var contexte = Assert.Single(banc.Assistant.Recus);
        Assert.Equal(8, contexte.Manquantes.Count);
        Assert.DoesNotContain("criteresReussite", contexte.AQuestionner);
        Assert.Equal(new Classement(Categorie.Materiel, true), tour.Fiche.Classement);
        Assert.Equal(tour.Fiche, banc.Depot.FicheDe(Id));
        Assert.Equal(
            new[]
            {
                new Echange(AuteurEchange.Agent, "Il me faudrait une souris", Maintenant),
                new Echange(AuteurEchange.IA, tour.Message, Maintenant.AddSeconds(4)),
            },
            banc.Depot.HistoriqueDe(Id).ToArray());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Non_repond_hors_perimetre_sans_appeler_l_IA(bool differe)
    {
        var banc = Monter(differe, ClasseHorsPerimetre);
        banc.Depot.Placer(Brouillon());

        var tour = Valeur(await banc.Service.EnvoyerMessage(Id, "Ma trottinette de service a un pneu crevé", Annulation));

        Assert.Empty(banc.Assistant.Recus);
        Assert.True(tour.HorsPerimetre);
        Assert.Equal(Dialogue.HorsPerimetre, tour.Message);
        Assert.Empty(tour.Ecartees);
        Assert.Equal(Brouillon(), banc.Depot.FicheDe(Id));
        Assert.Equal(1, banc.Depot.Enregistrements);
        Assert.Equal(
            new[]
            {
                new Echange(AuteurEchange.Agent, "Ma trottinette de service a un pneu crevé", Maintenant),
                new Echange(AuteurEchange.IA, Dialogue.HorsPerimetre, Maintenant.AddSeconds(4)),
            },
            banc.Depot.HistoriqueDe(Id).ToArray());
        Assert.Empty(banc.Depot.TransitionsDe(Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Incertain_pose_la_question_fixe_sans_appeler_l_IA(bool differe)
    {
        var banc = Monter(differe, ClasseIncertain);
        banc.Depot.Placer(Brouillon());

        var tour = Valeur(await banc.Service.EnvoyerMessage(Id, DemandeVisio, Annulation));

        Assert.Empty(banc.Assistant.Recus);
        Assert.False(tour.HorsPerimetre);
        Assert.Equal(Triage.QuestionPerimetre, tour.Message);
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, false), banc.Depot.FicheDe(Id)!.Classement);
        Assert.Equal(Triage.QuestionPerimetre, banc.Depot.HistoriqueDe(Id)[1].Texte);
    }

    // --- Réponse à la question fixe ---

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Reponse_non_a_la_question_fixe_hors_perimetre_sans_classer_ni_appeler_l_IA(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel);
        var fiche = Classee(Categorie.ReseauTelephonie, nette: false);
        banc.Depot.Placer(fiche, Historique(QuestionPosee()));

        var tour = Valeur(await banc.Service.EnvoyerMessage(Id, "Non", Annulation));

        Assert.Empty(banc.Classifieur.Recus);
        Assert.Empty(banc.Assistant.Recus);
        Assert.True(tour.HorsPerimetre);
        Assert.Equal(Dialogue.HorsPerimetre, tour.Message);
        Assert.Equal(fiche, banc.Depot.FicheDe(Id));
        Assert.Equal(4, banc.Depot.HistoriqueDe(Id).Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Reponse_oui_a_la_question_fixe_appelle_l_IA_aux_dix_rubriques(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel, ReponseSansProposition);
        banc.Depot.Placer(Classee(Categorie.ReseauTelephonie, nette: false), Historique(QuestionPosee()));

        var tour = Valeur(await banc.Service.EnvoyerMessage(Id, "oui", Annulation));

        Assert.Empty(banc.Classifieur.Recus);
        var contexte = Assert.Single(banc.Assistant.Recus);
        Assert.Equal(10, contexte.Manquantes.Count);
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, false), tour.Fiche.Classement);
        Assert.Equal("Application ou service concerné : Quelle application ou quel équipement est concerné ?", tour.Message);
    }

    // --- Messages suivants, pannes ---

    [Fact]
    public async Task Apres_le_premier_message_le_classifieur_n_est_plus_appele()
    {
        var banc = Monter(false, ClasseMateriel, ReponseSansProposition);
        banc.Depot.Placer(Brouillon(), Historique(new Echange(AuteurEchange.Agent, "Bonjour", CreeeLe), new Echange(AuteurEchange.IA, "Bienvenue", CreeeLe)));

        var tour = Valeur(await banc.Service.EnvoyerMessage(Id, "Il me faudrait une souris", Annulation));

        Assert.Empty(banc.Classifieur.Recus);
        Assert.Single(banc.Assistant.Recus);
        Assert.Null(tour.Fiche.Classement);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Panne_du_classifieur_mode_degrade_le_tour_continue(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel, ReponseSansProposition);
        banc.Classifieur.Panne = new HttpRequestExceptionFactice("classifieur injoignable");
        banc.Depot.Placer(Brouillon());

        var tour = Valeur(await banc.Service.EnvoyerMessage(Id, "Il me faudrait une souris", Annulation));

        Assert.Single(banc.Classifieur.Recus);
        Assert.Equal(10, Assert.Single(banc.Assistant.Recus).Manquantes.Count);
        Assert.Null(tour.Fiche.Classement);
        Assert.Equal(1, banc.Depot.Enregistrements);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Delai_du_classifieur_sans_annulation_de_la_requete_mode_degrade(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel, ReponseSansProposition);
        banc.Classifieur.Panne = new TaskCanceledException("délai dépassé");
        banc.Depot.Placer(Brouillon());

        var tour = Valeur(await banc.Service.EnvoyerMessage(Id, "Il me faudrait une souris", Annulation));

        Assert.Single(banc.Assistant.Recus);
        Assert.Null(tour.Fiche.Classement);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Annulation_de_la_requete_se_propage_sans_rien_ecrire(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel, ReponseSansProposition);
        using var source = new CancellationTokenSource();
        await source.CancelAsync();
        banc.Classifieur.Panne = new OperationCanceledException(source.Token);
        banc.Depot.Placer(Brouillon());

        // Délégué typé : pas d'ambiguïté entre les surcharges Task et ValueTask de ThrowsAnyAsync.
        Func<Task> appel = async () => await banc.Service.EnvoyerMessage(Id, "Il me faudrait une souris", source.Token);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(appel);

        Assert.Empty(banc.Assistant.Recus);
        Assert.Equal(0, banc.Depot.Enregistrements);
    }

    // --- Soumission, catégorie ---

    [Fact]
    public async Task Soumettre_juge_la_completude_selon_la_grille()
    {
        var banc = Monter(false, ClasseMateriel);
        var fiche = new[]
            {
                Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.ResultatRecherche,
                Rubrique.UtilisateursConcernes, Rubrique.ProcessusMetier,
            }
            .Aggregate(Classee(Categorie.ComptesAcces), (courante, rubrique) => Saisir(courante, rubrique, "valeur"));
        banc.Depot.Placer(fiche);

        var soumise = Valeur(await banc.Service.Soumettre(Id, true, Annulation));

        Assert.Equal(Statut.Soumise, soumise.Statut);
        Assert.Equal(soumise, banc.Depot.FicheDe(Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChangerCategorie_enregistre_un_classement_net(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel);
        banc.Depot.Placer(Classee(Categorie.ReseauTelephonie, nette: false));

        var fiche = Valeur(await banc.Service.ChangerCategorie(Id, "exploitation", Annulation));

        Assert.Equal(new Classement(Categorie.Exploitation, true), fiche.Classement);
        Assert.Equal(fiche, banc.Depot.FicheDe(Id));
        Assert.Equal(1, banc.Depot.Enregistrements);
        Assert.Empty(banc.Depot.TransitionsDe(Id));
    }

    [Fact]
    public async Task ChangerCategorie_refuse_sans_ecrire()
    {
        var banc = Monter(false, ClasseMateriel);
        banc.Depot.Placer(Soumise());

        Assert.Equal("categorie.inconnue", CodeRefus(await banc.Service.ChangerCategorie(Id, "aucune", Annulation)));
        Assert.Equal("fiche.nonModifiable", CodeRefus(await banc.Service.ChangerCategorie(Id, "materiel", Annulation)));
        Assert.Equal("fiche.introuvable", CodeRefus(await banc.Service.ChangerCategorie(IdAbsent, "materiel", Annulation)));
        Assert.Equal(0, banc.Depot.Enregistrements);
    }

    /// <summary>Panne réseau simulée, sans dépendre de System.Net.Http (projet sans E/S).</summary>
    private sealed class HttpRequestExceptionFactice(string message) : Exception(message);
}
