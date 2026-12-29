using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot Z1 (DEB-Q316, DEB-Q317) : durée d'un tour, table de vérité de la règle pure (<see cref="DureesTour"/>), puis la
/// même durée rendue par le tour joué et relue dans l'historique écrit. Attendus calculés par une réplique Python
/// indépendante (hors dépôt, <c>replique_z1.py</c> : paires consécutives, ticks entiers, division entière).
/// </summary>
public sealed class DureesTourTests
{
    private static readonly DateTimeOffset Base = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// Échanges décrits par « auteur:ticks » séparés par des espaces (A : agent, I : application), ticks comptés depuis
    /// <see cref="Base"/> : données de théorie sérialisables.
    /// </summary>
    private static ListeImmuable<Echange> Suite(string description) =>
        ListeImmuable<Echange>.De(description
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select((element, rang) =>
            {
                var parties = element.Split(':');
                var auteur = parties[0] == "A" ? AuteurEchange.Agent : AuteurEchange.IA;
                return new Echange(auteur, "texte " + rang, Base.AddTicks(long.Parse(parties[1], System.Globalization.CultureInfo.InvariantCulture)));
            }));

    /// <summary>Durées attendues décrites par des nombres séparés par des espaces, « - » pour <c>null</c>.</summary>
    private static long?[] Durees(string description) =>
        [.. description
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(element => element == "-" ? (long?)null : long.Parse(element, System.Globalization.CultureInfo.InvariantCulture))];

    // --- Écart de deux instants ---

    [Theory]
    [InlineData(0L, 0L)]
    [InlineData(9_999L, 0L)]
    [InlineData(10_000L, 1L)]
    [InlineData(41_679_999L, 4167L)]
    public void Entre_rend_les_millisecondes_tronquees(long ticks, long attendu) =>
        Assert.Equal<long?>(attendu, DureesTour.Entre(Base, Base.AddTicks(ticks)));

    [Theory]
    [InlineData(-1L)]
    [InlineData(-10_000L)]
    public void Entre_rend_null_pour_un_ecart_negatif(long ticks) =>
        Assert.Null(DureesTour.Entre(Base, Base.AddTicks(ticks)));

    [Fact]
    public void Entre_compare_les_instants_quel_que_soit_leur_decalage()
    {
        var debut = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.FromHours(1));
        var fin = new DateTimeOffset(2026, 12, 12, 9, 0, 1, 500, TimeSpan.Zero);

        Assert.Equal<long?>(1500L, DureesTour.Entre(debut, fin));
    }

    // --- Durées d'un historique ---

    [Theory]
    [InlineData("", "")]
    [InlineData("A:0", "-")]
    [InlineData("I:0", "-")]
    [InlineData("A:0 I:40000000", "- 4000")]
    [InlineData("I:0 I:5", "- -")]
    [InlineData("A:0 A:10000000 I:30000000", "- - 2000")]
    [InlineData("A:10 I:9", "- -")]
    [InlineData("I:0 A:5 I:5", "- - 0")]
    [InlineData("A:0 I:41679999 A:600000000 I:625000000", "- 4167 - 2500")]
    public void DesEchanges_rend_la_duree_de_chaque_reponse_qui_suit_l_agent(string echanges, string attendues)
    {
        var suite = Suite(echanges);

        var durees = DureesTour.DesEchanges(suite);

        Assert.Equal(Durees(attendues), durees.ToArray());
        Assert.Equal(durees.ToArray(), Enumerable.Range(0, suite.Count).Select(rang => DureesTour.De(suite, rang)).ToArray());
    }

    // --- Tour décidé (pur) ---

    [Fact]
    public void ConclureTour_rend_la_duree_de_ses_deux_echanges()
    {
        var tour = Valeur(DecisionsFiches.PreparerTour(Brouillon(), ListeImmuable<Echange>.Vide, Id, "Bonjour"));

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseSansProposition, Base, Base.AddTicks(41_679_999)));

        Assert.Equal<long?>(4167L, issue.Tour.DureeMs);
        Assert.Equal<long?>(issue.Tour.DureeMs, DureesTour.DesEchanges(issue.Echanges)[1]);
    }

    [Fact]
    public void ConclureTour_horloge_recalee_rend_null()
    {
        var tour = Valeur(DecisionsFiches.PreparerTour(Brouillon(), ListeImmuable<Echange>.Vide, Id, "Bonjour"));

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseSansProposition, Base, Base.AddTicks(-1)));

        Assert.Null(issue.Tour.DureeMs);
    }

    [Fact]
    public void Signaler_garde_la_duree_du_tour()
    {
        var tour = Valeur(DecisionsFiches.PreparerTour(Brouillon(), ListeImmuable<Echange>.Vide, Id, "Bonjour"));
        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseSansProposition, Base, Base.AddSeconds(2.5)));

        var signalee = DecisionsFiches.Signaler(issue);

        Assert.NotEqual(issue.Tour.Message, signalee.Tour.Message);
        Assert.Equal<long?>(2500L, signalee.Tour.DureeMs);
        Assert.Equal<long?>(2500L, DureesTour.DesEchanges(signalee.Echanges)[1]);
    }

    // --- Coquille : la durée couvre tous les appels du tour, et vaut celle de l'historique écrit ---

    /// <summary>Horloge réglée qu'un appel fait avancer de <paramref name="duree"/> : temps passé chez l'IA.</summary>
    private sealed class ClassifieurQuiDure(HorlogeReglee horloge, TimeSpan duree, string reponse) : IClassifieurDemande
    {
        public int Appels { get; private set; }

        public ValueTask<string> Classer(string demande, CancellationToken annulation)
        {
            Appels++;
            horloge.Maintenant += duree;
            return ValueTask.FromResult(reponse);
        }
    }

    private sealed class AssistantQuiDure(HorlogeReglee horloge, TimeSpan duree, string reponse) : IAssistantIA
    {
        public string? Modele => null;

        public int Appels { get; private set; }

        public ValueTask<string> Repondre(ContexteTour contexte, CancellationToken annulation)
        {
            Appels++;
            horloge.Maintenant += duree;
            return ValueTask.FromResult(reponse);
        }
    }

    private static (DepotEnMemoire Depot, ClassifieurQuiDure Classifieur, AssistantQuiDure Assistant, ServiceFiches Service) Monter(
        string classement)
    {
        var depot = new DepotEnMemoire();
        var horloge = new HorlogeReglee(Maintenant);
        var classifieur = new ClassifieurQuiDure(horloge, TimeSpan.FromSeconds(2.5), classement);
        var assistant = new AssistantQuiDure(horloge, TimeSpan.FromTicks(16_667_000), ReponseSansProposition);
        var service = new ServiceFiches(
            depot,
            assistant,
            new GenerateurFactice(),
            new ReferentielFictif(),
            horloge,
            FuseauPlusUneHeure,
            () => Id,
            classifieur,
            GrilleT1);
        depot.Placer(Brouillon());
        return (depot, classifieur, assistant, service);
    }

    [Fact]
    public async Task EnvoyerMessage_compte_le_classement_et_la_reponse_tronques_comme_l_historique_ecrit()
    {
        var (depot, classifieur, assistant, service) = Monter(ClasseMateriel);

        var tour = Valeur(await service.EnvoyerMessage(Id, Testeur, "Il me faudrait une souris", Annulation));

        Assert.Equal((1, 1), (classifieur.Appels, assistant.Appels));
        Assert.Equal<long?>(4166L, tour.DureeMs);
        Assert.Equal(Durees("- 4166"), DureesTour.DesEchanges(depot.HistoriqueDe(Id)).ToArray());
    }

    [Fact]
    public async Task EnvoyerMessage_arrete_par_le_triage_ne_compte_que_le_classement()
    {
        var (depot, classifieur, assistant, service) = Monter(ClasseHorsPerimetre);

        var tour = Valeur(await service.EnvoyerMessage(Id, Testeur, "Ma trottinette est crevée", Annulation));

        Assert.Equal((1, 0), (classifieur.Appels, assistant.Appels));
        Assert.True(tour.HorsPerimetre);
        Assert.Equal<long?>(2500L, tour.DureeMs);
        Assert.Equal(Durees("- 2500"), DureesTour.DesEchanges(depot.HistoriqueDe(Id)).ToArray());
    }

    [Fact]
    public async Task EnvoyerMessage_deux_tours_chacun_sa_duree_dans_l_historique()
    {
        var (depot, _, _, service) = Monter(ClasseMateriel);

        var premier = Valeur(await service.EnvoyerMessage(Id, Testeur, "Il me faudrait une souris", Annulation));
        var second = Valeur(await service.EnvoyerMessage(Id, Testeur, "Une souris sans fil", Annulation));

        Assert.Equal(((long?)4166L, (long?)1666L), (premier.DureeMs, second.DureeMs));
        Assert.Equal(Durees("- 4166 - 1666"), DureesTour.DesEchanges(depot.HistoriqueDe(Id)).ToArray());
    }
}
