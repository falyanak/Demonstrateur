using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Application.Documents;

/// <summary>
/// Port d'extraction du texte d'un document à structure (docx ; DEB-Q371, DEB-Q386 ; PDF hors de PJ pour l'instant,
/// DEB-Q390), implémenté par l'Infrastructure. Le texte rendu est BRUT : la normalisation et le comptage sont des décisions pures
/// (<see cref="DecisionsDocuments"/>). Fichier illisible ou trop gros une fois décompressé → refus
/// <c>document.*</c>, jamais d'exception.
/// </summary>
public interface IExtracteurTexte
{
    /// <summary>Texte de <paramref name="octets"/>, au format <see cref="FormatDocument.Docx"/>.</summary>
    Resultat<string> Extraire(FormatDocument format, ReadOnlyMemory<byte> octets);
}
