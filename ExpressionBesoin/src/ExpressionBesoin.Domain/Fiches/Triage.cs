using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace ExpressionBesoin.Domain.Fiches;

/// <summary>Catégorie de la demande (chantier T, DEB-Q189) : liste fermée de sept familles, dans l'ordre du catalogue de services.</summary>
public enum Categorie : byte
{
    AssistancePoste,
    ComptesAcces,
    Materiel,
    Applications,
    ReseauTelephonie,
    Exploitation,
    Developpement,
}

/// <summary>Décision « dans le périmètre » du triage, distincte de la catégorie (DEB-Q189) : trois issues.</summary>
public enum Perimetre : byte
{
    Oui,
    Non,
    Incertain,
}

/// <summary>
/// Définition d'une catégorie : <paramref name="Code"/> camelCase stable (réponse du classifieur, grille
/// <c>specifications/triage/grille-T1.json</c>, contrat de l'API au lot T3), libellé affiché (badge, lot T4).
/// </summary>
public sealed record DefinitionCategorie(Categorie Categorie, string Code, string Libelle);

/// <summary>Catalogue des catégories (DEB-Q189).</summary>
public static class Categories
{
    /// <summary>Toutes les catégories ; <c>Toutes[(int)c].Categorie == c</c>.</summary>
    public static ImmutableArray<DefinitionCategorie> Toutes { get; } =
    [
        new(Categorie.AssistancePoste, "assistancePoste", "Assistance au poste"),
        new(Categorie.ComptesAcces, "comptesAcces", "Comptes et accès"),
        new(Categorie.Materiel, "materiel", "Matériel numérique"),
        new(Categorie.Applications, "applications", "Applications"),
        new(Categorie.ReseauTelephonie, "reseauTelephonie", "Réseau et téléphonie"),
        new(Categorie.Exploitation, "exploitation", "Exploitation"),
        new(Categorie.Developpement, "developpement", "Développement"),
    ];

    private static readonly FrozenDictionary<string, Categorie> ParCode =
        Toutes.ToFrozenDictionary(definition => definition.Code, definition => definition.Categorie, StringComparer.OrdinalIgnoreCase);

    public static DefinitionCategorie Definition(Categorie categorie) => Toutes[(int)categorie];

    /// <summary>Catégorie d'un code, casse ignorée (comme les rubriques, DEB-Q19) ; « aucune » n'en est pas une.</summary>
    public static bool EssayerTrouver(string code, out Categorie categorie) => ParCode.TryGetValue(code, out categorie);
}

/// <summary>
/// Classement de la fiche (DEB-Q196, DEB-Q202) : sa catégorie, et si elle est NETTE (triage « oui », ou choix de
/// l'agent). Seul un classement net applique la grille des rubriques obligatoires ; sinon (catégorie venue de l'issue
/// « incertain »), les dix rubriques obligatoires d'avant T restent (DEB-Q199).
/// </summary>
public sealed record Classement(Categorie Categorie, bool Nette);

/// <summary>Réponse du classifieur relue (DEB-Q195) : issue de périmètre, catégorie (<c>null</c> : « aucune », absente ou inconnue).</summary>
public sealed record ClassementDemande(Perimetre Perimetre, Categorie? Categorie)
{
    /// <summary>
    /// Nature de la demande (chantier U, DEB-Q280) ; <see cref="Nature.Demande"/> par défaut. Propriété <c>init</c> hors du
    /// constructeur : les constructions existantes restent inchangées (comme <see cref="FicheBesoin.Classement"/>).
    /// </summary>
    public Nature Nature { get; init; }
}

/// <summary>
/// Triage de la demande (chantier T, plan-v2 §6) : lecture de la réponse du classifieur (DEB-Q195, DEB-Q205), classement
/// qui en découle (DEB-Q202), question fixe de l'issue « incertain » et lecture de la réponse de l'agent (DEB-Q197,
/// DEB-Q204). Fonctions pures.
/// </summary>
public static class Triage
{
    /// <summary>Question fixe posée par l'application quand le classement rend « incertain » (DEB-Q197).</summary>
    public const string QuestionPerimetre =
        "Votre demande concerne-t-elle un outil informatique : un équipement, un logiciel, une application, un compte, le réseau ou le téléphone ?";

    /// <summary>
    /// Phrase fixe placée en tête du message d'un tour dont le classement a été tenté sans aboutir (chantier K, DEB-Q232,
    /// DEB-Q236, DEB-Q237) : panne, délai dépassé, réponse illisible ou sans catégorie. En tête, pour que la question de
    /// l'application reste la dernière ligne du message (<see cref="Dialogue.RubriqueQuestionnee"/>, <see cref="EstQuestionPerimetre"/>).
    /// </summary>
    public const string ClassementManquant =
        "La catégorie de la demande n'a pas pu être déterminée : vous pouvez la choisir dans la fiche.";

    /// <summary>Nombre maximal d'appels du classifieur pour une fiche, premier message compris (DEB-Q235).</summary>
    public const int EssaisClassement = 3;

    private static readonly FrozenDictionary<string, Perimetre> Perimetres = new Dictionary<string, Perimetre>
    {
        ["oui"] = Perimetre.Oui,
        ["non"] = Perimetre.Non,
        ["incertain"] = Perimetre.Incertain,
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Lecture du texte rendu par le classifieur : <c>{ "categorie": code, "perimetre": "oui" | "non" | "incertain",
    /// "nature": "incident" | "demande", "justification": texte }</c> (consignes <c>specifications/triage/consignes-U-classement.txt</c>
    /// depuis le lot U3, DEB-Q288 ; <c>nature</c> depuis le chantier U, DEB-Q280). Une clôture <c>```json</c> est tolérée, comme pour
    /// <see cref="ReponseIA.Lire"/> ; casse ignorée. JSON invalide, racine non objet, périmètre absent ou inconnu → refus (la
    /// coquille passe alors en mode dégradé, DEB-Q199). Catégorie « aucune », absente ou inconnue → <c>null</c>, sans refus ;
    /// nature absente ou autre que « incident » → <see cref="Nature.Demande"/>, sans refus (une fiche n'est jamais qualifiée
    /// à tort) ; la justification n'est pas lue (elle sert aux sondes).
    /// </summary>
    public static Resultat<ClassementDemande> Lire(string texte)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(ReponseIA.RetirerCloture(texte));
        }
        catch (JsonException exception)
        {
            return new Refus("triage.jsonInvalide", "La réponse du classement n'est pas un JSON valide : " + exception.Message);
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

    /// <summary>
    /// Classement de la fiche tiré de la réponse du classifieur (DEB-Q202) : net pour « oui », non net pour « incertain »,
    /// aucun sans catégorie ou pour « non ».
    /// </summary>
    public static Classement? ClassementDe(ClassementDemande classement) =>
        classement.Categorie is { } categorie && classement.Perimetre != Perimetre.Non
            ? new Classement(categorie, classement.Perimetre == Perimetre.Oui)
            : null;

    /// <summary>
    /// Classement rattrapé après le premier message (chantier K, DEB-Q234) : le dialogue n'est jamais arrêté ; net pour
    /// « oui », NON NET pour « incertain » et « non » (badge « à confirmer », les dix rubriques obligatoires, DEB-Q199 ; le
    /// chef de service tranche, refuser à tort bloquerait l'agent) ; aucun sans catégorie.
    /// </summary>
    public static Classement? ClassementRattrape(ClassementDemande classement) =>
        classement.Categorie is { } categorie ? new Classement(categorie, classement.Perimetre == Perimetre.Oui) : null;

    /// <summary>Message d'un tour précédé de <see cref="ClassementManquant"/> (DEB-Q232), séparé comme les parties d'un message composé.</summary>
    public static string AvecClassementManquant(string message) => ClassementManquant + Dialogue.Separateur + message;

    /// <summary>Vrai si le message de l'application signale un classement manquant : un essai du classifieur a échoué (DEB-Q235).</summary>
    public static bool SignaleClassementManquant(string messageIA) => messageIA.StartsWith(ClassementManquant, StringComparison.Ordinal);

    /// <summary>Vrai si le message de l'application se termine par la question fixe : le message suivant de l'agent y répond (DEB-Q204).</summary>
    public static bool EstQuestionPerimetre(string messageIA) => messageIA.EndsWith(QuestionPerimetre, StringComparison.Ordinal);

    /// <summary>
    /// Réponse de l'agent à la question fixe (DEB-Q197, DEB-Q204) : négative si son premier mot (lettres consécutives
    /// après les blancs de tête, accents et casse ignorés) est « non » ; toute autre réponse est positive (refuser à tort
    /// bloque l'agent, plan-v2 §5).
    /// </summary>
    public static bool ReponseNegative(string reponse)
    {
        var mot = new StringBuilder(3);
        foreach (var caractere in reponse.TrimStart().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (!char.IsLetter(caractere))
            {
                break;
            }

            mot.Append(caractere);
        }

        return string.Equals(mot.ToString(), "non", StringComparison.OrdinalIgnoreCase);
    }

    private static Resultat<ClassementDemande> Interpreter(JsonElement racine)
    {
        if (racine.ValueKind != JsonValueKind.Object)
        {
            return FormeInvalide("la racine n'est pas un objet");
        }

        if (ReponseIA.Texte(racine, "perimetre") is not { } code || !Perimetres.TryGetValue(code, out var perimetre))
        {
            return FormeInvalide("« perimetre » doit valoir « oui », « non » ou « incertain »");
        }

        Categorie? categorie = ReponseIA.Texte(racine, "categorie") is { } nom && Categories.EssayerTrouver(nom, out var trouvee)
            ? trouvee
            : null;
        var nature = string.Equals(ReponseIA.Texte(racine, "nature"), "incident", StringComparison.OrdinalIgnoreCase)
            ? Nature.Incident
            : Nature.Demande;
        return Resultat.Succes(new ClassementDemande(perimetre, categorie) { Nature = nature });
    }

    private static Refus FormeInvalide(string detail) =>
        new("triage.formeInvalide", "Réponse du classement inattendue : " + detail + ".");
}
