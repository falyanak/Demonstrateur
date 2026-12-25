using System.Collections.Frozen;
using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Web.Api;

/// <summary>Correspondance refus → HTTP et lecture des requêtes (DEB-Q42), fonctions pures.</summary>
public static class StatutHttp
{
    /// <summary>Code de la panne d'un port (DEB-Q22) : 503, jamais un refus métier.</summary>
    public const string Panne = "panne.technique";

    /// <summary>
    /// <c>*.introuvable</c> → 404 ; <c>document.nonValidee</c> et <c>fiche.modifiee</c> (lot CE1, DEB-Q424) → 409 ; documents joints (lot PJ2, DEB-Q397) : envoi au-delà
    /// du plafond de la requête → 413, format non reconnu → 415 ; <c>origine.refusee</c> (lot AC1) et <c>fiche.autreAuteur</c> (lot AC2) → 403 ; <c>debit.depasse</c> (lot AC3) → 429 ; tout autre refus → 422.
    /// </summary>
    public static int De(string code) =>
        code.EndsWith(".introuvable", StringComparison.Ordinal) ? StatusCodes.Status404NotFound
        : code is "document.nonValidee" or Concurrence.CodeFicheModifiee ? StatusCodes.Status409Conflict
        : code == DecisionsDocuments.CodeEnvoiTropLourd ? StatusCodes.Status413PayloadTooLarge
        : code == DecisionsDocuments.CodeFormatNonReconnu ? StatusCodes.Status415UnsupportedMediaType
        : code is ControleOrigine.CodeRefusee or Droits.CodeAutreAuteur ? StatusCodes.Status403Forbidden
        : code == DecisionsDebit.CodeDepasse ? StatusCodes.Status429TooManyRequests
        : StatusCodes.Status422UnprocessableEntity;

    // Noms seuls, casse ignorée : ni valeur numérique (« 2 ») ni combinaison (« Valider,Refuser ») qu'accepterait Enum.Parse.
    private static readonly FrozenDictionary<string, TypeDecision> Decisions =
        Enum.GetValues<TypeDecision>().ToFrozenDictionary(type => type.ToString(), StringComparer.OrdinalIgnoreCase);

    /// <summary>Décision simulée par son nom (<c>Valider</c>, <c>DemanderComplements</c>, <c>Refuser</c>), casse ignorée.</summary>
    public static Resultat<TypeDecision> LireDecision(string? nom) =>
        nom is not null && Decisions.TryGetValue(nom, out var type)
            ? Resultat.Succes(type)
            : new Refus("decision.inconnue", $"Décision inconnue : « {nom} » (Valider, DemanderComplements ou Refuser).");
}
