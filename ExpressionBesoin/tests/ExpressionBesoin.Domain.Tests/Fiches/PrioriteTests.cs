using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.EssaisIncident;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot U2 : priorité d'un incident, matrice impact × urgence (DEB-Q281, plan-v3 §8.2). Tables attendues calculées par une
/// réplique Python indépendante (<c>verification\replique_u2.py</c> : urgence unique sur toutes les complétions des faits
/// inconnus), jamais recopiées de la sortie du code.
/// </summary>
public sealed class PrioriteTests
{
    /// <summary>Urgence des 27 combinaisons (H haute, M moyenne, B basse, « ? » non fixée), ordre de <c>CombinaisonsUrgence</c>.</summary>
    private const string TableUrgence = "?H??H??H??H??HMHHH?HB?HB?HB";

    /// <summary>Priorité des 108 combinaisons (Q à qualifier, 1 à 4), ordre de <c>Combinaisons</c>.</summary>
    private const string TablePriorite = "QQQQQQQQQQQQQQQQQQQQQQQQQQQQ3QQ3QQ3QQ3QQ34333Q34Q34Q34Q2QQ2QQ2QQ2QQ23222Q24Q24Q24Q1QQ1QQ1QQ1QQ12111Q13Q13Q13";

    private static char CodeUrgence(Urgence? urgence) => urgence is { } u ? "HMB"[(int)u] : '?';

    private static char CodePriorite(Priorite priorite) => "Q1234"[(int)priorite];

    [Fact]
    public void Urgence_des_27_combinaisons()
    {
        var obtenue = string.Concat(CombinaisonsUrgence().Select(faits => CodeUrgence(Priorites.UrgenceDe(faits))));

        Assert.Equal(TableUrgence, obtenue);
    }

    [Fact]
    public void Priorite_des_108_combinaisons()
    {
        var obtenue = string.Concat(Combinaisons().Select(faits => CodePriorite(Priorites.Calculer(faits))));

        Assert.Equal(TablePriorite, obtenue);
    }

    [Theory]
    [InlineData(Impact.Tous, true, false, false, Priorite.P1)]
    [InlineData(Impact.Tous, true, true, false, Priorite.P2)]
    [InlineData(Impact.Tous, false, false, false, Priorite.P3)]
    [InlineData(Impact.Service, true, false, false, Priorite.P2)]
    [InlineData(Impact.Service, true, true, false, Priorite.P3)]
    [InlineData(Impact.Service, false, true, false, Priorite.P4)]
    [InlineData(Impact.Personne, true, false, false, Priorite.P3)]
    [InlineData(Impact.Personne, true, true, false, Priorite.P4)]
    [InlineData(Impact.Personne, false, false, false, Priorite.P4)]
    public void Matrice_impact_par_urgence(Impact impact, bool bloque, bool contournement, bool securite, Priorite attendue)
    {
        Assert.Equal(attendue, Priorites.Calculer(new Faits(impact, bloque, contournement, securite)));
    }

    [Theory]
    [InlineData(Impact.Tous, Priorite.P1)]
    [InlineData(Impact.Service, Priorite.P2)]
    [InlineData(Impact.Personne, Priorite.P3)]
    public void Securite_rend_l_urgence_haute_sans_autre_fait(Impact impact, Priorite attendue)
    {
        Assert.Equal(attendue, Priorites.Calculer(new Faits(impact, null, null, true)));
    }

    [Fact]
    public void Aucun_fait_a_qualifier()
    {
        Assert.Equal(Priorite.AQualifier, Priorites.Calculer(Faits.Aucun));
        Assert.Null(Priorites.UrgenceDe(Faits.Aucun));
    }

    [Fact]
    public void Urgence_moyenne_ou_basse_non_fixee_reste_a_qualifier_meme_pour_une_personne()
    {
        // Personne × moyenne et personne × basse donnent toutes deux P4, mais l'urgence n'est pas fixée : jamais devinée.
        Assert.Equal(Priorite.AQualifier, Priorites.Calculer(new Faits(Impact.Personne, null, true, false)));
    }

    [Fact]
    public void Priorite_d_une_demande_nulle_d_un_incident_calculee()
    {
        Assert.Null(Priorites.De(Essais.Brouillon()));
        Assert.Equal(Priorite.AQualifier, Priorites.De(Incident(Faits.Aucun)));
        Assert.Equal(Priorite.P2, Priorites.De(Incident(new Faits(Impact.Service, true, false, null))));
    }
}
