using ExpressionBesoin.Application.Fiches;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Adaptateur d'<see cref="IAssistantIA"/> vers l'IA réelle (lot A1, DEB-D5, DEB-Q83 à DEB-Q88) : un agent Microsoft
/// Agent Framework (<see cref="ChatClientAgent"/>, sans outils ni session) sur l'<see cref="IChatClient"/> OpenAI de
/// Microsoft.Extensions.AI, pointé sur l'API compatible OpenAI du profil courant (Albert API ; Claude par la couche
/// compatible d'Anthropic : lot A6, DEB-Q105, DEB-Q106). Coquille sans décision : le prompt est <see cref="PromptFiche"/>, le
/// nouvel essai <see cref="GestionnaireLimiteDebit"/>, le corps nettoyé par <see cref="GestionnaireCorpsRequete"/> (A5b) ;
/// le texte rendu est relu par <c>ReponseIA.Lire</c>. Une panne (réseau, délai, statut d'échec, deux réponses vides de
/// suite : DEB-A5, DEB-Q112) lève une exception : 503 (DEB-Q22). Lot U3 : un second agent porte les consignes d'un
/// incident (<see cref="PromptFiche.ConsignesIncident"/>) ; le contexte du tour choisit l'agent et le schéma, sans décision
/// ici (<see cref="ContexteTour.Incident"/> posé par l'Application).
/// </summary>
public sealed class AssistantIAAlbert : IAssistantIA, IDisposable
{
    public const string NomAgent = "AssistantFicheBesoin";

    /// <summary>Clé des options lue par Microsoft.Extensions.AI.OpenAI : schéma de réponse strict (DEB-Q85).</summary>
    public const string CleStrict = "strict";

    /// <summary>Appels au plus pour un tour : une réponse vide est redemandée UNE fois, puis c'est une panne (DEB-Q112).</summary>
    public const int AppelsParTour = 2;

    public const string MessageReponsesVides =
        "L'IA a rendu une réponse vide à chaque essai (DEB-A5) : panne technique, détail dans le journal du site.";

    private readonly HttpClient _http;

    private readonly ChatClientAgent _agent;

    private readonly ChatClientAgent _agentIncident;

    private readonly OptionsIA _options;

    private AssistantIAAlbert(HttpClient http, ChatClientAgent agent, ChatClientAgent agentIncident, OptionsIA options)
    {
        _http = http;
        _agent = agent;
        _agentIncident = agentIncident;
        _options = options;
    }

    /// <summary>Modèle du profil, tel que configuré (lot HY13) : celui de la requête, jamais celui que la réponse annonce.</summary>
    public string? Modele => _options.Modele;

    /// <summary>
    /// Assemblage sur <paramref name="transport"/>, le transport unique du site (lot G1, DEB-Q242 : proxy réglé par
    /// environnement, identifiants Windows remis au seul proxy) ou un faux réseau (tests) ; jamais libéré par l'adaptateur.
    /// <paramref name="attendre"/> remplace l'attente du nouvel essai (tests). Les nouvels essais du client OpenAI sont
    /// désactivés : un seul, décidé par <see cref="LimiteDebit"/>. <paramref name="journal"/> reçoit le diagnostic d'une
    /// réponse vide (DEB-Q430) ; à défaut, rien n'est écrit. Chaîne HTTP : <see cref="ClientCompatibleOpenAI"/> (lot T3).
    /// </summary>
    public static AssistantIAAlbert Creer(
        OptionsIA options,
        HttpMessageHandler transport,
        Func<TimeSpan, CancellationToken, Task>? attendre = null,
        ILogger? journal = null)
    {
        var (http, chat) = ClientCompatibleOpenAI.Creer(options, transport, attendre, journal);
        var agent = new ChatClientAgent(chat, PromptFiche.Consignes, NomAgent);
        var agentIncident = new ChatClientAgent(chat, PromptFiche.ConsignesIncident, NomAgent);
        return new AssistantIAAlbert(http, agent, agentIncident, options);
    }

    /// <summary>
    /// Texte brut de l'IA ; une réponse vide (contenu absent ou blanc, DEB-A5) est redemandée, au plus
    /// <see cref="AppelsParTour"/> appels, puis lève : panne, 503 (DEB-Q112), jamais un refus « JSON invalide ».
    /// </summary>
    public async ValueTask<string> Repondre(ContexteTour contexte, CancellationToken annulation)
    {
        var incident = contexte.Incident is not null;
        var agent = incident ? _agentIncident : _agent;
        for (var appel = 1; appel <= AppelsParTour; appel++)
        {
            // Messages et options neufs à chaque appel : le nouvel essai envoie la même requête.
            List<ChatMessage> messages = [.. PromptFiche.Messages(contexte).Select(Convertir)];
            var reponse = await agent.RunAsync(messages, null, new ChatClientAgentRunOptions(OptionsTour(_options, incident)), annulation)
                .ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(reponse.Text))
            {
                return reponse.Text;
            }
        }

        throw new InvalidOperationException(MessageReponsesVides);
    }

    /// <summary>
    /// Options d'un tour, neuves à chaque appel : température et plafond de jetons du profil (absents de la requête quand ils
    /// sont <c>null</c>, DEB-Q105, DEB-Q128), réponse contrainte par le schéma, strict.
    /// </summary>
    internal static ChatOptions OptionsTour(OptionsIA options) => OptionsTour(options, false);

    /// <summary>Comme <see cref="OptionsTour(OptionsIA)"/>, le schéma d'un incident pour <paramref name="incident"/> (lot U3).</summary>
    internal static ChatOptions OptionsTour(OptionsIA options, bool incident) =>
        new()
        {
            Temperature = options.Temperature,
            MaxOutputTokens = options.JetonsMax,
            ResponseFormat = incident
                ? ChatResponseFormat.ForJsonSchema(PromptFiche.SchemaIncident, PromptFiche.NomSchemaIncident)
                : ChatResponseFormat.ForJsonSchema(PromptFiche.Schema, PromptFiche.NomSchema),
            AdditionalProperties = new() { [CleStrict] = true },
        };

    public void Dispose() => _http.Dispose();

    private static ChatMessage Convertir(MessageIA message) =>
        new(message.Role == RoleMessage.Agent ? ChatRole.User : ChatRole.Assistant, message.Texte);
}
