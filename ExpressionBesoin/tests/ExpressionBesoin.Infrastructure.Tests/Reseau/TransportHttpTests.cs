using System.Net;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Infrastructure.Reseau;

namespace ExpressionBesoin.Infrastructure.Tests.Reseau;

/// <summary>
/// Transport unique (lot G1, DEB-Q241, DEB-Q242) : réglages du <see cref="SocketsHttpHandler"/> selon le mode du proxy,
/// proxy explicite et ses contournements, fabriques de <see cref="ReglageProxy"/>. Aucun appel réseau.
/// </summary>
public sealed class TransportHttpTests
{
    private static readonly Uri AdresseProxy = new("http://proxy.essai:3128");

    private static readonly Uri Albert = new("https://albert.api.etalab.gouv.fr/v1/chat/completions");

    private static readonly Uri Interne = new("https://intranet.interne.fr/api");

    private static ReglageProxy Explicite(IdentifiantsProxy identifiants) =>
        ReglageProxy.Explicite(AdresseProxy, ListeImmuable<string>.De(new[] { "intranet.interne.fr" }), identifiants);

    [Fact]
    public void Delais_de_la_reserve_de_connexions()
    {
        Assert.Equal(
            (TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(5)),
            (TransportHttp.DelaiConnexion, TransportHttp.InactiviteMax, TransportHttp.DureeDeVieMax));

        foreach (var reglage in new[] { ReglageProxy.Systeme, ReglageProxy.Aucun, Explicite(IdentifiantsProxy.Pool) })
        {
            using var transport = TransportHttp.Creer(reglage);
            Assert.Equal(
                (TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(5)),
                (transport.ConnectTimeout, transport.PooledConnectionIdleTimeout, transport.PooledConnectionLifetime));
        }
    }

    /// <summary>Poste : proxy du système, identifiants Windows de l'utilisateur remis au seul proxy (comme avant G1).</summary>
    [Fact]
    public void Mode_systeme()
    {
        using var transport = TransportHttp.Creer(ReglageProxy.Systeme);

        Assert.Equal((true, (IWebProxy?)null), (transport.UseProxy, transport.Proxy));
        Assert.Same(CredentialCache.DefaultCredentials, transport.DefaultProxyCredentials);
    }

    [Fact]
    public void Mode_aucun_connexion_directe()
    {
        using var transport = TransportHttp.Creer(ReglageProxy.Aucun);

        Assert.Equal((false, (IWebProxy?)null, (ICredentials?)null), (transport.UseProxy, transport.Proxy, transport.DefaultProxyCredentials));
    }

    /// <summary>Serveurs : toute destination par l'adresse fixée, sauf un hôte contourné ; identifiants de l'identité du pool.</summary>
    [Fact]
    public void Mode_explicite_identifiants_du_pool()
    {
        using var transport = TransportHttp.Creer(Explicite(IdentifiantsProxy.Pool));
        var proxy = Assert.IsType<ProxyExplicite>(transport.Proxy);

        Assert.Equal((true, (ICredentials?)null), (transport.UseProxy, transport.DefaultProxyCredentials));
        Assert.Same(CredentialCache.DefaultCredentials, proxy.Credentials);
        Assert.Equal((AdresseProxy, false), (proxy.GetProxy(Albert), proxy.IsBypassed(Albert)));
        Assert.Equal(((Uri?)null, true), (proxy.GetProxy(Interne), proxy.IsBypassed(Interne)));
    }

    [Fact]
    public void Mode_explicite_sans_identifiants()
    {
        using var transport = TransportHttp.Creer(Explicite(IdentifiantsProxy.Aucun));
        var proxy = Assert.IsType<ProxyExplicite>(transport.Proxy);

        Assert.Equal(((ICredentials?)null, (ICredentials?)null), (proxy.Credentials, transport.DefaultProxyCredentials));
    }

    /// <summary><c>IWebProxy.Credentials</c> est modifiable par contrat ; le transport ne le modifie pas.</summary>
    [Fact]
    public void Identifiants_du_proxy_remplacables()
    {
        var proxy = new ProxyExplicite(AdresseProxy, ListeImmuable<string>.Vide, CredentialCache.DefaultCredentials) { Credentials = null };
        Assert.Null(proxy.Credentials);
    }

    [Fact]
    public void Fabriques_du_reglage()
    {
        var explicite = Explicite(IdentifiantsProxy.Aucun);

        Assert.Equal(
            (ModeProxy.Systeme, (Uri?)null, 0, IdentifiantsProxy.Pool),
            (ReglageProxy.Systeme.Mode, ReglageProxy.Systeme.Adresse, ReglageProxy.Systeme.Contournements.Count, ReglageProxy.Systeme.Identifiants));
        Assert.Equal(
            (ModeProxy.Aucun, (Uri?)null, 0, IdentifiantsProxy.Aucun),
            (ReglageProxy.Aucun.Mode, ReglageProxy.Aucun.Adresse, ReglageProxy.Aucun.Contournements.Count, ReglageProxy.Aucun.Identifiants));
        Assert.Equal(
            (ModeProxy.Explicite, (Uri?)AdresseProxy, ListeImmuable<string>.De(new[] { "intranet.interne.fr" }), IdentifiantsProxy.Aucun),
            (explicite.Mode, explicite.Adresse, explicite.Contournements, explicite.Identifiants));
    }
}
