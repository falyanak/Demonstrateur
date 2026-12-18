using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>Durées au format de Go (lot K5, plan-v4 §3.3) : table de vérité, ticks recalculés par réplique Python.</summary>
public sealed class DureeGoTests
{
    [Theory]
    [InlineData("1m0s", 600000000L)]
    [InlineData("54s", 540000000L)]
    [InlineData("1h2m3.5s", 37235000000L)]
    [InlineData("20ms", 200000L)]
    [InlineData("1.5h", 54000000000L)]
    [InlineData("0s", 0L)]
    [InlineData("300us", 3000L)]
    [InlineData("2µs", 20L)]
    [InlineData("2μs", 20L)]
    [InlineData("150ns", 1L)]
    [InlineData(".5s", 5000000L)]
    [InlineData("23h59m59s", 863990000000L)]
    [InlineData("100000000000000000ns", 1000000000000000L)]
    [InlineData("256204778h48m5.4775807s", 9223372036854775807L)]
    public void Duree_lue(string texte, long ticks) => Assert.Equal((TimeSpan?)new TimeSpan(ticks), DureeGo.Lire(texte));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("s")]
    [InlineData("5")]
    [InlineData("1m0")]
    [InlineData("1x")]
    [InlineData("1d")]
    [InlineData("-1s")]
    [InlineData("1S")]
    [InlineData("1m 0s")]
    [InlineData("1..5s")]
    [InlineData(".s")]
    [InlineData("1234567890123456789s")]
    [InlineData("999999999999999999h")]
    [InlineData("256204778h48m5.4775808s")]
    public void Texte_illisible_valeur_inconnue(string? texte) => Assert.Null(DureeGo.Lire(texte));

    [Fact]
    public void Chiffres_au_plus() => Assert.Equal(18, DureeGo.ChiffresMax);
}
