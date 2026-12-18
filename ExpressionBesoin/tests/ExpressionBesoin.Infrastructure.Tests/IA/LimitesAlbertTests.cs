using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Lecture de <c>GET /v1/limits</c>, fraîcheur du cache et seuil d'alerte (lot K5, DEB-Q329, DEB-Q330) : tables de vérité,
/// corps à la forme de l'OpenAPI d'Albert avec les valeurs de la sonde K4 (plan-v4 §3.2).
/// </summary>
public sealed class LimitesAlbertTests
{
    /// <summary>Corps de référence : <c>gemma-4-31b-it</c> au 17/12/2026 22:10 UTC (sonde K4), puis la dictée.</summary>
    internal const string Corps =
        "{\"object\":\"list\",\"data\":[{\"object\":\"model_limits\",\"router_id\":7,\"model\":\"gemma-4-31b-it\",\"limits\":["
        + "{\"type\":\"rpm\",\"value\":25,\"remaining\":24},{\"type\":\"rpd\",\"value\":500,\"remaining\":328},"
        + "{\"type\":\"tpm\",\"value\":128000,\"remaining\":127994},{\"type\":\"tpd\",\"value\":2460000,\"remaining\":2235695}]},"
        + "{\"object\":\"model_limits\",\"router_id\":3,\"model\":\"whisper-large-v3\",\"limits\":[{\"type\":\"rpd\",\"value\":100,\"remaining\":99}]}]}";

    private static (long?, long?, long?, long?) Champs(ResteDuJour reste) =>
        (reste.LimiteRequetes, reste.ResteRequetes, reste.LimiteTokens, reste.ResteTokens);

    [Fact]
    public void Reste_du_jour_du_modele_du_profil()
    {
        Assert.Equal(((long?)500, (long?)328, (long?)2460000, (long?)2235695), Champs(LimitesAlbert.Lire(Corps, "gemma-4-31b-it")!));
        Assert.Equal(((long?)100, (long?)99, (long?)null, (long?)null), Champs(LimitesAlbert.Lire(Corps, "whisper-large-v3")!));
    }

    /// <summary>Entrées nulles sautées ; <c>value</c> nulle : illimitée ; type absent : inconnu.</summary>
    [Fact]
    public void Entrees_nulles_illimite_et_type_absent()
    {
        const string corps =
            "{\"data\":[null,{\"model\":\"autre\",\"limits\":[]},{\"model\":\"gemma-4-31b-it\",\"limits\":[null,"
            + "{\"type\":\"rpd\",\"value\":null,\"remaining\":12}]}]}";

        Assert.Equal(((long?)null, (long?)12, (long?)null, (long?)null), Champs(LimitesAlbert.Lire(corps, "gemma-4-31b-it")!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("[]")]
    [InlineData("{\"data\":null}")]
    [InlineData("{\"data\":\"x\"}")]
    [InlineData("{\"data\":[{\"model\":\"gemma-4-31b-it\",\"limits\":null}]}")]
    [InlineData("{\"data\":[{\"model\":\"gemma-4-31b-it\"}]}")]
    [InlineData("{\"data\":[{\"model\":\"gemma-4-31b-it\",\"limits\":[{\"type\":\"rpd\",\"value\":\"500\",\"remaining\":1}]}]}")]
    [InlineData("<html>Bad Gateway</html>")]
    [InlineData(Corps + "x")]
    public void Corps_illisible_valeur_inconnue(string? corps) => Assert.Null(LimitesAlbert.Lire(corps, "gemma-4-31b-it"));

    [Fact]
    public void Modele_absent_valeur_inconnue() => Assert.Null(LimitesAlbert.Lire(Corps, "mistral-small"));

    /// <summary>Quota lu : 60 s (DEB-Q329) ; échec ou autre état : 10 s (lot K6b, DEB-Q348).</summary>
    [Theory]
    [InlineData(0, EtatQuota.Disponible, true)]
    [InlineData(59999, EtatQuota.Disponible, true)]
    [InlineData(60000, EtatQuota.Disponible, false)]
    [InlineData(61000, EtatQuota.Disponible, false)]
    [InlineData(-5000, EtatQuota.Disponible, true)]
    [InlineData(0, EtatQuota.Indisponible, true)]
    [InlineData(9999, EtatQuota.Indisponible, true)]
    [InlineData(10000, EtatQuota.Indisponible, false)]
    [InlineData(30000, EtatQuota.Indisponible, false)]
    [InlineData(59999, EtatQuota.Indisponible, false)]
    [InlineData(-5000, EtatQuota.Indisponible, true)]
    [InlineData(9999, EtatQuota.SansQuota, true)]
    [InlineData(10000, EtatQuota.SansQuota, false)]
    public void Fraicheur_une_minute_si_lu_dix_secondes_sinon(int millisecondes, EtatQuota etat, bool frais)
    {
        var lu = new DateTimeOffset(2026, 12, 17, 22, 10, 9, TimeSpan.Zero);
        Assert.Equal(frais, LimitesAlbert.Frais(lu, lu.AddMilliseconds(millisecondes), etat));
    }

    [Theory]
    [InlineData(500L, 49L, true)]
    [InlineData(500L, 50L, false)]
    [InlineData(500L, 0L, true)]
    [InlineData(500L, 328L, false)]
    [InlineData(2460000L, 245999L, true)]
    [InlineData(2460000L, 246000L, false)]
    [InlineData(null, 0L, false)]
    [InlineData(0L, 0L, false)]
    [InlineData(500L, null, false)]
    [InlineData(null, null, false)]
    public void Sous_le_seuil_de_dix_pour_cent(long? limite, long? reste, bool attendu) =>
        Assert.Equal(attendu, LimitesAlbert.SousLeSeuil(limite, reste));

    [Theory]
    [InlineData(49L, 2235695L, true)]
    [InlineData(328L, 245999L, true)]
    [InlineData(328L, 2235695L, false)]
    [InlineData(null, null, false)]
    public void Alerte_requetes_ou_tokens(long? resteRequetes, long? resteTokens, bool attendu) =>
        Assert.Equal(attendu, LimitesAlbert.Alerte(new ResteDuJour(500, resteRequetes, 2460000, resteTokens)));

    [Fact]
    public void Etat_du_quota()
    {
        var reste = new ResteDuJour(500, 328, 2460000, 2235695);
        var disponible = QuotaDuJour.De(reste);

        Assert.Equal((EtatQuota.Disponible, reste), (disponible.Etat, disponible.Reste));
        Assert.Same(QuotaDuJour.Indisponible, QuotaDuJour.De(null));
        Assert.Equal((EtatQuota.Indisponible, (ResteDuJour?)null), (QuotaDuJour.Indisponible.Etat, QuotaDuJour.Indisponible.Reste));
        Assert.Equal((EtatQuota.SansQuota, (ResteDuJour?)null), (QuotaDuJour.SansQuota.Etat, QuotaDuJour.SansQuota.Reste));
    }

    [Fact]
    public void Constantes() =>
        Assert.Equal(
            (TimeSpan.FromSeconds(60), TimeSpan.FromSeconds(10), 10),
            (LimitesAlbert.Fraicheur, LimitesAlbert.FraicheurEchec, LimitesAlbert.SeuilAlertePourcent));
}
