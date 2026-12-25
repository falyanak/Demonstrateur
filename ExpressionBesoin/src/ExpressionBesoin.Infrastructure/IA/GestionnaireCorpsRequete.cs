using Microsoft.Extensions.Logging;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Maillon HTTP de l'adaptateur IA (lot A5b, DEB-A5), coquille sans décision, placé AVANT le maillon du nouvel essai :
/// le corps de la requête part nettoyé par <see cref="CorpsRequete.Nettoyer"/> (DEB-Q113) ; une réponse réussie dont le
/// contenu est vide (<see cref="CorpsRequete.ContenuVide"/>) est journalisée sans son contenu ni celui de la requête
/// (<see cref="CorpsRequete.Diagnostic"/>, DEB-Q430). La réponse lue est mise en mémoire : le client la relit. Un statut
/// d'échec que <see cref="GestionnaireLimiteDebit"/> n'a pas classé (400, 500…) lève ICI (lot JL1, DEB-A32) : rendu au
/// client OpenAI, il deviendrait une exception dont le message cite l'explication du serveur, donc peut-être le texte de
/// l'agent, écrite au journal par la route. Rendu à l'agent inchangé : 503 <c>panne.technique</c>.
/// </summary>
public sealed class GestionnaireCorpsRequete(ILogger journal) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken annulation)
    {
        byte[]? corps = null;
        if (requete.Content is not null)
        {
            corps = CorpsRequete.Nettoyer(await requete.Content.ReadAsByteArrayAsync(annulation).ConfigureAwait(false));
            var type = requete.Content.Headers.ContentType;
            requete.Content = new ByteArrayContent(corps);
            requete.Content.Headers.ContentType = type;
        }

        var reponse = await base.SendAsync(requete, annulation).ConfigureAwait(false);
        if (!reponse.IsSuccessStatusCode)
        {
            var erreur = await reponse.Content.ReadAsStringAsync(annulation).ConfigureAwait(false);
            var statut = reponse.StatusCode;
            reponse.Dispose();
            throw new HttpRequestException($"IA : HTTP {(int)statut} : {ResumeCorps.Erreur(erreur)}", null, statut);
        }

        if (corps is not null)
        {
            var octets = await reponse.Content.ReadAsByteArrayAsync(annulation).ConfigureAwait(false);
            if (CorpsRequete.ContenuVide(octets))
            {
                journal.LogWarning("{Diagnostic}", CorpsRequete.Diagnostic(corps, (int)reponse.StatusCode, octets));
            }
        }

        return reponse;
    }
}
