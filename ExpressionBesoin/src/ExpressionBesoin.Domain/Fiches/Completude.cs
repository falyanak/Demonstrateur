using System.Collections.Immutable;

namespace ExpressionBesoin.Domain.Fiches;

/// <summary>
/// Complétude (plan §3) : toutes les rubriques obligatoires ont une valeur acceptée ou manuelle. Rubriques obligatoires
/// selon la grille et le classement de la fiche (chantier T, DEB-Q194) ; sans grille, celles du catalogue (mode dégradé,
/// DEB-Q199, DEB-Q201).
/// </summary>
public static class Completude
{
    /// <summary>Rubriques obligatoires du catalogue sans valeur retenue, dans l'ordre du catalogue (mode dégradé).</summary>
    public static ImmutableArray<Rubrique> Manquantes(FicheBesoin fiche) => Manquantes(fiche, GrilleObligatoires.Aucune);

    /// <summary>Rubriques obligatoires pour la fiche (<see cref="GrilleObligatoires.EstObligatoire"/>) sans valeur retenue, dans l'ordre du catalogue.</summary>
    public static ImmutableArray<Rubrique> Manquantes(FicheBesoin fiche, GrilleObligatoires grille)
    {
        var manquantes = ImmutableArray.CreateBuilder<Rubrique>();
        foreach (var definition in Catalogue.Toutes)
        {
            if (grille.EstObligatoire(fiche.Classement, definition.Rubrique) && fiche.ChampDe(definition.Rubrique).Origine == Origine.Vide)
            {
                manquantes.Add(definition.Rubrique);
            }
        }

        return manquantes.ToImmutable();
    }

    /// <summary>Rubriques obligatoires pour la fiche, renseignées ou non, dans l'ordre du catalogue (jauge, lot T3).</summary>
    public static ImmutableArray<Rubrique> Obligatoires(FicheBesoin fiche, GrilleObligatoires grille) =>
        [.. Catalogue.Toutes.Where(definition => grille.EstObligatoire(fiche.Classement, definition.Rubrique)).Select(definition => definition.Rubrique)];

    public static bool EstComplete(FicheBesoin fiche) => Manquantes(fiche).IsEmpty;

    public static bool EstComplete(FicheBesoin fiche, GrilleObligatoires grille) => Manquantes(fiche, grille).IsEmpty;

    /// <summary>Rubriques, obligatoires ou non, qui portent une proposition en attente (DEB-Q17).</summary>
    public static ImmutableArray<Rubrique> PropositionsEnAttente(FicheBesoin fiche)
    {
        var enAttente = ImmutableArray.CreateBuilder<Rubrique>();
        foreach (var definition in Catalogue.Toutes)
        {
            if (fiche.ChampDe(definition.Rubrique).PropositionEnAttente is not null)
            {
                enAttente.Add(definition.Rubrique);
            }
        }

        return enAttente.ToImmutable();
    }
}
