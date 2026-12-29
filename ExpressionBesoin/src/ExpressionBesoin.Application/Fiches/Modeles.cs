using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>Agent du référentiel fictif : nom, bureau et chef de service qui valide ses fiches.</summary>
public sealed record Agent(string Identifiant, string Nom, string Bureau, string Valideur);

/// <summary>Auteur d'un échange du dialogue.</summary>
public enum AuteurEchange : byte
{
    Agent,
    IA,
}

/// <summary>Échange du dialogue, persisté à part de la fiche (DEB-Q21).</summary>
public sealed record Echange(AuteurEchange Auteur, string Texte, DateTimeOffset Le)
{
    /// <summary>
    /// Nom EXACT du modèle qui a servi au tour (lot HY13, DEB-Q453), porté par la réponse de l'application ; <c>null</c> pour
    /// un message de l'agent, une réponse fixe, l'IA scénarisée et tout échange antérieur au schéma 6. Propriété <c>init</c>,
    /// comme <see cref="ContexteTour.Incident"/>.
    /// </summary>
    public string? Modele { get; init; }
}

/// <summary>
/// Fiche et version de son enregistrement (lot CE1, DEB-Q423) : donnée de STOCKAGE, inconnue du Domaine et du contenu JSON ;
/// elle avance de un à chaque écriture et dit d'après quel état une décision a été prise.
/// </summary>
public sealed record FicheVersionnee(FicheBesoin Fiche, long Version)
{
    /// <summary>Version d'une fiche créée, et de toute fiche d'une base migrée.</summary>
    public const long Premiere = 1;
}

/// <summary>
/// Échange réduit à ce que demande la liste (chantier TC, DEB-Q354) : fiche, auteur, instant, modèle ; le texte n'est ni
/// lu ni transféré.
/// </summary>
public sealed record InstantEchange(Guid FicheId, AuteurEchange Auteur, DateTimeOffset Le)
{
    /// <summary>Modèle de l'échange (<see cref="Echange.Modele"/>, lot HY13).</summary>
    public string? Modele { get; init; }
}

/// <summary>
/// Ligne de la liste rendue par <see cref="ServiceFiches.Lister"/> (chantier TC, DEB-Q355) : le résumé du dépôt, inchangé,
/// et le temps cumulé des réponses de l'assistant (<see cref="TempsCumule"/>), <c>null</c> sans aucune durée de tour.
/// <c>Modeles</c> en dernier (lot HY13, DEB-Q453) : modèles distincts de la fiche (<see cref="ModelesFiche"/>), liste vide si
/// aucun n'est connu ; sans valeur par défaut, pour qu'une construction qui l'oublie ne compile pas.
/// </summary>
public sealed record LigneListe(ResumeFiche Resume, long? TempsCumuleMs, ListeImmuable<string> Modeles);

/// <summary>
/// Ligne de la page Liste (plan §6) ; colonnes dénormalisées du dépôt (plan §4, performance). <c>Classement</c> en
/// dernier (lot X1, DEB-Q274) : <c>null</c> pour une fiche sans classement ; sans valeur par défaut, pour qu'un appel qui
/// l'oublie ne compile pas. <c>CreePar</c> en dernier (lot Y1, DEB-Q306) : login Windows du créateur, <c>null</c> pour
/// une fiche antérieure à Y ; sans valeur par défaut, de même.
/// </summary>
public sealed record ResumeFiche(
    Guid Id,
    string? Numero,
    string? Intitule,
    string Demandeur,
    Statut Statut,
    DateTimeOffset CreeeLe,
    DateTimeOffset? ConfirmeeLe,
    Classement? Classement,
    string? CreePar)
{
    /// <summary>Projection d'une fiche : seule source des colonnes de liste, au dépôt comme aux tests.</summary>
    public static ResumeFiche De(FicheBesoin fiche) =>
        new(
            fiche.Id,
            fiche.Numero,
            fiche.ChampDe(Rubrique.Intitule).Valeur,
            fiche.EnTete.Demandeur,
            fiche.Statut,
            fiche.EnTete.CreeeLe,
            fiche.ConfirmeeLe,
            fiche.Classement,
            fiche.EnTete.CreePar);
}

/// <summary>État d'une rubrique transmis à l'IA : code du contrat, libellé, valeur retenue, proposition en attente.</summary>
public sealed record EtatRubrique(string Code, string Libelle, bool Obligatoire, string? Valeur, string? PropositionEnAttente);

/// <summary>
/// Partie VARIABLE d'un tour de dialogue (plan §4) : message de l'agent, historique, état de la fiche, rubriques
/// obligatoires manquantes, prochaine rubrique à questionner (<c>null</c> s'il n'y en a plus), codes des rubriques à
/// questionner dans l'ordre, sans le résumé (<see cref="Dialogue.AQuestionner"/>, lot A7, DEB-Q117). La partie fixe du
/// prompt (consignes, modèle de fiche) appartient à l'adaptateur (A1).
/// </summary>
public sealed record ContexteTour(
    string Message,
    ListeImmuable<Echange> Historique,
    ListeImmuable<EtatRubrique> Rubriques,
    ListeImmuable<string> Manquantes,
    string? ProchaineRubrique,
    ListeImmuable<string> AQuestionner)
{
    /// <summary>
    /// Partie du tour propre à une fiche d'incident (lot U3, DEB-Q282, DEB-Q295) ; <c>null</c> pour une demande, ou sans
    /// checklist (chantier U inactif) : le prompt reste celui d'avant U. Propriété <c>init</c> hors du constructeur : les
    /// constructions existantes restent inchangées.
    /// </summary>
    public ContexteIncident? Incident { get; init; }

    /// <summary>
    /// Documents joints lus par l'IA à CE tour seulement (chantier PJ, DEB-Q370, DEB-Q391) : textes normalisés, dans
    /// l'ordre de l'envoi ; <see cref="Message"/> est alors la mention enregistrée dans l'historique, jamais le texte.
    /// <c>null</c> pour un tour ordinaire. Propriété <c>init</c>, comme <see cref="Incident"/>.
    /// </summary>
    public ListeImmuable<DocumentExtrait>? Documents { get; init; }

    /// <summary>
    /// L'agent demande le résumé, que l'application vient de lui proposer (lot HY15, DEB-Q457 ;
    /// <see cref="DecisionsFiches.DemandeDeResume"/>) : l'IA ne rend que lui, <c>{ "resume": texte }</c>, relu par
    /// <see cref="ReponseIA.LireResume"/>.
    /// </summary>
    public bool ResumeDemande { get; init; }
}

/// <summary>Fait à demander au tour (lot U3) : code des consignes de relevé, libellé et question type de la checklist.</summary>
public sealed record FaitAQuestionner(string Code, string Libelle, string QuestionType);

/// <summary>
/// Contexte d'un tour pour un incident (lot U3) : <paramref name="FaitQuestionne"/>, code du fait sur lequel portait la
/// dernière question de l'application (<see cref="Incidents.FaitQuestionne"/>), <c>null</c> sinon ;
/// <paramref name="FaitADemander"/>, fait annoncé à l'IA pour qu'elle en rédige la question (DEB-Q295),
/// <c>null</c> quand aucun ne reste (<see cref="Incidents.ProchainFait"/>).
/// </summary>
public sealed record ContexteIncident(string? FaitQuestionne, FaitAQuestionner? FaitADemander);

/// <summary>
/// Fiche, historique de son dialogue (DEB-Q21) et transitions de son cycle de vie (DEB-Q77), pour l'affichage et la
/// reprise.
/// </summary>
public sealed record FicheConsultee(FicheBesoin Fiche, ListeImmuable<Echange> Historique, ListeImmuable<Transition> Transitions)
{
    /// <summary>Version lue avec la fiche (lot CE1) ; propriété <c>init</c>, comme <see cref="ContexteTour.Incident"/>.</summary>
    public long Version { get; init; }
}

/// <summary>
/// Issue d'un tour (plan §5 : <c>{ message, fiche }</c>) : réponse de l'IA, indicateur hors périmètre (DEB-Q23),
/// propositions écartées à la lecture (DEB-Q19), fiche après fusion. <c>DureeMs</c> en dernier (lot Z1, DEB-Q316,
/// DEB-Q317) : durée du tour par <see cref="DureesTour.De"/> sur ses deux échanges, <c>null</c> pour un écart négatif ;
/// sans valeur par défaut, pour qu'une construction qui l'oublie ne compile pas.
/// </summary>
public sealed record TourDialogue(
    string Message,
    bool HorsPerimetre,
    ListeImmuable<PropositionEcartee> Ecartees,
    FicheBesoin Fiche,
    long? DureeMs)
{
    /// <summary>Version de la fiche une fois le tour écrit (lot CE1), posée par le cas d'usage après l'écriture.</summary>
    public long Version { get; init; }
}

/// <summary>Fiche validée au format .docx.</summary>
public sealed record DocumentFiche(string NomFichier, byte[] Contenu);
