using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>Droits sur une fiche (lot AC2, DEB-Q435) : table de vérité créateur × personne.</summary>
public sealed class DroitsTests
{
    private static FicheBesoin CreeePar(string? login) => Fiche.Creer(Id, EnTeteFictif with { CreePar = login });

    [Theory]
    [InlineData(@"ESSAI\camille", @"ESSAI\camille", true)]
    [InlineData(@"ESSAI\camille", @"essai\CAMILLE", true)]
    [InlineData(@"ESSAI\camille", @"  ESSAI\camille ", true)]
    [InlineData(@"ESSAI\camille", @"ESSAI\dominique", false)]
    [InlineData(@"ESSAI\camille", @"AUTRE\camille", false)]
    [InlineData(@"ESSAI\camille", "camille", false)]
    [InlineData(@"ESSAI\camille", null, false)]
    [InlineData(@"ESSAI\camille", " ", false)]
    [InlineData(null, @"ESSAI\dominique", true)]
    [InlineData(null, null, true)]
    public void Le_createur_seul_modifie_une_fiche_sans_login_est_ouverte(string? createur, string? nom, bool attendu)
    {
        var fiche = CreeePar(createur);
        var personne = Personne.De(nom);

        Assert.Equal(attendu, Droits.PeutModifier(fiche, personne));
        Assert.Equal(attendu ? "succès" : "fiche.autreAuteur", Droits.Exiger(fiche, personne).Match(rendue => rendue == fiche ? "succès" : "autre fiche", refus => refus.Code));
    }

    [Fact]
    public void Le_refus_ne_nomme_personne() =>
        Assert.Equal("Cette fiche a été créée par une autre personne : elle est en lecture seule.", Droits.AutreAuteur.Message);
}
