using System.Globalization;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Lecture d'une durée au format de Go (<c>time.Duration.String</c>), forme des en-têtes <c>x-ratelimit-reset-*</c>
/// d'Albert (sonde K4, plan-v4 §3.2 : <c>1m0s</c>, <c>54s</c>) : suite de nombres (décimales permises) suivis chacun d'une
/// unité <c>h</c>, <c>m</c>, <c>s</c>, <c>ms</c>, <c>us</c>, <c>µs</c>, <c>ns</c>. Fonction PURE ; texte absent, vide,
/// signé, sans unité ou démesuré → <c>null</c> : valeur inconnue, jamais devinée (plan-v4 §3.3).
/// </summary>
public static class DureeGo
{
    /// <summary>Chiffres au plus d'un nombre : au-delà, le texte n'est pas une durée d'Albert (et le calcul déborderait).</summary>
    public const int ChiffresMax = 18;

    // Unités de deux lettres d'abord : « ms » ne doit pas être lu « m » suivi de « s ».
    private static readonly (string Nom, decimal Ticks)[] Unites =
    [
        ("ms", TimeSpan.TicksPerMillisecond),
        ("us", 10m),
        ("µs", 10m),
        ("μs", 10m),
        ("ns", 0.01m),
        ("h", TimeSpan.TicksPerHour),
        ("m", TimeSpan.TicksPerMinute),
        ("s", TimeSpan.TicksPerSecond),
    ];

    public static TimeSpan? Lire(string? texte)
    {
        if (string.IsNullOrEmpty(texte))
        {
            return null;
        }

        var ticks = 0m;
        var position = 0;
        while (position < texte.Length)
        {
            var debut = position;
            while (position < texte.Length && (char.IsAsciiDigit(texte[position]) || texte[position] == '.'))
            {
                position++;
            }

            if (position - debut > ChiffresMax
                || !decimal.TryParse(texte.AsSpan(debut, position - debut), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var nombre)
                || Unite(texte, position) is not { } unite)
            {
                return null;
            }

            ticks += nombre * unite.Ticks;
            if (ticks > TimeSpan.MaxValue.Ticks)
            {
                return null;
            }

            position += unite.Nom.Length;
        }

        return new TimeSpan((long)ticks);
    }

    private static (string Nom, decimal Ticks)? Unite(string texte, int position)
    {
        foreach (var unite in Unites)
        {
            if (string.CompareOrdinal(texte, position, unite.Nom, 0, unite.Nom.Length) == 0)
            {
                return unite;
            }
        }

        return null;
    }
}
