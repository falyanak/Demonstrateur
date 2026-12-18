using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Reste du JOUR d'un modèle, lu dans <c>GET /v1/limits</c> (DEB-Q329) : limite et reste des requêtes (<c>rpd</c>) et
/// des tokens (<c>tpd</c>). Limite <c>null</c> : illimitée ou absente ; reste <c>null</c> : inconnu.
/// </summary>
public sealed record ResteDuJour(long? LimiteRequetes, long? ResteRequetes, long? LimiteTokens, long? ResteTokens);

/// <summary>État du quota rendu par <c>GET api/quota</c>.</summary>
public enum EtatQuota : byte
{
    /// <summary>Reste du jour lu.</summary>
    Disponible,

    /// <summary><c>/v1/limits</c> en panne ou illisible : jamais une panne de la page (DEB-Q329).</summary>
    Indisponible,

    /// <summary>IA sans quota (profil scénarisé, hors réseau) : rien à afficher.</summary>
    SansQuota,
}

/// <summary>Quota du jour : <see cref="Reste"/> renseigné si et seulement si <see cref="Etat"/> vaut <c>Disponible</c>.</summary>
public sealed record QuotaDuJour(EtatQuota Etat, ResteDuJour? Reste)
{
    public static QuotaDuJour Indisponible { get; } = new(EtatQuota.Indisponible, null);

    public static QuotaDuJour SansQuota { get; } = new(EtatQuota.SansQuota, null);

    /// <summary>Reste lu → disponible ; <c>null</c> (corps illisible, modèle absent) → indisponible.</summary>
    public static QuotaDuJour De(ResteDuJour? reste) => reste is null ? Indisponible : new(EtatQuota.Disponible, reste);
}

/// <summary>
/// Lecture de <c>GET /v1/limits</c> d'Albert, fraîcheur du cache et seuil d'alerte (DEB-Q329, DEB-Q330), fonctions PURES.
/// Forme du corps : schéma <c>LimitsResponse</c> de l'OpenAPI d'Albert (<c>data[]</c> : <c>model</c>, <c>limits[]</c> :
/// <c>type</c> parmi <c>rpm</c>, <c>rpd</c>, <c>tpm</c>, <c>tpd</c> ; <c>value</c>, <c>null</c> = illimité ;
/// <c>remaining</c>), cohérente avec la sonde K4 (plan-v4 §3.2 : rpd 500, reste 328 ; tpd 2 460 000, reste 2 235 695).
/// </summary>
public static class LimitesAlbert
{
    /// <summary>Âge au-delà duquel un quota LU est relu : au plus un appel à <c>/v1/limits</c> par minute (DEB-Q329).</summary>
    public static readonly TimeSpan Fraicheur = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Âge au-delà duquel un ÉCHEC de lecture est relu (lot K6b, DEB-Q340, révise DEB-Q335) : <c>/v1/limits</c> n'est pas
    /// compté dans le quota ; un échec passager (connexion froide, DEB-A25) n'est plus affiché une minute entière.
    /// </summary>
    public static readonly TimeSpan FraicheurEchec = TimeSpan.FromSeconds(10);

    /// <summary>Alerte quand le reste du jour passe SOUS ce pourcentage de la limite (DEB-Q330).</summary>
    public const int SeuilAlertePourcent = 10;

    // Nombres STRICTS : les options Web liraient « "500" » comme 500 ; un type faux est illisible, jamais réinterprété.
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { NumberHandling = JsonNumberHandling.Strict };

    /// <summary>Reste du jour de <paramref name="modele"/> ; corps illisible, modèle absent ou sans limites → <c>null</c>.</summary>
    public static ResteDuJour? Lire(string? corps, string modele)
    {
        Reponse? lue;
        try
        {
            lue = JsonSerializer.Deserialize<Reponse>(corps ?? "", Options);
        }
        catch (JsonException)
        {
            return null;
        }

        if (lue?.Data?.FirstOrDefault(entree => entree?.Model == modele)?.Limits is not { } limites)
        {
            return null;
        }

        var (limiteRequetes, resteRequetes) = Limite(limites, "rpd");
        var (limiteTokens, resteTokens) = Limite(limites, "tpd");
        return new ResteDuJour(limiteRequetes, resteRequetes, limiteTokens, resteTokens);
    }

    /// <summary>
    /// Lecture faite à <paramref name="lu"/>, d'état <paramref name="etat"/>, encore fraîche à <paramref name="maintenant"/> :
    /// moins de 60 s pour un quota lu, moins de 10 s pour tout autre état (DEB-Q340).
    /// </summary>
    public static bool Frais(DateTimeOffset lu, DateTimeOffset maintenant, EtatQuota etat) =>
        maintenant - lu < (etat == EtatQuota.Disponible ? Fraicheur : FraicheurEchec);

    /// <summary>Alerte : reste des requêtes OU des tokens sous 10 % de sa limite (DEB-Q330) ; inconnu ou illimité : non.</summary>
    public static bool Alerte(ResteDuJour reste) =>
        SousLeSeuil(reste.LimiteRequetes, reste.ResteRequetes) || SousLeSeuil(reste.LimiteTokens, reste.ResteTokens);

    internal static bool SousLeSeuil(long? limite, long? reste) =>
        limite is { } plafond && plafond > 0 && reste is { } restant && restant * 100 < plafond * SeuilAlertePourcent;

    private static (long? Limite, long? Reste) Limite(LimiteJson?[] limites, string type) =>
        limites.FirstOrDefault(limite => limite?.Type == type) is { } trouvee ? (trouvee.Value, trouvee.Remaining) : (null, null);

    private sealed record Reponse(EntreeJson?[]? Data);

    private sealed record EntreeJson(string? Model, LimiteJson?[]? Limits);

    private sealed record LimiteJson(string? Type, long? Value, long? Remaining);
}
