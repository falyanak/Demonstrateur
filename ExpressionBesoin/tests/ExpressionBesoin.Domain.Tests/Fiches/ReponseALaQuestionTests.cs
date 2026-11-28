using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Garde-fou contre la question reposée en boucle (lot A8, DEB-A9, DEB-Q160) : la réponse de l'agent est proposée pour
/// la rubrique questionnée restée vide et sans proposition après la fusion. Table de vérité, attendus écrits à la main.
/// </summary>
public sealed class ReponseALaQuestionTests
{
    [Fact]
    public void Rubrique_questionnee_vide_et_sans_proposition_recoit_la_reponse_rognee()
    {
        var propositions = Dialogue.ReponseALaQuestion(Brouillon(), Rubrique.ResultatRecherche, "  gagner du temps \n", false);

        Assert.Equal(
            new[] { new PropositionRubrique(Rubrique.ResultatRecherche, new Proposition("gagner du temps", "Réponse de l'agent à la question posée.")) },
            propositions.ToArray());
        Assert.Equal("Réponse de l'agent à la question posée.", Dialogue.JustificationReponse);
    }

    [Fact]
    public void Reponse_hors_perimetre_rien_n_est_propose()
    {
        Assert.Empty(Dialogue.ReponseALaQuestion(Brouillon(), Rubrique.ResultatRecherche, "gagner du temps", true));
    }

    [Fact]
    public void Sans_rubrique_questionnee_rien_n_est_propose()
    {
        Assert.Empty(Dialogue.ReponseALaQuestion(Brouillon(), null, "gagner du temps", false));
    }

    /// <summary>La relance du résumé demande « résumé » : ce mot n'est pas un résumé (DEB-Q102).</summary>
    [Fact]
    public void Resume_questionne_rien_n_est_propose()
    {
        Assert.Empty(Dialogue.ReponseALaQuestion(Brouillon(), Rubrique.Resume, "résumé", false));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" \n\t ")]
    public void Reponse_blanche_rien_n_est_propose(string reponse)
    {
        Assert.Empty(Dialogue.ReponseALaQuestion(Brouillon(), Rubrique.ResultatRecherche, reponse, false));
    }

    /// <summary>L'IA a proposé pour la rubrique questionnée : sa proposition est gardée, rien ne s'y ajoute.</summary>
    [Fact]
    public void Rubrique_questionnee_deja_proposee_rien_n_est_propose()
    {
        var fiche = Proposer(Brouillon(), Rubrique.ResultatRecherche, "Gagner du temps de trajet");

        Assert.Empty(Dialogue.ReponseALaQuestion(fiche, Rubrique.ResultatRecherche, "gagner du temps", false));
    }

    /// <summary>L'agent a saisi la rubrique entre deux tours : sa valeur n'est jamais concurrencée.</summary>
    [Fact]
    public void Rubrique_questionnee_deja_saisie_rien_n_est_propose()
    {
        var fiche = Saisir(Brouillon(), Rubrique.ResultatRecherche, "Valeur saisie");

        Assert.Empty(Dialogue.ReponseALaQuestion(fiche, Rubrique.ResultatRecherche, "gagner du temps", false));
    }

    [Fact]
    public void Rubrique_questionnee_deja_acceptee_rien_n_est_propose()
    {
        var fiche = Valeur(Fiche.AccepterProposition(Proposer(Brouillon(), Rubrique.ResultatRecherche, "Gagner du temps"), Rubrique.ResultatRecherche));

        Assert.Empty(Dialogue.ReponseALaQuestion(fiche, Rubrique.ResultatRecherche, "gagner du temps", false));
    }
}
