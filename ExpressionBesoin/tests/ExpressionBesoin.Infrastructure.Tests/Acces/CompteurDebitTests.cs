using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Acces;

namespace ExpressionBesoin.Infrastructure.Tests.Acces;

/// <summary>
/// État de la limite de débit (lot AC3, DEB-Q436) : ce que la coquille ajoute à la décision pure (comptes séparés par
/// personne et par usage, horloge, requêtes simultanées).
/// </summary>
public sealed class CompteurDebitTests
{
    private static readonly Personne Camille = new(@"ESSAI\camille");

    private sealed class HorlogeReglable : TimeProvider
    {
        public DateTimeOffset Maintenant { get; set; } = new(2026, 12, 25, 9, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Maintenant;
    }

    private static LimitesDebit Limites(int tours, int dictees) =>
        new(
            ListeImmuable<FenetreDebit>.De([new FenetreDebit(DecisionsDebit.Minute, tours)]),
            ListeImmuable<FenetreDebit>.De([new FenetreDebit(DecisionsDebit.Minute, dictees)]));

    [Fact]
    public void Limite_atteinte_puis_rouverte_a_l_heure_de_l_horloge()
    {
        var horloge = new HorlogeReglable();
        var compteur = new CompteurDebit(horloge, Limites(1, 1));

        Assert.Null(compteur.Passer(UsageDebit.Tour, Camille));
        horloge.Maintenant += TimeSpan.FromSeconds(45);
        Assert.Equal(TimeSpan.FromSeconds(15), compteur.Passer(UsageDebit.Tour, Camille)?.Attente);
        horloge.Maintenant += TimeSpan.FromSeconds(15);
        Assert.Null(compteur.Passer(UsageDebit.Tour, Camille));
    }

    [Fact]
    public void Comptes_separes_par_personne_et_par_usage_casse_du_login_ignoree()
    {
        var compteur = new CompteurDebit(new HorlogeReglable(), Limites(1, 1));

        Assert.Null(compteur.Passer(UsageDebit.Tour, Camille));
        Assert.Null(compteur.Passer(UsageDebit.Dictee, Camille));
        Assert.Null(compteur.Passer(UsageDebit.Tour, new Personne(@"ESSAI\dominique")));
        Assert.Null(compteur.Passer(UsageDebit.Tour, new Personne(null)));
        Assert.Equal(UsageDebit.Tour, compteur.Passer(UsageDebit.Tour, new Personne(@"essai\CAMILLE"))?.Usage);
        Assert.NotNull(compteur.Passer(UsageDebit.Tour, new Personne(null)));
    }

    /// <summary>
    /// Écrivains concurrents (plan-v6 §3.5) : huit fils partent ensemble d'une barrière et demandent chacun cinquante
    /// passages ; il y a exactement autant d'admis que de places.
    /// </summary>
    [Fact]
    public async Task Requetes_simultanees_jamais_plus_d_admis_que_de_places()
    {
        const int Fils = 8;
        var compteur = new CompteurDebit(new HorlogeReglable(), Limites(100, 1));
        using var depart = new Barrier(Fils);
        var admis = 0;

        var fils = Enumerable.Range(0, Fils).Select(_ => Task.Factory.StartNew(
            () =>
            {
                Assert.True(depart.SignalAndWait(TimeSpan.FromSeconds(10)));
                for (var i = 0; i < 50; i++)
                {
                    if (compteur.Passer(UsageDebit.Tour, Camille) is null)
                    {
                        Interlocked.Increment(ref admis);
                    }
                }
            },
            TaskCreationOptions.LongRunning));
        await Task.WhenAll(fils).WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);

        Assert.Equal(100, admis);
    }
}
