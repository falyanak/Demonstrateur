using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Concurrence optimiste (lot CE1, DEB-Q423, DEB-Q424, DEB-A31) : décisions pures, puis cas d'usage avec un AUTRE écrivain
/// placé juste avant l'écriture (<see cref="DepotEnMemoire.AvantEcriture"/>). Les mêmes scénarios sont joués sur le vrai dépôt
/// SQLite par <c>ConcurrenceSqliteTests</c> (Infrastructure).
/// </summary>
public sealed class ConcurrenceTests
{
    private static readonly Echange EchangeAilleurs = new(AuteurEchange.Agent, "ailleurs", Maintenant);

    private static (DepotEnMemoire Depot, AssistantScenarise Assistant, HorlogeReglee Horloge, ServiceFiches Service) Monter(params string[] reponses)
    {
        var depot = new DepotEnMemoire();
        var assistant = new AssistantScenarise(false, reponses);
        var horloge = new HorlogeReglee(Maintenant);
        var service = new ServiceFiches(depot, assistant, new GenerateurFactice(), new ReferentielFictif(), horloge, FuseauPlusUneHeure, () => Id);
        return (depot, assistant, horloge, service);
    }

    private static FicheBesoin ACompleter() =>
        Valeur(Cycle.Decider(Soumise(), TypeDecision.DemanderComplements, "Chef Fictif", "préciser", Maintenant));

    // --- Décisions pures ---

    [Theory]
    [InlineData(false, null, 5L, null)]
    [InlineData(false, 3L, 5L, null)]
    [InlineData(true, null, 5L, 5L)]
    [InlineData(true, 3L, 5L, 3L)]
    [InlineData(true, 3L, null, 3L)]
    [InlineData(true, null, null, null)]
    public void Attendue_seulement_pour_une_action_qui_engage_la_version_vue_d_abord(bool engage, long? vue, long? lue, long? attendue) =>
        Assert.Equal(attendue, Concurrence.Attendue(engage, vue, lue));

    [Theory]
    [InlineData(5L, null, "succès")]
    [InlineData(5L, 5L, "succès")]
    [InlineData(5L, 4L, "fiche.modifiee")]
    [InlineData(5L, 6L, "fiche.modifiee")]
    public void Verifier_admet_la_version_attendue_ou_toute_version_si_aucune_ne_l_est(long version, long? attendue, string code) =>
        Assert.Equal(code, CodeRefus(Concurrence.Verifier(Brouillon(), version, attendue)));

    [Theory]
    [InlineData("a", "a", "a", "a")]
    [InlineData("a", "tour", "a", "tour")]
    [InlineData("a", "a", "autre", "autre")]
    [InlineData("a", "tour", "autre", "autre")]
    [InlineData(null, "tour", null, "tour")]
    [InlineData(null, "tour", "autre", "autre")]
    public void Fusionner_reporte_le_tour_sauf_si_un_autre_a_change_la_valeur(string? avant, string? tour, string? courante, string? attendue) =>
        Assert.Equal(attendue, Concurrence.Fusionner(avant, tour, courante));

    // --- Saisie : rejouée sur l'état relu ---

    [Fact]
    public async Task Deux_rubriques_saisies_en_meme_temps_sont_gardees_toutes_les_deux()
    {
        var (depot, _, _, service) = Monter();
        depot.Placer(Brouillon());
        depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, fiche => Saisir(fiche, Rubrique.Intitule, "saisi ailleurs")));

        var ecrite = Valeur<FicheVersionnee>(await service.ModifierChamp(Id, "application", "saisie ici", Annulation));

        Assert.Equal(("saisi ailleurs", "saisie ici"), (ecrite.Fiche.ChampDe(Rubrique.Intitule).Valeur, ecrite.Fiche.ChampDe(Rubrique.Application).Valeur));
        Assert.Equal(ecrite, new FicheVersionnee(depot.FicheDe(Id)!, depot.VersionDe(Id)));
        Assert.Equal(3L, ecrite.Version);
        Assert.Equal(1, depot.Enregistrements);
    }

    [Fact]
    public async Task Saisie_sur_une_fiche_soumise_entre_temps_refus_du_Domaine_rien_d_ecrit()
    {
        var (depot, _, _, service) = Monter();
        depot.Placer(Complete());
        depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, _ => Soumise()));

        Assert.Equal("fiche.nonModifiable", CodeRefus(await service.ModifierChamp(Id, "application", "tard", Annulation)));
        Assert.Equal(Soumise(), depot.FicheDe(Id));
    }

    [Fact]
    public async Task Trois_essais_au_plus_puis_refus_explicite()
    {
        var (depot, _, _, service) = Monter();
        depot.Placer(Brouillon());
        for (var rang = 1; rang <= 4; rang++)
        {
            var valeur = "ailleurs " + rang;
            depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, fiche => Saisir(fiche, Rubrique.Intitule, valeur)));
        }

        Assert.Equal("fiche.modifiee", CodeRefus(await service.ModifierChamp(Id, "application", "ici", Annulation)));
        Assert.Equal(3, Concurrence.EssaisMax);
        Assert.Single(depot.AvantEcriture);
        Assert.Equal(0, depot.Enregistrements);
        Assert.Null(depot.FicheDe(Id)!.ChampDe(Rubrique.Application).Valeur);
    }

    [Fact]
    public async Task Le_troisieme_essai_peut_aboutir()
    {
        var (depot, _, _, service) = Monter();
        depot.Placer(Brouillon());
        depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, fiche => Saisir(fiche, Rubrique.Intitule, "a")));
        depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, fiche => Saisir(fiche, Rubrique.Intitule, "b")));

        Assert.Equal(4L, Valeur<FicheVersionnee>(await service.ModifierChamp(Id, "application", "ici", Annulation)).Version);
    }

    // --- Actions qui engagent : jamais rejouées sur un état que la personne n'a pas vu ---

    [Theory]
    [InlineData(null)]
    [InlineData(1L)]
    public async Task Soumission_refusee_si_la_fiche_change_entre_la_lecture_et_l_ecriture(long? vue)
    {
        var (depot, _, _, service) = Monter();
        depot.Placer(Complete());
        depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, fiche => Saisir(fiche, Rubrique.Intitule, "changé ailleurs")));

        Assert.Equal("fiche.modifiee", CodeRefus(await service.Soumettre(Id, true, vue, Annulation)));
        Assert.Equal((Statut.Brouillon, (string?)null), (depot.FicheDe(Id)!.Statut, depot.FicheDe(Id)!.Numero));
        Assert.Empty(depot.TransitionsDe(Id));
    }

    [Fact]
    public async Task Soumission_decision_et_reprise_sur_une_version_depassee_refusees_sans_ecrire()
    {
        var (depot, _, _, service) = Monter();
        depot.Placer(Complete());
        depot.EcrireAilleurs(Id, fiche => fiche);
        Assert.Equal("fiche.modifiee", CodeRefus(await service.Soumettre(Id, true, 1, Annulation)));
        depot.Placer(Soumise());
        depot.EcrireAilleurs(Id, fiche => fiche);
        Assert.Equal("fiche.modifiee", CodeRefus(await service.Decider(Id, TypeDecision.Valider, null, 1, Annulation)));
        depot.Placer(ACompleter());
        depot.EcrireAilleurs(Id, fiche => fiche);
        Assert.Equal("fiche.modifiee", CodeRefus(await service.Reprendre(Id, 1, Annulation)));
        Assert.Equal(0, depot.Enregistrements);

        Assert.Equal(3L, Valeur<FicheVersionnee>(await service.Reprendre(Id, 2, Annulation)).Version);
    }

    [Fact]
    public async Task Numero_pris_entre_temps_relu_et_soumission_rejouee_a_la_meme_heure()
    {
        var (depot, _, horloge, service) = Monter();
        horloge.Pas = TimeSpan.FromMinutes(1);
        depot.Placer(Complete());
        depot.AvantEcriture.Enqueue(autre => autre.Placer(Soumise() with { Id = IdAbsent }));

        var soumise = Valeur(await service.Soumettre(Id, true, 1, Annulation));

        Assert.Equal("EB-2026-0002", soumise.Numero);
        Assert.Equal(Maintenant, soumise.ConfirmeeLe);
        Assert.Single(depot.TransitionsDe(Id));
    }

    // --- Tour de dialogue : fusion rejouée, IA appelée une seule fois ---

    [Fact]
    public async Task Tour_les_saisies_faites_pendant_l_appel_de_l_IA_sont_gardees()
    {
        var (depot, assistant, _, service) = Monter(ReponseAvecPropositions);
        depot.Placer(Brouillon());
        depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, fiche => Saisir(fiche, Rubrique.Difficultes, "saisie pendant le tour")));

        var tour = Valeur(await service.EnvoyerMessage(Id, "Bonjour", Annulation));

        Assert.Single(assistant.Recus);
        Assert.Equal("saisie pendant le tour", tour.Fiche.ChampDe(Rubrique.Difficultes).Valeur);
        Assert.Equal("Outil de contrôle", tour.Fiche.ChampDe(Rubrique.Application).PropositionEnAttente!.Valeur);
        Assert.Equal((tour.Fiche, 3L), (depot.FicheDe(Id)!, tour.Version));
        Assert.Equal(2, depot.HistoriqueDe(Id).Count);
    }

    [Fact]
    public async Task Tour_sur_une_fiche_soumise_pendant_l_appel_refuse_et_la_soumission_reste()
    {
        var (depot, assistant, _, service) = Monter(ReponseAvecPropositions);
        depot.Placer(Complete());
        depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, _ => Soumise()));

        Assert.Equal("fiche.modifiee", CodeRefus(await service.EnvoyerMessage(Id, "Bonjour", Annulation)));

        Assert.Single(assistant.Recus);
        Assert.Equal(Soumise(), depot.FicheDe(Id));
        Assert.Empty(depot.HistoriqueDe(Id));
    }

    [Fact]
    public async Task Deux_tours_en_meme_temps_le_second_est_refuse()
    {
        var (depot, _, _, service) = Monter(ReponseAvecPropositions);
        depot.Placer(Brouillon());
        depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, fiche => fiche, EchangeAilleurs));

        Assert.Equal("fiche.modifiee", CodeRefus(await service.EnvoyerMessage(Id, "Bonjour", Annulation)));
        Assert.Equal(new[] { EchangeAilleurs }, depot.HistoriqueDe(Id).ToArray());
    }

    [Fact]
    public async Task Tour_sur_une_fiche_supprimee_pendant_l_appel_ne_la_recree_pas()
    {
        var (depot, _, _, service) = Monter(ReponseAvecPropositions);
        depot.Placer(Brouillon());
        depot.AvantEcriture.Enqueue(autre => autre.SupprimerAilleurs(Id));

        Assert.Equal("fiche.introuvable", CodeRefus(await service.EnvoyerMessage(Id, "Bonjour", Annulation)));
        Assert.Null(depot.FicheDe(Id));
    }

    [Fact]
    public async Task Tour_trois_essais_au_plus_un_seul_appel_de_l_IA()
    {
        var (depot, assistant, _, service) = Monter(ReponseAvecPropositions);
        depot.Placer(Brouillon());
        for (var rang = 1; rang <= 4; rang++)
        {
            var valeur = "ailleurs " + rang;
            depot.AvantEcriture.Enqueue(autre => autre.EcrireAilleurs(Id, fiche => Saisir(fiche, Rubrique.Difficultes, valeur)));
        }

        Assert.Equal("fiche.modifiee", CodeRefus(await service.EnvoyerMessage(Id, "Bonjour", Annulation)));
        Assert.Single(depot.AvantEcriture);
        Assert.Single(assistant.Recus);
        Assert.Equal(0, depot.Enregistrements);
    }

    // --- Rejouer : classement posé par le tour, arrêt du triage ---

    /// <summary>
    /// Classement posé par le tour et reporté sur la fiche relue ; si l'agent a choisi une catégorie pendant le tour, son choix
    /// l'emporte. Même règle pour la fiche d'un arrêt du triage.
    /// </summary>
    [Theory]
    [InlineData(false, false, Categorie.Materiel)]
    [InlineData(true, false, Categorie.Applications)]
    [InlineData(false, true, Categorie.Materiel)]
    [InlineData(true, true, Categorie.Applications)]
    public void Rejouer_reporte_le_classement_du_tour_sauf_choix_de_l_agent(bool choisie, bool arret, Categorie attendue)
    {
        var avant = Brouillon();
        var prepare = Valeur(DecisionsFiches.PreparerTour(avant, ListeImmuable<Echange>.Vide, Id, "Bonjour"));
        var classee = avant with { Classement = new Classement(Categorie.Materiel, true) };
        var suite = new SuiteTriage(prepare with { Fiche = classee }, arret ? new ArretTriage(classee, "question", false) : null);
        var courante = Saisir(avant, Rubrique.Intitule, "saisi");
        courante = choisie ? courante with { Classement = new Classement(Categorie.Applications, true) } : courante;

        var rejoue = Valeur(DecisionsFiches.Rejouer(new TourDeroule(suite, "", Maintenant, Maintenant), avant, courante, Id, ListeImmuable<Echange>.Vide));

        var attendu = courante with { Classement = new Classement(attendue, true) };
        Assert.Equal(attendu, rejoue.Suite.Tour.Fiche);
        Assert.Equal(arret ? attendu : null, rejoue.Suite.Arret?.Fiche);
        Assert.Equal(prepare.Contexte, rejoue.Suite.Tour.Contexte);
    }
}
