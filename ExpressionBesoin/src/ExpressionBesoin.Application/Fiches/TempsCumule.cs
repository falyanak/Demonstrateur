using System.Collections.Immutable;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Temps cumulé des réponses de l'assistant d'une fiche (chantier TC, DEB-Q353, DEB-Q354) : SOMME des durées de tour de
/// <see cref="DureesTour"/>, chacune tronquée à la milliseconde AVANT l'addition (la colonne de la liste égale la somme
/// des bulles) ; durées nulles (réponse orpheline, écart négatif) ignorées ; aucune durée → absente (<c>null</c> dans la
/// ligne), jamais 0. Une seule règle : la durée d'un tour vient de <see cref="DureesTour.Entre"/>, la paire agent puis
/// application de <see cref="DureesTour.De"/>. Fonctions PURES.
/// </summary>
public static class TempsCumule
{
    /// <summary>
    /// Temps cumulé par fiche, en UNE passe sur <paramref name="instants"/>, sans liste intermédiaire. Précondition (port
    /// <see cref="IDepotFiches.InstantsEchanges"/>) : les échanges d'une fiche sont contigus et dans l'ordre de son
    /// historique. Une fiche sans aucune durée de tour est absente du résultat ; une durée de 0 ms y compte.
    /// </summary>
    public static IReadOnlyDictionary<Guid, long> Des(IEnumerable<InstantEchange> instants)
    {
        var temps = new Dictionary<Guid, long>();
        InstantEchange? precedent = null;
        foreach (var instant in instants)
        {
            if (instant.Auteur == AuteurEchange.IA
                && precedent is { Auteur: AuteurEchange.Agent } agent
                && agent.FicheId == instant.FicheId
                && DureesTour.Entre(agent.Le, instant.Le) is long duree)
            {
                temps[instant.FicheId] = temps.TryGetValue(instant.FicheId, out var cumul) ? cumul + duree : duree;
            }

            precedent = instant;
        }

        return temps;
    }

    /// <summary>
    /// Lignes de la liste, dans l'ordre de <paramref name="resumes"/> : chaque résumé et son temps cumulé, <c>null</c> pour
    /// une fiche absente de <paramref name="temps"/> ; ses modèles (<see cref="ModelesFiche.Des"/>), liste vide pour une fiche
    /// absente de <paramref name="modeles"/>.
    /// </summary>
    public static ImmutableArray<LigneListe> Joindre(
        ImmutableArray<ResumeFiche> resumes,
        IReadOnlyDictionary<Guid, long> temps,
        IReadOnlyDictionary<Guid, ListeImmuable<string>> modeles)
    {
        var lignes = ImmutableArray.CreateBuilder<LigneListe>(resumes.Length);
        foreach (var resume in resumes)
        {
            lignes.Add(new LigneListe(
                resume,
                temps.TryGetValue(resume.Id, out var cumul) ? cumul : null,
                modeles.TryGetValue(resume.Id, out var siens) ? siens : ListeImmuable<string>.Vide));
        }

        return lignes.MoveToImmutable();
    }
}
