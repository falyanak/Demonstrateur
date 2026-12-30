using ExpressionBesoin.Application.Fiches;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Classifieur en mémoire (lot T2) : rend <paramref name="reponse"/>, ou lève <see cref="Panne"/> après réception de la
/// demande ; differe = true : rend la main avant de répondre (branches des machines asynchrones, comme les autres doublures).
/// </summary>
internal sealed class ClassifieurScenarise(bool differe, string reponse) : IClassifieurDemande
{
    public List<string> Recus { get; } = [];

    public Exception? Panne { get; set; }

    /// <summary>Réponse rendue ; changée en cours de parcours (lot HY18).</summary>
    public string Reponse { get; set; } = reponse;

    public async ValueTask<string> Classer(string demande, CancellationToken annulation)
    {
        if (differe)
        {
            await Task.Yield();
        }

        Recus.Add(demande);
        if (Panne is not null)
        {
            throw Panne;
        }

        return Reponse;
    }
}
