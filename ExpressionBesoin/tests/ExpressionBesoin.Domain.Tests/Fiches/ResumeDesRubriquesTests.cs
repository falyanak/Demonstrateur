using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Garde-fou contre la relance du résumé en boucle (lot HY11, DEB-A42, DEB-Q451) : résumé composé des valeurs retenues quand
/// l'IA ne l'a pas proposé, invitation à accepter quand aucune ne l'est. Table de vérité, attendus écrits à la main.
/// </summary>
public sealed class ResumeDesRubriquesTests
{
    private const string Invitation =
        "Acceptez ou corrigez d'abord les propositions en attente : le résumé ne reprend que les rubriques retenues.";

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

    private static string Inviter(FicheBesoin fiche, string message = "Voici.", Rubrique? questionnee = Rubrique.Resume, bool horsPerimetre = false) =>
        Dialogue.InviterAAccepter(message, fiche, questionnee, horsPerimetre, GrilleObligatoires.Aucune);

    [Fact]
    public void Resume_demande_compose_une_ligne_par_rubrique_obligatoire_retenue()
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

        Assert.Equal(new PropositionRubrique(Rubrique.Resume, new Proposition(attendu, "Synthèse des rubriques retenues, sans ajout.")), proposition);
    }

    /// <summary>Une proposition en attente peut encore être rejetée : elle n'entre pas dans le résumé.</summary>
    [Fact]
    public void Proposition_en_attente_absente_du_resume()
    {
        var fiche = Saisir(ToutPropose(), Rubrique.Intitule, "Écran noir");

        Assert.Equal("Intitulé court : Écran noir", Assert.Single(Composer(fiche)).Proposition.Valeur);
    }

    [Fact]
    public void Valeur_acceptee_retenue_comme_une_valeur_saisie()
    {
        var fiche = Valeur(Fiche.AccepterProposition(ToutPropose(), Rubrique.Difficultes));

        Assert.Equal("Difficultés rencontrées : proposition", Assert.Single(Composer(fiche)).Proposition.Valeur);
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

    [Fact]
    public void Aucune_valeur_retenue_rien_n_est_propose_et_l_agent_est_invite_a_accepter()
    {
        Assert.Empty(Composer(ToutPropose()));
        Assert.Equal("Voici.\n\n" + Invitation, Inviter(ToutPropose()));
    }

    [Fact]
    public void Invitation_deja_presente_jamais_repetee()
    {
        Assert.Equal(Invitation, Inviter(ToutPropose(), Invitation));
    }

    [Fact]
    public void Sans_resume_attendu_le_message_reste_inchange()
    {
        Assert.Equal("Voici.", Inviter(ToutPropose(), questionnee: null));
        Assert.Equal("Voici.", Inviter(ToutPropose(), horsPerimetre: true));
        Assert.Equal("Voici.", Inviter(Proposer(ToutPropose(), Rubrique.Resume, "Résumé")));
    }
}
