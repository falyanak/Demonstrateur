using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Web.Api;

/// <summary>Limite et reste d'un axe du quota du jour ; <c>null</c> : illimitée ou inconnue, reste inconnu.</summary>
public sealed record AxeQuotaVue(long? Limite, long? Reste);

/// <summary>
/// Corps de <c>GET api/quota</c> (lot K5, DEB-Q329, DEB-Q330), camelCase, champs toujours présents dans cet ordre :
/// <c>etat</c> (<see cref="Disponible"/>, <see cref="Indisponible"/>, <see cref="SansQuota"/>), <c>requetes</c> et
/// <c>tokens</c> (<c>null</c> hors <see cref="Disponible"/>), <c>alerte</c> (décidée par le serveur, DEB-Q50), <c>modele</c> en dernier (lot HY12, DEB-Q452 : nom exact du profil, <c>null</c> en IA
/// scénarisée ; connu même quand le quota est illisible). Figé à
/// l'octet par <c>quota-reference.json</c>, partagé avec Vitest.
/// </summary>
public sealed record QuotaVue(string Etat, AxeQuotaVue? Requetes, AxeQuotaVue? Tokens, bool Alerte, string? Modele)
{
    public const string Disponible = "ok";

    public const string Indisponible = "indisponible";

    public const string SansQuota = "sansQuota";

    public static QuotaVue De(QuotaDuJour quota, string? modele) =>
        quota.Etat switch
        {
            EtatQuota.Disponible when quota.Reste is { } reste => new(
                Disponible,
                new AxeQuotaVue(reste.LimiteRequetes, reste.ResteRequetes),
                new AxeQuotaVue(reste.LimiteTokens, reste.ResteTokens),
                LimitesAlbert.Alerte(reste),
                modele),
            EtatQuota.SansQuota => new(SansQuota, null, null, false, modele),
            _ => new(Indisponible, null, null, false, modele),
        };
}

/// <summary>
/// Route <c>GET api/quota</c> (lot K5, DEB-Q329) : reste du jour d'Albert pour la page Dialogue, lue au chargement et
/// après chaque tour. Adaptateur mince, identité exigée comme le reste de l'API (lot AC1) ; jamais en panne : une lecture impossible rend
/// l'état « indisponible » (<see cref="QuotaAlbertReel"/>).
/// </summary>
public static class PointsQuota
{
    public const string Route = "/api/quota";

    public static IEndpointRouteBuilder MapQuota(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(Route, async (IQuotaAlbert quota, CancellationToken annulation) =>
            Results.Json(QuotaVue.De(await quota.Lire(annulation), quota.Modele), ContratJson.Options))
            .RequireAuthorization();
        return routes;
    }
}
