using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot HY17 : « je ne sais pas » n'est la valeur d'aucune rubrique ; la rubrique est passée, puis réclamée avant le résumé.
/// Tables de vérité, attendus écrits à la main.
/// </summary>
public sealed class RubriquesPasseesTests
{
    private const string RelanceDeuxPassees =
        "Il reste à compléter : « Situation actuelle », « Critères de réussite ». Complétez la fiche quand vous le pourrez, puis envoyez « résumé ».";

    private static readonly GrilleObligatoires SansGrille = GrilleObligatoires.Aucune;

    /// <summary>Rubriques obligatoires saisies, sauf le résumé et <paramref name="vides"/>.</summary>
    private static FicheBesoin SaufResumeEt(params Rubrique[] vides)
    {
        var fiche = Brouillon();
        foreach (var rubrique in Catalogue.OrdreQuestionnement)
        {
            if (rubrique != Rubrique.Resume && !vides.Contains(rubrique))
            {
                fiche = Saisir(fiche, rubrique, "valeur");
            }
        }

        return fiche;
    }

    private static FicheBesoin Passees(FicheBesoin fiche, params Rubrique[] rubriques) =>
        rubriques.Aggregate(fiche, (courante, rubrique) => Dialogue.Passer(courante, rubrique, "je ne sais pas", false));

    // --- Non-réponse ---

    [Theory]
    [InlineData("je ne sais pas", true)]
    [InlineData("Je ne sais pas.", true)]
    [InlineData("JE NE SAIS PAS ENCORE, désolée", true)]
    [InlineData("Je ne sais vraiment pas", true)]
    [InlineData("On ne sait pas", true)]
    [InlineData("Je n'ai pas d'idée", true)]
    [InlineData("Non, aucune idée !", true)]
    [InlineData("Je n'ai aucune idée", true)]
    [InlineData("J’en sais rien", true)]
    [InlineData("Je n'en sais rien pour l'instant", true)]
    [InlineData("Je ne sais plus", true)]
    [InlineData("Je l'ignore", true)]
    [InlineData("je ne sais pas, je ne sais pas", true)]
    [InlineData("?", true)]
    [InlineData(" - ", true)]
    [InlineData("", true)]
    [InlineData("Je ne sais pas qui d'autre l'utilise", false)]
    [InlineData("Je ne sais pas encore, à voir avec le chef", false)]
    [InlineData("Ça dépend des jours", false)]
    [InlineData("parfois", false)]
    [InlineData("non", false)]
    [InlineData("merci", false)]
    [InlineData("Je sais que c'est urgent", false)]
    [InlineData("aucune", false)]
    [InlineData("On ne sait rien", true)]
    [InlineData("Je sais", false)]
    [InlineData("pas mal", false)]
    [InlineData("aucune difficulté", false)]
    [InlineData("350", false)]
    public void Non_reponse_seulement_si_rien_d_autre_n_est_dit(string reponse, bool attendu) =>
        Assert.Equal(attendu, Incertitude.SansReponse(reponse));

    [Theory]
    [InlineData("je ne sais pas", true)]
    [InlineData("Résumé", true)]
    [InlineData("gagner du temps", false)]
    public void Texte_inexploitable(string texte, bool attendu)
    {
        Assert.Equal(attendu, Dialogue.Inexploitable(texte));
        Assert.Equal(attendu, Dialogue.ReponseALaQuestion(Brouillon(), Rubrique.ResultatRecherche, texte, false).Count == 0);
        Assert.Equal(attendu, Dialogue.IntituleDeLaDemande(Brouillon(), true, texte, false).Count == 0);
    }

    [Fact]
    public void Propositions_de_l_IA_sans_les_non_reponses()
    {
        var bonne = new PropositionRubrique(Rubrique.Application, new Proposition("Messagerie", "j"));
        var vide = new PropositionRubrique(Rubrique.CriteresReussite, new Proposition("Je ne sais pas", "j"));

        Assert.Equal(new[] { bonne }, Dialogue.Exploitables(ListeImmuable<PropositionRubrique>.De([vide, bonne])).ToArray());
    }

    // --- Rubrique passée ---

    [Fact]
    public void Non_reponse_passe_la_rubrique_questionnee_et_elle_seule()
    {
        var fiche = Dialogue.Passer(Brouillon(), Rubrique.Application, "je ne sais pas", false);

        Assert.True(fiche.Passees.Contient(Rubrique.Application));
        Assert.False(fiche.Passees.Contient(Rubrique.Intitule));
        Assert.Equal(Rubrique.Intitule, Dialogue.ProchaineRubrique(fiche));
        Assert.Equal(Rubrique.Intitule, Dialogue.AQuestionner(fiche)[0]);
        Assert.Equal(Brouillon(), fiche with { Passees = default });
    }

    [Fact]
    public void Rien_n_est_passe_sans_question_ouverte_ni_non_reponse()
    {
        var saisie = Saisir(Brouillon(), Rubrique.Application, "Messagerie");
        var proposee = Proposer(Brouillon(), Rubrique.Application, "Messagerie");

        Assert.Equal(Brouillon(), Dialogue.Passer(Brouillon(), null, "je ne sais pas", false));
        Assert.Equal(Brouillon(), Dialogue.Passer(Brouillon(), Rubrique.Application, "je ne sais pas", true));
        Assert.Equal(Brouillon(), Dialogue.Passer(Brouillon(), Rubrique.Resume, "je ne sais pas", false));
        Assert.Equal(Brouillon(), Dialogue.Passer(Brouillon(), Rubrique.Application, "Messagerie", false));
        Assert.Equal(Brouillon(), Dialogue.Passer(Brouillon(), Rubrique.Application, "résumé", false));
        Assert.Equal(saisie, Dialogue.Passer(saisie, Rubrique.Application, "je ne sais pas", false));
        Assert.Equal(proposee, Dialogue.Passer(proposee, Rubrique.Application, "je ne sais pas", false));
    }

    // --- Relance ---

    [Fact]
    public void Rubriques_passees_reclamees_avant_le_resume()
    {
        var fiche = Passees(SaufResumeEt(Rubrique.CriteresReussite, Rubrique.SituationActuelle), Rubrique.CriteresReussite, Rubrique.SituationActuelle);

        Assert.Null(Dialogue.ProchaineRubrique(fiche));
        Assert.Equal(new[] { Rubrique.SituationActuelle, Rubrique.CriteresReussite }, Dialogue.ACompleter(fiche, SansGrille).ToArray());
        Assert.Equal(RelanceDeuxPassees, Dialogue.Relance(fiche, ListeImmuable<QuestionCandidate>.Vide));
        Assert.Equal(Rubrique.Resume, Dialogue.RubriqueQuestionnee("Merci.\n\n" + RelanceDeuxPassees));
        Assert.False(Completude.EstComplete(fiche));
    }

    /// <summary>Fiche complétée à la main : le résumé redevient la suite, sans que la marque gêne.</summary>
    [Fact]
    public void Rubrique_passee_puis_saisie_resume_demande()
    {
        var fiche = Saisir(Passees(SaufResumeEt(Rubrique.CriteresReussite), Rubrique.CriteresReussite), Rubrique.CriteresReussite, "moins de conflits");

        Assert.Empty(Dialogue.ACompleter(fiche, SansGrille));
        Assert.Equal(Rubrique.Resume, Dialogue.ProchaineRubrique(fiche));
    }

    [Fact]
    public void Resume_deja_propose_les_rubriques_passees_restent_reclamees()
    {
        var fiche = Proposer(Passees(SaufResumeEt(Rubrique.CriteresReussite), Rubrique.CriteresReussite), Rubrique.Resume, "Résumé");

        Assert.StartsWith("Il reste à compléter : « Critères de réussite ».", Dialogue.Relance(fiche, ListeImmuable<QuestionCandidate>.Vide), StringComparison.Ordinal);
    }

    /// <summary>Catégorie changée : une rubrique que la grille n'exige plus n'est pas réclamée.</summary>
    [Fact]
    public void Rubrique_passee_devenue_facultative_non_reclamee()
    {
        var fiche = Passees(SaufResumeEt(Rubrique.CriteresReussite), Rubrique.CriteresReussite) with
        {
            Classement = new Classement(Categorie.AssistancePoste, true),
        };

        Assert.Empty(Dialogue.ACompleter(fiche, EssaisTriage.GrilleT1));
        Assert.Equal(Rubrique.Resume, Dialogue.ProchaineRubrique(fiche, EssaisTriage.GrilleT1));
    }
}
