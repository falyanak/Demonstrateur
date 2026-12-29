namespace ExpressionBesoin.Domain.Fiches;

/// <summary>Origine de la valeur d'un champ (DEB-Q13 : une proposition vit toujours dans la proposition en attente).</summary>
public enum Origine : byte
{
    Vide,
    AccepteeIA,
    Manuelle,
}

/// <summary>Statut de la fiche (plan §3).</summary>
public enum Statut : byte
{
    Brouillon,
    Soumise,
    Validee,
    ACompleter,
    Refusee,
}

/// <summary>Décision simulée du chef de service (DEB-Q3).</summary>
public enum TypeDecision : byte
{
    Valider,
    DemanderComplements,
    Refuser,
}

/// <summary>Valeur proposée par l'IA, avec sa justification.</summary>
public sealed record Proposition(string Valeur, string Justification);

/// <summary>
/// Métadonnées d'un document joint à l'ouverture de la fiche (chantier PJ, DEB-Q373, DEB-Q396) : nom affiché, format
/// (<c>txt</c>, <c>md</c>, <c>docx</c>), octets reçus, empreinte SHA-256 en hexadécimal majuscule, caractères comptés.
/// Ni le fichier ni son texte ne sont conservés.
/// </summary>
public sealed record DocumentJoint(string Nom, string Format, long Octets, string Sha256, int Caracteres);

/// <summary>Champ d'une rubrique : valeur retenue, son origine, au plus une proposition en attente.</summary>
public sealed record Champ(string? Valeur, Origine Origine, Proposition? PropositionEnAttente)
{
    public static Champ Initial { get; } = new(null, Origine.Vide, null);

    /// <summary>État affiché « Proposée » : aucune valeur retenue, une proposition en attente (DEB-Q13).</summary>
    public bool EstProposee => Origine == Origine.Vide && PropositionEnAttente is not null;
}

/// <summary>En-tête renseigné par le système (référentiel fictif agent → service → chef de service).</summary>
public sealed record EnTete(string Demandeur, string Bureau, string Valideur, DateTimeOffset CreeeLe)
{
    /// <summary>
    /// Login Windows de la personne qui a CRÉÉ la fiche (chantier Y, DEB-Q306), <c>DOMAINE\nom</c> : posé une fois à la
    /// création (<see cref="Fiche.LoginCreateur"/>), jamais changé ensuite ; <c>null</c> pour une fiche antérieure à Y.
    /// Étranger au flux fictif (demandeur, valideur). Propriété <c>init</c> hors du constructeur, comme
    /// <see cref="FicheBesoin.Classement"/> : les constructions existantes restent inchangées.
    /// </summary>
    public string? CreePar { get; init; }
}

/// <summary>Décision du circuit ; la liste des décisions ne fait que s'allonger (DEB-Q18).</summary>
public sealed record Decision(TypeDecision Type, string Auteur, DateTimeOffset Le, string? Commentaire);

/// <summary>
/// Rubriques passées (lot HY17) : questionnées une fois, l'agent a dit ne pas savoir. Un bit par <see cref="Rubrique"/>, sans
/// allocation ; <c>default</c> : aucune.
/// </summary>
public readonly record struct RubriquesPassees(uint Masque)
{
    public bool Contient(Rubrique rubrique) => (Masque & (1u << (int)rubrique)) != 0;

    public RubriquesPassees Avec(Rubrique rubrique) => new(Masque | (1u << (int)rubrique));
}

/// <summary>
/// Fiche d'expression de besoin, immuable. <paramref name="Champs"/> : un champ par rubrique, indexé par l'ordinal de
/// <see cref="Rubrique"/> (<see cref="ChampDe"/>). <paramref name="Numero"/> : attribué à la première soumission.
/// </summary>
public sealed record FicheBesoin(
    Guid Id,
    string? Numero,
    Statut Statut,
    EnTete EnTete,
    ListeImmuable<Champ> Champs,
    DateTimeOffset? ConfirmeeLe,
    ListeImmuable<Decision> Decisions)
{
    /// <summary>
    /// Classement de la demande (chantier T, DEB-Q196, DEB-Q202) : posé par le triage au premier message, changé par
    /// l'agent en Brouillon ; <c>null</c> : aucun (mode dégradé, dix rubriques obligatoires, DEB-Q199). Propriété
    /// <c>init</c> hors du constructeur (DEB-Q201) : les constructions existantes restent inchangées.
    /// </summary>
    public Classement? Classement { get; init; }

    /// <summary>
    /// Qualification d'un incident (chantier U, DEB-Q280 à DEB-Q282) : faits relevés et faits demandés ; <c>null</c> pour
    /// une demande. Posée au classement (<see cref="Incidents.QualificationInitiale"/>), gardée quand l'agent change la
    /// catégorie (DEB-Q292). Propriété <c>init</c> hors du constructeur, comme <see cref="Classement"/>.
    /// </summary>
    public Qualification? Qualification { get; init; }

    /// <summary>
    /// Documents joints à l'ouverture (chantier PJ, DEB-Q396), dans l'ordre de l'envoi ; <c>null</c> : aucun (fiche ouverte
    /// par un message, ou antérieure à PJ2). Propriété <c>init</c> hors du constructeur, comme <see cref="Classement"/>.
    /// </summary>
    public ListeImmuable<DocumentJoint>? Documents { get; init; }

    /// <summary>
    /// Rubriques que l'agent a dit ne pas savoir renseigner (lot HY17, <see cref="Dialogue.Passer"/>) : plus jamais questionnées,
    /// toujours obligatoires, donc à compléter avant de soumettre. Sans effet dès que la rubrique a une valeur ou une
    /// proposition. Propriété <c>init</c> hors du constructeur, comme <see cref="Classement"/>.
    /// </summary>
    public RubriquesPassees Passees { get; init; }

    /// <summary>Nature de la fiche (DEB-Q280) : incident si elle porte une qualification ; un état incohérent est impossible.</summary>
    public Nature Nature => Qualification is null ? Nature.Demande : Nature.Incident;

    public Champ ChampDe(Rubrique rubrique) => Champs[(int)rubrique];

    /// <summary>Seule une fiche au statut Brouillon se modifie (DEB-Q16).</summary>
    public bool EstModifiable => Statut == Statut.Brouillon;
}
