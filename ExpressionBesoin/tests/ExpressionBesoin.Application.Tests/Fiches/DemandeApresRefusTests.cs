using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot HY18 (DEB-Q459, DEB-A53) : après un refus hors périmètre, la demande suivante n'était jamais classée ; dix rubriques au
/// lieu de sept, incident non qualifié (essai du 29/12/2026 : tableau blanc, puis ordinateur). Attendus écrits à la main.
/// </summary>
public sealed class DemandeApresRefusTests
{
    private const string Ordinateur = "L'ordinateur ne s'allume plus.";

    private const string Question = "Application ou service concerné : De quel matériel s'agit-il ?";

    private static readonly Echange[] Refusee = [Agent("Je souhaite réserver un tableau blanc."), IA(Dialogue.HorsPerimetre)];

    private static Echange Agent(string texte) => new(AuteurEchange.Agent, texte, CreeeLe);

    private static Echange IA(string texte) => new(AuteurEchange.IA, texte, CreeeLe);

    private static TourPrepare Preparer(string message, params Echange[] historique) =>
        Valeur(DecisionsFiches.PreparerTour(Brouillon(), Historique(historique), Id, message, GrilleT1, ChecklistU));

    // --- Faut-il classer, et quoi ? ---

    [Theory]
    [InlineData(Ordinateur, true)]
    [InlineData("Je ne sais pas.", false)]
    [InlineData("résumé", false)]
    public void Demande_exploitable_classee_apres_un_refus(string message, bool attendu)
    {
        Assert.Equal(attendu, DecisionsFiches.AClasser(Preparer(message, Refusee)));
        Assert.Equal(attendu, DecisionsFiches.AClasser(Preparer(message, [.. Refusee, Agent("Je ne sais pas."), IA(Question)])));
    }

    [Fact]
    public void Refus_et_essais_manques_partagent_la_limite_de_trois()
    {
        Echange[] manque = [Agent(Ordinateur), IA(Triage.AvecClassementManquant(Question))];

        Assert.True(DecisionsFiches.AClasser(Preparer("Pour mon poste", [.. Refusee, .. manque])));
        Assert.True(DecisionsFiches.AClasser(Preparer(Ordinateur, [.. Refusee, .. Refusee])));
        Assert.False(DecisionsFiches.AClasser(Preparer("Pour mon poste", [.. Refusee, .. manque, .. manque])));
        Assert.False(DecisionsFiches.AClasser(Preparer(Ordinateur, [.. Refusee, .. Refusee, .. Refusee])));
    }

    /// <summary>Seul le message fixe du triage est un refus : ni la phrase recopiée par l'agent, ni le jugement de l'IA principale.</summary>
    [Fact]
    public void Refus_reconnu_au_message_fixe_de_l_application_seulement()
    {
        Assert.False(DecisionsFiches.AClasser(Preparer(Ordinateur, Agent(Dialogue.HorsPerimetre), IA(Question))));
        Assert.False(DecisionsFiches.AClasser(Preparer(Ordinateur, Agent("Une recette"), IA(Dialogue.HorsPerimetre + Dialogue.Separateur + "Pas de recettes."))));
    }

    [Fact]
    public void Demande_classee_est_la_premiere_exploitable_apres_le_dernier_refus()
    {
        Assert.Equal(Ordinateur, DecisionsFiches.DemandeInitiale(Preparer(Ordinateur, Refusee)));
        Assert.Equal(Ordinateur, DecisionsFiches.DemandeInitiale(Preparer(Ordinateur, [.. Refusee, Agent("Je ne sais pas."), IA(Question)])));
        Assert.Equal(
            Ordinateur,
            DecisionsFiches.DemandeInitiale(Preparer("Pour mon poste", [.. Refusee, .. Refusee, Agent(Ordinateur), IA(Triage.AvecClassementManquant(Question))])));
    }

    /// <summary>La réponse fixe clôt un message NON LU : c'est le suivant qui est classé (DEB-Q343).</summary>
    [Fact]
    public void Message_non_lu_avant_la_reponse_fixe_jamais_classe()
    {
        Echange[] fixe = [.. Refusee, .. Refusee, Agent("Un vélo"), IA(ToursHorsPerimetre.ReponseFixe)];

        Assert.Equal(Ordinateur, DecisionsFiches.DemandeInitiale(Preparer(Ordinateur, fixe)));
        // Phrase recopiée par l'agent : elle n'ouvre rien, elle est un message comme un autre.
        Assert.Equal(ToursHorsPerimetre.ReponseFixe, DecisionsFiches.DemandeInitiale(Preparer(Ordinateur, [.. fixe, Agent(ToursHorsPerimetre.ReponseFixe)])));
    }

    // --- Arrêt ou rattrapage ---

    [Fact]
    public void Encore_hors_perimetre_juste_apres_le_refus_nouveau_refus()
    {
        var tour = Preparer("Alors un vélo", Refusee);

        Assert.Equal(new ArretTriage(Brouillon(), Dialogue.HorsPerimetre, true), DecisionsFiches.Trier(tour, new EssaiClassement(ClasseHorsPerimetre)).Arret);
    }

    [Fact]
    public void Apres_la_reponse_fixe_la_demande_peut_etre_refusee()
    {
        Assert.True(DecisionsFiches.OuvreUneDemande(Historique([.. Refusee, .. Refusee, Agent("Un vélo"), IA(ToursHorsPerimetre.ReponseFixe)])));
    }

    [Fact]
    public void Incertain_juste_apres_le_refus_question_fixe()
    {
        var suite = DecisionsFiches.Trier(Preparer(DemandeVisio, Refusee), new EssaiClassement(ClasseIncertain));

        Assert.Equal(Triage.QuestionPerimetre, suite.Arret!.Message);
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, false), suite.Arret.Fiche.Classement);
    }

    [Fact]
    public void Dialogue_repris_jamais_d_arret()
    {
        var suite = DecisionsFiches.Trier(
            Preparer("Un vélo", [.. Refusee, Agent("Je ne sais pas."), IA(Question)]),
            new EssaiClassement(ClasseHorsPerimetre));

        Assert.Null(suite.Arret);
        Assert.True(suite.ClassementManquant);
    }

    /// <summary>Hors périmètre jugé par l'IA principale, sans refus du triage : règle de DEB-Q234 inchangée.</summary>
    [Fact]
    public void Sans_refus_du_triage_un_message_ulterieur_n_ouvre_pas_de_demande()
    {
        Assert.False(DecisionsFiches.OuvreUneDemande(Historique(
            Agent("Une recette"), IA(Triage.AvecClassementManquant(Dialogue.HorsPerimetre + Dialogue.Separateur + "Pas de recettes.")))));
    }

    // --- Parcours de l'essai du 29/12/2026, par le service ---

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Tableau_blanc_puis_ordinateur_incident_d_assistance_au_poste(bool differe)
    {
        var depot = new DepotEnMemoire(differe);
        var assistant = new AssistantScenarise(differe, ReponseSansProposition, ReponseSansProposition);
        var classifieur = new ClassifieurScenarise(differe, ClasseHorsPerimetre);
        var service = new ServiceFiches(
            depot, assistant, new GenerateurFactice(differe), new ReferentielFictif(differe), new HorlogeReglee(Maintenant),
            FuseauPlusUneHeure, () => Id, classifieur, GrilleT1, ChecklistU);
        depot.Placer(Brouillon());

        Assert.True(Valeur(await service.EnvoyerMessage(Id, Testeur, "Je souhaite réserver un tableau blanc.", Annulation)).HorsPerimetre);
        classifieur.Reponse = ClasseIncident;
        await service.EnvoyerMessage(Id, Testeur, "Je ne sais pas.", Annulation);
        Assert.Null(depot.FicheDe(Id)!.Classement);
        var tour = Valeur(await service.EnvoyerMessage(Id, Testeur, Ordinateur, Annulation));

        Assert.Equal(new[] { "Je souhaite réserver un tableau blanc.", Ordinateur }, classifieur.Recus.ToArray());
        var fiche = depot.FicheDe(Id)!;
        Assert.Equal(new Classement(Categorie.AssistancePoste, true), fiche.Classement);
        Assert.NotNull(fiche.Qualification);
        Assert.EndsWith(QuestionImpact, tour.Message, StringComparison.Ordinal);
        Assert.Equal(7, assistant.Recus[1].Rubriques.Count(rubrique => rubrique.Obligatoire));
    }
}
