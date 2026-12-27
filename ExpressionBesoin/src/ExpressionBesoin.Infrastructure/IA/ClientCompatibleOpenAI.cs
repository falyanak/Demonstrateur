using System.ClientModel;
using System.ClientModel.Primitives;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OpenAI;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Chaîne HTTP d'une API compatible OpenAI, commune à l'assistant (<see cref="AssistantIAAlbert"/>) et au classifieur de
/// la demande (<see cref="ClassifieurDemandeIA"/>, lot T3, DEB-Q208), extraite d'<see cref="AssistantIAAlbert.Creer"/>
/// sans changement : corps nettoyé (<see cref="GestionnaireCorpsRequete"/>, A5b), nouvel essai sur 429
/// (<see cref="GestionnaireLimiteDebit"/>, DEB-Q87), nouvels essais du client OpenAI désactivés, délai du profil, sur le
/// transport UNIQUE du site (lot G1, DEB-Q242 : <c>Reseau.TransportHttp</c>, proxy réglé par environnement), que le client
/// ne libère jamais. Coquille sans décision. Le client HTTP est SEUL maître du délai (DEB-A40) : lui seul marque un délai
/// dépassé d'une <see cref="TimeoutException"/>, que <see cref="LimiteDebit"/> classe en panne de réseau ; il couvre aussi la
/// lecture du corps, faite dans <see cref="GestionnaireCorpsRequete"/>.
/// </summary>
internal static class ClientCompatibleOpenAI
{
    /// <summary>
    /// Assemblage sur <paramref name="transport"/>, partagé (lot G1, DEB-Q242 ; un faux réseau dans les tests) : le client
    /// HTTP rendu ne le libère pas. <paramref name="attendre"/> remplace l'attente du nouvel essai (tests) ;
    /// <paramref name="journal"/> reçoit le diagnostic d'une réponse vide (DEB-Q430), à défaut rien n'est écrit. Rend le
    /// client HTTP (à libérer par l'adaptateur) et le client de conversation du modèle.
    /// </summary>
    public static (HttpClient Http, IChatClient Chat) Creer(
        OptionsIA options,
        HttpMessageHandler transport,
        Func<TimeSpan, CancellationToken, Task>? attendre,
        ILogger? journal)
    {
        var maillon = new GestionnaireCorpsRequete(journal ?? NullLogger.Instance)
        {
            InnerHandler = new GestionnaireLimiteDebit(attendre ?? Attendre)
            {
                InnerHandler = transport,
            },
        };
        // disposeHandler: false : libérer un maillon libère son InnerHandler, donc le transport partagé (DEB-Q242).
        var http = new HttpClient(maillon, disposeHandler: false) { Timeout = options.Delai };
        var client = new OpenAIClient(
            new ApiKeyCredential(options.Cle),
            new OpenAIClientOptions
            {
                Endpoint = options.Point,
                Transport = new HttpClientPipelineTransport(http),
                RetryPolicy = new ClientRetryPolicy(0),
                // Un délai ici, armé avant celui du client HTTP, lèverait le premier, sans TimeoutException (DEB-A40).
                NetworkTimeout = Timeout.InfiniteTimeSpan,
            });
        return (http, client.GetChatClient(options.Modele).AsIChatClient());
    }

    private static Task Attendre(TimeSpan attente, CancellationToken annulation) => Task.Delay(attente, annulation);
}
