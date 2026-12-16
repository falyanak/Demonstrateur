using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace ExpressionBesoin.Domain.Fiches;

/// <summary>
/// Réponse incertaine de l'agent (lot U6, DEB-Q323) : marqueurs français d'ignorance ou de variabilité, cherchés comme
/// suites de mots entiers dans la réponse normalisée (<see cref="Normaliser"/>). Sert au garde-fou du relevé
/// (<see cref="Incidents.Garder"/>) : un faux positif rend la priorité « à qualifier », jamais une priorité plus basse.
/// Exclus à dessein, parce qu'ils accompagnent des réponses nettes du jeu d'essai U1 : « je crois » (U-I13), « à ma
/// connaissance » (U-I03), « peut être » sans trait d'union (verbe : « ça peut être réparé »), « pas sûr » (« pas sur
/// site »). Fonctions pures ; liste vérifiée par <c>verification\replique_u6.py</c> sur les 74 réponses de faits du jeu.
/// </summary>
public static class Incertitude
{
    /// <summary>Marqueurs, sous leur forme normalisée (minuscules, sans accents, apostrophes en blanc).</summary>
    public static ImmutableArray<string> Marqueurs { get; } =
    [
        "je ne sais pas",
        "je sais pas",
        "j en sais rien",
        "je n en sais rien",
        "aucune idee",
        "ca depend",
        "parfois",
        "peut-etre",
        "difficile a dire",
        "je ne suis pas certain",
        "je ne suis pas certaine",
    ];

    /// <summary>Marqueurs entourés d'un blanc, calculés une fois : une recherche par marqueur, sans allocation.</summary>
    private static readonly string[] Motifs = [.. Marqueurs.Select(marqueur => " " + marqueur + " ")];

    /// <summary>Vrai si <paramref name="reponse"/> contient un marqueur d'incertitude ; vide ou blanche : faux.</summary>
    public static bool Exprimee(string? reponse)
    {
        if (string.IsNullOrWhiteSpace(reponse))
        {
            return false;
        }

        var texte = Normaliser(reponse);
        foreach (var motif in Motifs)
        {
            if (texte.Contains(motif, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Forme de comparaison : décomposition canonique sans marques diacritiques (« ça » → « ca »), minuscules
    /// invariantes ; lettres, chiffres et traits d'union gardés ; toute autre suite de caractères (blancs, ponctuation,
    /// apostrophes droites ou typographiques) ramenée à un blanc ; un blanc en tête et en queue.
    /// </summary>
    internal static string Normaliser(string texte)
    {
        var decompose = texte.Normalize(NormalizationForm.FormD);
        var sortie = new StringBuilder(decompose.Length + 2).Append(' ');
        var blanc = true;
        foreach (var caractere in decompose)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(caractere) || caractere == '-')
            {
                sortie.Append(char.ToLowerInvariant(caractere));
                blanc = false;
            }
            else if (!blanc)
            {
                sortie.Append(' ');
                blanc = true;
            }
        }

        return (blanc ? sortie : sortie.Append(' ')).ToString();
    }
}
