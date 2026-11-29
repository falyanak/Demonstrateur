using System.Collections.Immutable;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Décision du ménage des démonstrations (lot E3, DEB-Q148), fonction PURE : permis seulement sur le poste, quand la
/// configuration le dit (<c>Demonstration:Menage</c>, lue à la composition) ; sinon refus, jamais d'écriture.
/// </summary>
public static class DecisionsMenage
{
    public static readonly Refus Indisponible = new(
        "menage.indisponible",
        "Suppression des fiches indisponible : elle n'est permise que sur le poste de démonstration.");

    /// <summary>Refus du ménage, <c>null</c> s'il est permis.</summary>
    public static Refus? Verifier(bool permis) => permis ? null : Indisponible;
}

/// <summary>
/// Cas d'usage du ménage (lot E3, route <c>DELETE api/fiches</c>) et de l'export des cas de sonde qui le précède (lot E3b,
/// route <c>GET api/fiches/cas</c>) : coquille vérifier (pur) → supprimer (port), sans
/// lecture d'horloge ni décision. <paramref name="permis"/> vient de la configuration ; faux, la page d'accueil n'affiche
/// pas le bouton et la route refuse <c>menage.indisponible</c> (422). Une panne du dépôt se propage (503, DEB-Q22).
/// </summary>
public sealed class ServiceMenage(IDepotFiches depot, bool permis)
{
    public bool Permis => permis;

    /// <summary>Nombre de fiches supprimées ; la numérotation repart de zéro à la soumission suivante.</summary>
    public async ValueTask<Resultat<int>> ToutSupprimer(CancellationToken annulation)
    {
        if (DecisionsMenage.Verifier(permis) is { } refus)
        {
            return refus;
        }

        return Resultat.Succes(await depot.ToutSupprimer(annulation));
    }

    /// <summary>
    /// Export des cas de sonde avant le ménage (lot E3b, DEB-Q179, DEB-Q180), même garde que lui : les fiches validées,
    /// dans l'ordre de la liste (plus récente d'abord), chacune avec son dialogue. Une fiche supprimée entre la liste et
    /// sa lecture est ignorée. Rien n'est écrit.
    /// </summary>
    public async ValueTask<Resultat<ImmutableArray<CasSonde>>> ExporterCas(CancellationToken annulation)
    {
        if (DecisionsMenage.Verifier(permis) is { } refus)
        {
            return refus;
        }

        var cas = ImmutableArray.CreateBuilder<CasSonde>();
        foreach (var resume in await depot.Lister(annulation))
        {
            if (DecisionsCas.EstUnCas(resume) && await depot.Lire(resume.Id, annulation) is { } fiche)
            {
                cas.Add(DecisionsCas.Construire(fiche, await depot.LireHistorique(resume.Id, annulation)));
            }
        }

        return Resultat.Succes(cas.ToImmutable());
    }
}
