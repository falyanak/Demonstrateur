using System.Buffers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// IA SCÉNARISÉE (plan §7, DEB-Q41), fonction pure : rend une réponse au contrat du plan §2, relue par
/// <see cref="ReponseIA.Lire"/> comme celle de l'IA réelle. Elle n'invente rien : ses propositions reprennent mot pour
/// mot le message de l'agent, ou, pour le résumé, les valeurs retenues et proposées.
/// Elle ne classe jamais une demande hors périmètre (DEB-Q89) : toute demande adressée au service informatique
/// (assistance, exploitation, réseau, applications, développement) est une fiche ; reconnaître une demande étrangère
/// au service informatique relève de l'IA réelle, aucune liste de mots ne le fait sûrement.
/// Comme l'IA réelle depuis A5 (DEB-Q100), elle ne pose aucune question : l'application ajoute la question type de la
/// rubrique suivante après la fusion (<see cref="Dialogue.Composer"/>). La rubrique questionnée est la prochaine
/// rubrique du contexte.
/// <list type="number">
/// <item>Résumé demandé (lot HY15, <see cref="ContexteTour.ResumeDemande"/>) : <c>{ "resume": … }</c>, la synthèse ci-dessous.</item>
/// <item>Non-réponse ou « résumé » envoyé trop tôt (lot HY17, <see cref="Dialogue.Inexploitable"/>) : rien à proposer.</item>
/// <item>Premier tour : la demande initiale est proposée comme intitulé.</item>
/// <item>Rubrique questionnée = résumé : synthèse des rubriques obligatoires retenues, à défaut proposées, une ligne « libellé : valeur »
/// chacune (lot HY14, DEB-Q456) ; aucune → rien à proposer.</item>
/// <item>Sinon : le message répond à la question posée, il est proposé pour la rubrique questionnée.</item>
/// <item>Plus de rubrique questionnée : rien à proposer.</item>
/// </list>
/// </summary>
public static class ScenarioDialogue
{
    public const string MessageIntitule = "Je propose votre demande comme intitulé.";

    public const string MessageReprise = "Je propose votre réponse pour la rubrique questionnée.";

    public const string MessageRien = "Je n'ai rien de plus à proposer.";

    public const string MessageResume = "Voici un résumé tiré des rubriques retenues et proposées : acceptez-le ou corrigez-le.";

    public const string JustificationReprise = "Reprend les mots de l'agent.";

    public const string JustificationResume = Dialogue.JustificationResume;

    private static readonly JsonWriterOptions Ecriture = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static readonly string CodeIntitule = Catalogue.Definition(Rubrique.Intitule).Code;

    private static readonly string CodeResume = Catalogue.Definition(Rubrique.Resume).Code;

    public static string Repondre(ContexteTour contexte)
    {
        if (contexte.ResumeDemande)
        {
            return JsonResume(Synthese(contexte));
        }

        var cible = contexte.ProchaineRubrique;
        if (cible is null)
        {
            return Json(MessageRien, []);
        }

        if (cible != CodeResume && Dialogue.Inexploitable(Source(contexte)))
        {
            return Json(MessageRien, []);
        }

        if (contexte.Historique.Count == 0 && cible != CodeIntitule && EstLibre(contexte, CodeIntitule))
        {
            return Json(MessageIntitule, [(CodeIntitule, Source(contexte), JustificationReprise)]);
        }

        if (cible == CodeResume)
        {
            var synthese = Synthese(contexte);
            return synthese.Length == 0
                ? Json(MessageRien, [])
                : Json(MessageResume, [(CodeResume, synthese, JustificationResume)]);
        }

        return Json(MessageReprise, [(cible, Source(contexte), JustificationReprise)]);
    }

    /// <summary>
    /// Mots repris de l'agent : son message ; pour un tour de documents (lot PJ2), la première ligne du premier document,
    /// jamais la mention de l'envoi (texte normalisé : première ligne non vide).
    /// </summary>
    internal static string Source(ContexteTour contexte) =>
        contexte.Documents is { } documents ? documents[0].Texte.Split('\n')[0] : contexte.Message;

    internal static string Synthese(ContexteTour contexte) =>
        string.Join("\n", contexte.Rubriques
            .Where(etat => etat.Obligatoire && etat.Code != CodeResume && !EstVide(etat))
            .Select(etat => $"{etat.Libelle} : {etat.Valeur ?? etat.PropositionEnAttente}"));

    private static bool EstVide(EtatRubrique etat) => etat is { Valeur: null, PropositionEnAttente: null };

    private static EtatRubrique? Etat(ContexteTour contexte, string code) =>
        contexte.Rubriques.FirstOrDefault(etat => etat.Code == code);

    private static bool EstLibre(ContexteTour contexte, string code) =>
        Etat(contexte, code) is { Valeur: null, PropositionEnAttente: null };

    private static string JsonResume(string resume) => $"{{\"resume\":{JsonSerializer.Serialize(resume)}}}";

    private static string Json(string message, (string Rubrique, string Valeur, string Justification)[] propositions)
    {
        var tampon = new ArrayBufferWriter<byte>(256);
        using (var ecrivain = new Utf8JsonWriter(tampon, Ecriture))
        {
            ecrivain.WriteStartObject();
            ecrivain.WriteString("message", message);
            ecrivain.WriteStartArray("propositions");
            foreach (var (rubrique, valeur, justification) in propositions)
            {
                ecrivain.WriteStartObject();
                ecrivain.WriteString("rubrique", rubrique);
                ecrivain.WriteString("valeur", valeur);
                ecrivain.WriteString("justification", justification);
                ecrivain.WriteEndObject();
            }

            ecrivain.WriteEndArray();
            ecrivain.WriteBoolean("horsPerimetre", false);
            ecrivain.WriteEndObject();
        }

        return Encoding.UTF8.GetString(tampon.WrittenSpan);
    }
}
