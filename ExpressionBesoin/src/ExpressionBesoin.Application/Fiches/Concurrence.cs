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
    /// Version sur laquelle une action peut être décidée ; <c>null</c> : n'importe laquelle. Une action qui n'engage pas
    /// (saisie d'une rubrique) se rejoue sur tout état ; une action qui <paramref name="engage"/> (soumission, décision,
    /// reprise) vaut pour la version que la personne a <paramref name="vue"/>, à défaut pour la première <paramref name="lue"/>.
    /// </summary>
    public static long? Attendue(bool engage, long? vue, long? lue) => engage ? vue ?? lue : null;

    /// <summary>Fiche lue, si elle est à la version <paramref name="attendue"/> ou si aucune n'est attendue ; sinon refus.</summary>
    public static Resultat<FicheBesoin> Verifier(FicheBesoin fiche, long version, long? attendue) =>
        attendue is null || version == attendue ? Resultat.Succes(fiche) : FicheModifiee;

    /// <summary>
    /// Fusion à trois voies d'une valeur : ce que le tour a changé est reporté, sauf si une autre écriture a changé la même
    /// valeur (le choix de l'agent l'emporte sur celui du classifieur).
    /// </summary>
    public static T Fusionner<T>(T avant, T tour, T courante) =>
        EqualityComparer<T>.Default.Equals(courante, avant) ? tour : courante;
}
