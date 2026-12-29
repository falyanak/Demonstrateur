using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Modèles d'IA qui ont servi à une fiche (lot HY13, DEB-Q453) : le modèle peut changer au cours d'un dialogue, il est donc
/// enregistré par réponse et la fiche montre tous les siens, sans doublon, dans l'ordre de leur première réponse. Rien n'est
/// deviné : une fiche dont aucun échange ne porte de modèle est absente du résultat. Fonction PURE.
/// </summary>
public static class ModelesFiche
{
    /// <summary>
    /// Modèles distincts par fiche, en UNE passe sur <paramref name="instants"/> ; les échanges d'une fiche sont dans l'ordre
    /// de son historique (port <see cref="IDepotFiches.InstantsEchanges"/>). Noms comparés à l'identique, casse comprise.
    /// </summary>
    public static IReadOnlyDictionary<Guid, ListeImmuable<string>> Des(IEnumerable<InstantEchange> instants)
    {
        var modeles = new Dictionary<Guid, ListeImmuable<string>>();
        foreach (var instant in instants)
        {
            if (instant.Modele is not { } modele)
            {
                continue;
            }

            var connus = modeles.TryGetValue(instant.FicheId, out var deja) ? deja : ListeImmuable<string>.Vide;
            if (!Porte(connus, modele))
            {
                modeles[instant.FicheId] = connus.Ajouter(modele);
            }
        }

        return modeles;
    }

    /// <summary>Recherche linéaire sans allocation : une fiche a un ou deux modèles, un échange sur deux passe ici.</summary>
    private static bool Porte(ListeImmuable<string> connus, string modele)
    {
        foreach (var connu in connus)
        {
            if (connu == modele)
            {
                return true;
            }
        }

        return false;
    }
}
