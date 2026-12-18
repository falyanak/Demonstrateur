using System.Globalization;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>Fenêtre d'une limite d'Albert, déduite de la durée de <c>reset</c> (plan-v4 §3.3).</summary>
public enum FenetreQuota : byte
{
    /// <summary>Remise à zéro dans 60 s au plus.</summary>
    Minute,

    /// <summary>Remise à zéro dans plus de 60 s.</summary>
    Jour,
}

/// <summary>
/// Une limite lue dans les en-têtes (requêtes ou tokens) : chaque valeur absente ou illisible est <c>null</c>, jamais
/// devinée ; <see cref="RemiseAZero"/> = <c>Date</c> de la réponse + durée de <c>reset</c> (instant UTC).
/// </summary>
public sealed record LimiteLue(long? Limite, long? Reste, DateTimeOffset? RemiseAZero, FenetreQuota? Fenetre);

/// <summary>Limites des requêtes et des tokens lues dans les en-têtes d'une réponse d'Albert.</summary>
public sealed record QuotaLu(LimiteLue Requetes, LimiteLue Tokens);

/// <summary>
/// Lecture des en-têtes <c>x-ratelimit-*</c> d'une réponse d'Albert (DEB-Q327, DEB-Q329 ; sonde K4, plan-v4 §3.2 : six
/// en-têtes, ceux de la fenêtre la plus contraignante, presque toujours la minute). Fonction PURE : l'adaptateur passe la
/// lecture d'un en-tête par son nom et la <c>Date</c> de la réponse ; fenêtre déduite de la durée (60 s au plus : minute,
/// sinon jour).
/// </summary>
public static class EnTetesQuota
{
    public const string Prefixe = "x-ratelimit-";

    /// <summary>Durée de remise à zéro la plus longue d'une fenêtre de la minute.</summary>
    public static readonly TimeSpan FinMinute = TimeSpan.FromSeconds(60);

    public static QuotaLu Lire(Func<string, string?> enTete, DateTimeOffset? date) =>
        new(Limite(enTete, "requests", date), Limite(enTete, "tokens", date));

    internal static LimiteLue Limite(Func<string, string?> enTete, string objet, DateTimeOffset? date)
    {
        var duree = DureeGo.Lire(enTete($"{Prefixe}reset-{objet}"));
        return new LimiteLue(
            Entier(enTete($"{Prefixe}limit-{objet}")),
            Entier(enTete($"{Prefixe}remaining-{objet}")),
            date is { } instant && duree is { } attente ? instant.ToUniversalTime() + attente : null,
            duree switch
            {
                null => null,
                { } lue when lue <= FinMinute => FenetreQuota.Minute,
                _ => FenetreQuota.Jour,
            });
    }

    /// <summary>Entier positif ou nul, chiffres seuls ; autre chose → <c>null</c>.</summary>
    internal static long? Entier(string? texte) =>
        long.TryParse(texte, NumberStyles.None, CultureInfo.InvariantCulture, out var nombre) ? nombre : null;
}
