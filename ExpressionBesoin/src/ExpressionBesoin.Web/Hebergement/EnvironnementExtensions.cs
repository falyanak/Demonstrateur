namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// Environnement « Localhost » : poste du développeur (Vite tourne toujours en local, jamais sur un serveur).
/// Comparaison insensible à la casse ; les serveurs gardent Development, Staging, Production.
/// </summary>
public static class EnvironnementExtensions
{
    public const string Localhost = "Localhost";

    public static bool IsLocalhost(this IHostEnvironment environnement) => EstLocalhost(environnement.EnvironmentName);

    internal static bool EstLocalhost(string? nomEnvironnement) =>
        string.Equals(nomEnvironnement, Localhost, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Page d'erreur générique exigée (DEB-A16, DEB-Q252) : partout sauf sur le poste. Development désigne un serveur
    /// (DEB-Q248) : la pile d'appels d'une exception n'y est jamais montrée au visiteur.
    /// </summary>
    public static bool ExigePageErreur(this IHostEnvironment environnement) => PageErreurExigee(environnement.EnvironmentName);

    internal static bool PageErreurExigee(string? nomEnvironnement) => !EstLocalhost(nomEnvironnement);
}
