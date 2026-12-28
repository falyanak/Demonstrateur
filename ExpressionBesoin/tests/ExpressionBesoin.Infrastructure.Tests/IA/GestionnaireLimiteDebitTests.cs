using System.Net;
using System.Text;
using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Maillon HTTP du nouvel essai et des pannes typées (DEB-Q87 ; lot K5 : DEB-Q327, DEB-Q331), éprouvé sur un faux
/// fournisseur, attentes relevées sans attendre.
/// </summary>
public sealed class GestionnaireLimiteDebitTests
{
    private readonly List<TimeSpan> _attentes = [];

    private HttpMessageInvoker Invocateur(FauxFournisseurIA faux) =>
        new(new GestionnaireLimiteDebit((attente, _) =>
        {
            _attentes.Add(attente);
            return Task.CompletedTask;
        })
        {
            InnerHandler = faux,
        });

    private static HttpRequestMessage Requete()
    {
        var requete = new HttpRequestMessage(HttpMethod.Post, "https://albert.test/v1/chat/completions")
        {
            Content = new StringContent("{\"model\":\"m\"}", Encoding.UTF8, "application/json"),
        };
        requete.Headers.Add(FauxFournisseurIA.EnTeteEssai, "1");
        return requete;
    }

    /// <summary>Réponse d'Albert portant <c>Date</c> et des en-têtes <c>x-ratelimit-*</c>.</summary>
    private static HttpResponseMessage AvecEnTetes(HttpResponseMessage reponse, DateTimeOffset date, params (string Nom, string Valeur)[] enTetes)
    {
        reponse.Headers.Date = date;
        foreach (var (nom, valeur) in enTetes)
        {
            reponse.Headers.TryAddWithoutValidation(nom, valeur);
        }

        return reponse;
    }

    private async Task<PanneAlbert> Panne(FauxFournisseurIA faux)
    {
        using var invocateur = Invocateur(faux);
        return await Assert.ThrowsAsync<PanneAlbert>(async () => await invocateur.SendAsync(Requete(), Essais.Annulation));
    }

    private static (ClassePanne, TimeSpan?, DateTimeOffset?) Champs(PanneAlbert panne) =>
        (panne.Echec.Classe, panne.Echec.Delai, panne.Echec.RemiseAZero);

    [Fact]
    public async Task Reponse_ordinaire_transmise_requete_copiee_a_l_identique()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.OK, "{}"));
        using var invocateur = Invocateur(faux);

        using var reponse = await invocateur.SendAsync(Requete(), Essais.Annulation);

        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
        var recue = Assert.Single(faux.Requetes);
        Assert.Equal(
            new RequeteRecue(HttpMethod.Post, new Uri("https://albert.test/v1/chat/completions"), null, "1", "application/json; charset=utf-8", "{\"model\":\"m\"}"),
            recue);
        Assert.Empty(_attentes);
    }

    [Fact]
    public async Task Requete_sans_contenu()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.OK, "{}"));
        using var invocateur = Invocateur(faux);

        using var reponse = await invocateur.SendAsync(new HttpRequestMessage(HttpMethod.Get, "https://albert.test/v1/models"), Essais.Annulation);

        Assert.Equal(new RequeteRecue(HttpMethod.Get, new Uri("https://albert.test/v1/models"), null, null, null, null), Assert.Single(faux.Requetes));
    }

    [Theory]
    [InlineData(4, 4)]
    [InlineData(null, 2)]
    public async Task Limite_par_minute_un_nouvel_essai_apres_l_attente(int? reessayerApres, int attente)
    {
        var faux = new FauxFournisseurIA(
            () => FauxFournisseurIA.Reponse(HttpStatusCode.TooManyRequests, FauxFournisseurIA.LimiteMinute, reessayerApres is { } s ? TimeSpan.FromSeconds(s) : null),
            () => FauxFournisseurIA.Reponse(HttpStatusCode.OK, "{\"ok\":true}"));
        using var invocateur = Invocateur(faux);

        using var reponse = await invocateur.SendAsync(Requete(), Essais.Annulation);

        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
        Assert.Equal("{\"ok\":true}", await reponse.Content.ReadAsStringAsync(Essais.Annulation));
        Assert.Equal(new[] { TimeSpan.FromSeconds(attente) }, _attentes);
        Assert.Equal(2, faux.Requetes.Count);
        Assert.Equal(faux.Requetes[0], faux.Requetes[1]);
    }

    /// <summary>DEB-Q331 : 503 « Model is too busy », même règle que la minute : un nouvel essai si l'attente est brève.</summary>
    [Fact]
    public async Task Modele_sature_un_nouvel_essai_apres_l_attente()
    {
        var faux = new FauxFournisseurIA(
            () => FauxFournisseurIA.Reponse(HttpStatusCode.ServiceUnavailable, "{\"detail\":\"Model is too busy\"}", TimeSpan.FromSeconds(3)),
            () => FauxFournisseurIA.Reponse(HttpStatusCode.OK, "{\"ok\":true}"));
        using var invocateur = Invocateur(faux);

        using var reponse = await invocateur.SendAsync(Requete(), Essais.Annulation);

        Assert.Equal("{\"ok\":true}", await reponse.Content.ReadAsStringAsync(Essais.Annulation));
        Assert.Equal(new[] { TimeSpan.FromSeconds(3) }, _attentes);
        Assert.Equal(faux.Requetes[0], faux.Requetes[1]);
    }

    /// <summary>Sans nouvel essai, le 429 devient une panne TYPÉE (lot K5) ; message du journal : classe, statut, taille du corps (JL1).</summary>
    [Theory]
    [InlineData(FauxFournisseurIA.LimiteJour, 1, ClassePanne.QuotaJour, null)]
    [InlineData(FauxFournisseurIA.LimiteMinute, 11, ClassePanne.QuotaMinute, 11)]
    [InlineData("Too many requests", 1, ClassePanne.QuotaFenetreInconnue, null)]
    public async Task Sans_nouvel_essai_le_429_est_une_panne_typee(string corps, int reessayerApres, ClassePanne classe, int? delai)
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.TooManyRequests, corps, TimeSpan.FromSeconds(reessayerApres)));

        var panne = await Panne(faux);

        Assert.Equal((classe, delai is { } s ? TimeSpan.FromSeconds(s) : (TimeSpan?)null, (DateTimeOffset?)null), Champs(panne));
        Assert.Equal($"Albert : {classe} (HTTP 429) : corps de {corps.Length} caractère(s)", panne.Message);
        Assert.Single(faux.Requetes);
        Assert.Empty(_attentes);
    }

    /// <summary>Quota du jour : instant de remise à zéro = <c>Date</c> + durée de <c>reset</c> (plan-v4 §3.3).</summary>
    [Fact]
    public async Task Quota_du_jour_remise_a_zero_lue_dans_les_en_tetes()
    {
        var faux = new FauxFournisseurIA(() => AvecEnTetes(
            FauxFournisseurIA.Reponse(HttpStatusCode.TooManyRequests, FauxFournisseurIA.LimiteJour),
            new DateTimeOffset(2026, 11, 21, 9, 0, 0, TimeSpan.Zero),
            ("x-ratelimit-remaining-requests", "0"),
            ("x-ratelimit-reset-requests", "15h0m0s")));

        var panne = await Panne(faux);

        Assert.Equal(
            (ClassePanne.QuotaJour, (TimeSpan?)null, (DateTimeOffset?)new DateTimeOffset(2026, 11, 22, 0, 0, 0, TimeSpan.Zero)),
            Champs(panne));
    }

    [Fact]
    public async Task Modele_sature_longtemps_panne_typee_sans_nouvel_essai()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.ServiceUnavailable, "Model is too busy", TimeSpan.FromSeconds(20)));

        var panne = await Panne(faux);

        Assert.Equal((ClassePanne.Saturation, (TimeSpan?)TimeSpan.FromSeconds(20), (DateTimeOffset?)null), Champs(panne));
        Assert.Single(faux.Requetes);
        Assert.Empty(_attentes);
    }

    [Fact]
    public async Task Proxy_407_albert_injoignable()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.ProxyAuthenticationRequired, ""));

        var panne = await Panne(faux);

        Assert.Same(EchecAlbert.Reseau, panne.Echec);
        Assert.Equal("Albert : Reseau (HTTP 407) : corps de 0 caractère(s)", panne.Message);
    }

    [Fact]
    public async Task Exception_reseau_albert_injoignable_cause_gardee()
    {
        var cause = new HttpRequestException("Aucun hôte connu (essai).");
        var faux = new FauxFournisseurIA(() => throw cause);

        var panne = await Panne(faux);

        Assert.Same(EchecAlbert.Reseau, panne.Echec);
        Assert.Same(cause, panne.InnerException);
        Assert.Equal("Albert injoignable (réseau ou proxy) : Aucun hôte connu (essai).", panne.Message);
    }

    [Fact]
    public async Task Exception_reseau_au_nouvel_essai()
    {
        var faux = new FauxFournisseurIA(
            () => FauxFournisseurIA.Reponse(HttpStatusCode.TooManyRequests, FauxFournisseurIA.LimiteMinute, TimeSpan.FromSeconds(1)),
            () => throw new HttpRequestException("Connexion refusée (essai)."));

        var panne = await Panne(faux);

        Assert.Same(EchecAlbert.Reseau, panne.Echec);
        Assert.Equal(2, faux.Requetes.Count);
    }

    [Fact]
    public async Task Un_seul_nouvel_essai_meme_si_la_limite_persiste()
    {
        var faux = new FauxFournisseurIA(
            () => FauxFournisseurIA.Reponse(HttpStatusCode.TooManyRequests, FauxFournisseurIA.LimiteMinute, TimeSpan.FromSeconds(1)),
            () => FauxFournisseurIA.Reponse(HttpStatusCode.TooManyRequests, FauxFournisseurIA.LimiteMinute, TimeSpan.FromSeconds(1)));

        var panne = await Panne(faux);

        Assert.Equal((ClassePanne.QuotaMinute, (TimeSpan?)TimeSpan.FromSeconds(1), (DateTimeOffset?)null), Champs(panne));
        Assert.Equal(2, faux.Requetes.Count);
        Assert.Equal(new[] { TimeSpan.FromSeconds(1) }, _attentes);
    }

    /// <summary>Statut non classé : la réponse passe, corps lisible par le client, comme avant K5 (panne.technique).</summary>
    [Fact]
    public async Task Erreur_non_classee_rendue_corps_lisible()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.BadRequest, "{\"detail\":\"erreur\"}"));
        using var invocateur = Invocateur(faux);

        using var reponse = await invocateur.SendAsync(Requete(), Essais.Annulation);

        Assert.Equal(HttpStatusCode.BadRequest, reponse.StatusCode);
        Assert.Equal("{\"detail\":\"erreur\"}", await reponse.Content.ReadAsStringAsync(Essais.Annulation));
        Assert.Single(faux.Requetes);
    }

    [Fact]
    public async Task Second_echec_non_classe_rendu_tel_quel()
    {
        var faux = new FauxFournisseurIA(
            () => FauxFournisseurIA.Reponse(HttpStatusCode.ServiceUnavailable, "Model is too busy", TimeSpan.FromSeconds(1)),
            () => FauxFournisseurIA.Reponse(HttpStatusCode.BadRequest, "{\"detail\":\"erreur\"}"));
        using var invocateur = Invocateur(faux);

        using var reponse = await invocateur.SendAsync(Requete(), Essais.Annulation);

        Assert.Equal(HttpStatusCode.BadRequest, reponse.StatusCode);
        Assert.Equal("{\"detail\":\"erreur\"}", await reponse.Content.ReadAsStringAsync(Essais.Annulation));
        Assert.Equal(new[] { TimeSpan.FromSeconds(1) }, _attentes);
    }

    /// <summary>Albert en panne (DEB-A41, DEB-Q449) : panne typée au premier échec, sans nouvel essai ni attente.</summary>
    [Fact]
    public async Task Panne_du_fournisseur_levee_sans_nouvel_essai()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.BadGateway, "<html>502 Bad Gateway</html>"));

        var panne = await Panne(faux);

        Assert.Same(EchecAlbert.Fournisseur, panne.Echec);
        Assert.Equal("Albert : Fournisseur (HTTP 502) : corps de 28 caractère(s)", panne.Message);
        Assert.Single(faux.Requetes);
        Assert.Empty(_attentes);
    }

    [Fact]
    public async Task Saturation_puis_panne_du_fournisseur()
    {
        var faux = new FauxFournisseurIA(
            () => FauxFournisseurIA.Reponse(HttpStatusCode.ServiceUnavailable, "Model is too busy", TimeSpan.FromSeconds(1)),
            () => FauxFournisseurIA.Reponse(HttpStatusCode.InternalServerError, "{\"detail\":\"erreur\"}"));

        var panne = await Panne(faux);

        Assert.Same(EchecAlbert.Fournisseur, panne.Echec);
        Assert.Equal(2, faux.Requetes.Count);
    }
}
