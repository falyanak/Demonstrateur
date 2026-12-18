using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// Composition de la source du quota d'Albert (lot K5, DEB-Q329), sans décision : profil courant compatible OpenAI →
/// <see cref="QuotaAlbertReel"/> (point, clé et modèle du profil, transport UNIQUE du site, horloge du site) ; IA
/// scénarisée → <see cref="QuotaAlbertAbsent"/>. Lu à la résolution, sur la configuration finale (celle des tests
/// comprise) ; la configuration de l'IA est déjà vérifiée au démarrage (<see cref="CompositionFiches.Initialiser"/>).
/// </summary>
public static class CompositionQuota
{
    public static IServiceCollection AjouterQuota(this IServiceCollection services) =>
        services.AddSingleton(fournisseur => Creer(
            fournisseur.GetRequiredService<IConfiguration>(),
            fournisseur.GetRequiredService<HttpMessageHandler>(),
            fournisseur.GetRequiredService<TimeProvider>(),
            fournisseur.GetRequiredService<ILogger<QuotaAlbertReel>>()));

    public static IQuotaAlbert Creer(IConfiguration configuration, HttpMessageHandler transport, TimeProvider horloge, ILogger journal) =>
        CompositionIA.Lire(cle => configuration[cle]) is { } options
            ? (IQuotaAlbert)QuotaAlbertReel.Creer(options, transport, horloge, journal)
            : new QuotaAlbertAbsent();
}
