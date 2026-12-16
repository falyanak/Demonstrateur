using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Text.Json;

namespace ExpressionBesoin.Domain.Fiches;

/// <summary>
/// Nature de la demande (chantier U, DEB-Q280), rendue par le classifieur. <see cref="Demande"/> vaut zéro : la valeur
/// par défaut, absente ou inconnue, ne qualifie jamais une fiche à tort.
/// </summary>
public enum Nature : byte
{
    Demande,
    Incident,
}

/// <summary>Fait de la priorité d'un incident (DEB-Q281, DEB-Q286), dans l'ordre où l'application les demande (DEB-Q285).</summary>
public enum Fait : byte
{
    Impact,
    Bloque,
    Contournement,
    Securite,
}

/// <summary>Impact d'un incident (DEB-Q281) : une personne (bas), un service (moyen), tous (haut).</summary>
public enum Impact : byte
{
    Personne,
    Service,
    Tous,
}

/// <summary>Urgence d'un incident (DEB-Q281).</summary>
public enum Urgence : byte
{
    Haute,
    Moyenne,
    Basse,
}

/// <summary>Priorité d'un incident (DEB-Q281) ; <see cref="AQualifier"/> tant qu'un fait nécessaire manque, jamais devinée.</summary>
public enum Priorite : byte
{
    AQualifier,
    P1,
    P2,
    P3,
    P4,
}

/// <summary>Ensemble des faits déjà demandés à l'agent (DEB-Q289) : un bit par <see cref="Fait"/>, à son ordinal.</summary>
[Flags]
public enum FaitsDemandes : byte
{
    Aucun = 0,
    Impact = 1,
    Bloque = 2,
    Contournement = 4,
    Securite = 8,
}

/// <summary>
/// Définition d'un fait : <paramref name="Code"/> camelCase stable (réponse de l'IA, checklist
/// <c>specifications/triage/checklist-U.json</c>, consignes <c>consignes-U-releve.txt</c>) et ses valeurs énumérées, dans
/// l'ordre des consignes ; « inconnu » n'en est pas une (le fait reste inconnu).
/// </summary>
public sealed record DefinitionFait(Fait Fait, string Code, ImmutableArray<string> Valeurs);

/// <summary>Catalogue des quatre faits communs (DEB-Q286).</summary>
public static class FaitsIncident
{
    /// <summary>Tous les faits ; <c>Tous[(int)f].Fait == f</c>.</summary>
    public static ImmutableArray<DefinitionFait> Tous { get; } =
    [
        new(Fait.Impact, "impact", ["personne", "service", "tous"]),
        new(Fait.Bloque, "bloque", ["oui", "non"]),
        new(Fait.Contournement, "contournement", ["oui", "non"]),
        new(Fait.Securite, "securite", ["oui", "non"]),
    ];

    private static readonly FrozenDictionary<string, Fait> ParCode =
        Tous.ToFrozenDictionary(definition => definition.Code, definition => definition.Fait, StringComparer.OrdinalIgnoreCase);

    public static DefinitionFait Definition(Fait fait) => Tous[(int)fait];

    /// <summary>Fait d'un code, casse ignorée (comme les rubriques, DEB-Q19).</summary>
    public static bool EssayerTrouver(string code, out Fait fait) => ParCode.TryGetValue(code, out fait);

    /// <summary>
    /// Valeur connue d'un fait, par son code des consignes de relevé (« personne », « service », « tous » ; « oui »,
    /// « non ») ; <c>null</c> s'il est inconnu (lot U3 : stockage, DEB-Q296 ; API, DEB-Q297).
    /// </summary>
    public static string? Valeur(Faits faits, Fait fait) => fait switch
    {
        Fait.Impact => faits.Impact is { } impact ? Definition(Fait.Impact).Valeurs[(int)impact] : null,
        Fait.Bloque => OuiNon(faits.Bloque, Fait.Bloque),
        Fait.Contournement => OuiNon(faits.Contournement, Fait.Contournement),
        Fait.Securite => OuiNon(faits.Securite, Fait.Securite),
        _ => throw new ArgumentOutOfRangeException(nameof(fait), fait, "Fait inconnu."),
    };

    /// <summary>« oui » ou « non » (premières valeurs du fait, dans l'ordre des consignes) ; <c>null</c> si inconnu.</summary>
    private static string? OuiNon(bool? valeur, Fait fait) => valeur is { } oui ? Definition(fait).Valeurs[oui ? 0 : 1] : null;
}

/// <summary>
/// Valeurs relevées des quatre faits ; <c>null</c> : inconnu. Structure sans allocation ; <c>default</c> : tout inconnu.
/// </summary>
public readonly record struct Faits(Impact? Impact, bool? Bloque, bool? Contournement, bool? Securite)
{
    /// <summary>Aucun fait connu.</summary>
    public static Faits Aucun => default;

    /// <summary>Vrai si la valeur de <paramref name="fait"/> est connue.</summary>
    public bool EstConnu(Fait fait) => fait switch
    {
        Fait.Impact => Impact.HasValue,
        Fait.Bloque => Bloque.HasValue,
        Fait.Contournement => Contournement.HasValue,
        Fait.Securite => Securite.HasValue,
        _ => throw new ArgumentOutOfRangeException(nameof(fait), fait, "Fait inconnu."),
    };

    /// <summary>
    /// Fusion d'un relevé (DEB-Q291) : chaque valeur relevée remplace la précédente, l'agent peut se corriger ; un fait
    /// inconnu au relevé garde sa valeur.
    /// </summary>
    public Faits Fusionner(Faits releves) => new(
        releves.Impact ?? Impact,
        releves.Bloque ?? Bloque,
        releves.Contournement ?? Contournement,
        releves.Securite ?? Securite);

    /// <summary>
    /// Faits où <paramref name="fait"/> redevient inconnu, les autres inchangés (lot U6, DEB-Q323) : un relevé ainsi
    /// réduit, fusionné (<see cref="Fusionner"/>), laisse la valeur précédente du fait, inconnue pour un fait questionné.
    /// </summary>
    public Faits Oublier(Fait fait) => fait switch
    {
        Fait.Impact => this with { Impact = null },
        Fait.Bloque => this with { Bloque = null },
        Fait.Contournement => this with { Contournement = null },
        Fait.Securite => this with { Securite = null },
        _ => throw new ArgumentOutOfRangeException(nameof(fait), fait, "Fait inconnu."),
    };
}

/// <summary>
/// Qualification d'une fiche d'incident (DEB-Q280 à DEB-Q282) : faits relevés et faits déjà demandés (DEB-Q289). Une
/// fiche de nature « demande » n'en a pas (<see cref="FicheBesoin.Qualification"/> nulle).
/// </summary>
public sealed record Qualification(Faits Faits, FaitsDemandes Demandes)
{
    /// <summary>Incident tout juste reconnu : aucun fait connu, aucun demandé.</summary>
    public static Qualification Vide { get; } = new(Faits.Aucun, FaitsDemandes.Aucun);

    /// <summary>Vrai si <paramref name="fait"/> a déjà été demandé à l'agent.</summary>
    public bool EstDemande(Fait fait) => (Demandes & Bit(fait)) != 0;

    /// <summary>Qualification où <paramref name="fait"/> est noté comme demandé.</summary>
    public Qualification AvecDemande(Fait fait) => this with { Demandes = Demandes | Bit(fait) };

    /// <summary>Qualification où le relevé est fusionné (<see cref="Faits.Fusionner"/>).</summary>
    public Qualification AvecReleves(Faits releves) => this with { Faits = Faits.Fusionner(releves) };

    private static FaitsDemandes Bit(Fait fait) => (FaitsDemandes)(1 << (int)fait);
}

/// <summary>
/// Lecture des faits relevés par l'IA (DEB-Q282, DEB-Q287) : objet <c>{ "impact": "personne" | "service" | "tous" |
/// "inconnu", "bloque", "contournement", "securite": "oui" | "non" | "inconnu", "justification": texte }</c> (consignes
/// <c>consignes-U-releve.txt</c>, DEB-Q288). Valeurs à la casse ignorée ; « inconnu », valeur hors énumération, absente
/// ou non textuelle → fait inconnu, sans refus ; la justification n'est pas lue. Fonctions pures.
/// </summary>
public static class ReleveFaits
{
    /// <summary>
    /// Lecture d'une réponse de relevé (forme mesurée par U1). Une clôture <c>```json</c> est tolérée, comme pour
    /// <see cref="ReponseIA.Lire"/>. JSON invalide ou racine non objet → refus ; tout le reste se lit.
    /// </summary>
    public static Resultat<Faits> Lire(string texte)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(ReponseIA.RetirerCloture(texte));
        }
        catch (JsonException exception)
        {
            return new Refus("releve.jsonInvalide", "Le relevé des faits n'est pas un JSON valide : " + exception.Message);
        }

        try
        {
            return document.RootElement.ValueKind == JsonValueKind.Object
                ? Resultat.Succes(DepuisObjet(document.RootElement))
                : new Refus("releve.formeInvalide", "Relevé des faits inattendu : la racine n'est pas un objet.");
        }
        finally
        {
            document.Dispose();
        }
    }

    /// <summary>Faits de la propriété <paramref name="nom"/> de <paramref name="racine"/> ; absente ou non objet → <see cref="Faits.Aucun"/>.</summary>
    internal static Faits Dans(JsonElement racine, string nom) =>
        racine.TryGetProperty(nom, out var objet) && objet.ValueKind == JsonValueKind.Object ? DepuisObjet(objet) : Faits.Aucun;

    /// <summary>Faits d'un objet JSON (<paramref name="objet"/> est un objet).</summary>
    internal static Faits DepuisObjet(JsonElement objet) => new(
        LireImpact(ReponseIA.Texte(objet, "impact")),
        LireOuiNon(ReponseIA.Texte(objet, "bloque")),
        LireOuiNon(ReponseIA.Texte(objet, "contournement")),
        LireOuiNon(ReponseIA.Texte(objet, "securite")));

    private static Impact? LireImpact(string? code) =>
        Egal(code, "personne") ? Impact.Personne
        : Egal(code, "service") ? Impact.Service
        : Egal(code, "tous") ? Impact.Tous
        : null;

    private static bool? LireOuiNon(string? code) =>
        Egal(code, "oui") ? true
        : Egal(code, "non") ? false
        : null;

    private static bool Egal(string? code, string attendu) => string.Equals(code, attendu, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Priorité d'un incident (DEB-Q281) : matrice ITIL impact × urgence, en table. Urgence haute : sécurité = oui, ou bloque
/// = oui et contournement = non ; moyenne : bloque = oui et contournement = oui ; basse : bloque = non ; l'urgence n'est
/// fixée que si les faits connus la fixent (plan-v3 §8.2). Fonctions pures et totales.
/// </summary>
public static class Priorites
{
    /// <summary>Indexée par <c>(int)impact * 3 + (int)urgence</c> : personne, service, tous × haute, moyenne, basse.</summary>
    private static readonly Priorite[] Matrice =
    [
        Priorite.P3, Priorite.P4, Priorite.P4,
        Priorite.P2, Priorite.P3, Priorite.P4,
        Priorite.P1, Priorite.P2, Priorite.P3,
    ];

    /// <summary>Urgence fixée par les faits connus ; <c>null</c> si un fait nécessaire manque.</summary>
    public static Urgence? UrgenceDe(Faits faits)
    {
        if (faits.Securite == true || (faits.Bloque == true && faits.Contournement == false))
        {
            return Urgence.Haute;
        }

        if (faits.Securite is null)
        {
            return null;
        }

        return faits.Bloque switch
        {
            false => Urgence.Basse,
            true when faits.Contournement == true => Urgence.Moyenne,
            _ => null,
        };
    }

    /// <summary>Priorité des faits ; <see cref="Priorite.AQualifier"/> si l'impact ou l'urgence n'est pas fixé.</summary>
    public static Priorite Calculer(Faits faits) =>
        faits.Impact is { } impact && UrgenceDe(faits) is { } urgence ? Matrice[((int)impact * 3) + (int)urgence] : Priorite.AQualifier;

    /// <summary>Priorité d'une fiche : celle de ses faits pour un incident ; <c>null</c> pour une demande (aucune priorité).</summary>
    public static Priorite? De(FicheBesoin fiche) => fiche.Qualification is { } qualification ? Calculer(qualification.Faits) : null;
}
