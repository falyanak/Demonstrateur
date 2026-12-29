using System.Net;
using ExpressionBesoin.Infrastructure.IA;
using Microsoft.Extensions.Logging;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>Horloge d'essai que le test avance.</summary>
internal sealed class HorlogeReglable(DateTimeOffset maintenant) : TimeProvider
{
    public DateTimeOffset Maintenant { get; set; } = maintenant;

    public override DateTimeOffset GetUtcNow() => Maintenant;
}

/// <summary>
/// Source du reste du jour (lot K5, DEB-Q329) éprouvée SANS réseau : requête au contrat de <c>GET /v1/limits</c>, cache
/// d'une minute pour un quota lu et de 10 s pour un échec (lot K6b, DEB-Q348), panne ou corps illisible → « indisponible »
/// journalisée (DEB-Q349), délai du profil (DEB-Q347), annulation de la requête rendue telle quelle. Une requête de trop
/// fait échouer le test (faux fournisseur).
/// </summary>
public sealed class QuotaAlbertTests
{
    /// <summary>Fausse clé construite par concaténation : une archive ne la masque pas (règles §13).</summary>
    private static readonly OptionsIA Options = new(new Uri("https://albert.test/v1"), "gemma-4-31b-it", "cle-" + "essai");

    private readonly HorlogeReglable _horloge = new(new DateTimeOffset(2026, 12, 17, 22, 10, 9, TimeSpan.Zero));

    private readonly JournalEssai _journal = new();

    private static HttpResponseMessage Limites() => FauxFournisseurIA.Reponse(HttpStatusCode.OK, LimitesAlbertTests.Corps);

    private QuotaAlbertReel Source(FauxFournisseurIA faux) => QuotaAlbertReel.Creer(Options, faux, _horloge, _journal);

    private static (long?, long?, long?, long?) Champs(QuotaDuJour quota) =>
        (quota.Reste!.LimiteRequetes, quota.Reste.ResteRequetes, quota.Reste.LimiteTokens, quota.Reste.ResteTokens);

    /// <summary>Nom exact du profil, rendu sans aucun appel, donc aussi quand Albert est en panne (lot HY12, DEB-Q452).</summary>
    [Fact]
    public void Modele_du_profil_connu_sans_appel()
    {
        using var source = Source(new FauxFournisseurIA());

        Assert.Equal("gemma-4-31b-it", source.Modele);
        Assert.Null(new QuotaAlbertAbsent().Modele);
    }

    [Fact]
    public async Task Reste_du_jour_requete_au_contrat()
    {
        var faux = new FauxFournisseurIA(Limites);
        using var source = Source(faux);

        var quota = await source.Lire(Essais.Annulation);

        Assert.Equal(EtatQuota.Disponible, quota.Etat);
        Assert.Equal(((long?)500, (long?)328, (long?)2460000, (long?)2235695), Champs(quota));
        Assert.Equal(
            new RequeteRecue(HttpMethod.Get, new Uri("https://albert.test/v1/limits"), "Bearer cle-essai", null, null, null),
            Assert.Single(faux.Requetes));
        Assert.Empty(_journal.Ecritures);
    }

    [Fact]
    public async Task Au_plus_une_lecture_par_minute()
    {
        var faux = new FauxFournisseurIA(Limites, Limites);
        using var source = Source(faux);

        var premiere = await source.Lire(Essais.Annulation);
        _horloge.Maintenant = _horloge.Maintenant.AddSeconds(59);
        Assert.Same(premiere, await source.Lire(Essais.Annulation));
        Assert.Single(faux.Requetes);

        _horloge.Maintenant = _horloge.Maintenant.AddSeconds(1);
        Assert.NotSame(premiere, await source.Lire(Essais.Annulation));
        Assert.Equal(2, faux.Requetes.Count);
    }

    /// <summary>
    /// Un échec est gardé 10 s, pas une minute (DEB-Q348, révise DEB-Q335) : la connexion froide qui a coupé une lecture
    /// (DEB-A25) ne laisse plus « indisponible » à l'écran ; la lecture suivante, réussie, n'écrit rien au journal.
    /// </summary>
    [Fact]
    public async Task Statut_d_echec_indisponible_journalise_garde_dix_secondes()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.InternalServerError, "{\"detail\":\"erreur\"}"), Limites);
        using var source = Source(faux);

        Assert.Same(QuotaDuJour.Indisponible, await source.Lire(Essais.Annulation));
        _horloge.Maintenant = _horloge.Maintenant.AddMilliseconds(9999);
        Assert.Same(QuotaDuJour.Indisponible, await source.Lire(Essais.Annulation));
        Assert.Single(faux.Requetes);

        _horloge.Maintenant = _horloge.Maintenant.AddMilliseconds(1);
        Assert.Equal(EtatQuota.Disponible, (await source.Lire(Essais.Annulation)).Etat);

        Assert.Equal(2, faux.Requetes.Count);
        Assert.Equal((LogLevel.Warning, QuotaAlbertReel.MessagePanne), Assert.Single(_journal.Ecritures));
    }

    /// <summary>Corps illisible (DEB-Q349) : avertissement avec le statut et la longueur, jamais le contenu du corps.</summary>
    [Fact]
    public async Task Corps_illisible_indisponible_journalise_sans_le_contenu()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.OK, "<html>Bad Gateway</html>"));
        using var source = Source(faux);

        Assert.Same(QuotaDuJour.Indisponible, await source.Lire(Essais.Annulation));

        Assert.Equal(
            (LogLevel.Warning, QuotaAlbertReel.MessagePanne + " Statut 200, corps de 24 caractère(s)."),
            Assert.Single(_journal.Ecritures));
    }

    [Fact]
    public async Task Reseau_en_panne_indisponible_sans_journal_configure()
    {
        var faux = new FauxFournisseurIA(() => throw new HttpRequestException("Aucun hôte connu (essai)."));
        using var source = QuotaAlbertReel.Creer(Options, faux, _horloge);

        Assert.Same(QuotaDuJour.Indisponible, await source.Lire(Essais.Annulation));
    }

    /// <summary>Délai dépassé (annulation qui ne vient pas de la requête) : panne, donc « indisponible ».</summary>
    [Fact]
    public async Task Delai_depasse_indisponible()
    {
        var faux = new FauxFournisseurIA(() => throw new TaskCanceledException("Délai dépassé (essai)."));
        using var source = Source(faux);

        Assert.Same(QuotaDuJour.Indisponible, await source.Lire(Essais.Annulation));
        Assert.Single(_journal.Ecritures);
    }

    /// <summary>L'agent quitte la page : l'annulation passe, rien n'est gardé ni journalisé ; la lecture suivante interroge.</summary>
    [Fact]
    public async Task Annulation_de_la_requete_rendue_rien_garde()
    {
        using var annulation = new CancellationTokenSource();
        var faux = new FauxFournisseurIA(
            () =>
            {
                annulation.Cancel();
                throw new OperationCanceledException(annulation.Token);
            },
            Limites);
        using var source = Source(faux);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await source.Lire(annulation.Token));

        Assert.Equal(EtatQuota.Disponible, (await source.Lire(Essais.Annulation)).Etat);
        Assert.Equal(2, faux.Requetes.Count);
        Assert.Empty(_journal.Ecritures);
    }

    /// <summary>Transport partagé (lot G1, DEB-Q242) : libérer la source ne libère pas le transport.</summary>
    [Fact]
    public async Task Transport_partage_jamais_libere()
    {
        var faux = new FauxFournisseurIA(Limites);
        using (var source = Source(faux))
        {
            await source.Lire(Essais.Annulation);
        }

        Assert.False(faux.Libere);
    }

    [Theory]
    [InlineData("https://albert.test/v1")]
    [InlineData("https://albert.test/v1/")]
    public void Adresse_sous_le_point_du_profil(string point) =>
        Assert.Equal(new Uri("https://albert.test/v1/limits"), QuotaAlbertReel.Adresse(new Uri(point)));

    /// <summary>Délai du profil, celui des tours (DEB-Q347) : jamais plus court que la connexion du transport (DEB-A25).</summary>
    [Fact]
    public void Delai_du_profil()
    {
        using var parDefaut = Source(new FauxFournisseurIA());
        using var regle = QuotaAlbertReel.Creer(
            new OptionsIA(new Uri("https://albert.test/v1"), "gemma-4-31b-it", "cle-" + "essai") { Delai = TimeSpan.FromSeconds(42) },
            new FauxFournisseurIA(),
            _horloge);

        Assert.Equal((OptionsIA.DelaiParDefaut, TimeSpan.FromSeconds(42)), (parDefaut.Delai, regle.Delai));
    }

    [Fact]
    public async Task Ia_sans_quota()
    {
        var absent = new QuotaAlbertAbsent();

        Assert.Same(QuotaDuJour.SansQuota, await absent.Lire(Essais.Annulation));
    }
}
