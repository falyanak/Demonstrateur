using System.Text.Json;

namespace ExpressionBesoin.Domain.Fiches;

/// <summary>
/// Checklist des faits d'un incident (DEB-Q282, DEB-Q286), en DONNÉES : lue et contrôlée par <see cref="Lire"/> depuis
/// le fichier versionné <c>specifications/triage/checklist-U.json</c> (embarqué au lot U3), passée en paramètre aux
/// fonctions du Domaine. Elle porte le libellé et la question type de chaque fait ; codes, valeurs et ordre des
/// questions sont ceux du code (<see cref="FaitsIncident"/>, <see cref="Incidents.ProchainFait"/>), que le fichier doit
/// répéter exactement. Immuable.
/// </summary>
public sealed class ChecklistIncident
{
    private readonly string[] _libelles;
    private readonly string[] _questions;

    private ChecklistIncident(string[] libelles, string[] questions)
    {
        _libelles = libelles;
        _questions = questions;
    }

    /// <summary>Libellé du fait, placé devant sa question comme celui d'une rubrique (DEB-Q118).</summary>
    public string Libelle(Fait fait) => _libelles[(int)fait];

    /// <summary>Question type du fait, posée quand l'IA n'en rédige pas de valide (DEB-Q282).</summary>
    public string QuestionType(Fait fait) => _questions[(int)fait];

    /// <summary>
    /// Lecture et contrôle de <c>{ "faits": [ { "code", "libelle", "question", "valeurs": [...] } ] }</c> (les autres clés,
    /// dont « description », sont ignorées) : exactement les quatre faits, une fois chacun ; libellé non vide, distinct du
    /// libellé de toute rubrique ; question type qui passe <see cref="Dialogue.QuestionValide"/> et ne se termine par la
    /// question type d'aucune rubrique (sans quoi <see cref="Dialogue.RubriqueQuestionnee"/> prendrait le fait pour une
    /// rubrique) ; valeurs égales à celles du code, sans doublon, casse ignorée. Tout écart → refus au message explicite
    /// (arrêt au démarrage, lot U3).
    /// </summary>
    public static Resultat<ChecklistIncident> Lire(string json)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException exception)
        {
            return new Refus("checklist.jsonInvalide", "La checklist des faits n'est pas un JSON valide : " + exception.Message);
        }

        try
        {
            return Interpreter(document.RootElement);
        }
        finally
        {
            document.Dispose();
        }
    }

    private static Resultat<ChecklistIncident> Interpreter(JsonElement racine)
    {
        if (racine.ValueKind != JsonValueKind.Object
            || !racine.TryGetProperty("faits", out var faits)
            || faits.ValueKind != JsonValueKind.Array)
        {
            return Invalide("la racine doit être un objet dont « faits » est un tableau");
        }

        var libelles = new string[FaitsIncident.Tous.Length];
        var questions = new string[FaitsIncident.Tous.Length];
        var position = 0;
        foreach (var element in faits.EnumerateArray())
        {
            var erreur = LireFait(element, libelles, questions);
            if (erreur is not null)
            {
                return Invalide($"fait n° {position + 1} : {erreur}");
            }

            position++;
        }

        var absents = FaitsIncident.Tous.Where(definition => libelles[(int)definition.Fait] is null).Select(definition => definition.Code).ToArray();
        if (absents.Length > 0)
        {
            return Invalide("faits absents : " + string.Join(", ", absents));
        }

        return Resultat.Succes(new ChecklistIncident(libelles, questions));
    }

    /// <summary>Lit un fait dans les tableaux ; rend le motif du refus, ou <c>null</c>.</summary>
    private static string? LireFait(JsonElement element, string[] libelles, string[] questions)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return "un fait doit être un objet";
        }

        if (ReponseIA.Texte(element, "code") is not { } code || !FaitsIncident.EssayerTrouver(code, out var fait))
        {
            return "code absent ou inconnu (impact, bloque, contournement, securite)";
        }

        if (libelles[(int)fait] is not null)
        {
            return $"fait « {code} » en double";
        }

        if (ReponseIA.Texte(element, "libelle") is not { } libelle)
        {
            return $"« {code} » : libellé absent ou vide";
        }

        if (Catalogue.Toutes.Any(definition => definition.Libelle == libelle))
        {
            return $"« {code} » : libellé « {libelle} » déjà porté par une rubrique";
        }

        if (ReponseIA.Texte(element, "question") is not { } question || !Dialogue.QuestionValide(question))
        {
            return $"« {code} » : question type absente ou invalide (une seule phrase terminée par « ? », {Dialogue.LongueurMaxQuestion} caractères au plus)";
        }

        if (Catalogue.Toutes.Any(definition => definition.QuestionType is { } type && question.EndsWith(type, StringComparison.Ordinal)))
        {
            return $"« {code} » : question type confondue avec celle d'une rubrique";
        }

        var erreurValeurs = ControlerValeurs(element, FaitsIncident.Definition(fait));
        if (erreurValeurs is not null)
        {
            return $"« {code} » : {erreurValeurs}";
        }

        libelles[(int)fait] = libelle;
        questions[(int)fait] = question;
        return null;
    }

    private static string? ControlerValeurs(JsonElement element, DefinitionFait definition)
    {
        var attendues = string.Join(", ", definition.Valeurs);
        if (!element.TryGetProperty("valeurs", out var valeurs) || valeurs.ValueKind != JsonValueKind.Array)
        {
            return $"« valeurs » doit être un tableau ({attendues})";
        }

        var vues = new bool[definition.Valeurs.Length];
        foreach (var valeur in valeurs.EnumerateArray())
        {
            var texte = valeur.ValueKind == JsonValueKind.String ? valeur.GetString()! : valeur.GetRawText();
            var index = IndexDe(definition, texte);
            if (index < 0)
            {
                return $"valeur inconnue « {texte} » (attendues : {attendues})";
            }

            if (vues[index])
            {
                return $"valeur « {texte} » en double";
            }

            vues[index] = true;
        }

        return Array.IndexOf(vues, false) >= 0 ? $"valeurs manquantes (attendues : {attendues})" : null;
    }

    private static int IndexDe(DefinitionFait definition, string texte)
    {
        for (var i = 0; i < definition.Valeurs.Length; i++)
        {
            if (string.Equals(definition.Valeurs[i], texte, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    private static Refus Invalide(string detail) =>
        new("checklist.invalide", "Checklist des faits d'un incident invalide : " + detail + ".");
}
