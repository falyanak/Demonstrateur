using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot U3 : coquille du tour avec la checklist des faits (DEB-Q282) : la qualification posée au classement est écrite avec
/// la fiche, l'IA reçoit le contexte de l'incident, la question du fait est enregistrée dans l'historique. Joué en réponses
/// immédiates et différées (branches des machines asynchrones), comme les tests du triage.
/// </summary>
public sealed class ServiceFichesIncidentTests
{
    private const string Reponse = """
        { "message": "Je note la panne de l'imprimante.",
          "faits": { "impact": "inconnu", "bloque": "oui", "contournement": "inconnu", "securite": "inconnu", "justification": "« ne marche plus »" },
          "questionFait": "Combien de collègues sont gênés par la panne ?" }
        """;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Premier_message_d_un_incident_qualifie_et_question_du_premier_fait(bool differe)
    {
        var depot = new DepotEnMemoire(differe);
        var assistant = new AssistantScenarise(differe, Reponse);
        var classifieur = new ClassifieurScenarise(differe, ClasseIncident);
        var horloge = new HorlogeReglee(Maintenant) { Pas = TimeSpan.FromSeconds(4) };
        var service = new ServiceFiches(
            depot,
            assistant,
            new GenerateurFactice(differe),
            new ReferentielFictif(differe),
            horloge,
            FuseauPlusUneHeure,
            () => Id,
            classifieur,
            GrilleT1,
            ChecklistU);
        depot.Placer(Brouillon());

        var tour = Valeur(await service.EnvoyerMessage(Id, Testeur, DemandeImprimante, Annulation));

        var contexte = Assert.Single(assistant.Recus);
        Assert.Equal(new ContexteIncident(null, new FaitAQuestionner("impact", "Personnes touchées", QuestionTypeImpact)), contexte.Incident);
        Assert.Equal("Je note la panne de l'imprimante.\n\nPersonnes touchées : Combien de collègues sont gênés par la panne ?", tour.Message);
        var ecrite = depot.FicheDe(Id)!;
        Assert.Equal(new Qualification(new Faits(null, true, null, null), FaitsDemandes.Impact), ecrite.Qualification);
        Assert.Equal(new Classement(Categorie.AssistancePoste, true), ecrite.Classement);
        Assert.Equal(tour.Fiche, ecrite);
        Assert.Equal(tour.Message, depot.HistoriqueDe(Id)[1].Texte);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Sans_checklist_incident_jamais_qualifie(bool differe)
    {
        var depot = new DepotEnMemoire(differe);
        var assistant = new AssistantScenarise(differe, Reponse);
        var service = new ServiceFiches(
            depot,
            assistant,
            new GenerateurFactice(differe),
            new ReferentielFictif(differe),
            new HorlogeReglee(Maintenant),
            FuseauPlusUneHeure,
            () => Id,
            new ClassifieurScenarise(differe, ClasseIncident),
            GrilleT1);
        depot.Placer(Brouillon());

        var tour = Valeur(await service.EnvoyerMessage(Id, Testeur, DemandeImprimante, Annulation));

        Assert.Null(Assert.Single(assistant.Recus).Incident);
        Assert.Null(depot.FicheDe(Id)!.Qualification);
        Assert.Equal(
            "Je note la panne de l'imprimante.\n\nApplication ou service concerné : Quelle application ou quel équipement est concerné ?",
            tour.Message);
    }
}
