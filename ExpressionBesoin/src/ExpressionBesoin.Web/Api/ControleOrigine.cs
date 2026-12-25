using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Web.Api;

/// <summary>
/// Contrôle d'origine des requêtes qui écrivent (lot AC1, DEB-A33, DEB-Q433). L'identité Windows part d'elle-même avec
/// chaque requête du navigateur, y compris celles qu'un AUTRE site lui fait envoyer (falsification de requête, CSRF) :
/// l'exiger ne suffit donc pas, il faut savoir d'où vient la requête. Le navigateur le dit par <c>Sec-Fetch-Site</c>, à
/// défaut par <c>Origin</c>, deux en-têtes qu'une page ne peut pas forger. Décision PURE (<see cref="Admise"/>), appliquée
/// avant l'authentification : une requête étrangère n'ouvre pas même la négociation.
/// </summary>
public static class ControleOrigine
{
    public const string CodeRefusee = "origine.refusee";

    public const string EnTeteSite = "Sec-Fetch-Site";

    public static readonly Refus Refusee = new(CodeRefusee, "Requête venue d'un autre site : refusée.");

    /// <summary>
    /// Une lecture passe toujours : elle n'écrit rien, et le navigateur cache sa réponse à l'autre site. Une écriture passe
    /// si <paramref name="site"/> dit « même origine » ou « aucun site » (adresse tapée) ; sans cet en-tête (navigateur
    /// ancien, HTTP hors du poste), si <paramref name="origine"/> désigne l'<paramref name="hote"/> demandé, port compris ;
    /// sans aucun des deux, elle ne vient pas d'une page : outil ou sonde, admis (l'identité reste exigée). Le schéma n'est
    /// pas comparé : derrière un relais TLS, le site se verrait en <c>http</c>.
    /// </summary>
    public static bool Admise(string methode, string? site, string? origine, string? hote)
    {
        if (HttpMethods.IsGet(methode) || HttpMethods.IsHead(methode) || HttpMethods.IsOptions(methode))
        {
            return true;
        }

        if (!string.IsNullOrEmpty(site))
        {
            return site is "same-origin" or "none";
        }

        return string.IsNullOrEmpty(origine)
            || (Uri.TryCreate(origine, UriKind.Absolute, out var adresse) && string.Equals(adresse.Authority, hote, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Adaptateur mince : lit les en-têtes, applique <see cref="Admise"/> ; refus → 403, rien n'est lu ni écrit.</summary>
    public static IApplicationBuilder UseControleOrigine(this IApplicationBuilder application) =>
        application.Use((contexte, suivant) =>
        {
            var requete = contexte.Request;
            return Admise(requete.Method, requete.Headers[EnTeteSite], requete.Headers.Origin, requete.Host.Value)
                ? suivant(contexte)
                : PointsFiches.Erreur(Refusee).ExecuteAsync(contexte);
        });
}
