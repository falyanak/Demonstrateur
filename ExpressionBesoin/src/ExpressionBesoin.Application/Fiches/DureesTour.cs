using System.Collections.Immutable;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Temps de réponse de l'IA (chantier Z, DEB-Q316, DEB-Q317) : durée d'un tour lue de l'écart des deux échanges que le
/// cas d'usage écrit déjà (l'agent à l'instant lu AVANT le classement et la réponse, l'application à l'instant lu après :
/// <see cref="ServiceFiches.EnvoyerMessage"/>). Une seule règle sert au tour joué (<see cref="TourDialogue.DureeMs"/>) et à
/// l'historique relu : même valeur en direct et au rechargement, fiches antérieures à Z comprises, sans schéma changé.
/// Fonctions PURES.
/// </summary>
public static class DureesTour
{
    /// <summary>
    /// Millisecondes entières, TRONQUÉES, de <paramref name="debut"/> à <paramref name="fin"/> (instants comparés en UTC) ;
    /// <c>null</c> pour un écart négatif (horloge murale recalée pendant le tour : jamais une durée fausse affichée).
    /// </summary>
    public static long? Entre(DateTimeOffset debut, DateTimeOffset fin)
    {
        var ecart = fin - debut;
        return ecart < TimeSpan.Zero ? null : ecart.Ticks / TimeSpan.TicksPerMillisecond;
    }

    /// <summary>
    /// Durée de l'échange de rang <paramref name="rang"/> : pour une réponse de l'application qui suit IMMÉDIATEMENT un
    /// échange de l'agent, <see cref="Entre"/> leurs deux instants ; <c>null</c> pour un échange de l'agent et pour une
    /// réponse sans échange de l'agent juste avant (orpheline).
    /// </summary>
    public static long? De(IReadOnlyList<Echange> echanges, int rang)
    {
        var echange = echanges[rang];
        if (echange.Auteur != AuteurEchange.IA || rang == 0)
        {
            return null;
        }

        var precedent = echanges[rang - 1];
        return precedent.Auteur == AuteurEchange.Agent ? Entre(precedent.Le, echange.Le) : null;
    }

    /// <summary>Durées de tous les échanges, dans leur ordre (<see cref="De"/> pour chacun) ; une seule passe.</summary>
    public static ImmutableArray<long?> DesEchanges(IReadOnlyList<Echange> echanges)
    {
        var durees = ImmutableArray.CreateBuilder<long?>(echanges.Count);
        for (var rang = 0; rang < echanges.Count; rang++)
        {
            durees.Add(De(echanges, rang));
        }

        return durees.MoveToImmutable();
    }
}
