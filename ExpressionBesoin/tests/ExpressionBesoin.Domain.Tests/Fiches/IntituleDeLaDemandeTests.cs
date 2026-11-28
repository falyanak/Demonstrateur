using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Intitulé tiré de la première demande (lot A8c, DEB-A11, DEB-Q162) : table de vérité, attendus écrits à la main ;
/// longueurs limites construites dans le test (100 et 101 caractères).
/// </summary>
public sealed class IntituleDeLaDemandeTests
{
    private const string Demande = "Je souhaite obtenir un prêt d'un disque dur";

    [Fact]
    public void Premiere_demande_courte_proposee_comme_intitule_rognee()
    {
        var propositions = Dialogue.IntituleDeLaDemande(Brouillon(), true, "  " + Demande + " \n", false);

        Assert.Equal(
            new[] { new PropositionRubrique(Rubrique.Intitule, new Proposition(Demande, "Reprend la demande de l'agent.")) },
            propositions.ToArray());
        Assert.Equal("Reprend la demande de l'agent.", Dialogue.JustificationIntitule);
        Assert.Equal(100, Dialogue.LongueurMaxIntitule);
    }

    [Fact]
    public void Demande_de_cent_caracteres_proposee_de_cent_un_non()
    {
        var cent = new string('a', 100);

        Assert.Equal(cent, Assert.Single(Dialogue.IntituleDeLaDemande(Brouillon(), true, cent, false)).Proposition.Valeur);
        Assert.Empty(Dialogue.IntituleDeLaDemande(Brouillon(), true, cent + "b", false));
    }

    [Theory]
    [InlineData("Mon PC ne s'allume plus.\nJ'ai essayé de le rebrancher.")]
    [InlineData("Mon PC ne s'allume plus.\r\nJ'ai essayé de le rebrancher.")]
    [InlineData("Mon PC ne s'allume plus.\rJ'ai essayé de le rebrancher.")]
    public void Demande_sur_plusieurs_lignes_rien_n_est_propose(string message)
    {
        Assert.Empty(Dialogue.IntituleDeLaDemande(Brouillon(), true, message, false));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Demande_blanche_rien_n_est_propose(string message)
    {
        Assert.Empty(Dialogue.IntituleDeLaDemande(Brouillon(), true, message, false));
    }

    [Fact]
    public void Apres_le_premier_message_rien_n_est_propose()
    {
        Assert.Empty(Dialogue.IntituleDeLaDemande(Brouillon(), false, Demande, false));
    }

    [Fact]
    public void Hors_perimetre_rien_n_est_propose()
    {
        Assert.Empty(Dialogue.IntituleDeLaDemande(Brouillon(), true, "je demande un prêt d'un vélo", true));
    }

    /// <summary>L'IA a proposé un intitulé : sa proposition est gardée.</summary>
    [Fact]
    public void Intitule_deja_propose_rien_n_est_ajoute()
    {
        var fiche = Proposer(Brouillon(), Rubrique.Intitule, "Prêt d'un disque dur");

        Assert.Empty(Dialogue.IntituleDeLaDemande(fiche, true, Demande, false));
    }

    [Fact]
    public void Intitule_deja_saisi_rien_n_est_ajoute()
    {
        var fiche = Saisir(Brouillon(), Rubrique.Intitule, "Prêt de disque");

        Assert.Empty(Dialogue.IntituleDeLaDemande(fiche, true, Demande, false));
    }
}
