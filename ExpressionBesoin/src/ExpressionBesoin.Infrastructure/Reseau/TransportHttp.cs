using System.Net;

namespace ExpressionBesoin.Infrastructure.Reseau;

/// <summary>
/// Transport HTTP UNIQUE des appels sortants (lot G1, DEB-Q242) : un <see cref="SocketsHttpHandler"/> composé une fois au
/// Web (singleton) et partagé par l'assistant, le classifieur et la dictée, donc une seule réserve de connexions vers
/// Albert : une poignée de main TLS et une négociation avec le proxy par connexion réutilisée, au lieu de trois réserves.
/// Aucun client ne le libère (<c>HttpClient</c> créé sans <c>disposeHandler</c>) ; le conteneur le libère à l'arrêt.
/// Coquille sans décision : le réglage vient de la lecture pure de la configuration.
/// </summary>
public static class TransportHttp
{
    /// <summary>
    /// Délai d'établissement d'une connexion, proxy et tunnel compris : un proxy ou un réseau muet rend la panne en 10 s,
    /// au lieu du délai de l'appel (30 s pour le classement, 60 s pour l'assistant).
    /// </summary>
    public static readonly TimeSpan DelaiConnexion = TimeSpan.FromSeconds(10);

    /// <summary>Connexion inactive fermée au bout de 2 min.</summary>
    public static readonly TimeSpan InactiviteMax = TimeSpan.FromMinutes(2);

    /// <summary>Connexion renouvelée au bout de 5 min (changement d'adresse DNS pris en compte), comme avant G1.</summary>
    public static readonly TimeSpan DureeDeVieMax = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Transport selon <paramref name="reglage"/> : <see cref="ModeProxy.Systeme"/> → proxy du système ;
    /// <see cref="ModeProxy.Aucun"/> → connexion directe ; <see cref="ModeProxy.Explicite"/> → <see cref="ProxyExplicite"/>.
    /// Identifiants <see cref="IdentifiantsProxy.Pool"/> → identifiants Windows de l'identité courante, remis au seul proxy.
    /// </summary>
    public static SocketsHttpHandler Creer(ReglageProxy reglage)
    {
        var identifiants = reglage.Identifiants == IdentifiantsProxy.Pool ? CredentialCache.DefaultCredentials : null;
        return new SocketsHttpHandler
        {
            ConnectTimeout = DelaiConnexion,
            PooledConnectionIdleTimeout = InactiviteMax,
            PooledConnectionLifetime = DureeDeVieMax,
            UseProxy = reglage.Mode != ModeProxy.Aucun,
            Proxy = reglage.Adresse is { } adresse ? new ProxyExplicite(adresse, reglage.Contournements, identifiants) : null,
            DefaultProxyCredentials = reglage.Mode == ModeProxy.Systeme ? identifiants : null,
        };
    }
}
