using ExpressionBesoin.Web.Vite;
using Microsoft.Extensions.Primitives;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// En-têtes de sécurité de toute réponse de l'application (lot AC3b, DEB-A36) : politique de contenu (CSP) et
/// <c>nosniff</c>. La politique est une CONSTANTE par environnement (<see cref="Politique"/>, pure), sans nonce ni calcul par
/// requête (DEB-Q442). Pas de HSTS : il vaudrait pour tout le nom d'hôte, donc pour les autres sites (DEB-Q439).
/// </summary>
public static class EnTetesSecurite
{
    public const string PasDeDeduction = "nosniff";

    /// <summary>
    /// Empreinte du seul script en ligne, <c>theme-initial</c> de <c>_Layout.cshtml</c>, fins de ligne en LF comme le
    /// navigateur les lit. À changer avec le script : <c>EnTetesSecuriteTests</c> échoue alors et donne la nouvelle valeur.
    /// </summary>
    public const string EmpreinteTheme = "sha256-tZM76Dh8pByFCLBNUzgqgpcL68+7od4Gan7Aglvme+A=";

    /// <summary>Canal de rechargement à chaud de Vite, même hôte et même port que son serveur.</summary>
    private const string CanalVite = "ws://localhost:5173";

    /// <summary>
    /// Politique PURE. Serveur : rien que le site, plus les images <c>data:</c> (icône vide, dessins de Bootstrap) ; aucun
    /// cadre ne peut contenir une page. Poste (<paramref name="localhost"/>, DEB-Q443) : la même, élargie au serveur de Vite et
    /// aux styles en ligne qu'il pose ; jamais émise ailleurs.
    /// </summary>
    public static string Politique(bool localhost)
    {
        var (source, canal, styles) = localhost
            ? (" " + ViteTags.ServeurDeveloppement, " " + CanalVite, " 'unsafe-inline'")
            : ("", "", "");
        return string.Join("; ",
            "default-src 'none'",
            $"script-src 'self' '{EmpreinteTheme}'{source}",
            $"style-src 'self'{styles}{source}",
            $"img-src 'self' data:{source}",
            $"font-src 'self'{source}",
            $"connect-src 'self'{source}{canal}",
            "form-action 'self'",
            "base-uri 'none'",
            "frame-ancestors 'none'");
    }

    /// <summary>
    /// Adaptateur mince. À placer juste APRÈS la page d'erreur : elle efface les en-têtes déjà posés, puis rejoue la suite
    /// de la chaîne, qui les pose de nouveau.
    /// </summary>
    public static IApplicationBuilder UseEnTetesSecurite(this IApplicationBuilder application, bool localhost)
    {
        var politique = new StringValues(Politique(localhost));
        var pasDeDeduction = new StringValues(PasDeDeduction);
        return application.Use((contexte, suivant) =>
        {
            var enTetes = contexte.Response.Headers;
            enTetes.ContentSecurityPolicy = politique;
            enTetes.XContentTypeOptions = pasDeDeduction;
            return suivant(contexte);
        });
    }
}
