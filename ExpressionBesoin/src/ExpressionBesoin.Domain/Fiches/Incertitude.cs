using System.Collections.Frozen;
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

    /// <summary>Mots sans contenu, ignorés pour reconnaître une non-réponse (lot HY17), forme normalisée.</summary>
    private static readonly FrozenSet<string> MotsVides = FrozenSet.ToFrozenSet(
        [
            "a", "ai", "bonjour", "ce", "d", "desole", "desolee", "du", "en", "encore", "euh", "honnetement", "instant", "j", "je", "l", "le",
            "merci", "moment", "n", "ne", "non", "on", "pour", "stade", "tout", "trop", "vraiment",
        ],
        StringComparer.Ordinal);

    /// <summary>
    /// Non-réponse (lot HY17) : <paramref name="reponse"/> ne dit RIEN d'autre que l'ignorance (« je ne sais pas encore,
    /// désolé »), ou n'a ni lettre ni chiffre (« ? », blancs). Une réponse incertaine qui porte un contenu (« ça dépend des
    /// jours », « je ne sais pas qui d'autre l'utilise ») n'en est pas une : l'agent en juge. Pure.
    /// </summary>
    public static bool SansReponse(string reponse)
    {
        var texte = Normaliser(reponse);
        if (texte.AsSpan().IndexOfAnyExcept(' ', '-') < 0)
        {
            return true;
        }

        var mots = texte.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(mot => !MotsVides.Contains(mot)).ToArray();
        var rang = 0;
        while (rang < mots.Length)
        {
            var longueur = LongueurAveu(mots.AsSpan(rang));
            if (longueur == 0)
            {
                return false;
            }

            rang += longueur;
        }

        return rang > 0;
    }

    /// <summary>Nombre de mots de l'aveu d'ignorance qui ouvre <paramref name="mots"/> (non vide) ; 0 : aucun.</summary>
    private static int LongueurAveu(ReadOnlySpan<string> mots) => mots switch
    {
        ["ignore", ..] => 1,
        ["sais" or "sait", "pas" or "plus" or "rien", ..] => 2,
        ["aucune" or "pas", "idee", ..] => 2,
        _ => 0,
    };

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
