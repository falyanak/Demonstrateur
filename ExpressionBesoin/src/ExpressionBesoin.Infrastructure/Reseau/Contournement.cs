namespace ExpressionBesoin.Infrastructure.Reseau;

/// <summary>
/// Contournements du proxy explicite (lot G1, DEB-Q241), fonctions PURES : un motif d'hôte est un nom exact
/// (<c>intranet.interne.fr</c>, une adresse IPv4 s'écrit de même) ou un suffixe (<c>*.interne.fr</c> : tout hôte qui finit
/// par <c>.interne.fr</c>, pas <c>interne.fr</c> lui-même, à lister à part). Lettres ASCII, chiffres, « - » et « . »
/// seulement, sans étiquette vide : ni expression régulière (les <c>BypassList</c> de <c>WebProxy</c> en sont), ni joker
/// ailleurs qu'en tête. Casse ignorée.
/// </summary>
public static class Contournement
{
    /// <summary>Longueur maximale d'un nom d'hôte (RFC 1035), joker compris.</summary>
    public const int LongueurMax = 253;

    public const string Joker = "*.";

    /// <summary>Motif normalisé (sans espaces de bord, en minuscules), ou <c>null</c> s'il est invalide.</summary>
    public static string? Normaliser(string? motif)
    {
        var lu = motif?.Trim() ?? "";
        var nom = lu.StartsWith(Joker, StringComparison.Ordinal) ? lu[Joker.Length..] : lu;
        return lu.Length <= LongueurMax && NomValide(nom) ? lu.ToLowerInvariant() : null;
    }

    /// <summary>
    /// Vrai si <paramref name="hote"/> (nom d'hôte de la destination, sans port) est joint sans proxy ; motifs normalisés
    /// par <see cref="Normaliser"/>.
    /// </summary>
    public static bool Contourne(string hote, IReadOnlyList<string> motifs)
    {
        foreach (var motif in motifs)
        {
            var joint = motif.StartsWith(Joker, StringComparison.Ordinal)
                ? hote.EndsWith(motif[1..], StringComparison.OrdinalIgnoreCase)
                : string.Equals(hote, motif, StringComparison.OrdinalIgnoreCase);
            if (joint)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Étiquettes non vides séparées par « . », faites de lettres ASCII, de chiffres et de « - ».</summary>
    private static bool NomValide(string nom)
    {
        if (nom.Length == 0)
        {
            return false;
        }

        foreach (var etiquette in nom.Split('.'))
        {
            if (etiquette.Length == 0 || !etiquette.All(caractere => char.IsAsciiLetterOrDigit(caractere) || caractere == '-'))
            {
                return false;
            }
        }

        return true;
    }
}
