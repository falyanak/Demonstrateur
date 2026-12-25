using System.Collections.Immutable;
using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Infrastructure.Acces;

/// <summary>
/// État de la limite de débit (lot AC3, DEB-Q436) : passages de chaque personne, par usage, en mémoire du processus.
/// Coquille sans décision (<see cref="DecisionsDebit.Juger"/>). Lecture de l'horloge, verdict et écriture se font sous UN
/// verrou : deux requêtes simultanées ne prennent jamais la même dernière place. Un recyclage du pool remet les comptes à
/// zéro : la limite protège le quota d'Albert d'un usage excessif, elle ne garantit aucune intégrité.
/// </summary>
public sealed class CompteurDebit(TimeProvider horloge, LimitesDebit limites)
{
    private readonly Lock _verrou = new();

    private readonly Dictionary<(UsageDebit Usage, string Login), ImmutableArray<DateTimeOffset>> _passages = [];

    /// <summary>Compte un passage de <paramref name="personne"/> ; <c>null</c> s'il est admis, sinon le dépassement.</summary>
    public DepassementDebit? Passer(UsageDebit usage, Personne personne)
    {
        // Casse ignorée, comme pour les droits : Windows tient « DOMAINE\Nom » et « domaine\nom » pour le même compte.
        var cle = (usage, personne.Login?.ToUpperInvariant() ?? "");
        lock (_verrou)
        {
            var connus = _passages.GetValueOrDefault(cle, ImmutableArray<DateTimeOffset>.Empty);
            var verdict = DecisionsDebit.Juger(usage, connus, horloge.GetUtcNow(), limites.De(usage));
            _passages[cle] = verdict.Passages;
            return verdict.Depassement;
        }
    }
}
