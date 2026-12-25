namespace ExpressionBesoin.Web.Sante;

/// <summary>
/// Adaptateur mince : lit l'horloge et les deux singletons, délègue à <see cref="DiagnosticSante"/>. Seule route ANONYME de
/// l'API (lot AC1) : elle sert au contrôle de livraison et ne rend aucune donnée de fiche.
/// </summary>
public static class PointsSante
{
    public const string Route = "/api/sante";

    public static IEndpointRouteBuilder MapSante(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(Route, (TimeProvider horloge, Demarrage demarrage, VersionApplication version) =>
            DiagnosticSante.Decrire(version.Valeur, demarrage.Instant, horloge.GetUtcNow()))
            .AllowAnonymous();
        return routes;
    }
}
