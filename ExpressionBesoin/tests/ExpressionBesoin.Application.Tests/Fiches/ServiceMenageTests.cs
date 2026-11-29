using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>Ménage des démonstrations (lot E3, DEB-Q148) : décision pure et coquille, sur la doublure du dépôt.</summary>
public sealed class ServiceMenageTests
{
    private static string Issue(Resultat<int> resultat) => resultat.Match(nombre => "supprimees:" + nombre, refus => refus.Code);

    [Fact]
    public void Permis_aucun_refus() => Assert.Null(DecisionsMenage.Verifier(true));

    [Fact]
    public void Non_permis_refus_menage_indisponible()
    {
        var refus = DecisionsMenage.Verifier(false);

        Assert.Same(DecisionsMenage.Indisponible, refus);
        Assert.Equal(
            ("menage.indisponible", "Suppression des fiches indisponible : elle n'est permise que sur le poste de démonstration."),
            (refus!.Code, refus.Message));
    }

    [Fact]
    public async Task Non_permis_le_depot_n_est_pas_appele_et_les_fiches_restent()
    {
        var depot = new DepotEnMemoire().Placer(Soumise());
        var service = new ServiceMenage(depot, permis: false);

        Assert.False(service.Permis);
        Assert.Equal("menage.indisponible", Issue(await service.ToutSupprimer(Annulation)));
        Assert.Equal(0, depot.Suppressions);
        Assert.NotNull(depot.FicheDe(Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Permis_toutes_les_fiches_supprimees_numerotation_repartie_de_zero(bool differe)
    {
        var autre = Fiche.Creer(IdAbsent, EnTeteFictif);
        var depot = new DepotEnMemoire(differe)
            .Placer(Soumise(), Historique(new Echange(AuteurEchange.Agent, "demande", CreeeLe)))
            .Placer(autre);
        var service = new ServiceMenage(depot, permis: true);

        Assert.True(service.Permis);
        Assert.Equal("EB-2026-0001", await depot.DernierNumero(Annulation));
        Assert.Equal("supprimees:2", Issue(await service.ToutSupprimer(Annulation)));
        Assert.Equal(1, depot.Suppressions);
        Assert.Equal(((FicheBesoin?)null, (FicheBesoin?)null), (depot.FicheDe(Id), depot.FicheDe(IdAbsent)));
        Assert.Empty(depot.HistoriqueDe(Id));
        Assert.Empty(await depot.Lister(Annulation));
        Assert.Null(await depot.DernierNumero(Annulation));
    }

    [Fact]
    public async Task Permis_sur_un_depot_vide_zero_fiche()
    {
        var depot = new DepotEnMemoire();

        Assert.Equal("supprimees:0", Issue(await new ServiceMenage(depot, permis: true).ToutSupprimer(Annulation)));
        Assert.Equal(1, depot.Suppressions);
    }
}
