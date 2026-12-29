using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Garde-fou contre la relance du résumé en boucle (lots HY11, HY14, DEB-A42, DEB-A44, DEB-Q456) : résumé composé des valeurs
/// retenues, à défaut proposées, quand l'IA ne l'a pas proposé. Table de vérité, attendus écrits à la main.
/// </summary>
public sealed class ResumeDesRubriquesTests
{
    /// <summary>Tout est retenu, sauf le résumé.</summary>
    private static FicheBesoin SansResume() => Saisir(Complete(), Rubrique.Resume, null);

    /// <summary>Tout est proposé, rien n'est retenu ; résumé vide.</summary>
    private static FicheBesoin ToutPropose()
    {
        var fiche = Brouillon();
        foreach (var rubrique in Catalogue.OrdreQuestionnement.Where(rubrique => rubrique != Rubrique.Resume))
        {
            fiche = Proposer(fiche, rubrique, "proposition");
        }

        return fiche;
    }

    private static ListeImmuable<PropositionRubrique> Composer(FicheBesoin fiche, Rubrique? questionnee = Rubrique.Resume, bool horsPerimetre = false) =>
        Dialogue.ResumeDesRubriques(fiche, questionnee, horsPerimetre, GrilleObligatoires.Aucune);

    /// <summary>Lot HY15 (DEB-Q457) : le mot seul, tel que la relance le demande ; tout autre message suit le dialogue.</summary>
    [Theory]
    [InlineData("résumé", true)]
    [InlineData("resume", true)]
    [InlineData("RÉSUMÉ", true)]
    [InlineData("re\u0301sume\u0301", true)]
    [InlineData(" « résumé ». ", true)]
    [InlineData("«\u00A0Résumé\u00A0» !", true)]
    [InlineData("\"resumé\"\n", true)]
    [InlineData("", false)]
    [InlineData("résumé plus court", false)]
    [InlineData("le résumé", false)]
    [InlineData("résumés", false)]
    [InlineData("résumé ?", false)]
    public void Demande_du_resume_reconnue_au_mot_seul(string message, bool attendu)
    {
        Assert.Equal(attendu, Dialogue.DemandeLeResume(message));
    }

    [Fact]
    public void Resume_demande_compose_une_ligne_par_rubrique_obligatoire()
    {
        const string attendu =
            "Application ou service concerné : valeur de application\n"
            + "Intitulé court : valeur de intitule\n"
            + "Situation actuelle : valeur de situationActuelle\n"
            + "Difficultés rencontrées : valeur de difficultes\n"
            + "Résultat recherché : valeur de resultatRecherche\n"
            + "Critères de réussite : valeur de criteresReussite\n"
            + "Utilisateurs ou services concernés : valeur de utilisateursConcernes\n"
            + "Processus métier : valeur de processusMetier\n"
            + "Bénéfices attendus : valeur de beneficesAttendus";

        // L'échéance, facultative, est retenue mais n'entre pas dans le résumé.
        var proposition = Assert.Single(Composer(Saisir(SansResume(), Rubrique.Echeance, "fin janvier")));

        Assert.Equal(new PropositionRubrique(Rubrique.Resume, new Proposition(attendu, "Synthèse des rubriques retenues et proposées, sans ajout.")), proposition);
    }

    /// <summary>DEB-A44 : rien n'est encore accepté, le résumé est composé des propositions, dès la première demande.</summary>
    [Fact]
    public void Tout_propose_rien_de_retenu_resume_des_propositions()
    {
        const string attendu =
            "Application ou service concerné : proposition\n"
            + "Intitulé court : proposition\n"
            + "Situation actuelle : proposition\n"
            + "Difficultés rencontrées : proposition\n"
            + "Résultat recherché : proposition\n"
            + "Critères de réussite : proposition\n"
            + "Utilisateurs ou services concernés : proposition\n"
            + "Processus métier : proposition\n"
            + "Bénéfices attendus : proposition";

        Assert.Equal(attendu, Assert.Single(Composer(ToutPropose())).Proposition.Valeur);
    }

    /// <summary>Saisie, acceptation et proposition mêlées ; un remplacement proposé ne prime pas sur la valeur retenue.</summary>
    [Fact]
    public void Valeur_retenue_prioritaire_sur_la_proposition_en_attente()
    {
        var acceptee = Valeur(Fiche.AccepterProposition(ToutPropose(), Rubrique.Difficultes));
        var fiche = Proposer(Saisir(acceptee, Rubrique.Intitule, "Écran noir"), Rubrique.Intitule, "Écran éteint");
        Assert.NotNull(fiche.ChampDe(Rubrique.Intitule).PropositionEnAttente);

        var lignes = Assert.Single(Composer(fiche)).Proposition.Valeur.Split('\n');

        Assert.Equal(9, lignes.Length);
        Assert.Equal("Intitulé court : Écran noir", lignes[1]);
        Assert.Equal("Difficultés rencontrées : proposition", lignes[3]);
    }

    /// <summary>Grille qui n'exige que le résumé : rien à résumer, jamais une proposition vide.</summary>
    [Fact]
    public void Aucune_autre_rubrique_obligatoire_rien_n_est_propose()
    {
        var grille = Valeur(GrilleObligatoires.Lire(
            "{\"categories\":{" + string.Join(',', Categories.Toutes.Select(definition => $"\"{definition.Code}\":[\"resume\"]")) + "}}"));
        var fiche = ToutPropose() with { Classement = new Classement(Categorie.Materiel, true) };

        Assert.Empty(Dialogue.ResumeDesRubriques(fiche, Rubrique.Resume, false, grille));
    }

    /// <summary>Une rubrique que la grille retire pour la catégorie n'entre pas dans le résumé.</summary>
    [Fact]
    public void Rubrique_retiree_par_la_grille_absente_du_resume()
    {
        var fiche = SansResume() with { Classement = new Classement(Categorie.AssistancePoste, true) };

        var valeur = Assert.Single(Dialogue.ResumeDesRubriques(fiche, Rubrique.Resume, false, EssaisTriage.GrilleT1)).Proposition.Valeur;

        Assert.StartsWith("Application ou service concerné : ", valeur);
        Assert.DoesNotContain("Bénéfices attendus", valeur);
    }

    [Fact]
    public void Resume_non_demande_ou_hors_perimetre_rien_n_est_propose()
    {
        Assert.Empty(Composer(SansResume(), null));
        Assert.Empty(Composer(SansResume(), Rubrique.BeneficesAttendus));
        Assert.Empty(Composer(SansResume(), horsPerimetre: true));
    }

    [Fact]
    public void Resume_deja_propose_ou_saisi_rien_n_est_propose()
    {
        Assert.Empty(Composer(Proposer(SansResume(), Rubrique.Resume, "Résumé de l'IA")));
        Assert.Empty(Composer(Complete()));
    }

    /// <summary>Une rubrique vidée depuis la relance est questionnée d'abord : le résumé serait incomplet.</summary>
    [Fact]
    public void Autre_rubrique_redevenue_vide_rien_n_est_propose()
    {
        Assert.Empty(Composer(Saisir(SansResume(), Rubrique.Difficultes, null)));
    }
}
