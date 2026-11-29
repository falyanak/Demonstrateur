using System.Text;

namespace ExpressionBesoin.Infrastructure.Fiches;

/// <summary>
/// Données du triage embarquées (lot T3, DEB-Q210) : les fichiers MESURÉS par les sondes de T1,
/// <c>specifications/triage/consignes-T1.txt</c> et <c>specifications/triage/grille-T1.json</c>, inclus par lien dans
/// l'assembly (<c>ExpressionBesoin.Infrastructure.csproj</c>) : un seul exemplaire de chaque, lu aussi par les sondes. Leurs
/// empreintes sont figées par <c>RessourcesTriageTests</c> : changer l'un d'eux oblige à rejouer les sondes, puis à
/// relever l'empreinte. Lus une fois, au démarrage (composition du Web).
/// </summary>
public static class RessourcesTriage
{
    public const string NomConsignes = "ExpressionBesoin.Infrastructure.Fiches.consignes-T1.txt";

    public const string NomGrille = "ExpressionBesoin.Infrastructure.Fiches.grille-T1.json";

    /// <summary>Octets de la ressource <paramref name="nom"/> ; absente → <see cref="InvalidDataException"/> (arrêt au démarrage).</summary>
    public static byte[] Octets(string nom)
    {
        using var flux = typeof(RessourcesTriage).Assembly.GetManifestResourceStream(nom)
            ?? throw new InvalidDataException($"Ressource embarquée « {nom} » absente de l'assembly de l'Infrastructure.");
        using var copie = new MemoryStream();
        flux.CopyTo(copie);
        return copie.ToArray();
    }

    /// <summary>Texte UTF-8 de la ressource, octet pour octet (fins de ligne du fichier comprises, comme la sonde l'envoyait).</summary>
    public static string Texte(string nom) => Encoding.UTF8.GetString(Octets(nom));
}
