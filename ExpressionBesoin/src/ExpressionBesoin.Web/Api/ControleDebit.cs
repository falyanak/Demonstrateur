using System.Globalization;
using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Infrastructure.Acces;

namespace ExpressionBesoin.Web.Api;

/// <summary>
/// Limite de débit des routes qui appellent Albert (lot AC3, DEB-A33, DEB-Q436) : adaptateur mince, un passage compté par
/// requête de la personne authentifiée AVANT le cas d'usage ; au-delà, 429 <c>debit.depasse</c>, <c>Retry-After</c> en
/// secondes, l'IA n'est pas appelée. Toute requête admise compte, même refusée ensuite par le cas d'usage.
/// </summary>
public static class ControleDebit
{
    /// <summary>Marque des routes limitées, lue par leur garde mécanique (<c>DebitApiTests</c>).</summary>
    public sealed record RouteLimitee(UsageDebit Usage);

    public static RouteHandlerBuilder LimiterDebit(this RouteHandlerBuilder route, UsageDebit usage) =>
        route.WithMetadata(new RouteLimitee(usage)).AddEndpointFilter((contexte, suivant) =>
        {
            var http = contexte.HttpContext;
            if (http.RequestServices.GetRequiredService<CompteurDebit>().Passer(usage, PointsFiches.PersonneDe(http.User)) is not { } depassement)
            {
                return suivant(contexte);
            }

            http.Response.Headers.RetryAfter = DecisionsDebit.Secondes(depassement.Attente).ToString(CultureInfo.InvariantCulture);
            return ValueTask.FromResult<object?>(PointsFiches.Erreur(DecisionsDebit.Refuser(depassement)));
        });
}
