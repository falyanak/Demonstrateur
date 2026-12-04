using System.Net;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Infrastructure.Reseau;

/// <summary>
/// Proxy explicite du transport (lot G1, DEB-Q241) : une adresse pour toute destination, sauf les hôtes contournés
/// (<see cref="Contournement.Contourne"/>, pur), joints directement. Coquille sans décision.
/// </summary>
internal sealed class ProxyExplicite(Uri adresse, ListeImmuable<string> contournements, ICredentials? identifiants) : IWebProxy
{
    public ICredentials? Credentials { get; set; } = identifiants;

    public Uri? GetProxy(Uri destination) => IsBypassed(destination) ? null : adresse;

    public bool IsBypassed(Uri host) => Contournement.Contourne(host.IdnHost, contournements);
}
