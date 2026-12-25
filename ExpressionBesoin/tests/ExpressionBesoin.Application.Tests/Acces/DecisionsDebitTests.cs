using System.Collections.Immutable;
using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Application.Tests.Acces;

/// <summary>
/// Limite de débit par personne (lot AC3, DEB-Q436, DEB-Q437) : table de vérité de la décision PURE, instants en secondes
/// depuis une origine fixe, attentes calculées à la main.
/// </summary>
public sealed class DecisionsDebitTests
{
    private static readonly DateTimeOffset Origine = new(2026, 12, 25, 9, 0, 0, TimeSpan.Zero);

    private static readonly FenetreDebit ParMinute = new(DecisionsDebit.Minute, 2);

    private static readonly FenetreDebit ParJour = new(DecisionsDebit.Jour, 3);

    private static readonly ListeImmuable<FenetreDebit> Fenetres = ListeImmuable<FenetreDebit>.De([ParMinute, ParJour]);

    private static ImmutableArray<DateTimeOffset> Instants(params int[] secondes) =>
        [.. secondes.Select(seconde => Origine.AddSeconds(seconde))];

    private static VerdictDebit Juger(int maintenant, params int[] passages) =>
        DecisionsDebit.Juger(UsageDebit.Tour, Instants(passages), Origine.AddSeconds(maintenant), Fenetres);

    [Theory]
    [InlineData(0, new int[0], new[] { 0 })]
    [InlineData(10, new[] { 0 }, new[] { 0, 10 })]
    [InlineData(10, new[] { 10 }, new[] { 10, 10 })]
    [InlineData(60, new[] { 0, 30 }, new[] { 0, 30, 60 })]
    [InlineData(86_400, new[] { 0, 100, 200 }, new[] { 100, 200, 86_400 })]
    [InlineData(200_000, new[] { 0, 100, 200 }, new[] { 200_000 })]
    public void Admis_et_compte_les_passages_sortis_oublies(int maintenant, int[] passages, int[] gardes)
    {
        var verdict = Juger(maintenant, passages);

        Assert.Null(verdict.Depassement);
        Assert.Equal(Instants(gardes).ToArray(), verdict.Passages.ToArray());
    }

    /// <summary>Un refus n'est pas compté : la liste des passages ne s'allonge pas, insister ne coûte rien.</summary>
    [Theory]
    [InlineData(59, new[] { 0, 30 }, 60, 1)]
    [InlineData(31, new[] { 0, 30 }, 60, 29)]
    [InlineData(30, new[] { 30, 30 }, 60, 60)]
    [InlineData(500, new[] { 0, 100, 200 }, 86_400, 85_900)]
    [InlineData(210, new[] { 0, 200, 205 }, 86_400, 86_190)]
    [InlineData(86_399, new[] { 0, 86_380, 86_390 }, 60, 41)]
    public void Refuse_sans_compter_la_plus_longue_attente(int maintenant, int[] passages, int fenetre, int attente)
    {
        var verdict = Juger(maintenant, passages);

        Assert.Equal(
            new DepassementDebit(UsageDebit.Tour, fenetre == 60 ? ParMinute : ParJour, TimeSpan.FromSeconds(attente)),
            verdict.Depassement);
        Assert.Equal(Instants(passages).ToArray(), verdict.Passages.ToArray());
        Assert.Null(Juger(maintenant + attente, passages).Depassement);
    }

    /// <summary>Six tours par minute sans relâche (DEB-Q437) : 60 admis en vingt-quatre heures, jamais davantage.</summary>
    [Fact]
    public void Valeurs_des_serveurs_soixante_tours_par_jour_au_plus()
    {
        var fenetres = ListeImmuable<FenetreDebit>.De([new FenetreDebit(DecisionsDebit.Minute, 6), new FenetreDebit(DecisionsDebit.Jour, 60)]);
        var passages = ImmutableArray<DateTimeOffset>.Empty;
        var admis = 0;
        for (var seconde = 0; seconde < 86_400; seconde += 10)
        {
            var verdict = DecisionsDebit.Juger(UsageDebit.Tour, passages, Origine.AddSeconds(seconde), fenetres);
            passages = verdict.Passages;
            admis += verdict.Depassement is null ? 1 : 0;
        }

        Assert.Equal((60, 60), (admis, passages.Length));
    }

    [Theory]
    [InlineData(UsageDebit.Tour, 60, 6, 12, "Trop de demandes à l'assistant : 6 au plus par minute et par personne. Réessayez dans 12 s.")]
    [InlineData(UsageDebit.Tour, 86_400, 60, 11_100, "Trop de demandes à l'assistant : 60 au plus par 24 heures et par personne. Réessayez dans 3 h 05.")]
    [InlineData(UsageDebit.Dictee, 60, 10, 60, "Trop de dictées : 10 au plus par minute et par personne. Réessayez dans 60 s.")]
    public void Refus_affichable(UsageDebit usage, int duree, int maximum, int attente, string message) =>
        Assert.Equal(
            new Refus("debit.depasse", message),
            DecisionsDebit.Refuser(new DepassementDebit(usage, new FenetreDebit(TimeSpan.FromSeconds(duree), maximum), TimeSpan.FromSeconds(attente))));

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1_000, 1)]
    [InlineData(1_001, 2)]
    [InlineData(59_999, 60)]
    public void Secondes_arrondies_au_dessus(int millisecondes, int attendues) =>
        Assert.Equal(attendues, DecisionsDebit.Secondes(TimeSpan.FromMilliseconds(millisecondes)));

    [Theory]
    [InlineData(1, "1 s")]
    [InlineData(90, "90 s")]
    [InlineData(91, "2 min")]
    [InlineData(120, "2 min")]
    [InlineData(3_540, "59 min")]
    [InlineData(3_541, "1 h")]
    [InlineData(3_601, "1 h 01")]
    [InlineData(86_400, "24 h")]
    public void Duree_lisible(int secondes, string attendue) => Assert.Equal(attendue, DecisionsDebit.Duree(secondes));

    [Fact]
    public void Limites_par_usage()
    {
        var limites = new LimitesDebit(Fenetres, ListeImmuable<FenetreDebit>.De([ParMinute]));

        Assert.Same(limites.Tours, limites.De(UsageDebit.Tour));
        Assert.Same(limites.Dictees, limites.De(UsageDebit.Dictee));
        Assert.Throws<ArgumentOutOfRangeException>(() => limites.De((UsageDebit)9));
    }
}
