using System.Text;

namespace ExpressionBesoin.Infrastructure.Fiches;

/// <summary>
/// Données du triage embarquées (lot T3, DEB-Q210 ; lot U3, DEB-Q288) : les fichiers MESURÉS par les sondes,
/// <c>specifications/triage/consignes-U-classement.txt</c> (consignes de T1 mot pour mot, plus la nature, sonde de
/// classement de U1), <c>consignes-U-releve.txt</c> (sonde de relevé de U1), <c>checklist-U.json</c> (lot U2) et
/// <c>grille-T1.json</c> (sondes de T1), inclus par lien dans l'assembly (<c>ExpressionBesoin.Infrastructure.csproj</c>) :
/// un seul exemplaire de chaque, lu aussi par les sondes. Leurs empreintes sont figées par <c>RessourcesTriageTests</c> :
/// changer l'un d'eux oblige à rejouer les sondes, puis à relever l'empreinte. Lus une fois, au démarrage (composition du
/// Web) ou à la construction du prompt (<c>PromptFiche</c>).
/// </summary>
public static class RessourcesTriage
{
    /// <summary>Consignes du classifieur (lot U3 : celles de U1, avec la nature ; T3 : <c>consignes-T1.txt</c>).</summary>
    public const string NomConsignes = "ExpressionBesoin.Infrastructure.Fiches.consignes-U-classement.txt";

    /// <summary>Consignes de relevé des faits d'un incident, insérées dans le prompt du dialogue (lot U3, DEB-Q282).</summary>
    public const string NomReleve = "ExpressionBesoin.Infrastructure.Fiches.consignes-U-releve.txt";

    /// <summary>Checklist des faits d'un incident (lot U2), lue et contrôlée au démarrage (lot U3).</summary>
    public const string NomChecklist = "ExpressionBesoin.Infrastructure.Fiches.checklist-U.json";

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
