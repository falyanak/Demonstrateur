using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Login Windows du créateur (chantier Y, lot Y1, DEB-Q306) : lu de l'identité par <see cref="Fiche.LoginCreateur"/>,
/// porté par l'en-tête, posé une fois et jamais changé par le cycle de la fiche. Attendus écrits d'après la décision.
/// </summary>
public sealed class CreateurTests
{
    private const string Login = @"ESSAI\agent.essai";

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("\t\r\n", null)]
    [InlineData(Login, Login)]
    [InlineData("  " + Login + " ", Login)]
    [InlineData(@"ÉQUIPE\zoé.lambert", @"ÉQUIPE\zoé.lambert")]
    [InlineData("agent", "agent")]
    public void LoginCreateur_retire_les_espaces_de_bord_et_n_invente_rien(string? nom, string? attendu)
    {
        Assert.Equal(attendu, Fiche.LoginCreateur(nom));
    }

    [Fact]
    public void En_tete_sans_login_comme_une_fiche_anterieure_a_Y()
    {
        Assert.Null(EnTeteFictif.CreePar);
        Assert.Null(Brouillon().EnTete.CreePar);
    }

    [Fact]
    public void Creer_garde_le_login_de_l_en_tete_qui_compte_dans_l_egalite()
    {
        var avecLogin = EnTeteFictif with { CreePar = Login };

        Assert.Equal(Login, Fiche.Creer(Id, avecLogin).EnTete.CreePar);
        Assert.NotEqual(EnTeteFictif, avecLogin);
        Assert.NotEqual(Brouillon(), Fiche.Creer(Id, avecLogin));
    }

    /// <summary>Saisie, proposition acceptée, soumission, retour pour complément, reprise : l'en-tête n'est jamais changé.</summary>
    [Fact]
    public void Le_login_traverse_le_cycle_de_la_fiche_sans_changer()
    {
        var enTete = EnTeteFictif with { CreePar = Login };
        var fiche = Fiche.Creer(Id, enTete);
        foreach (var definition in Catalogue.Toutes)
        {
            if (definition.Obligatoire)
            {
                fiche = Saisir(fiche, definition.Rubrique, "valeur de " + definition.Code);
            }
        }

        fiche = Proposer(fiche, Rubrique.Contraintes, "Avant juin");
        fiche = Valeur(Fiche.AccepterProposition(fiche, Rubrique.Contraintes));
        Assert.Equal(enTete, fiche.EnTete);

        fiche = Valeur(Cycle.Soumettre(fiche, true, "EB-2026-0001", Maintenant));
        Assert.Equal(enTete, fiche.EnTete);

        fiche = Valeur(Cycle.Decider(fiche, TypeDecision.DemanderComplements, "Chef Fictif", "Préciser", Maintenant.AddHours(1)));
        Assert.Equal(enTete, fiche.EnTete);

        fiche = Valeur(Cycle.Reprendre(fiche));
        Assert.Equal(enTete, fiche.EnTete);
        Assert.Equal(Login, fiche.EnTete.CreePar);
    }
}
