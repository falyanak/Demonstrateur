using System.Collections.Concurrent;
using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// IA réelle (profil d'essai) sur un faux Albert à la place du transport unique (lot K5) : chaque requête sortante reçoit
/// la réponse de <c>repondre</c> (qui peut lever, comme un réseau en panne) ; les chemins demandés sont gardés. Une usine
/// par scénario : l'horloge des tests est fixe, la source du quota garde sa première lecture.
/// </summary>
public sealed class UsineAlbertSimulee(Func<HttpRequestMessage, HttpResponseMessage> repondre) : UsineWeb
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _repondre = repondre;

    public ConcurrentQueue<string> Chemins { get; } = new();

    protected override string ProfilIA => ProfilEssai;

    /// <summary>Fausse clé construite par concaténation : une archive ne la masque pas (règles §13).</summary>
    protected override string CleIA => "cle-" + "essai";

    protected override void Remplacer(IServiceCollection services) => services.AddSingleton<HttpMessageHandler>(new Transport(this));

    /// <summary>Réponse JSON d'Albert, <c>Date</c> à l'heure fixe des tests, en-têtes ajoutés.</summary>
    public static HttpResponseMessage Reponse(HttpStatusCode statut, string corps, TimeSpan? reessayerApres = null, params (string Nom, string Valeur)[] enTetes)
    {
        var reponse = new HttpResponseMessage(statut) { Content = new StringContent(corps, Encoding.UTF8, "application/json") };
        reponse.Headers.Date = Maintenant;
        if (reessayerApres is { } attente)
        {
            reponse.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(attente);
        }

        foreach (var (nom, valeur) in enTetes)
        {
            reponse.Headers.TryAddWithoutValidation(nom, valeur);
        }

        return reponse;
    }

    private sealed class Transport(UsineAlbertSimulee usine) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken annulation)
        {
            usine.Chemins.Enqueue(requete.RequestUri!.AbsolutePath);
            return Task.FromResult(usine._repondre(requete));
        }
    }
}
