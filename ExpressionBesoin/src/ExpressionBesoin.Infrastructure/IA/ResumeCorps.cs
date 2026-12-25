using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Corps d'un échange avec l'IA décrit pour le journal SANS être cité (lot JL1, DEB-A32, DEB-Q430), fonctions PURES : un
/// corps de requête porte ce que l'agent a écrit, dicté ou joint, et une erreur peut le recopier. Seuls sortent des tailles,
/// des comptes, une empreinte et des identifiants courts (<see cref="EstIdentifiant"/>) ; tout le reste est omis, jamais
/// tronqué ni masqué.
/// </summary>
internal static class ResumeCorps
{
    /// <summary>Longueur au plus d'un identifiant repris d'une réponse (<c>invalid_request_error</c>, <c>stop</c>…).</summary>
    public const int IdentifiantMax = 64;

    /// <summary>Caractères de l'empreinte d'une requête : assez pour reconnaître deux envois identiques.</summary>
    public const int EmpreinteMax = 12;

    /// <summary>
    /// Corps d'une réponse d'échec : sa longueur, puis <c>type</c> et <c>code</c> s'ils sont des identifiants, lus dans
    /// l'objet <c>error</c> (forme OpenAI) ou, à défaut, à la racine (forme de vLLM). La phrase d'explication
    /// (<c>message</c>, <c>detail</c>) n'est jamais reprise.
    /// </summary>
    public static string Erreur(string corps) =>
        $"corps de {corps.Length} caractère(s)" + Lire(corps, racine =>
        {
            var porteur = racine.TryGetProperty("error", out var erreur) && erreur.ValueKind == JsonValueKind.Object ? erreur : racine;
            return Champ(porteur, "type") + Champ(porteur, "code");
        });

    /// <summary>Requête de conversation : taille, nombre de messages (s'il se lit) et début de l'empreinte SHA-256.</summary>
    public static string Requete(byte[] corps) =>
        $"{corps.Length} octet(s)"
        + Lire(corps, racine => racine.TryGetProperty("messages", out var messages) && messages.ValueKind == JsonValueKind.Array
            ? $", {messages.GetArrayLength()} message(s)"
            : "")
        + $", empreinte {Convert.ToHexString(SHA256.HashData(corps))[..EmpreinteMax]}";

    /// <summary>Réponse au contenu vide : taille et <c>finish_reason</c> du premier choix, si c'est un identifiant.</summary>
    public static string Reponse(byte[] corps) =>
        $"{corps.Length} octet(s)" + Lire(corps, racine => Champ(racine.GetProperty("choices")[0], "finish_reason"));

    /// <summary>
    /// Identifiant technique : 1 à <see cref="IdentifiantMax"/> lettres ou chiffres ASCII, <c>_</c>, <c>.</c> ou <c>-</c>.
    /// Ni espace ni accent : une phrase n'en est jamais un.
    /// </summary>
    public static bool EstIdentifiant(string texte) =>
        texte.Length is > 0 and <= IdentifiantMax && texte.All(c => char.IsAsciiLetterOrDigit(c) || "_.-".Contains(c));

    private static string Champ(JsonElement porteur, string nom)
    {
        if (!porteur.TryGetProperty(nom, out var valeur))
        {
            return "";
        }

        // ToString : texte d'une chaîne, vide pour null, JSON brut du reste ; un objet ou un tableau n'est jamais un identifiant.
        var texte = valeur.ToString();
        return EstIdentifiant(texte) ? $", {nom} « {texte} »" : "";
    }

    /// <summary>
    /// <paramref name="decrire"/> appliqué à la racine d'un corps JSON objet ; corps illisible, d'une autre forme ou au
    /// texte invalide (demi-codet isolé) → rien. Toute exception est absorbée : un résumé ne doit jamais remplacer la panne
    /// qu'il décrit, et le message d'une erreur de lecture peut citer le corps.
    /// </summary>
    private static string Lire(ReadOnlyMemory<byte> corps, Func<JsonElement, string> decrire)
    {
        try
        {
            using var document = JsonDocument.Parse(corps);
            return decrire(document.RootElement);
        }
        catch (Exception)
        {
            return "";
        }
    }

    private static string Lire(string corps, Func<JsonElement, string> decrire) =>
        Lire(Encoding.UTF8.GetBytes(corps), decrire);
}
