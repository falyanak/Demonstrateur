using System.Collections.Immutable;
using System.Globalization;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Application.Acces;

/// <summary>Usage compté à part : un tour (message ou documents) appelle le modèle de dialogue, une dictée celui de transcription.</summary>
public enum UsageDebit : byte
{
    Tour,
    Dictee,
}

/// <summary>Au plus <paramref name="Maximum"/> passages (strictement positif) pendant toute durée <paramref name="Duree"/>, glissante.</summary>
public readonly record struct FenetreDebit(TimeSpan Duree, int Maximum);

/// <summary>Limites de chaque usage (DEB-Q437), lues STRICTEMENT dans la section <c>Debit</c> des réglages (<c>CompositionDebit</c>, Web).</summary>
public sealed record LimitesDebit(ListeImmuable<FenetreDebit> Tours, ListeImmuable<FenetreDebit> Dictees)
{
    public ListeImmuable<FenetreDebit> De(UsageDebit usage) => usage switch
    {
        UsageDebit.Tour => Tours,
        UsageDebit.Dictee => Dictees,
        _ => throw new ArgumentOutOfRangeException(nameof(usage), usage, "Usage inconnu."),
    };
}

/// <summary>Limite atteinte : la fenêtre qui retient le plus longtemps, et l'attente, strictement positive, avant un passage admis.</summary>
public sealed record DepassementDebit(UsageDebit Usage, FenetreDebit Fenetre, TimeSpan Attente);

/// <summary>Passages à garder pour la suite, et le dépassement s'il y en a un (le passage demandé n'est alors pas compté).</summary>
public readonly record struct VerdictDebit(ImmutableArray<DateTimeOffset> Passages, DepassementDebit? Depassement);

/// <summary>
/// Limite de débit par personne sur ce qui appelle Albert (lot AC3, DEB-A33, DEB-Q436), fonctions PURES : passages connus,
/// instant et limites en entrée, verdict et passages à garder en sortie ; l'état et l'horloge restent à l'adaptateur. La
/// fenêtre du jour s'ajoute à celle de la minute : 6 tours par minute, seuls, épuiseraient en moins d'une heure les
/// 500 requêtes quotidiennes d'Albert, partagées par tous.
/// </summary>
public static class DecisionsDebit
{
    public const string CodeDepasse = "debit.depasse";

    public static readonly TimeSpan Minute = TimeSpan.FromMinutes(1);

    /// <summary>24 heures glissantes, comme le quota d'Albert.</summary>
    public static readonly TimeSpan Jour = TimeSpan.FromHours(24);

    /// <summary>
    /// Admis si aucune fenêtre n'est pleine : le passage est alors compté. Refusé, il ne l'est pas : insister n'allonge
    /// jamais l'attente. <paramref name="passages"/> dans l'ordre chronologique ; ceux qui sortent de la plus longue fenêtre
    /// sont oubliés, l'état ne dépasse donc jamais le plus grand maximum.
    /// </summary>
    public static VerdictDebit Juger(
        UsageDebit usage,
        ImmutableArray<DateTimeOffset> passages,
        DateTimeOffset maintenant,
        ListeImmuable<FenetreDebit> fenetres)
    {
        var horizon = fenetres.Max(fenetre => fenetre.Duree);
        var gardes = passages.RemoveAll(passage => maintenant - passage >= horizon);
        DepassementDebit? depassement = null;
        foreach (var fenetre in fenetres)
        {
            if (gardes.Count(passage => maintenant - passage < fenetre.Duree) < fenetre.Maximum)
            {
                continue;
            }

            // La fenêtre se rouvre quand le passage de rang « Maximum » en partant du plus récent en sort.
            var attente = gardes[^fenetre.Maximum] + fenetre.Duree - maintenant;
            if (depassement is null || attente > depassement.Attente)
            {
                depassement = new DepassementDebit(usage, fenetre, attente);
            }
        }

        return new VerdictDebit(depassement is null ? gardes.Add(maintenant) : gardes, depassement);
    }

    /// <summary>Refus affiché tel quel par la page : la limite atteinte et le moment où réessayer.</summary>
    public static Refus Refuser(DepassementDebit depassement)
    {
        var objet = depassement.Usage == UsageDebit.Tour ? "demandes à l'assistant" : "dictées";
        var periode = depassement.Fenetre.Duree == Minute ? "par minute" : "par 24 heures";
        return new Refus(
            CodeDepasse,
            $"Trop de {objet} : {depassement.Fenetre.Maximum.ToString(CultureInfo.InvariantCulture)} au plus {periode} et par personne. Réessayez dans {Duree(Secondes(depassement.Attente))}.");
    }

    /// <summary>Attente en secondes entières, arrondie au-dessus : au moins 1.</summary>
    public static int Secondes(TimeSpan attente) => (int)Math.Ceiling(attente.TotalSeconds);

    /// <summary>« 12 s » jusqu'à 90 secondes, puis « 5 min », « 3 h », « 3 h 05 », arrondi à la minute au-dessus.</summary>
    internal static string Duree(int secondes)
    {
        if (secondes <= 90)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{secondes} s");
        }

        var (heures, minutes) = Math.DivRem((secondes + 59) / 60, 60);
        return heures == 0 ? string.Create(CultureInfo.InvariantCulture, $"{minutes} min")
            : minutes == 0 ? string.Create(CultureInfo.InvariantCulture, $"{heures} h")
            : string.Create(CultureInfo.InvariantCulture, $"{heures} h {minutes:00}");
    }
}
