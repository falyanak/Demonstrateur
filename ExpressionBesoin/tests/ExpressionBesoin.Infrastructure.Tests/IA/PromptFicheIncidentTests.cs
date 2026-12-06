using System.Text;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Infrastructure.Fiches;
using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Lot U3 : prompt d'un tour d'incident (DEB-Q282, DEB-Q288, DEB-Q295). Schéma attendu écrit par une réplique Python
/// indépendante (forme des consignes de relevé de U1) ; texte des consignes ajoutées écrit à la main ; le prompt d'une
/// demande reste celui d'avant U, à l'octet (tests existants de <see cref="PromptFicheTests"/>).
/// </summary>
public sealed class PromptFicheIncidentTests
{
    private static ContexteTour Contexte(string message, ContexteIncident? incident, params Echange[] historique) =>
        new(
            message,
            ListeImmuable<Echange>.De(historique),
            ListeImmuable<EtatRubrique>.De([new EtatRubrique("application", "Application ou service concerné", true, null, null)]),
            ListeImmuable<string>.De(["application"]),
            "application",
            ListeImmuable<string>.De(["application"]))
        {
            Incident = incident,
        };

    private static readonly FaitAQuestionner FaitImpact =
        new("impact", "Personnes touchées", "Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?");

    private const string DebutFiche =
        "État de la fiche :\n- application : vide\nRubriques obligatoires manquantes : application\nRubriques à questionner : application\n";

    [Fact]
    public void Premier_message_d_un_incident_fait_a_demander_avant_la_mention_du_premier_message()
    {
        Assert.Equal(
            DebutFiche
            + "Fait à demander : impact (Personnes touchées ; question type : « Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ? »)\n"
            + "Premier message de l'agent : sa demande initiale.\n"
            + "\nMessage de l'agent :\nL'imprimante ne marche plus",
            PromptFiche.Tour(Contexte("L'imprimante ne marche plus", new ContexteIncident(null, FaitImpact))));
    }

    [Fact]
    public void Fait_questionne_rubrique_questionnee_aucune()
    {
        var historique = new[]
        {
            new Echange(AuteurEchange.Agent, "L'imprimante ne marche plus", Essais.T0),
            new Echange(AuteurEchange.IA, "Je note.\n\nPersonnes touchées : Combien de collègues ?", Essais.T0.AddSeconds(2)),
        };

        Assert.Equal(
            DebutFiche
            + "Fait à demander : bloque (Travail bloqué ; question type : « Pouvez-vous travailler ? »)\n"
            + "Rubrique questionnée : aucune\n"
            + "Fait questionné : impact\n"
            + "\nMessage de l'agent :\nTout le service",
            PromptFiche.Tour(Contexte(
                "Tout le service",
                new ContexteIncident("impact", new FaitAQuestionner("bloque", "Travail bloqué", "Pouvez-vous travailler ?")),
                historique)));
    }

    [Fact]
    public void Aucun_fait_a_demander_rubrique_questionnee_comme_pour_une_demande()
    {
        var historique = new[]
        {
            new Echange(AuteurEchange.Agent, "L'imprimante ne marche plus", Essais.T0),
            new Echange(AuteurEchange.IA, "Application ou service concerné : Quelle application ?", Essais.T0.AddSeconds(2)),
        };

        Assert.Equal(
            DebutFiche
            + "Fait à demander : aucun\n"
            + "Rubrique questionnée : application\n"
            + "\nMessage de l'agent :\nL'imprimante du bureau",
            PromptFiche.Tour(Contexte("L'imprimante du bureau", new ContexteIncident(null, null), historique)));
    }

    [Fact]
    public void Consignes_d_un_incident_consignes_du_dialogue_puis_regles_18_a_20_releve_et_contrat()
    {
        var obtenues = PromptFiche.ConstruireConsignesIncident("Relevé ligne 1\r\nRelevé ligne 2\r\n\r\n");

        Assert.Equal(
            PromptFiche.Consignes
            + "\n\nIncident : la demande de cette fiche est un incident. En plus de ce qui précède, à chaque tour :\n"
            + "18. Relève les quatre faits de l'incident dans tous les messages de l'agent, selon les consignes de relevé ci-dessous, "
            + "et rends-les dans l'objet « faits » de ta réponse ; sa forme est celle de la règle 4 de ces consignes.\n"
            + "19. Le message du tour donne le « Fait à demander » : rédige dans « questionFait » une question pour ce fait, selon "
            + "les règles 13 à 16 ; « questionFait » est vide quand le fait à demander est « aucun ». Jamais de question sur un fait "
            + "dans « questions » ni dans ton message.\n"
            + "20. Quand le message du tour donne un « Fait questionné », le dernier message de l'agent répond à la question de ce "
            + "fait : relève sa réponse dans « faits ».\n"
            + "\nConsignes de relevé des faits :\nRelevé ligne 1\nRelevé ligne 2\n\n"
            + "Réponse pour un incident : un objet JSON seulement, { \"message\": texte pour l'agent, \"propositions\": [ { \"rubrique\": "
            + "code, \"valeur\": texte, \"justification\": texte } ], \"questions\": [ { \"rubrique\": code, \"question\": texte } ], "
            + "\"horsPerimetre\": booléen, \"faits\": { \"impact\": \"personne\" | \"service\" | \"tous\" | \"inconnu\", \"bloque\": "
            + "\"oui\" | \"non\" | \"inconnu\", \"contournement\": \"oui\" | \"non\" | \"inconnu\", \"securite\": \"oui\" | \"non\" | "
            + "\"inconnu\", \"justification\": texte }, \"questionFait\": texte }.",
            obtenues);
    }

    [Fact]
    public void Consignes_d_un_incident_avec_le_releve_embarque_sans_retour_chariot()
    {
        var releve = RessourcesTriage.Texte(RessourcesTriage.NomReleve).Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd();

        Assert.Equal(PromptFiche.ConstruireConsignesIncident(RessourcesTriage.Texte(RessourcesTriage.NomReleve)), PromptFiche.ConsignesIncident);
        Assert.StartsWith(PromptFiche.Consignes + "\n\nIncident : ", PromptFiche.ConsignesIncident);
        Assert.Contains("\nConsignes de relevé des faits :\n" + releve + "\n\nRéponse pour un incident : ", PromptFiche.ConsignesIncident);
        Assert.Contains("Tu lis les messages d'un agent de l'administration qui signale un incident", PromptFiche.ConsignesIncident);
        Assert.DoesNotContain("\r", PromptFiche.ConsignesIncident);
    }

    [Fact]
    public void Schema_d_un_incident_celui_d_une_demande_plus_faits_et_question_du_fait()
    {
        const string attendu =
            "{\"type\":\"object\",\"additionalProperties\":false,\"required\":[\"message\",\"propositions\",\"questions\","
            + "\"horsPerimetre\",\"faits\",\"questionFait\"],\"properties\":{\"message\":{\"type\":\"string\"},"
            + "\"propositions\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"additionalProperties\":false,"
            + "\"required\":[\"rubrique\",\"valeur\",\"justification\"],\"properties\":{\"rubrique\":{\"type\":\"string\","
            + "\"enum\":[\"application\",\"intitule\",\"resume\",\"situationActuelle\",\"difficultes\",\"exempleRepresentatif\","
            + "\"resultatRecherche\",\"criteresReussite\",\"solutionEnvisagee\",\"utilisateursConcernes\",\"processusMetier\","
            + "\"liens\",\"beneficesAttendus\",\"echeance\",\"contraintes\",\"documentsReferences\",\"pointsAClarifier\"]},"
            + "\"valeur\":{\"type\":\"string\"},\"justification\":{\"type\":\"string\"}}}},\"questions\":{\"type\":\"array\","
            + "\"items\":{\"type\":\"object\",\"additionalProperties\":false,\"required\":[\"rubrique\",\"question\"],"
            + "\"properties\":{\"rubrique\":{\"type\":\"string\",\"enum\":[\"application\",\"intitule\",\"resume\","
            + "\"situationActuelle\",\"difficultes\",\"exempleRepresentatif\",\"resultatRecherche\",\"criteresReussite\","
            + "\"solutionEnvisagee\",\"utilisateursConcernes\",\"processusMetier\",\"liens\",\"beneficesAttendus\","
            + "\"echeance\",\"contraintes\",\"documentsReferences\",\"pointsAClarifier\"]},\"question\":{\"type\":\"string\"}}}},"
            + "\"horsPerimetre\":{\"type\":\"boolean\"},\"faits\":{\"type\":\"object\",\"additionalProperties\":false,"
            + "\"required\":[\"impact\",\"bloque\",\"contournement\",\"securite\",\"justification\"],\"properties\":{\"impact\":{\"type\":\"string\","
            + "\"enum\":[\"personne\",\"service\",\"tous\",\"inconnu\"]},\"bloque\":{\"type\":\"string\",\"enum\":[\"oui\","
            + "\"non\",\"inconnu\"]},\"contournement\":{\"type\":\"string\",\"enum\":[\"oui\",\"non\",\"inconnu\"]},"
            + "\"securite\":{\"type\":\"string\",\"enum\":[\"oui\",\"non\",\"inconnu\"]},\"justification\":{\"type\":\"string\"}}},"
            + "\"questionFait\":{\"type\":\"string\"}}}";

        Assert.Equal(attendu, PromptFiche.SchemaIncidentJson);
        Assert.Equal(attendu, PromptFiche.SchemaIncident.GetRawText());
        Assert.Equal(("reponse_fiche_incident", "inconnu", "aucun"), (PromptFiche.NomSchemaIncident, PromptFiche.Inconnu, PromptFiche.Aucun));
        Assert.Equal(Encoding.UTF8.GetByteCount(attendu), Encoding.UTF8.GetByteCount(PromptFiche.SchemaIncidentJson));
    }
}
