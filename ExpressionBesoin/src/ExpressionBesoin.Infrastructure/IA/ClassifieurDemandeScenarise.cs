using ExpressionBesoin.Application.Fiches;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Adaptateur d'<see cref="IClassifieurDemande"/> sans réseau, compagnon d'<see cref="AssistantIAScenarise"/> (lot T3,
/// DEB-Q195, DEB-Q209) : toute demande est dans le périmètre, catégorie « développement », dont la grille garde les dix
/// rubriques obligatoires : la démonstration hors réseau questionne comme avant T.
/// </summary>
public sealed class ClassifieurDemandeScenarise : IClassifieurDemande
{
    /// <summary>Réponse fixe, au contrat des consignes de triage.</summary>
    public const string Reponse =
        "{\"categorie\":\"developpement\",\"perimetre\":\"oui\",\"justification\":\"Classement scénarisé, sans réseau.\"}";

    public ValueTask<string> Classer(string demande, CancellationToken annulation)
    {
        annulation.ThrowIfCancellationRequested();
        return new ValueTask<string>(Reponse);
    }
}
