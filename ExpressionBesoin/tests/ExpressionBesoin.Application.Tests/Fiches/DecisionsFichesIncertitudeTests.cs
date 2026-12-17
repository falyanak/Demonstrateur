using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lots U6 et U6b (DEB-Q323) : le garde-fou d'incertitude est appliqué par <see cref="DecisionsFiches.ConclureTour"/> avant
/// la fusion du relevé, aux faits que l'agent a dit ignorer dans tout le dialogue (U6b : l'IA relève les faits dans tous
/// les messages et reproduisait au tour suivant le fait retiré). Tour de U-I18 rejoué tel que mesuré par U5b (fiche
/// 01a27bb1-9620-7c66-8d40-dc83dbed4c94, 15/12/2026 21:53:08 UTC), réponse de l'IA réduite à ce qui compte ici.
/// </summary>
public sealed class DecisionsFichesIncertitudeTests
{
    private static readonly DateTimeOffset Debut = new(2026, 12, 15, 21, 53, 8, TimeSpan.Zero);

    private static readonly DateTimeOffset Fin = new(2026, 12, 15, 21, 53, 14, TimeSpan.Zero);

    /// <summary>Copie de <c>specifications/triage/checklist-U.json</c> (libellés et questions types), description retirée.</summary>
    private const string ChecklistJson = """
        {
          "faits": [
            { "code": "impact", "libelle": "Personnes touchées", "question": "Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?", "valeurs": ["personne", "service", "tous"] },
            { "code": "bloque", "libelle": "Travail bloqué", "question": "L'incident vous empêche-t-il, vous ou vos collègues, de faire votre travail ?", "valeurs": ["oui", "non"] },
            { "code": "contournement", "libelle": "Solution de remplacement", "question": "Avez-vous un autre moyen de faire ce travail en attendant la réparation ?", "valeurs": ["oui", "non"] },
            { "code": "securite", "libelle": "Sécurité", "question": "Soupçonnez-vous une attaque, un piratage, une fraude ou un virus ?", "valeurs": ["oui", "non"] }
          ]
        }
        """;

    private const string QuestionBloque =
        "J'ai bien noté que vous êtes la seule personne concernée.\n\nTravail bloqué : Ce message d'erreur vous empêche-t-il de faire votre travail ?";

    private const string QuestionRubrique =
        "J'ai bien noté que vous êtes la seule personne concernée.\n\nSituation actuelle : Que se passe-t-il exactement ?";

    private static readonly ChecklistIncident Checklist = Valeur(ChecklistIncident.Lire(ChecklistJson));

    /// <summary>Réponse de l'IA d'un tour d'incident (contrat de <c>PromptFiche.ConsignesIncident</c>) : faits relevés donnés.</summary>
    private static string ReponseIA(string bloque, string impact = "inconnu", string securite = "inconnu") =>
        "{ \"message\": \"Je prends note.\", \"propositions\": [], \"questions\": [], \"horsPerimetre\": false, "
        + "\"faits\": { \"impact\": \"" + impact + "\", \"bloque\": \"" + bloque + "\", \"contournement\": \"inconnu\", "
        + "\"securite\": \"" + securite + "\", \"justification\": \"essai\" }, \"questionFait\": \"\" }";

    private const string QuestionSecurite =
        "Je prends note de l'instabilité de la réception de vos courriels.\n\nSécurité : Soupçonnez-vous une attaque, un piratage, une fraude ou un virus ?";

    private const string ReponseU18 = "Je ne sais pas, parfois les courriels arrivent, parfois non.";

    /// <summary>Tour de U-I18 après « Moi. » : impact connu, impact et bloque demandés, dernière question <paramref name="derniere"/>.</summary>
    private static TourPrepare Tour(string derniere, string message) =>
        Tour(new Qualification(new Faits(Impact.Personne, null, null, null), FaitsDemandes.Impact | FaitsDemandes.Bloque), message, derniere);

    /// <summary>Tour de U-I18 : historique de la demande, de « Moi. », puis des échanges <paramref name="suite"/> (question, réponse…).</summary>
    private static TourPrepare Tour(Qualification qualification, string message, params string[] suite)
    {
        var fiche = Brouillon() with { Qualification = qualification };
        var debut = new[]
        {
            new Echange(AuteurEchange.Agent, "Ma messagerie affiche un message d'erreur à chaque démarrage.", Debut.AddSeconds(-23)),
            new Echange(AuteurEchange.IA, "Je comprends.\n\nPersonnes touchées : Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?", Debut.AddSeconds(-7)),
            new Echange(AuteurEchange.Agent, "Moi.", Debut.AddSeconds(-7)),
        };
        var historique = ListeImmuable<Echange>.De(debut.Concat(suite.Select((texte, rang) =>
            new Echange(rang % 2 == 0 ? AuteurEchange.IA : AuteurEchange.Agent, texte, Debut))));
        return Valeur(DecisionsFiches.PreparerTour(fiche, historique, Id, message, GrilleObligatoires.Aucune, Checklist));
    }

    [Fact]
    public void Contexte_du_tour_porte_le_fait_questionne()
    {
        Assert.Equal("bloque", Tour(QuestionBloque, "Je ne sais pas.").Contexte.Incident?.FaitQuestionne);
    }

    [Fact]
    public void U_I18_bloque_lu_non_sur_une_reponse_incertaine_reste_inconnu()
    {
        var issue = Valeur(DecisionsFiches.ConclureTour(
            Tour(QuestionBloque, "Je ne sais pas, parfois les courriels arrivent, parfois non."), ReponseIA("non"), Debut, Fin));

        var faits = issue.Fiche.Qualification!.Faits;
        Assert.Null(faits.Bloque);
        Assert.Equal(Impact.Personne, faits.Impact);
        Assert.Equal(Fait.Securite, Incidents.FaitQuestionne(issue.Tour.Message, Checklist)); // contournement sauté
    }

    [Fact]
    public void Reponse_nette_bloque_garde()
    {
        var issue = Valeur(DecisionsFiches.ConclureTour(
            Tour(QuestionBloque, "Oui, je ne peux plus rien faire."), ReponseIA("oui"), Debut, Fin));

        Assert.True(issue.Fiche.Qualification!.Faits.Bloque);
        Assert.Equal(Fait.Contournement, Incidents.FaitQuestionne(issue.Tour.Message, Checklist));
    }

    [Fact]
    public void Derniere_question_sur_une_rubrique_releve_inchange()
    {
        var issue = Valeur(DecisionsFiches.ConclureTour(
            Tour(QuestionRubrique, "Je ne sais pas, parfois les courriels arrivent, parfois non."), ReponseIA("non"), Debut, Fin));

        Assert.False(issue.Fiche.Qualification!.Faits.Bloque);
    }

    [Fact]
    public void U_I18_bloque_reproduit_par_l_IA_au_tour_suivant_reste_inconnu()
    {
        // Mesure du 16/12/2026 (U6) : au tour de la sécurité, l'IA relit tout le dialogue et relève de nouveau
        // « bloque = non » ; la réponse incertaine de l'historique le fait toujours oublier.
        var qualification = new Qualification(new Faits(Impact.Personne, null, null, null), FaitsDemandes.Impact | FaitsDemandes.Bloque | FaitsDemandes.Securite);
        var tour = Tour(qualification, "Non.", QuestionBloque, ReponseU18, QuestionSecurite);

        var issue = Valeur(DecisionsFiches.ConclureTour(tour, ReponseIA("non", "personne", "non"), Debut, Fin));

        var faits = issue.Fiche.Qualification!.Faits;
        Assert.Null(faits.Bloque);
        Assert.False(faits.Securite);
        Assert.Equal(Priorite.AQualifier, Priorites.De(issue.Fiche));
    }

    [Fact]
    public void Paires_du_dialogue_puis_du_tour()
    {
        var historique = ListeImmuable<Echange>.De(new[]
        {
            new Echange(AuteurEchange.Agent, "demande", Debut),
            new Echange(AuteurEchange.IA, "q1", Debut),
            new Echange(AuteurEchange.Agent, "r1", Debut),
            new Echange(AuteurEchange.IA, "q2", Debut),
        });

        Assert.Equal(new[] { ("q1", "r1"), ("q2", "tour") }, DecisionsFiches.Paires(historique, "tour").ToArray());
        Assert.Empty(DecisionsFiches.Paires(ListeImmuable<Echange>.De(Array.Empty<Echange>()), "tour"));
        Assert.Empty(DecisionsFiches.Paires(ListeImmuable<Echange>.De(new[] { new Echange(AuteurEchange.Agent, "demande", Debut) }), "tour"));
    }

    [Fact]
    public void Seul_le_fait_questionne_est_oublie()
    {
        var issue = Valeur(DecisionsFiches.ConclureTour(
            Tour(QuestionBloque, "Je ne sais pas, parfois. Mais tout le service est touché."), ReponseIA("non", "service"), Debut, Fin));

        var faits = issue.Fiche.Qualification!.Faits;
        Assert.Null(faits.Bloque);
        Assert.Equal(Impact.Service, faits.Impact);
    }
}
