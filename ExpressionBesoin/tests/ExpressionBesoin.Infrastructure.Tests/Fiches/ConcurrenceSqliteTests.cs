using System.Collections.Immutable;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using static ExpressionBesoin.Infrastructure.Tests.Essais;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

/// <summary>
/// Scénarios de DEB-A31 (plan-v6 §3.1) sur le VRAI dépôt SQLite (lot CE1) : l'autre écrivain, un second service sur la même
/// base, agit pendant l'appel de l'IA ou juste avant l'écriture ; l'ordre est imposé, sans attente ni hasard. Après chaque
/// scénario, l'état stocké est cohérent (<see cref="Coherente"/>). Sans la condition de version de
/// <see cref="SchemaFiches.Remplacement"/>, ces essais échouent.
/// </summary>
public sealed class ConcurrenceSqliteTests
{
    private const string Reponse =
        """{"message":"Bien noté.","propositions":[{"rubrique":"liens","valeur":"Portail","justification":"cité"}],"questions":[],"horsPerimetre":false}""";

    [Fact]
    public async Task S1_rubrique_saisie_pendant_un_tour_gardee()
    {
        using var essai = new BaseTemporaire();
        var fiche = await Placer(essai, Complete(1, T0));
        var autre = Service(essai.Depot);
        var assistant = new AssistantOccupe(async () => Valeur(await autre.ModifierChamp(fiche.Id, Testeur, "difficultes", "saisie pendant le tour", Annulation)));

        var tour = Valeur(await Service(essai.Depot, assistant).EnvoyerMessage(fiche.Id, Testeur, "message", Annulation));

        var stockee = (await essai.Depot.LireVersionnee(fiche.Id, Annulation))!;
        Assert.Equal("saisie pendant le tour", stockee.Fiche.ChampDe(Rubrique.Difficultes).Valeur);
        Assert.Equal("Portail", stockee.Fiche.ChampDe(Rubrique.Liens).PropositionEnAttente!.Valeur);
        Assert.Equal((tour.Fiche, tour.Version), (stockee.Fiche, stockee.Version));
        Assert.Equal(1, assistant.Appels);
        // Lot HY13 : le modèle de la réponse survit au rejeu, une seule fois.
        Assert.Equal(new[] { null, "modele-essai" }, (await essai.Depot.LireHistorique(fiche.Id, Annulation)).Select(echange => echange.Modele).ToArray());
        await Coherente(essai, fiche.Id);
    }

    [Fact]
    public async Task S2_fiche_soumise_pendant_un_tour_reste_soumise_et_garde_son_numero()
    {
        using var essai = new BaseTemporaire();
        var fiche = await Placer(essai, Complete(1, T0));
        var seconde = await Placer(essai, Complete(2, T0));
        var autre = Service(essai.Depot);
        var assistant = new AssistantOccupe(async () => Valeur(await autre.Soumettre(fiche.Id, Testeur, true, 1, Annulation)));

        Assert.Equal("fiche.modifiee", Code(await Service(essai.Depot, assistant).EnvoyerMessage(fiche.Id, Testeur, "message", Annulation)));

        var stockee = (await essai.Depot.Lire(fiche.Id, Annulation))!;
        Assert.Equal((Statut.Soumise, "EB-2026-0001"), (stockee.Statut, stockee.Numero));
        Assert.Empty(await essai.Depot.LireHistorique(fiche.Id, Annulation));
        Assert.Equal("EB-2026-0002", Valeur(await autre.Soumettre(seconde.Id, Testeur, true, 1, Annulation)).Fiche.Numero);
        await Coherente(essai, fiche.Id);
        await Coherente(essai, seconde.Id);
    }

    [Fact]
    public async Task S3_deux_soumissions_simultanees_deux_numeros_aucune_panne()
    {
        using var essai = new BaseTemporaire();
        var premiere = await Placer(essai, Complete(1, T0));
        var seconde = await Placer(essai, Complete(2, T0));
        var autre = Service(essai.Depot);
        var entrelace = new DepotEntrelace(essai.Depot, async () => Valeur(await autre.Soumettre(seconde.Id, Testeur, true, 1, Annulation)));

        var soumise = Valeur(await Service(entrelace).Soumettre(premiere.Id, Testeur, true, 1, Annulation));

        Assert.Equal("EB-2026-0002", soumise.Fiche.Numero);
        Assert.Equal("EB-2026-0001", (await essai.Depot.Lire(seconde.Id, Annulation))!.Numero);
        await Coherente(essai, premiere.Id);
        await Coherente(essai, seconde.Id);
    }

    [Fact]
    public async Task S4_deux_decisions_simultanees_une_seule_aboutit()
    {
        using var essai = new BaseTemporaire();
        var fiche = await Placer(essai, Complete(1, T0));
        var autre = Service(essai.Depot);
        Valeur(await autre.Soumettre(fiche.Id, Testeur, true, 1, Annulation));
        var entrelace = new DepotEntrelace(essai.Depot, async () => Valeur(await autre.Decider(fiche.Id, Testeur, TypeDecision.Valider, null, 2, Annulation)));

        Assert.Equal("fiche.modifiee", Code(await Service(entrelace).Decider(fiche.Id, Testeur, TypeDecision.Refuser, "non", 2, Annulation)));

        var stockee = (await essai.Depot.Lire(fiche.Id, Annulation))!;
        Assert.Equal(Statut.Validee, stockee.Statut);
        Assert.Equal(TypeDecision.Valider, Assert.Single(stockee.Decisions).Type);
        Assert.Equal(3, (await essai.Depot.LireTransitions(fiche.Id, Annulation)).Count);
        await Coherente(essai, fiche.Id);
    }

    [Fact]
    public async Task S5_fiche_supprimee_pendant_un_tour_jamais_recreee()
    {
        using var essai = new BaseTemporaire();
        var fiche = await Placer(essai, Brouillon(1, T0));
        var assistant = new AssistantOccupe(async () => await essai.Depot.ToutSupprimer(Annulation));

        Assert.Equal("fiche.introuvable", Code(await Service(essai.Depot, assistant).EnvoyerMessage(fiche.Id, Testeur, "message", Annulation)));

        Assert.Equal(0L, essai.Scalaire("SELECT (SELECT COUNT(*) FROM Fiches) + (SELECT COUNT(*) FROM Echanges);"));
    }

    /// <summary>Sans ordre imposé : dix-sept saisies parallèles, sur de vrais verrous ; aucune acceptée n'est perdue.</summary>
    [Fact]
    public async Task Saisies_paralleles_toute_saisie_acceptee_est_gardee()
    {
        using var essai = new BaseTemporaire();
        var fiche = await Placer(essai, Brouillon(1, T0));
        var service = Service(essai.Depot);
        var codes = Catalogue.Toutes.Select(definition => definition.Code).ToArray();

        var issues = await Task.WhenAll(codes.Select(code => Task.Run(async () =>
            (Code: code, Issue: Code(await service.ModifierChamp(fiche.Id, Testeur, code, "valeur " + code, Annulation))))));

        var stockee = (await essai.Depot.LireVersionnee(fiche.Id, Annulation))!;
        var gardees = Catalogue.Toutes.Where(definition => stockee.Fiche.ChampDe(definition.Rubrique).Valeur is not null).Select(definition => definition.Code);
        Assert.Equal(issues.Where(issue => issue.Issue == "succès").Select(issue => issue.Code).ToArray(), gardees.ToArray());
        Assert.All(issues, issue => Assert.True(issue.Issue is "succès" or "fiche.modifiee", issue.Issue));
        Assert.Equal(1L + issues.Count(issue => issue.Issue == "succès"), stockee.Version);
    }

    // --- Issues du dépôt ---

    [Fact]
    public async Task Remplacer_a_une_autre_version_ou_une_fiche_absente_n_ecrit_rien()
    {
        using var essai = new BaseTemporaire();
        var fiche = await Placer(essai, Brouillon(1, T0));
        var echanges = Echanges(EchangeAgent("perdu", T0));
        var soumission = new Transition(Statut.Brouillon, Statut.Soumise, "Camille Martin", T0);
        var soumise = Soumise(1, T0, "EB-2026-0001");

        Assert.Equal(IssueEcriture.VersionDepassee, await essai.Depot.Remplacer(soumise, 0, echanges, soumission, Annulation));
        Assert.Equal(IssueEcriture.VersionDepassee, await essai.Depot.Remplacer(soumise, 2, echanges, soumission, Annulation));
        Assert.Equal(IssueEcriture.VersionDepassee, await essai.Depot.Remplacer(Brouillon(9, T0), 1, echanges, null, Annulation));

        Assert.Equal(new FicheVersionnee(fiche, 1), await essai.Depot.LireVersionnee(fiche.Id, Annulation));
        Assert.Null(await essai.Depot.LireVersionnee(IdNumero(9), Annulation));
        Assert.Equal(0L, essai.Scalaire("SELECT COUNT(*) FROM Echanges;"));
        Assert.Single(await essai.Depot.LireTransitions(fiche.Id, Annulation));
    }

    [Fact]
    public async Task Remplacer_avec_le_numero_d_une_autre_fiche_numero_pris_rien_d_ecrit()
    {
        using var essai = new BaseTemporaire();
        await Placer(essai, Soumise(1, T0, "EB-2026-0001"));
        var fiche = await Placer(essai, Brouillon(2, T0));

        Assert.Equal(
            IssueEcriture.NumeroPris,
            await essai.Depot.Remplacer(Soumise(2, T0, "EB-2026-0001"), 1, Echanges(EchangeAgent("perdu", T0)), null, Annulation));

        Assert.Equal(new FicheVersionnee(fiche, 1), await essai.Depot.LireVersionnee(fiche.Id, Annulation));
        Assert.Empty(await essai.Depot.LireHistorique(fiche.Id, Annulation));
    }

    // --- Aides ---

    /// <summary>Personne qui agit (lot AC2) ; les fiches de ces essais n'ont pas de créateur connu.</summary>
    private static readonly Personne Testeur = new(@"ESSAI\testeur");

    private static async Task<FicheBesoin> Placer(BaseTemporaire essai, FicheBesoin fiche)
    {
        await essai.Depot.Creer(fiche, new Transition(null, Statut.Brouillon, "Camille Martin", T0), Annulation);
        return fiche;
    }

    /// <summary>Invariants : statut = dernière transition ; une décision par transition de décision ; numéro présent dès la soumission.</summary>
    private static async Task Coherente(BaseTemporaire essai, Guid id)
    {
        var fiche = (await essai.Depot.Lire(id, Annulation))!;
        var transitions = await essai.Depot.LireTransitions(id, Annulation);
        Assert.Equal(fiche.Statut, transitions[^1].Apres);
        Assert.Equal(fiche.Decisions.Count, transitions.Count(transition => transition.Avant == Statut.Soumise));
        Assert.Equal(transitions.Any(transition => transition.Apres == Statut.Soumise), fiche.Numero is not null);
    }

    private static string Code<T>(Resultat<T> resultat) => resultat.Match(_ => "succès", refus => refus.Code);

    private static ServiceFiches Service(IDepotFiches depot, IAssistantIA? assistant = null) =>
        new(depot, assistant ?? new AssistantOccupe(() => Task.CompletedTask), new SansDocument(), new SansReferentiel(), new Horloge(), TimeZoneInfo.Utc, Guid.NewGuid);

    /// <summary>IA pendant l'appel de laquelle un autre écrivain agit.</summary>
    private sealed class AssistantOccupe(Func<Task> pendant) : IAssistantIA
    {
        public string? Modele => "modele-essai";

        public int Appels { get; private set; }

        public async ValueTask<string> Repondre(ContexteTour contexte, CancellationToken annulation)
        {
            Appels++;
            await pendant();
            return Reponse;
        }
    }

    /// <summary>Vrai dépôt ; un autre écrivain agit une fois, juste avant la première écriture demandée.</summary>
    private sealed class DepotEntrelace(IDepotFiches depot, Func<Task> avant) : IDepotFiches
    {
        private Func<Task>? _avant = avant;

        public async ValueTask<IssueEcriture> Remplacer(FicheBesoin fiche, long versionLue, ListeImmuable<Echange> echangesAjoutes, Transition? transition, CancellationToken annulation)
        {
            if (Interlocked.Exchange(ref _avant, null) is { } agir)
            {
                await agir();
            }

            return await depot.Remplacer(fiche, versionLue, echangesAjoutes, transition, annulation);
        }

        public ValueTask Creer(FicheBesoin fiche, Transition? creation, CancellationToken annulation) => depot.Creer(fiche, creation, annulation);

        public ValueTask<FicheBesoin?> Lire(Guid id, CancellationToken annulation) => depot.Lire(id, annulation);

        public ValueTask<FicheVersionnee?> LireVersionnee(Guid id, CancellationToken annulation) => depot.LireVersionnee(id, annulation);

        public ValueTask<ListeImmuable<Echange>> LireHistorique(Guid id, CancellationToken annulation) => depot.LireHistorique(id, annulation);

        public ValueTask<ListeImmuable<Transition>> LireTransitions(Guid id, CancellationToken annulation) => depot.LireTransitions(id, annulation);

        public ValueTask<ImmutableArray<ResumeFiche>> Lister(CancellationToken annulation) => depot.Lister(annulation);

        public ValueTask<ImmutableArray<InstantEchange>> InstantsEchanges(CancellationToken annulation) => depot.InstantsEchanges(annulation);

        public ValueTask<string?> DernierNumero(CancellationToken annulation) => depot.DernierNumero(annulation);

        public ValueTask<int> ToutSupprimer(CancellationToken annulation) => depot.ToutSupprimer(annulation);
    }

    private sealed class Horloge : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => T0.AddDays(1);
    }

    private sealed class SansDocument : IGenerateurDocument
    {
        public ValueTask<byte[]> Generer(ContenuDocument contenu, CancellationToken annulation) => throw new NotSupportedException();
    }

    private sealed class SansReferentiel : IReferentielOrganisation
    {
        public ValueTask<Agent?> TrouverAgent(string identifiant, CancellationToken annulation) => throw new NotSupportedException();

        public ValueTask<ImmutableArray<Agent>> ListerAgents(CancellationToken annulation) => throw new NotSupportedException();
    }
}
