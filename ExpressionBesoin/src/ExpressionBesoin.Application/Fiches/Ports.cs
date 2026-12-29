using System.Collections.Immutable;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Issue d'une écriture (lot CE1, DEB-Q423) : constat de l'adaptateur, jamais une décision ; hors <see cref="Ecrite"/>, RIEN
/// n'est écrit. Ce qu'il faut en faire (rejouer, refuser) appartient au cas d'usage.
/// </summary>
public enum IssueEcriture : byte
{
    Ecrite,

    /// <summary>La fiche a changé, ou disparu, depuis la version lue.</summary>
    VersionDepassee,

    /// <summary>Le numéro de la fiche vient d'être attribué à une autre (index unique, DEB-Q26).</summary>
    NumeroPris,
}

/// <summary>
/// Dépôt des fiches et de l'historique du dialogue (DEB-Q12, DEB-Q21). Adaptateur SQLite au lot I1. Concurrence optimiste
/// (lot CE1, DEB-Q423, DEB-A31) : une écriture dit d'après quelle version la fiche a été décidée ; création et remplacement
/// sont deux opérations, pour qu'une fiche supprimée ne soit jamais recréée.
/// </summary>
public interface IDepotFiches
{
    /// <summary>Fiche d'identifiant <paramref name="id"/>, <c>null</c> si elle n'existe pas.</summary>
    ValueTask<FicheBesoin?> Lire(Guid id, CancellationToken annulation);

    /// <summary>Comme <see cref="Lire"/>, avec la version à rendre à <see cref="Remplacer"/> (lot CE1) : pour qui va écrire.</summary>
    ValueTask<FicheVersionnee?> LireVersionnee(Guid id, CancellationToken annulation);

    /// <summary>Échanges du dialogue de la fiche, dans l'ordre ; liste vide si aucun (ou fiche inconnue).</summary>
    ValueTask<ListeImmuable<Echange>> LireHistorique(Guid id, CancellationToken annulation);

    /// <summary>Transitions du cycle de vie de la fiche, dans l'ordre ; liste vide si aucune (ou fiche inconnue) (DEB-Q74).</summary>
    ValueTask<ListeImmuable<Transition>> LireTransitions(Guid id, CancellationToken annulation);

    /// <summary>
    /// Crée la fiche, à la version <see cref="FicheVersionnee.Premiere"/>, avec sa transition de création, en une seule
    /// transaction. Un identifiant déjà pris lève : c'est une panne, jamais un remplacement.
    /// </summary>
    ValueTask Creer(FicheBesoin fiche, Transition? creation, CancellationToken annulation);

    /// <summary>
    /// Remplace la fiche SI elle est encore à <paramref name="versionLue"/> (la version avance alors de un), ajoute
    /// <paramref name="echangesAjoutes"/> à son historique et, s'il y en a une, <paramref name="transition"/> à son cycle de
    /// vie, en une seule transaction (DEB-Q22 : un tour est atomique ; DEB-Q75 : un changement de statut et sa trace aussi).
    /// Toute autre issue qu'<see cref="IssueEcriture.Ecrite"/> n'écrit rien.
    /// </summary>
    ValueTask<IssueEcriture> Remplacer(
        FicheBesoin fiche,
        long versionLue,
        ListeImmuable<Echange> echangesAjoutes,
        Transition? transition,
        CancellationToken annulation);

    /// <summary>Résumés de toutes les fiches (<see cref="ResumeFiche.De"/>), de la plus récente à la plus ancienne.</summary>
    ValueTask<ImmutableArray<ResumeFiche>> Lister(CancellationToken annulation);

    /// <summary>
    /// Instants et modèles de TOUS les échanges, sans leur texte (chantier TC, DEB-Q354 ; lot HY13) : ceux d'une même fiche
    /// CONTIGUS et dans l'ordre de son historique (précondition de <see cref="TempsCumule.Des"/>) ; l'ordre des fiches entre elles est libre.
    /// </summary>
    ValueTask<ImmutableArray<InstantEchange>> InstantsEchanges(CancellationToken annulation);

    /// <summary>
    /// Plus grand numéro attribué (ordre ordinal, toutes années confondues), <c>null</c> si aucun : l'entrée
    /// <c>dernier</c> de <see cref="Numerotation.Suivant"/>.
    /// </summary>
    ValueTask<string?> DernierNumero(CancellationToken annulation);

    /// <summary>
    /// Ménage des démonstrations (lot E3, DEB-Q148) : supprime toutes les fiches, leurs échanges et leurs transitions, en
    /// une seule transaction ; rend le nombre de fiches supprimées. Le plus grand numéro disparaît avec elles :
    /// <see cref="DernierNumero"/> redevient nul, la numérotation repart de zéro.
    /// </summary>
    ValueTask<int> ToutSupprimer(CancellationToken annulation);
}

/// <summary>
/// Assistant conversationnel (plan §2, DEB-D5). Rend le texte BRUT de l'IA, relu par <see cref="ReponseIA.Lire"/> dans
/// les décisions : l'adaptateur ne l'interprète pas. Une panne technique lève une exception (DEB-Q22), jamais un refus.
/// </summary>
public interface IAssistantIA
{
    /// <summary>
    /// Nom EXACT du modèle interrogé (lot HY13, DEB-Q453), enregistré avec la réponse ; <c>null</c> sans modèle (IA
    /// scénarisée). Le classifieur interroge le même : un seul profil d'IA est composé (DEB-Q105).
    /// </summary>
    string? Modele { get; }

    ValueTask<string> Repondre(ContexteTour contexte, CancellationToken annulation);
}

/// <summary>
/// Classifieur de la demande (chantier T, DEB-Q195) : appel SÉPARÉ, au premier message seulement, avec les consignes de
/// triage mesurées (embarquées par l'adaptateur, lot T3). Rend le texte BRUT, relu par <see cref="Triage.Lire"/> dans
/// les décisions. Une panne lève une exception : <see cref="ServiceFiches"/> la rattrape et passe en mode dégradé, une
/// panne du triage ne bloque jamais un tour (DEB-Q199, DEB-Q205).
/// </summary>
public interface IClassifieurDemande
{
    ValueTask<string> Classer(string demande, CancellationToken annulation);
}

/// <summary>
/// Production du .docx au modèle FEB (lot I2) depuis le contenu construit par le Domaine
/// (<see cref="ContenuDocument.Construire"/>, DEB-Q36) : l'adaptateur ne fait que la mise en page. Mêmes entrées, mêmes
/// octets (DEB-Q37).
/// </summary>
public interface IGenerateurDocument
{
    ValueTask<byte[]> Generer(ContenuDocument contenu, CancellationToken annulation);
}

/// <summary>Référentiel fictif agent → service → chef de service (plan §3, DEB-Q6).</summary>
public interface IReferentielOrganisation
{
    /// <summary>Agent d'identifiant <paramref name="identifiant"/>, <c>null</c> s'il est inconnu.</summary>
    ValueTask<Agent?> TrouverAgent(string identifiant, CancellationToken annulation);

    /// <summary>Agents proposés par le sélecteur de l'en-tête.</summary>
    ValueTask<ImmutableArray<Agent>> ListerAgents(CancellationToken annulation);
}
