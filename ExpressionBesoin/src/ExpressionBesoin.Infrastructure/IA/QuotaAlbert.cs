using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>Source du quota du jour rendu par <c>GET api/quota</c> (DEB-Q329) ; jamais une exception, sauf l'annulation.</summary>
public interface IQuotaAlbert
{
    /// <summary>Modèle du profil courant, nom exact de la configuration (lot HY12, DEB-Q452) ; <c>null</c> : IA sans modèle.</summary>
    string? Modele { get; }

    ValueTask<QuotaDuJour> Lire(CancellationToken annulation);
}

/// <summary>IA sans quota (profil scénarisé, hors réseau) : rien à lire, rien à afficher.</summary>
public sealed class QuotaAlbertAbsent : IQuotaAlbert
{
    public string? Modele => null;

    public ValueTask<QuotaDuJour> Lire(CancellationToken annulation) => ValueTask.FromResult(QuotaDuJour.SansQuota);
}

/// <summary>
/// Reste du jour d'Albert (DEB-Q329), coquille sans décision : <c>GET {Point}/limits</c> (non compté dans le quota, sonde
/// K4) sur le transport UNIQUE du site (lot G1, DEB-Q242), jamais libéré ici, avec la clé et le modèle du profil courant,
/// délai du PROFIL, celui des tours (lot K6b, DEB-Q347 : 5 s coupaient la connexion froide à travers le proxy, DEB-A25 ;
/// la page n'attend pas, DEB-Q338) ; lecture par <see cref="LimitesAlbert.Lire"/> ; cache d'une lecture, réussie ou non,
/// tant que <see cref="LimitesAlbert.Frais"/> le dit (60 s pour un quota lu, 10 s pour un échec, DEB-Q348 ; horloge
/// <see cref="TimeProvider"/>), une seule lecture à la fois. Panne (statut d'échec, réseau, délai) ou corps illisible
/// (DEB-Q349 : statut et longueur, jamais le contenu) → avertissement au journal, état « indisponible », jamais une panne
/// de la page ; l'annulation de la requête elle-même passe, sans rien garder.
/// </summary>
public sealed class QuotaAlbertReel : IQuotaAlbert, IDisposable
{
    public const string MessagePanne = "Quota d'Albert illisible (GET /v1/limits) : état « indisponible » rendu à la page.";

    /// <summary>Gabarit de l'avertissement d'un corps illisible (DEB-Q349) : <see cref="MessagePanne"/>, statut, longueur.</summary>
    public const string GabaritIllisible = "{Message} Statut {Statut}, corps de {Longueur} caractère(s).";

    private readonly HttpClient _http;

    private readonly Uri _adresse;

    private readonly TimeProvider _horloge;

    private readonly ILogger _journal;

    private readonly SemaphoreSlim _verrou = new(1, 1);

    private (DateTimeOffset Lu, QuotaDuJour Quota)? _derniere;

    private QuotaAlbertReel(HttpClient http, Uri adresse, string modele, TimeProvider horloge, ILogger journal)
    {
        _http = http;
        _adresse = adresse;
        Modele = modele;
        _horloge = horloge;
        _journal = journal;
    }

    /// <summary>
    /// Assemblage sur <paramref name="transport"/>, le transport unique du site ou un faux réseau (tests), jamais libéré ;
    /// délai d'une lecture : <see cref="OptionsIA.Delai"/> du profil (DEB-Q347) ; <paramref name="journal"/> reçoit
    /// l'avertissement d'une panne ; à défaut, rien n'est écrit.
    /// </summary>
    public static QuotaAlbertReel Creer(OptionsIA options, HttpMessageHandler transport, TimeProvider horloge, ILogger? journal = null)
    {
        // disposeHandler: false : libérer ce client libérerait le transport partagé (DEB-Q242).
        var http = new HttpClient(transport, disposeHandler: false) { Timeout = options.Delai };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.Cle);
        return new QuotaAlbertReel(http, Adresse(options.Point), options.Modele, horloge, journal ?? NullLogger.Instance);
    }

    /// <summary>Connu sans appel : rendu même quand Albert est en panne (DEB-Q452).</summary>
    public string Modele { get; }

    /// <summary>Délai d'une lecture, celui du profil (DEB-Q347).</summary>
    internal TimeSpan Delai => _http.Timeout;

    /// <summary>Adresse des limites sous le point du profil, barre finale ou non.</summary>
    internal static Uri Adresse(Uri point) => new(point.AbsoluteUri.TrimEnd('/') + "/limits");

    public async ValueTask<QuotaDuJour> Lire(CancellationToken annulation)
    {
        await _verrou.WaitAsync(annulation).ConfigureAwait(false);
        try
        {
            var maintenant = _horloge.GetUtcNow();
            if (_derniere is { } derniere && LimitesAlbert.Frais(derniere.Lu, maintenant, derniere.Quota.Etat))
            {
                return derniere.Quota;
            }

            var quota = await Interroger(annulation).ConfigureAwait(false);
            _derniere = (maintenant, quota);
            return quota;
        }
        finally
        {
            _verrou.Release();
        }
    }

    private async Task<QuotaDuJour> Interroger(CancellationToken annulation)
    {
        try
        {
            using var reponse = await _http.GetAsync(_adresse, annulation).ConfigureAwait(false);
            reponse.EnsureSuccessStatusCode();
            var corps = await reponse.Content.ReadAsStringAsync(annulation).ConfigureAwait(false);
            var quota = QuotaDuJour.De(LimitesAlbert.Lire(corps, Modele));
            if (quota.Etat != EtatQuota.Disponible)
            {
                _journal.LogWarning(GabaritIllisible, MessagePanne, (int)reponse.StatusCode, corps.Length);
            }

            return quota;
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !annulation.IsCancellationRequested)
        {
            _journal.LogWarning(exception, "{Message}", MessagePanne);
            return QuotaDuJour.Indisponible;
        }
    }

    public void Dispose()
    {
        _http.Dispose();
        _verrou.Dispose();
    }
}
