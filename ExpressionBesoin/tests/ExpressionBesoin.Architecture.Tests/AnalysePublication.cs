using System.Xml.Linq;

namespace ExpressionBesoin.Architecture.Tests;

/// <summary>
/// Fonctions pures (W1, DEB-Q263) : texte d'un .csproj ou d'un profil de publication -> fichiers retirés du paquet,
/// propriétés ; texte du web.config -> WebDAV retiré du site (W3g, DEB-A21). Aucune lecture de fichier ici.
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

    /// <summary>
    /// Vrai si le web.config retire WebDAV du site (W3g, DEB-A21) : un <c>system.webServer</c> qui s'applique au site
    /// (enfant direct de <c>configuration</c>, ou d'un <c>location</c> de chemin « . » ou vide) dont la DERNIÈRE entrée
    /// nommée <c>WebDAVModule</c> de <c>modules</c> et la DERNIÈRE entrée nommée <c>WebDAV</c> de <c>handlers</c> sont des
    /// <c>remove</c> (un <c>add</c> ultérieur le remettrait, comme IIS lit la collection dans l'ordre). Noms comparés casse
    /// ignorée, comme IIS.
    /// </summary>
    public static bool RetireWebDav(string texteWebConfig)
    {
        var sections = XDocument.Parse(texteWebConfig).Descendants()
            .Where(noeud => noeud.Name.LocalName == "system.webServer" && SAppliqueAuSite(noeud))
            .ToArray();
        return DernierEstRemove(sections, "modules", "WebDAVModule") && DernierEstRemove(sections, "handlers", "WebDAV");
    }

    private static bool SAppliqueAuSite(XElement section) => section.Parent switch
    {
        { Name.LocalName: "configuration", Parent: null } => true,
        { Name.LocalName: "location", Parent: { Name.LocalName: "configuration", Parent: null } } location =>
            ((string?)location.Attribute("path"))?.Trim() is null or "" or ".",
        _ => false,
    };

    private static bool DernierEstRemove(IEnumerable<XElement> sections, string collection, string nom) =>
        sections
            .SelectMany(section => section.Elements().Where(enfant => enfant.Name.LocalName == collection))
            .SelectMany(liste => liste.Elements())
            .Where(entree => entree.Name.LocalName is "add" or "remove"
                && string.Equals(((string?)entree.Attribute("name"))?.Trim(), nom, StringComparison.OrdinalIgnoreCase))
            .LastOrDefault()?.Name.LocalName == "remove";

    private static bool EstNever(string? valeur) => string.Equals(valeur?.Trim(), "Never", StringComparison.OrdinalIgnoreCase);

    private static bool MemeChemin(string a, string b) => string.Equals(Normaliser(a), Normaliser(b), StringComparison.OrdinalIgnoreCase);

    private static string Normaliser(string chemin)
    {
        var normalise = chemin.Trim().Replace('\\', '/');
        return normalise.StartsWith("./", StringComparison.Ordinal) ? normalise[2..] : normalise;
    }
}
