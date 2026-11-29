using System.ClientModel;
using System.ClientModel.Primitives;
using System.Net;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OpenAI;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Chaîne HTTP d'une API compatible OpenAI, commune à l'assistant (<see cref="AssistantIAAlbert"/>) et au classifieur de
/// la demande (<see cref="ClassifieurDemandeIA"/>, lot T3, DEB-Q208), extraite d'<see cref="AssistantIAAlbert.Creer"/>
/// sans changement : corps nettoyé (<see cref="GestionnaireCorpsRequete"/>, A5b), nouvel essai sur 429
/// (<see cref="GestionnaireLimiteDebit"/>, DEB-Q87), proxy du système auquel seul sont remis les identifiants Windows,
/// nouvels essais du client OpenAI désactivés, délai du profil. Coquille sans décision.
/// </summary>
internal static class ClientCompatibleOpenAI
{
    /// <summary>
    /// Assemblage. <paramref name="transport"/> remplace le réseau (tests) ; <paramref name="attendre"/> remplace l'attente
    /// du nouvel essai (tests) ; <paramref name="journal"/> reçoit le diagnostic d'une réponse vide (DEB-Q114), à défaut
    /// rien n'est écrit. Rend le client HTTP (à libérer par l'adaptateur) et le client de conversation du modèle.
    /// </summary>
    public static (HttpClient Http, IChatClient Chat) Creer(
        OptionsIA options,
        HttpMessageHandler? transport,
        Func<TimeSpan, CancellationToken, Task>? attendre,
        ILogger? journal)
    {
        var maillon = new GestionnaireCorpsRequete(journal ?? NullLogger.Instance)
        {
            InnerHandler = new GestionnaireLimiteDebit(attendre ?? Attendre)
            {
                InnerHandler = transport ?? new SocketsHttpHandler
                {
                    DefaultProxyCredentials = CredentialCache.DefaultCredentials,
                    PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                },
            },
        };
        var http = new HttpClient(maillon) { Timeout = options.Delai };
        var client = new OpenAIClient(
            new ApiKeyCredential(options.Cle),
            new OpenAIClientOptions
            {
                Endpoint = options.Point,
                Transport = new HttpClientPipelineTransport(http),
                RetryPolicy = new ClientRetryPolicy(0),
                NetworkTimeout = options.Delai,
            });
        return (http, client.GetChatClient(options.Modele).AsIChatClient());
    }

    private static Task Attendre(TimeSpan attente, CancellationToken annulation) => Task.Delay(attente, annulation);
}
