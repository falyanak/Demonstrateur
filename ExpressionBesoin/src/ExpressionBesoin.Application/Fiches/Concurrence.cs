using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Concurrence optimiste des écritures d'une fiche (lot CE1, DEB-Q423, DEB-Q424, DEB-A31), fonctions PURES. Une décision est
/// prise sur une version lue ; si une autre écriture est passée entre-temps, elle est REJOUÉE sur l'état relu quand elle y
/// reste juste, ou refusée quand elle engage une personne sur ce qu'elle a vu. Les effets (appel de l'IA) ne se rejouent
/// jamais.
/// </summary>
public static class Concurrence
{
    /// <summary>Essais d'écriture au plus, le premier compris ; au-delà, refus.</summary>
    public const int EssaisMax = 3;

    public const string CodeFicheModifiee = "fiche.modifiee";

    /// <summary>Refus d'une écriture décidée sur un état dépassé : 409, rien n'est écrit.</summary>
    public static readonly Refus FicheModifiee = new(
        CodeFicheModifiee,
        "La fiche a été modifiée entre-temps : relisez-la avant de recommencer.");

    /// <summary>
    /// Version affichée à la personne qui soumet, décide ou reprend (lot CE2, DEB-Q429), exigée : sans elle, rien ne dit sur
    /// quoi elle s'engage.
    /// </summary>
    public static Resultat<long> Exiger(long? vue) =>
        vue is { } version
            ? Resultat.Succes(version)
            : new Refus("version.absente", "Version de la fiche affichée absente : rechargez la page.");

    /// <summary>
    /// Fiche lue, si l'action peut y être décidée : une action qui engage vaut pour la seule version <paramref name="vue"/> ;
    /// <c>null</c> (saisie d'une rubrique, proposition, catégorie) : sur tout état.
    /// </summary>
    public static Resultat<FicheBesoin> Verifier(FicheBesoin fiche, long version, long? vue) =>
        vue is null || version == vue ? Resultat.Succes(fiche) : FicheModifiee;

    /// <summary>
    /// Fusion à trois voies d'une valeur : ce que le tour a changé est reporté, sauf si une autre écriture a changé la même
    /// valeur (le choix de l'agent l'emporte sur celui du classifieur).
    /// </summary>
    public static T Fusionner<T>(T avant, T tour, T courante) =>
        EqualityComparer<T>.Default.Equals(courante, avant) ? tour : courante;
}
