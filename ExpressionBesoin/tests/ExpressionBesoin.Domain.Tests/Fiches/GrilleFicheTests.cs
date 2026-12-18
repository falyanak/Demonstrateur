using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;
using static ExpressionBesoin.Domain.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot T2 : classement de la fiche (DEB-Q196, DEB-Q202) et fonctions du Domaine selon la grille (DEB-Q194, DEB-Q201) ;
/// sans grille, les surcharges d'avant T gardent les dix rubriques (mode dégradé, DEB-Q199). Attendus écrits à la main
/// d'après la grille T1 (réplique Python de l'ordre de questionnement).
/// </summary>
public sealed class GrilleFicheTests
{
    /// <summary>Rubriques de la grille T1 pour « assistancePoste », sauf le résumé.</summary>
    private static readonly Rubrique[] AssistanceSansResume =
    [
        Rubrique.Application, Rubrique.Intitule, Rubrique.SituationActuelle, Rubrique.Difficultes, Rubrique.ResultatRecherche,
        Rubrique.UtilisateursConcernes,
    ];

    private static FicheBesoin Remplir(FicheBesoin fiche, IEnumerable<Rubrique> rubriques) =>
        rubriques.Aggregate(fiche, (courante, rubrique) => Saisir(courante, rubrique, "valeur de " + Catalogue.Definition(rubrique).Code));

    /// <summary>Fiche « assistancePoste » nette dont les six rubriques de la grille autres que le résumé sont saisies.</summary>
    private static FicheBesoin AssistanceSaufResume() => Remplir(Classee(Categorie.AssistancePoste), AssistanceSansResume);

    // --- Classement de la fiche ---

    [Fact]
    public void Brouillon_sans_classement_et_classement_compte_dans_l_egalite()
    {
        Assert.Null(Brouillon().Classement);
        Assert.Equal(Classee(Categorie.Materiel), Classee(Categorie.Materiel));
        Assert.NotEqual(Brouillon(), Classee(Categorie.Materiel));
        Assert.NotEqual(Classee(Categorie.Materiel), Classee(Categorie.Materiel, nette: false));
    }

    [Fact]
    public void ChangerCategorie_rend_le_classement_net_sans_toucher_aux_champs()
    {
        var fiche = Saisir(Classee(Categorie.ReseauTelephonie, nette: false), Rubrique.Application, "Visioconférence");

        var changee = Valeur(Fiche.ChangerCategorie(fiche, Categorie.Exploitation));

        Assert.Equal(new Classement(Categorie.Exploitation, true), changee.Classement);
        Assert.Equal(fiche.Champs, changee.Champs);
        Assert.Equal(new Classement(Categorie.Materiel, true), Valeur(Fiche.ChangerCategorie(Brouillon(), Categorie.Materiel)).Classement);
    }

    [Fact]
    public void ChangerCategorie_refusee_hors_brouillon()
    {
        var resultat = Fiche.ChangerCategorie(Soumise(), Categorie.Materiel);

        Assert.Equal("fiche.nonModifiable", CodeRefus(resultat));
        Assert.Equal("La fiche est au statut Soumise : seule une fiche Brouillon est modifiable.", MessageRefus(resultat));
    }

    // --- Complétude selon la grille ---

    [Fact]
    public void Manquantes_et_obligatoires_selon_la_grille()
    {
        var fiche = Classee(Categorie.AssistancePoste);
        Rubrique[] attendues =
        [
            Rubrique.Application, Rubrique.Intitule, Rubrique.Resume, Rubrique.SituationActuelle, Rubrique.Difficultes,
            Rubrique.ResultatRecherche, Rubrique.UtilisateursConcernes,
        ];

        Assert.Equal(attendues, Completude.Manquantes(fiche, GrilleT1).ToArray());
        Assert.Equal(attendues, Completude.Obligatoires(fiche, GrilleT1).ToArray());
        Assert.Equal(10, Completude.Manquantes(fiche).Length);
    }

    [Fact]
    public void Fiche_complete_selon_la_grille_mais_pas_selon_le_catalogue()
    {
        var fiche = Saisir(AssistanceSaufResume(), Rubrique.Resume, "Synthèse");

        Assert.True(Completude.EstComplete(fiche, GrilleT1));
        Assert.Empty(Completude.Manquantes(fiche, GrilleT1));
        Assert.Equal(7, Completude.Obligatoires(fiche, GrilleT1).Length);
        Assert.False(Completude.EstComplete(fiche));
        Assert.Equal(
            new[] { Rubrique.CriteresReussite, Rubrique.ProcessusMetier, Rubrique.BeneficesAttendus },
            Completude.Manquantes(fiche).ToArray());
    }

    [Fact]
    public void Classement_non_net_garde_les_dix_rubriques_avec_la_grille()
    {
        var fiche = Classee(Categorie.AssistancePoste, nette: false);

        Assert.Equal(10, Completude.Manquantes(fiche, GrilleT1).Length);
        Assert.Equal(10, Completude.Obligatoires(fiche, GrilleT1).Length);
        Assert.False(Completude.EstComplete(fiche, GrilleT1));
    }

    // --- Questionnement selon la grille ---

    [Fact]
    public void Rubrique_retiree_par_la_grille_jamais_questionnee()
    {
        var fiche = Remplir(Classee(Categorie.ComptesAcces), [Rubrique.Application, Rubrique.Intitule, Rubrique.SituationActuelle]);

        Assert.Equal(Rubrique.ResultatRecherche, Dialogue.ProchaineRubrique(fiche, GrilleT1));
        Assert.Equal(Rubrique.Difficultes, Dialogue.ProchaineRubrique(fiche));
    }

    [Fact]
    public void Rubriques_a_questionner_selon_la_grille_sans_le_resume()
    {
        Assert.Equal(AssistanceSansResume, Dialogue.AQuestionner(Classee(Categorie.AssistancePoste), GrilleT1).ToArray());
        Assert.Equal(9, Dialogue.AQuestionner(Classee(Categorie.AssistancePoste)).Length);
    }

    [Fact]
    public void Resume_questionne_quand_la_grille_est_remplie()
    {
        var fiche = AssistanceSaufResume();

        Assert.Equal(Rubrique.Resume, Dialogue.ProchaineRubrique(fiche, GrilleT1));
        Assert.Empty(Dialogue.AQuestionner(fiche, GrilleT1));
        Assert.Equal(Dialogue.RelanceResume, Dialogue.Relance(fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1));
        Assert.Equal(
            "Critères de réussite : À quoi verrez-vous que c'est réglé ?",
            Dialogue.Relance(fiche, ListeImmuable<QuestionCandidate>.Vide));
    }

    [Fact]
    public void Plus_rien_a_questionner_selon_la_grille()
    {
        var fiche = Saisir(AssistanceSaufResume(), Rubrique.Resume, "Synthèse");

        Assert.Null(Dialogue.ProchaineRubrique(fiche, GrilleT1));
        Assert.Equal(Dialogue.RelanceFin, Dialogue.Relance(fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1));
    }

    [Fact]
    public void Composer_relance_selon_la_grille()
    {
        var fiche = AssistanceSaufResume();

        Assert.Equal(
            "C'est noté.\n\n" + Dialogue.RelanceResume,
            Dialogue.Composer("C'est noté. Autre chose ?", false, fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1));
        // Lot HP2b (DEB-Q342) : message hors périmètre marqué (avant HP2 : « C'est noté. » seul).
        Assert.Equal(
            "Cette demande ne relève pas du service informatique.\n\nC'est noté.",
            Dialogue.Composer("C'est noté.", true, fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1));
    }

    // --- Soumission selon la grille ---

    [Fact]
    public void Soumission_selon_la_grille_acceptee_la_ou_le_catalogue_refuse()
    {
        var fiche = Saisir(AssistanceSaufResume(), Rubrique.Resume, "Synthèse");

        var soumise = Valeur(Cycle.Soumettre(fiche, true, "EB-2026-0007", Maintenant, GrilleT1));
        var refus = Cycle.Soumettre(fiche, true, "EB-2026-0007", Maintenant);

        Assert.Equal(Statut.Soumise, soumise.Statut);
        Assert.Equal("EB-2026-0007", soumise.Numero);
        Assert.Equal(new Classement(Categorie.AssistancePoste, true), soumise.Classement);
        Assert.Equal("soumission.incomplete", CodeRefus(refus));
        Assert.Equal(
            "Rubriques obligatoires à renseigner : Critères de réussite, Processus métier, Bénéfices attendus.",
            MessageRefus(refus));
    }

    [Fact]
    public void Soumission_selon_la_grille_refusee_si_une_rubrique_de_la_grille_manque()
    {
        var fiche = AssistanceSaufResume();

        var refus = Cycle.Soumettre(fiche, true, "EB-2026-0007", Maintenant, GrilleT1);

        Assert.Equal("Rubriques obligatoires à renseigner : Résumé.", MessageRefus(refus));
    }
}
