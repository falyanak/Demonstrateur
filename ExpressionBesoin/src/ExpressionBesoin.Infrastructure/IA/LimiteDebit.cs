using System.Net;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>Limite de débit qu'une réponse HTTP 429 signale (DEB-Q87).</summary>
public enum NatureLimite : byte
{
    /// <summary>Non reconnue : pas de nouvel essai.</summary>
    Autre,

    /// <summary>Limite par minute : elle se lève d'elle-même ; un seul nouvel essai.</summary>
    Minute,

    /// <summary>Limite par jour : réessayer ne sert à rien avant sa remise à zéro.</summary>
    Jour,
}

/// <summary>Classe de l'échec d'un appel à Albert (DEB-Q327), qui choisit le code et le message rendus à l'agent.</summary>
public enum ClassePanne : byte
{
    /// <summary>Autre panne : rendue comme avant (<c>panne.technique</c>).</summary>
    Autre,

    /// <summary>429, quota de la minute.</summary>
    QuotaMinute,

    /// <summary>429, quota du jour.</summary>
    QuotaJour,

    /// <summary>429 dont ni le corps ni les en-têtes ne disent la fenêtre.</summary>
    QuotaFenetreInconnue,

    /// <summary>503 « Model is too busy » ou 503 avec <c>Retry-After</c> (DEB-Q331).</summary>
    Saturation,

    /// <summary>Albert injoignable : 407 du proxy, exception réseau, délai dépassé.</summary>
    Reseau,

    /// <summary>Albert joint mais en panne : 500, 502, 504, ou 503 sans signe de saturation (DEB-A41, DEB-Q449).</summary>
    Fournisseur,
}

/// <summary>
/// Échec classé d'un appel à Albert : <see cref="Delai"/> avant de réessayer (minute, saturation), <see cref="RemiseAZero"/>
/// du quota du jour (instant UTC) ; <c>null</c> quand inconnus, jamais devinés (DEB-Q332).
/// </summary>
public sealed record EchecAlbert(ClassePanne Classe, TimeSpan? Delai, DateTimeOffset? RemiseAZero)
{
    public static EchecAlbert Reseau { get; } = new(ClassePanne.Reseau, null, null);

    public static EchecAlbert Fournisseur { get; } = new(ClassePanne.Fournisseur, null, null);
}

/// <summary>
/// Classement des échecs d'un appel à Albert et décision de nouvel essai (DEB-Q87, DEB-Q327, DEB-Q331), fonctions PURES.
/// Corps d'un 429 d'Albert de la forme <c>{"detail":"1280000 input tokens per day exceeded (remaining: 0)."}</c> (relevé
/// dans CSAgent) ; la limite par jour l'emporte quand les deux mots figurent. Les en-têtes ne servent qu'à défaut du corps
/// (fenêtre de la limite épuisée) et à l'instant de remise à zéro du jour ; un nouvel essai seulement pour un 429 dont le
/// CORPS dit la minute (DEB-Q87, inchangé) et pour un 503 saturé (DEB-Q331), une fois, si l'attente ne dépasse pas
/// <see cref="AttenteMaximale"/>.
/// </summary>
public static class LimiteDebit
{
    /// <summary>Attente au-delà de laquelle on ne réessaie pas : la panne est rendue (503) plutôt qu'un écran figé.</summary>
    public static readonly TimeSpan AttenteMaximale = TimeSpan.FromSeconds(10);

    /// <summary>Attente quand la réponse ne porte pas de <c>Retry-After</c> en secondes.</summary>
    public static readonly TimeSpan AttenteParDefaut = TimeSpan.FromSeconds(2);

    /// <summary>Marque d'un 503 de saturation dans le corps d'Albert (« Model is too busy », plan-v4 §3.1), casse ignorée.</summary>
    public const string MarqueSaturation = "too busy";

    private static readonly string[] MarquesJour = ["per day", "per_day", "daily", "(tpd)", "(rpd)", "par jour"];

    private static readonly string[] MarquesMinute = ["per minute", "per min", "per_minute", "(tpm)", "(rpm)", "par minute"];

    public static NatureLimite Nature(string? corps)
    {
        if (string.IsNullOrEmpty(corps))
        {
            return NatureLimite.Autre;
        }

        var minuscules = corps.ToLowerInvariant();
        if (Contient(minuscules, MarquesJour))
        {
            return NatureLimite.Jour;
        }

        return Contient(minuscules, MarquesMinute) ? NatureLimite.Minute : NatureLimite.Autre;
    }

    /// <summary>
    /// Échec d'une réponse d'Albert, <c>null</c> si son statut n'est pas classé (succès, 400…) : la réponse passe alors
    /// telle quelle et le client lève comme avant. 407 → réseau ; 429 → quota (fenêtre lue dans le corps, à défaut dans les
    /// en-têtes) ; 503 « too busy » ou avec <c>Retry-After</c> → saturation ; tout autre 503, 500, 502 et 504 → panne du
    /// fournisseur (DEB-Q449), jamais réessayée : le 28/12/2026, un 500 d'Albert arrivait après 60 s.
    /// </summary>
    public static EchecAlbert? Classer(HttpStatusCode statut, string? corps, TimeSpan? reessayerApres, QuotaLu quota) =>
        statut switch
        {
            HttpStatusCode.ProxyAuthenticationRequired => EchecAlbert.Reseau,
            HttpStatusCode.TooManyRequests => Nature(corps) switch
            {
                NatureLimite.Minute => new EchecAlbert(ClassePanne.QuotaMinute, reessayerApres ?? AttenteParDefaut, null),
                NatureLimite.Jour => new EchecAlbert(ClassePanne.QuotaJour, null, RemiseDuJour(quota)),
                _ => QuotaSelonEnTetes(quota),
            },
            HttpStatusCode.ServiceUnavailable when reessayerApres is not null || Sature(corps) =>
                new EchecAlbert(ClassePanne.Saturation, reessayerApres ?? AttenteParDefaut, null),
            HttpStatusCode.InternalServerError or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout =>
                EchecAlbert.Fournisseur,
            _ => null,
        };

    /// <summary>
    /// Attente avant l'UNIQUE nouvel essai, <c>null</c> s'il ne faut pas réessayer : quota de la minute lu dans le corps
    /// (DEB-Q87) ou saturation (DEB-Q331), attente au plus <see cref="AttenteMaximale"/>.
    /// </summary>
    public static TimeSpan? NouvelEssai(EchecAlbert echec) =>
        echec.Classe is ClassePanne.QuotaMinute or ClassePanne.Saturation && echec.Delai is { } attente && attente <= AttenteMaximale
            ? attente
            : null;

    /// <summary>
    /// Échec d'Albert porté par une exception ou sa chaîne de causes : <see cref="PanneAlbert"/> (levée par
    /// <see cref="GestionnaireLimiteDebit"/>) ; délai dépassé (<see cref="TimeoutException"/>, posée par le client HTTP) →
    /// réseau ; sinon <c>null</c> : autre panne, rendue comme avant.
    /// </summary>
    public static EchecAlbert? Classer(Exception? exception)
    {
        for (var cause = exception; cause is not null; cause = cause.InnerException)
        {
            switch (cause)
            {
                case PanneAlbert panne:
                    return panne.Echec;
                case TimeoutException:
                    return EchecAlbert.Reseau;
            }
        }

        return null;
    }

    /// <summary>Instant de remise à zéro du jour : le plus tardif des en-têtes de fenêtre « jour » ; aucun → <c>null</c>.</summary>
    internal static DateTimeOffset? RemiseDuJour(QuotaLu quota)
    {
        DateTimeOffset? remise = null;
        foreach (var limite in new[] { quota.Requetes, quota.Tokens })
        {
            if (limite.Fenetre == FenetreQuota.Jour && limite.RemiseAZero is { } instant && (remise is not { } retenue || instant > retenue))
            {
                remise = instant;
            }
        }

        return remise;
    }

    /// <summary>429 au corps muet : la fenêtre d'une limite ÉPUISÉE (reste 0) ; le jour l'emporte ; aucune → inconnue.</summary>
    internal static EchecAlbert QuotaSelonEnTetes(QuotaLu quota)
    {
        if (Epuisee(quota, FenetreQuota.Jour))
        {
            return new EchecAlbert(ClassePanne.QuotaJour, null, RemiseDuJour(quota));
        }

        return Epuisee(quota, FenetreQuota.Minute)
            ? new EchecAlbert(ClassePanne.QuotaMinute, null, null)
            : new EchecAlbert(ClassePanne.QuotaFenetreInconnue, null, null);
    }

    private static bool Epuisee(QuotaLu quota, FenetreQuota fenetre) =>
        (quota.Requetes.Reste == 0 && quota.Requetes.Fenetre == fenetre) || (quota.Tokens.Reste == 0 && quota.Tokens.Fenetre == fenetre);

    private static bool Sature(string? corps) =>
        corps is not null && corps.Contains(MarqueSaturation, StringComparison.OrdinalIgnoreCase);

    private static bool Contient(string texte, string[] marques)
    {
        foreach (var marque in marques)
        {
            if (texte.Contains(marque, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
