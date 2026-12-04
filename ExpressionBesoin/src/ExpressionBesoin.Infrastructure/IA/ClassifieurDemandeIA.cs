using ExpressionBesoin.Application.Fiches;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Adaptateur d'<see cref="IClassifieurDemande"/> vers l'IA réelle du profil courant (lot T3, DEB-Q195, DEB-Q207,
/// DEB-Q208) : un appel par <see cref="IChatClient"/> (sans agent : un seul échange, sans historique), sur la chaîne HTTP
/// commune (<see cref="ClientCompatibleOpenAI"/>), avec la requête mesurée par la sonde de classement : consignes en message
/// système, demande en message de l'agent, schéma strict (<see cref="PromptTriage"/>), température et plafond de jetons du
/// profil (Albert : 0,1, sans plafond, comme la sonde). Délai propre, <see cref="Delai"/> : le premier tour attend le
/// classement avant l'IA principale. Un seul appel : réponse vide, statut d'échec, délai dépassé → exception, que
/// <see cref="ServiceFiches"/> rattrape (mode dégradé, DEB-Q199, DEB-Q205) ; la panne est d'abord écrite au journal en
/// avertissement, sans quoi le mode dégradé passerait inaperçu. Coquille sans décision : le texte est relu par
/// <c>Triage.Lire</c>.
/// </summary>
public sealed class ClassifieurDemandeIA : IClassifieurDemande, IDisposable
{
    /// <summary>
    /// Délai d'un appel de classement, nouvel essai sur 429 compris (DEB-Q208) : 30 s depuis le lot K2 (DEB-Q233), environ
    /// 1,5 fois le maximum mesuré par K1 (20,6 s sur 468 appels, plan-v2 §7.4).
    /// </summary>
    public static readonly TimeSpan Delai = TimeSpan.FromSeconds(30);

    public const string MessageReponseVide = "Le classement de la demande a rendu une réponse vide.";

    public const string MessagePanne = "Classement de la demande en panne (DEB-Q205) : tour en mode dégradé, rubriques obligatoires du catalogue.";

    private readonly HttpClient _http;

    private readonly IChatClient _chat;

    private readonly OptionsIA _options;

    private readonly string _consignes;

    private readonly ILogger _journal;

    private ClassifieurDemandeIA(HttpClient http, IChatClient chat, OptionsIA options, string consignes, ILogger journal)
    {
        _http = http;
        _chat = chat;
        _options = options;
        _consignes = consignes;
        _journal = journal;
    }

    /// <summary>
    /// Assemblage sur le point, le modèle, la clé, la température et le plafond de jetons de <paramref name="profil"/>, avec
    /// le délai <see cref="Delai"/>. <paramref name="consignes"/> : texte embarqué des consignes mesurées
    /// (<c>RessourcesTriage</c>). <paramref name="transport"/> (partagé, jamais libéré), <paramref name="attendre"/> : comme
    /// <see cref="AssistantIAAlbert.Creer"/> ; <paramref name="journal"/> : avertissement d'une panne et diagnostic
    /// d'une réponse vide ; à défaut, rien n'est écrit.
    /// </summary>
    public static ClassifieurDemandeIA Creer(
        OptionsIA profil,
        string consignes,
        HttpMessageHandler transport,
        Func<TimeSpan, CancellationToken, Task>? attendre = null,
        ILogger? journal = null)
    {
        var options = new OptionsIA(profil.Point, profil.Modele, profil.Cle)
        {
            Delai = Delai,
            Temperature = profil.Temperature,
            JetonsMax = profil.JetonsMax,
        };
        var ecrivain = journal ?? NullLogger.Instance;
        var (http, chat) = ClientCompatibleOpenAI.Creer(options, transport, attendre, ecrivain);
        return new ClassifieurDemandeIA(http, chat, options, consignes, ecrivain);
    }

    /// <summary>Texte brut du classement ; panne → avertissement au journal, puis exception (jamais un refus).</summary>
    public async ValueTask<string> Classer(string demande, CancellationToken annulation)
    {
        try
        {
            List<ChatMessage> messages = [new(ChatRole.System, _consignes), new(ChatRole.User, demande)];
            var reponse = await _chat.GetResponseAsync(messages, OptionsClassement(_options), annulation).ConfigureAwait(false);
            return string.IsNullOrWhiteSpace(reponse.Text) ? throw new InvalidOperationException(MessageReponseVide) : reponse.Text;
        }
        catch (Exception exception) when (EstPanne(exception, annulation))
        {
            _journal.LogWarning(exception, "{Message}", MessagePanne);
            throw;
        }
    }

    /// <summary>
    /// Options d'un appel, neuves à chaque appel : température et plafond de jetons du profil (absents de la requête quand
    /// ils sont <c>null</c>), réponse contrainte par <see cref="PromptTriage.Schema"/>, strict.
    /// </summary>
    internal static ChatOptions OptionsClassement(OptionsIA options) =>
        new()
        {
            Temperature = options.Temperature,
            MaxOutputTokens = options.JetonsMax,
            ResponseFormat = ChatResponseFormat.ForJsonSchema(PromptTriage.Schema, PromptTriage.NomSchema),
            AdditionalProperties = new() { [AssistantIAAlbert.CleStrict] = true },
        };

    /// <summary>
    /// Une exception est une panne du classement, sauf l'annulation de la requête elle-même (l'agent a quitté la page) :
    /// même règle que <see cref="ServiceFiches"/> (DEB-Q205). Un délai dépassé (annulation par le client HTTP) en est une.
    /// </summary>
    internal static bool EstPanne(Exception exception, CancellationToken annulation) =>
        exception is not OperationCanceledException || !annulation.IsCancellationRequested;

    public void Dispose() => _http.Dispose();
}
