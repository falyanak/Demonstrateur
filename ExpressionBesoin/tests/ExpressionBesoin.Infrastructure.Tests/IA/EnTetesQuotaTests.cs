using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Lecture des en-têtes <c>x-ratelimit-*</c> (lot K5, plan-v4 §3.2, §3.3) : valeurs de la sonde K4 du 17/12/2026,
/// instants recalculés par réplique Python ; en-tête absent ou illisible → <c>null</c>, jamais deviné.
/// </summary>
public sealed class EnTetesQuotaTests
{
    /// <summary>Lecture d'en-têtes d'essai, noms en minuscules comme Albert les envoie.</summary>
    internal static Func<string, string?> EnTetes(params (string Nom, string Valeur)[] valeurs) =>
        nom => valeurs.Where(valeur => valeur.Nom == nom).Select(valeur => valeur.Valeur).FirstOrDefault();

    private static (long?, long?, DateTimeOffset?, FenetreQuota?) Champs(LimiteLue limite) =>
        (limite.Limite, limite.Reste, limite.RemiseAZero, limite.Fenetre);

    /// <summary>Premier appel de la sonde K4 : <c>Date</c> 22:10:37 GMT, remise dans <c>1m0s</c>.</summary>
    [Fact]
    public void Premier_appel_de_la_sonde()
    {
        var lu = EnTetesQuota.Lire(
            EnTetes(
                ("x-ratelimit-limit-requests", "25"),
                ("x-ratelimit-remaining-requests", "24"),
                ("x-ratelimit-reset-requests", "1m0s"),
                ("x-ratelimit-limit-tokens", "128000"),
                ("x-ratelimit-remaining-tokens", "127994"),
                ("x-ratelimit-reset-tokens", "1m0s")),
            new DateTimeOffset(2026, 12, 17, 22, 10, 37, TimeSpan.Zero));

        var remise = new DateTimeOffset(2026, 12, 17, 22, 11, 37, TimeSpan.Zero);
        Assert.Equal(((long?)25, (long?)24, (DateTimeOffset?)remise, (FenetreQuota?)FenetreQuota.Minute), Champs(lu.Requetes));
        Assert.Equal(((long?)128000, (long?)127994, (DateTimeOffset?)remise, (FenetreQuota?)FenetreQuota.Minute), Champs(lu.Tokens));
    }

    /// <summary>Second appel, six secondes plus tard (<c>54s</c>) : même instant de remise à zéro, fenêtre fixe.</summary>
    [Fact]
    public void Second_appel_meme_remise_a_zero()
    {
        var lu = EnTetesQuota.Lire(
            EnTetes(("x-ratelimit-reset-requests", "54s"), ("x-ratelimit-remaining-requests", "23")),
            new DateTimeOffset(2026, 12, 17, 22, 10, 43, TimeSpan.Zero));

        Assert.Equal(
            ((long?)null, (long?)23, (DateTimeOffset?)new DateTimeOffset(2026, 12, 17, 22, 11, 37, TimeSpan.Zero), (FenetreQuota?)FenetreQuota.Minute),
            Champs(lu.Requetes));
        Assert.Equal(((long?)null, (long?)null, (DateTimeOffset?)null, (FenetreQuota?)null), Champs(lu.Tokens));
    }

    /// <summary>Instant rendu en UTC quelle que soit l'heure locale de <c>Date</c>.</summary>
    [Fact]
    public void Fenetre_du_jour_et_instant_utc()
    {
        var lu = EnTetesQuota.Lire(
            EnTetes(("x-ratelimit-reset-tokens", "15h0m0s"), ("x-ratelimit-remaining-tokens", "0"), ("x-ratelimit-limit-tokens", "2460000")),
            new DateTimeOffset(2026, 11, 21, 10, 0, 0, TimeSpan.FromHours(1)));

        var champs = Champs(lu.Tokens);
        Assert.Equal(((long?)2460000, (long?)0, (DateTimeOffset?)new DateTimeOffset(2026, 11, 22, 0, 0, 0, TimeSpan.Zero), (FenetreQuota?)FenetreQuota.Jour), champs);
        Assert.Equal(TimeSpan.Zero, lu.Tokens.RemiseAZero!.Value.Offset);
    }

    [Theory]
    [InlineData("60s", FenetreQuota.Minute)]
    [InlineData("1m0s", FenetreQuota.Minute)]
    [InlineData("1m0.001s", FenetreQuota.Jour)]
    [InlineData("23h59m0s", FenetreQuota.Jour)]
    public void Fenetre_deduite_de_la_duree(string reset, FenetreQuota attendue) =>
        Assert.Equal((FenetreQuota?)attendue, EnTetesQuota.Lire(EnTetes(("x-ratelimit-reset-requests", reset)), null).Requetes.Fenetre);

    [Fact]
    public void Sans_date_remise_inconnue_fenetre_lue()
    {
        var lu = EnTetesQuota.Lire(EnTetes(("x-ratelimit-reset-requests", "54s")), null);

        Assert.Equal(((long?)null, (long?)null, (DateTimeOffset?)null, (FenetreQuota?)FenetreQuota.Minute), Champs(lu.Requetes));
    }

    [Fact]
    public void En_tetes_illisibles_valeurs_inconnues()
    {
        var lu = EnTetesQuota.Lire(
            EnTetes(("x-ratelimit-limit-requests", "25.0"), ("x-ratelimit-remaining-requests", "-1"), ("x-ratelimit-reset-requests", "bientôt")),
            new DateTimeOffset(2026, 12, 17, 22, 10, 37, TimeSpan.Zero));

        Assert.Equal(((long?)null, (long?)null, (DateTimeOffset?)null, (FenetreQuota?)null), Champs(lu.Requetes));
    }

    [Theory]
    [InlineData("0", 0L)]
    [InlineData("25", 25L)]
    [InlineData("2235695", 2235695L)]
    [InlineData(" 25", null)]
    [InlineData("+25", null)]
    [InlineData("2.5", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void Entier_chiffres_seuls(string? texte, long? attendu) => Assert.Equal(attendu, EnTetesQuota.Entier(texte));

    [Fact]
    public void Constantes() => Assert.Equal(("x-ratelimit-", TimeSpan.FromSeconds(60)), (EnTetesQuota.Prefixe, EnTetesQuota.FinMinute));
}
