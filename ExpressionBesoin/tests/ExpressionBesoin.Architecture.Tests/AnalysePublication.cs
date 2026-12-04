using System.Xml.Linq;

namespace ExpressionBesoin.Architecture.Tests;

/// <summary>
/// Fonctions pures (W1, DEB-Q263) : texte d'un .csproj ou d'un profil de publication -> fichiers retirés du paquet,
/// propriétés. Aucune lecture de fichier ici.
/// </summary>
internal static class AnalysePublication
{
    /// <summary>
    /// Vrai si le projet retire <paramref name="fichier"/> du paquet publié : élément <c>Content</c> qui le MET À JOUR
    /// (<c>Update</c>, jamais <c>Include</c>, qui ajouterait un second élément) avec <c>CopyToPublishDirectory</c> =
    /// <c>Never</c>, en attribut ou en élément enfant. Chemins comparés casse ignorée, séparateurs « \ » et « / »
    /// confondus, « ./ » de tête ignoré.
    /// </summary>
    public static bool ExclutDuPaquet(string texteProjet, string fichier) =>
        XDocument.Parse(texteProjet).Descendants()
            .Where(noeud => noeud.Name.LocalName == "Content")
            .Where(noeud => (string?)noeud.Attribute("Update") is { } chemin && MemeChemin(chemin, fichier))
            .Any(noeud => EstNever((string?)noeud.Attribute("CopyToPublishDirectory"))
                || noeud.Elements().Any(enfant => enfant.Name.LocalName == "CopyToPublishDirectory" && EstNever(enfant.Value)));

    /// <summary>Propriétés des <c>PropertyGroup</c> (valeurs rognées), la dernière définition l'emporte, comme MSBuild.</summary>
    public static IReadOnlyDictionary<string, string> Proprietes(string texteProjet)
    {
        var proprietes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var propriete in XDocument.Parse(texteProjet).Descendants()
                     .Where(noeud => noeud.Name.LocalName == "PropertyGroup")
                     .SelectMany(groupe => groupe.Elements()))
        {
            proprietes[propriete.Name.LocalName] = propriete.Value.Trim();
        }

        return proprietes;
    }

    private static bool EstNever(string? valeur) => string.Equals(valeur?.Trim(), "Never", StringComparison.OrdinalIgnoreCase);

    private static bool MemeChemin(string a, string b) => string.Equals(Normaliser(a), Normaliser(b), StringComparison.OrdinalIgnoreCase);

    private static string Normaliser(string chemin)
    {
        var normalise = chemin.Trim().Replace('\\', '/');
        return normalise.StartsWith("./", StringComparison.Ordinal) ? normalise[2..] : normalise;
    }
}
