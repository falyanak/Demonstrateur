using System.Net;
using ExpressionBesoin.Infrastructure.IA;
using Microsoft.Extensions.AI;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Délai dépassé face à une IA muette (DEB-A40, panne d'Albert du 27/12/2026), sur la VRAIE chaîne du client OpenAI, commune
/// à l'assistant et au classifieur : l'exception réelle, jamais fabriquée par le test, est classée en panne de réseau.
/// Chaque attente est bornée par <see cref="Borne"/> : un délai qui ne joue plus fait échouer le test, sans le bloquer.
/// </summary>
public sealed class DelaiDepasseTests
{
    private static readonly TimeSpan Borne = TimeSpan.FromSeconds(20);

    private static CancellationToken Annulation => TestContext.Current.CancellationToken;

    private static async Task<Exception> Echouer(HttpMessageHandler transport, TimeSpan delai, CancellationToken annulation)
    {
        var options = new OptionsIA(new Uri("https://albert.test/v1"), "modele-essai", "cle-" + "essai") { Delai = delai };
        var (http, chat) = ClientCompatibleOpenAI.Creer(options, transport, null, null);
        using (http)
        using (chat)
        {
            return await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => chat.GetResponseAsync([new ChatMessage(ChatRole.User, "Bonjour")], null, annulation).WaitAsync(Borne, Annulation));
        }
    }

    [Fact]
    public async Task Aucune_reponse_panne_de_reseau()
    {
        using var transport = new TransportMuet(null);
        Assert.Same(EchecAlbert.Reseau, LimiteDebit.Classer(await Echouer(transport, TimeSpan.FromMilliseconds(200), Annulation)));
    }

    [Fact]
    public async Task Corps_jamais_termine_panne_de_reseau()
    {
        using var transport = new TransportMuet(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new CorpsMuet() });
        Assert.Same(EchecAlbert.Reseau, LimiteDebit.Classer(await Echouer(transport, TimeSpan.FromMilliseconds(200), Annulation)));
    }

    /// <summary>L'agent a quitté la page : annulation, jamais une panne de réseau.</summary>
    [Fact]
    public async Task Annulation_de_l_agent_non_classee()
    {
        using var transport = new TransportMuet(null);
        using var agent = CancellationTokenSource.CreateLinkedTokenSource(Annulation);
        agent.CancelAfter(TimeSpan.FromMilliseconds(200));
        Assert.Null(LimiteDebit.Classer(await Echouer(transport, Borne * 2, agent.Token)));
    }

    /// <summary>Réseau muet : aucune réponse avant l'annulation, ou celle de <c>reponse</c> aussitôt.</summary>
    private sealed class TransportMuet(Func<HttpResponseMessage>? reponse) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken annulation)
        {
            if (reponse is null)
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, annulation);
            }

            return reponse!();
        }
    }

    /// <summary>Corps dont aucun octet n'arrive avant l'annulation.</summary>
    private sealed class CorpsMuet : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream flux, TransportContext? contexte) =>
            SerializeToStreamAsync(flux, contexte, CancellationToken.None);

        protected override Task SerializeToStreamAsync(Stream flux, TransportContext? contexte, CancellationToken annulation) =>
            Task.Delay(Timeout.InfiniteTimeSpan, annulation);

        protected override bool TryComputeLength(out long longueur)
        {
            longueur = 0;
            return false;
        }
    }
}
