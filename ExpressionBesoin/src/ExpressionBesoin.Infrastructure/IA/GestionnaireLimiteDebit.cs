using System.Net;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Maillon HTTP des adaptateurs d'Albert (DEB-Q87, DEB-Q327, DEB-Q331), coquille sans décision : un échec est classé par
/// <see cref="LimiteDebit.Classer(HttpStatusCode, string, TimeSpan?, QuotaLu)"/> (statut, corps, <c>Retry-After</c>,
/// en-têtes <c>x-ratelimit-*</c> lus par <see cref="EnTetesQuota"/>) ; au plus UN nouvel essai, décidé par
/// <see cref="LimiteDebit.NouvelEssai"/>, sur une copie de la requête (contenu lu une fois, en octets) ; un échec classé
/// qui demeure lève une <see cref="PanneAlbert"/>, comme une exception réseau (407 du tunnel compris). Une réponse au
/// statut non classé (succès, 500…) passe telle quelle : le client lève alors comme avant, rendu 503
/// <c>panne.technique</c> (DEB-Q22). <paramref name="attendre"/> est injecté : les tests n'attendent pas réellement.
/// </summary>
public sealed class GestionnaireLimiteDebit(Func<TimeSpan, CancellationToken, Task> attendre) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken annulation)
    {
        var octets = requete.Content is null ? null : await requete.Content.ReadAsByteArrayAsync(annulation).ConfigureAwait(false);
        var reponse = await Envoyer(Copie(requete, octets), annulation).ConfigureAwait(false);
        var (echec, corps) = await Classer(reponse, annulation).ConfigureAwait(false);
        if (echec is null)
        {
            return reponse;
        }

        if (LimiteDebit.NouvelEssai(echec) is not { } attente)
        {
            throw Panne(reponse, echec, corps);
        }

        reponse.Dispose();
        await attendre(attente, annulation).ConfigureAwait(false);
        reponse = await Envoyer(Copie(requete, octets), annulation).ConfigureAwait(false);
        (echec, corps) = await Classer(reponse, annulation).ConfigureAwait(false);
        return echec is null ? reponse : throw Panne(reponse, echec, corps);
    }

    /// <summary>Envoi ; une exception réseau (DNS, connexion, tunnel du proxy refusé en 407) devient une panne typée.</summary>
    private async Task<HttpResponseMessage> Envoyer(HttpRequestMessage requete, CancellationToken annulation)
    {
        try
        {
            return await base.SendAsync(requete, annulation).ConfigureAwait(false);
        }
        catch (HttpRequestException exception)
        {
            throw new PanneAlbert(EchecAlbert.Reseau, "Albert injoignable (réseau ou proxy) : " + exception.Message, exception);
        }
    }

    /// <summary>
    /// Échec classé de la réponse et son corps ; succès : rien n'est lu. Le corps lu est mis en mémoire : le client le
    /// relit si la réponse lui est rendue.
    /// </summary>
    private static async Task<(EchecAlbert? Echec, string Corps)> Classer(HttpResponseMessage reponse, CancellationToken annulation)
    {
        if (reponse.IsSuccessStatusCode)
        {
            return (null, "");
        }

        var corps = await reponse.Content.ReadAsStringAsync(annulation).ConfigureAwait(false);
        var quota = EnTetesQuota.Lire(nom => EnTete(reponse, nom), reponse.Headers.Date);
        return (LimiteDebit.Classer(reponse.StatusCode, corps, reponse.Headers.RetryAfter?.Delta, quota), corps);
    }

    private static string? EnTete(HttpResponseMessage reponse, string nom) =>
        reponse.Headers.TryGetValues(nom, out var valeurs) ? valeurs.FirstOrDefault() : null;

    /// <summary>
    /// Panne levée, réponse libérée ; message pour le journal : classe, statut, résumé du corps, jamais cité (lot JL1,
    /// DEB-Q430 : <see cref="ResumeCorps.Erreur"/>).
    /// </summary>
    private static PanneAlbert Panne(HttpResponseMessage reponse, EchecAlbert echec, string corps)
    {
        var statut = (int)reponse.StatusCode;
        reponse.Dispose();
        return new PanneAlbert(echec, $"Albert : {echec.Classe} (HTTP {statut}) : {ResumeCorps.Erreur(corps)}");
    }

    /// <summary>Requête neuve : méthode, adresse, version, en-têtes ; contenu recréé depuis ses octets, en-têtes compris.</summary>
    internal static HttpRequestMessage Copie(HttpRequestMessage source, byte[]? octets)
    {
        var copie = new HttpRequestMessage(source.Method, source.RequestUri)
        {
            Version = source.Version,
            VersionPolicy = source.VersionPolicy,
        };
        foreach (var (nom, valeurs) in source.Headers)
        {
            copie.Headers.TryAddWithoutValidation(nom, valeurs);
        }

        if (octets is not null)
        {
            var contenu = new ByteArrayContent(octets);
            foreach (var (nom, valeurs) in source.Content!.Headers)
            {
                contenu.Headers.TryAddWithoutValidation(nom, valeurs);
            }

            copie.Content = contenu;
        }

        return copie;
    }
}
