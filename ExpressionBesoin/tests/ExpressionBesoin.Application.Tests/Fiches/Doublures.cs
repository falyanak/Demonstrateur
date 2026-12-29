using System.Collections.Immutable;
using System.Text;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Tests.Fiches;

// Doublures en mémoire des ports. differe = true : chaque appel rend la main avant de répondre (Task.Yield), pour que
// chaque attente des cas d'usage soit exercée terminée ET non terminée (branches des machines asynchrones).

internal sealed class DepotEnMemoire(bool differe = false) : IDepotFiches
{
    private readonly Dictionary<Guid, FicheBesoin> _fiches = [];
    private readonly Dictionary<Guid, ListeImmuable<Echange>> _historiques = [];
    private readonly Dictionary<Guid, ListeImmuable<Transition>> _transitions = [];

    private readonly Dictionary<Guid, long> _versions = [];

    /// <summary>
    /// Autres écrivains (lot CE1) : chaque action est jouée juste AVANT une écriture demandée, dans l'ordre, une par écriture ;
    /// l'entrelacement est imposé, jamais dû au hasard.
    /// </summary>
    public Queue<Action<DepotEnMemoire>> AvantEcriture { get; } = new();

    public long VersionDe(Guid id) => _versions.GetValueOrDefault(id);

    /// <summary>Écriture d'un autre écrivain : la fiche est changée, ses échanges complétés, sa version avance.</summary>
    public void EcrireAilleurs(Guid id, Func<FicheBesoin, FicheBesoin> changer, params Echange[] echanges)
    {
        _fiches[id] = changer(_fiches[id]);
        foreach (var echange in echanges)
        {
            _historiques[id] = HistoriqueDe(id).Ajouter(echange);
        }

        _versions[id]++;
    }

    public void SupprimerAilleurs(Guid id)
    {
        _fiches.Remove(id);
        _versions.Remove(id);
    }

    /// <summary>Nombre d'écritures abouties (<see cref="Creer"/>, <see cref="Remplacer"/>).</summary>
    public int Enregistrements { get; private set; }

    /// <summary>Dernier numéro imposé ; <c>null</c> → calculé sur les fiches présentes.</summary>
    public string? DernierImpose { get; set; }

    /// <summary>Mise en place d'un essai, hors compte des enregistrements.</summary>
    public DepotEnMemoire Placer(
        FicheBesoin fiche,
        ListeImmuable<Echange>? historique = null,
        ListeImmuable<Transition>? transitions = null)
    {
        _fiches[fiche.Id] = fiche;
        _historiques[fiche.Id] = historique ?? ListeImmuable<Echange>.Vide;
        _transitions[fiche.Id] = transitions ?? ListeImmuable<Transition>.Vide;
        _versions[fiche.Id] = FicheVersionnee.Premiere;
        return this;
    }

    public FicheBesoin? FicheDe(Guid id) => _fiches.GetValueOrDefault(id);

    /// <summary>Fiches listées mais introuvables à la lecture (supprimées entre deux appels, lot E3b).</summary>
    public HashSet<Guid> Effacees { get; } = [];

    public ListeImmuable<Echange> HistoriqueDe(Guid id) => _historiques.GetValueOrDefault(id) ?? ListeImmuable<Echange>.Vide;

    public ListeImmuable<Transition> TransitionsDe(Guid id) => _transitions.GetValueOrDefault(id) ?? ListeImmuable<Transition>.Vide;

    public async ValueTask<FicheBesoin?> Lire(Guid id, CancellationToken annulation)
    {
        await Attendre();
        return Effacees.Contains(id) ? null : FicheDe(id);
    }

    public async ValueTask<FicheVersionnee?> LireVersionnee(Guid id, CancellationToken annulation)
    {
        await Attendre();
        return FicheDe(id) is { } fiche ? new FicheVersionnee(fiche, VersionDe(id)) : null;
    }

    public async ValueTask<ListeImmuable<Echange>> LireHistorique(Guid id, CancellationToken annulation)
    {
        await Attendre();
        return HistoriqueDe(id);
    }

    public async ValueTask<ListeImmuable<Transition>> LireTransitions(Guid id, CancellationToken annulation)
    {
        await Attendre();
        return TransitionsDe(id);
    }

    public async ValueTask Creer(FicheBesoin fiche, Transition? creation, CancellationToken annulation)
    {
        await Attendre();
        Enregistrements++;
        Placer(fiche, null, creation is null ? null : ListeImmuable<Transition>.Vide.Ajouter(creation));
    }

    /// <summary>Même contrat que l'adaptateur SQLite : rien n'est écrit hors <see cref="IssueEcriture.Ecrite"/>.</summary>
    public async ValueTask<IssueEcriture> Remplacer(
        FicheBesoin fiche,
        long versionLue,
        ListeImmuable<Echange> echangesAjoutes,
        Transition? transition,
        CancellationToken annulation)
    {
        await Attendre();
        if (AvantEcriture.TryDequeue(out var autreEcrivain))
        {
            autreEcrivain(this);
        }

        if (VersionDe(fiche.Id) != versionLue)
        {
            return IssueEcriture.VersionDepassee;
        }

        if (fiche.Numero is { } numero && _fiches.Values.Any(autre => autre.Id != fiche.Id && autre.Numero == numero))
        {
            return IssueEcriture.NumeroPris;
        }

        Enregistrements++;
        var historique = HistoriqueDe(fiche.Id);
        foreach (var echange in echangesAjoutes)
        {
            historique = historique.Ajouter(echange);
        }

        _fiches[fiche.Id] = fiche;
        _historiques[fiche.Id] = historique;
        _transitions[fiche.Id] = transition is null ? TransitionsDe(fiche.Id) : TransitionsDe(fiche.Id).Ajouter(transition);
        _versions[fiche.Id] = versionLue + 1;
        return IssueEcriture.Ecrite;
    }

    public async ValueTask<ImmutableArray<ResumeFiche>> Lister(CancellationToken annulation)
    {
        await Attendre();
        return [.. _fiches.Values.OrderByDescending(fiche => fiche.EnTete.CreeeLe).Select(fiche => ResumeFiche.De(fiche))];
    }

    /// <summary>Instants des historiques placés ou écrits, fiche par fiche (contigus, dans l'ordre : contrat du port).</summary>
    public async ValueTask<ImmutableArray<InstantEchange>> InstantsEchanges(CancellationToken annulation)
    {
        await Attendre();
        return [.. _historiques.SelectMany(paire => paire.Value.Select(echange => new InstantEchange(paire.Key, echange.Auteur, echange.Le) { Modele = echange.Modele }))];
    }

    public async ValueTask<string?> DernierNumero(CancellationToken annulation)
    {
        await Attendre();
        return DernierImpose
            ?? _fiches.Values.Select(fiche => fiche.Numero).OfType<string>().Order(StringComparer.Ordinal).LastOrDefault();
    }

    /// <summary>Nombre d'appels à <see cref="ToutSupprimer"/> (lot E3).</summary>
    public int Suppressions { get; private set; }

    public async ValueTask<int> ToutSupprimer(CancellationToken annulation)
    {
        await Attendre();
        Suppressions++;
        var supprimees = _fiches.Count;
        _fiches.Clear();
        _historiques.Clear();
        _transitions.Clear();
        _versions.Clear();
        return supprimees;
    }

    private async ValueTask Attendre()
    {
        if (differe)
        {
            await Task.Yield();
        }
    }
}

internal sealed class AssistantScenarise(bool differe, params string[] reponses) : IAssistantIA
{
    private readonly Queue<string> _reponses = new(reponses);

    public List<ContexteTour> Recus { get; } = [];

    /// <summary>Modèle annoncé (lot HY13), changé en cours d'essai comme par un redémarrage sur un autre profil ; aucun par défaut.</summary>
    public string? Modele { get; set; }

    /// <summary>Panne simulée : levée à l'appel, après réception du contexte.</summary>
    public Exception? Panne { get; set; }

    public async ValueTask<string> Repondre(ContexteTour contexte, CancellationToken annulation)
    {
        if (differe)
        {
            await Task.Yield();
        }

        Recus.Add(contexte);
        if (Panne is not null)
        {
            throw Panne;
        }

        return _reponses.Dequeue();
    }
}

internal sealed class GenerateurFactice(bool differe = false) : IGenerateurDocument
{
    public List<ContenuDocument> Recus { get; } = [];

    public async ValueTask<byte[]> Generer(ContenuDocument contenu, CancellationToken annulation)
    {
        if (differe)
        {
            await Task.Yield();
        }

        Recus.Add(contenu);
        return Encoding.UTF8.GetBytes("docx de " + contenu.Numero);
    }
}

internal sealed class ReferentielFictif(bool differe = false) : IReferentielOrganisation
{
    public async ValueTask<Agent?> TrouverAgent(string identifiant, CancellationToken annulation)
    {
        if (differe)
        {
            await Task.Yield();
        }

        return identifiant == Essais.AgentFictif.Identifiant ? Essais.AgentFictif : null;
    }

    public async ValueTask<ImmutableArray<Agent>> ListerAgents(CancellationToken annulation)
    {
        if (differe)
        {
            await Task.Yield();
        }

        return [Essais.AgentFictif];
    }
}

/// <summary>Horloge réglée : rend <see cref="Maintenant"/>, puis avance de <see cref="Pas"/> à chaque lecture.</summary>
internal sealed class HorlogeReglee(DateTimeOffset maintenant) : TimeProvider
{
    public DateTimeOffset Maintenant { get; set; } = maintenant;

    public TimeSpan Pas { get; set; } = TimeSpan.Zero;

    public override DateTimeOffset GetUtcNow()
    {
        var lu = Maintenant;
        Maintenant += Pas;
        return lu;
    }
}
