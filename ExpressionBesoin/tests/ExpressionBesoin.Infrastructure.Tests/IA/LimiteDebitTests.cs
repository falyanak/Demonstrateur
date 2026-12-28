using System.Net;
using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Classement des échecs d'Albert et nouvel essai (DEB-Q87, lot K5 : DEB-Q327, DEB-Q331) : tables de vérité, attendus
/// écrits à la main ; quotas des en-têtes nommés par un mot (données de théorie sérialisables).
/// </summary>
public sealed class LimiteDebitTests
{
    private static readonly DateTimeOffset R1 = new(2026, 11, 22, 0, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset R2 = new(2026, 11, 22, 0, 30, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset RM = new(2026, 11, 21, 9, 1, 0, TimeSpan.Zero);

    private static LimiteLue Limite(long? reste, FenetreQuota? fenetre, DateTimeOffset? remise = null) => new(null, reste, remise, fenetre);

    /// <summary>En-têtes d'essai : reste et fenêtre des requêtes, puis des tokens.</summary>
    internal static QuotaLu Quota(string cas) =>
        cas switch
        {
            "aucun" => new(Limite(null, null), Limite(null, null)),
            "minute" => new(Limite(0, FenetreQuota.Minute, RM), Limite(null, null)),
            "jour" => new(Limite(0, FenetreQuota.Jour, R1), Limite(null, null)),
            "jourSansDate" => new(Limite(0, FenetreQuota.Jour), Limite(null, null)),
            "tokensJour" => new(Limite(5, FenetreQuota.Jour, R1), Limite(0, FenetreQuota.Jour, R2)),
            "tokensMinute" => new(Limite(3, FenetreQuota.Minute, RM), Limite(0, FenetreQuota.Minute, RM)),
            "deux" => new(Limite(0, FenetreQuota.Minute, RM), Limite(0, FenetreQuota.Jour, R2)),
            "ordre" => new(Limite(0, FenetreQuota.Jour, R2), Limite(0, FenetreQuota.Jour, R1)),
            "restant" => new(Limite(10, FenetreQuota.Jour, R1), Limite(100, FenetreQuota.Minute, RM)),
            _ => throw new ArgumentOutOfRangeException(nameof(cas), cas, "Cas de quota inconnu."),
        };

    private static DateTimeOffset? Instant(string? nom) => nom switch { "R1" => R1, "R2" => R2, _ => null };

    private static TimeSpan? Secondes(int? secondes) => secondes is { } s ? TimeSpan.FromSeconds(s) : null;

    private static void Echec(ClassePanne classe, int? delai, string? remise, EchecAlbert? echec)
    {
        Assert.NotNull(echec);
        Assert.Equal((classe, Secondes(delai), Instant(remise)), (echec.Classe, echec.Delai, echec.RemiseAZero));
    }

    [Theory]
    [InlineData(null, NatureLimite.Autre)]
    [InlineData("", NatureLimite.Autre)]
    [InlineData("Too many requests", NatureLimite.Autre)]
    [InlineData("{\"detail\":\"1280000 input tokens per day exceeded (remaining: 0).\"}", NatureLimite.Jour)]
    [InlineData("{\"detail\":\"100 requests per minute exceeded (remaining: 0).\"}", NatureLimite.Minute)]
    [InlineData("Rate limit reached (TPM)", NatureLimite.Minute)]
    [InlineData("Rate limit reached (RPD)", NatureLimite.Jour)]
    [InlineData("Quota PAR JOUR dépassé", NatureLimite.Jour)]
    [InlineData("Daily quota; also 10 per minute", NatureLimite.Jour)]
    [InlineData("limit_per_minute", NatureLimite.Minute)]
    public void Nature_de_la_limite(string? corps, NatureLimite attendue) => Assert.Equal(attendue, LimiteDebit.Nature(corps));

    /// <summary>Statuts non classés : la réponse passe telle quelle, comme avant K5.</summary>
    [Theory]
    [InlineData(200, "{}", null, "jour")]
    [InlineData(400, "Model is too busy", 3, "aucun")]
    [InlineData(401, "", null, "aucun")]
    [InlineData(404, "", null, "aucun")]
    [InlineData(422, "", null, "aucun")]
    [InlineData(499, "", null, "aucun")]
    [InlineData(501, "", null, "aucun")]
    [InlineData(505, "", null, "aucun")]
    public void Statut_non_classe(int statut, string? corps, int? reessayerApres, string quota) =>
        Assert.Null(LimiteDebit.Classer((HttpStatusCode)statut, corps, Secondes(reessayerApres), Quota(quota)));

    [Theory]
    [InlineData(407, "", null, "aucun", ClassePanne.Reseau, null, null)]
    [InlineData(429, FauxFournisseurIA.LimiteMinute, null, "aucun", ClassePanne.QuotaMinute, 2, null)]
    [InlineData(429, FauxFournisseurIA.LimiteMinute, 4, "jour", ClassePanne.QuotaMinute, 4, null)]
    [InlineData(429, FauxFournisseurIA.LimiteMinute, 11, "aucun", ClassePanne.QuotaMinute, 11, null)]
    [InlineData(429, FauxFournisseurIA.LimiteJour, null, "aucun", ClassePanne.QuotaJour, null, null)]
    [InlineData(429, FauxFournisseurIA.LimiteJour, 1, "jour", ClassePanne.QuotaJour, null, "R1")]
    [InlineData(429, "Too many requests", null, "aucun", ClassePanne.QuotaFenetreInconnue, null, null)]
    [InlineData(429, "Too many requests", 1, "minute", ClassePanne.QuotaMinute, null, null)]
    [InlineData(429, null, null, "jour", ClassePanne.QuotaJour, null, "R1")]
    [InlineData(429, "Too many requests", null, "deux", ClassePanne.QuotaJour, null, "R2")]
    [InlineData(503, "{\"detail\":\"Model is too busy\"}", null, "aucun", ClassePanne.Saturation, 2, null)]
    [InlineData(503, "MODEL IS TOO BUSY", 20, "aucun", ClassePanne.Saturation, 20, null)]
    [InlineData(503, "maintenance", 5, "jour", ClassePanne.Saturation, 5, null)]
    [InlineData(503, "maintenance", null, "jour", ClassePanne.Fournisseur, null, null)]
    [InlineData(503, null, null, "aucun", ClassePanne.Fournisseur, null, null)]
    [InlineData(500, "{\"detail\":\"erreur\"}", 3, "jour", ClassePanne.Fournisseur, null, null)]
    [InlineData(500, "Model is too busy", null, "aucun", ClassePanne.Fournisseur, null, null)]
    [InlineData(502, null, null, "aucun", ClassePanne.Fournisseur, null, null)]
    [InlineData(504, "", null, "minute", ClassePanne.Fournisseur, null, null)]
    public void Echec_classe(int statut, string? corps, int? reessayerApres, string quota, ClassePanne classe, int? delai, string? remise) =>
        Echec(classe, delai, remise, LimiteDebit.Classer((HttpStatusCode)statut, corps, Secondes(reessayerApres), Quota(quota)));

    /// <summary>429 au corps muet : fenêtre de la limite épuisée, le jour l'emporte ; remise du jour la plus tardive.</summary>
    [Theory]
    [InlineData("aucun", ClassePanne.QuotaFenetreInconnue, null)]
    [InlineData("minute", ClassePanne.QuotaMinute, null)]
    [InlineData("jour", ClassePanne.QuotaJour, "R1")]
    [InlineData("jourSansDate", ClassePanne.QuotaJour, null)]
    [InlineData("tokensJour", ClassePanne.QuotaJour, "R2")]
    [InlineData("tokensMinute", ClassePanne.QuotaMinute, null)]
    [InlineData("deux", ClassePanne.QuotaJour, "R2")]
    [InlineData("ordre", ClassePanne.QuotaJour, "R2")]
    [InlineData("restant", ClassePanne.QuotaFenetreInconnue, null)]
    public void Quota_selon_les_en_tetes(string quota, ClassePanne classe, string? remise) =>
        Echec(classe, null, remise, LimiteDebit.QuotaSelonEnTetes(Quota(quota)));

    [Theory]
    [InlineData("aucun", null)]
    [InlineData("minute", null)]
    [InlineData("restant", "R1")]
    [InlineData("tokensJour", "R2")]
    [InlineData("ordre", "R2")]
    [InlineData("jourSansDate", null)]
    public void Remise_du_jour_la_plus_tardive(string quota, string? remise) =>
        Assert.Equal(Instant(remise), LimiteDebit.RemiseDuJour(Quota(quota)));

    [Theory]
    [InlineData(ClassePanne.QuotaMinute, 2, 2)]
    [InlineData(ClassePanne.QuotaMinute, 0, 0)]
    [InlineData(ClassePanne.QuotaMinute, 10, 10)]
    [InlineData(ClassePanne.QuotaMinute, 11, null)]
    [InlineData(ClassePanne.QuotaMinute, null, null)]
    [InlineData(ClassePanne.Saturation, 4, 4)]
    [InlineData(ClassePanne.Saturation, 11, null)]
    [InlineData(ClassePanne.Saturation, null, null)]
    [InlineData(ClassePanne.QuotaJour, 1, null)]
    [InlineData(ClassePanne.QuotaFenetreInconnue, 1, null)]
    [InlineData(ClassePanne.Reseau, 1, null)]
    [InlineData(ClassePanne.Fournisseur, 1, null)]
    [InlineData(ClassePanne.Autre, 1, null)]
    public void Nouvel_essai_minute_et_saturation_seules(ClassePanne classe, int? delai, int? attendue) =>
        Assert.Equal(Secondes(attendue), LimiteDebit.NouvelEssai(new EchecAlbert(classe, Secondes(delai), null)));

    /// <summary>Table de DEB-Q87 inchangée : un 429 n'est réessayé que si son CORPS dit la minute, attente au plus 10 s.</summary>
    [Theory]
    [InlineData("per minute", null, 2)]
    [InlineData("per minute", 0, 0)]
    [InlineData("per minute", 4, 4)]
    [InlineData("per minute", 10, 10)]
    [InlineData("per minute", 11, null)]
    [InlineData("per day", 1, null)]
    [InlineData("per day", null, null)]
    [InlineData("Too many requests", 1, null)]
    public void Un_seul_nouvel_essai_pour_une_limite_par_minute_breve(string corps, int? reessayerApres, int? attendue) =>
        Assert.Equal(
            Secondes(attendue),
            LimiteDebit.NouvelEssai(LimiteDebit.Classer(HttpStatusCode.TooManyRequests, corps, Secondes(reessayerApres), Quota("minute"))!));

    [Fact]
    public void Panne_typee_trouvee_dans_la_chaine_des_causes()
    {
        var echec = new EchecAlbert(ClassePanne.QuotaJour, null, R1);
        var panne = new PanneAlbert(echec, "Albert : QuotaJour (HTTP 429) : essai", new TimeoutException());

        Assert.Same(echec, LimiteDebit.Classer(panne));
        Assert.Same(echec, LimiteDebit.Classer(new InvalidOperationException("enveloppe", panne)));
        Assert.Same(echec, LimiteDebit.Classer(new AggregateException(panne)));
        Assert.Equal("Albert : QuotaJour (HTTP 429) : essai", panne.Message);
        Assert.IsType<TimeoutException>(panne.InnerException);
    }

    [Fact]
    public void Delai_depasse_albert_injoignable()
    {
        Assert.Same(EchecAlbert.Reseau, LimiteDebit.Classer(new TimeoutException()));
        Assert.Same(EchecAlbert.Reseau, LimiteDebit.Classer(new TaskCanceledException("Délai de 60 s dépassé.", new TimeoutException())));
    }

    /// <summary>Toute autre exception reste une panne technique : HttpRequestException brute comprise (DEB-Q22 inchangé).</summary>
    [Fact]
    public void Autre_exception_non_classee()
    {
        Assert.Null(LimiteDebit.Classer(null));
        Assert.Null(LimiteDebit.Classer(new InvalidOperationException("L'IA a rendu une réponse vide.")));
        Assert.Null(LimiteDebit.Classer(new HttpRequestException("Fournisseur d'IA injoignable (essai).")));
        Assert.Null(LimiteDebit.Classer(new OperationCanceledException()));
    }

    [Fact]
    public void Bornes_et_constantes()
    {
        Assert.Equal((TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(2)), (LimiteDebit.AttenteMaximale, LimiteDebit.AttenteParDefaut));
        Assert.Equal("too busy", LimiteDebit.MarqueSaturation);
        Assert.Equal((ClassePanne.Reseau, (TimeSpan?)null, (DateTimeOffset?)null), (EchecAlbert.Reseau.Classe, EchecAlbert.Reseau.Delai, EchecAlbert.Reseau.RemiseAZero));
    }
}
