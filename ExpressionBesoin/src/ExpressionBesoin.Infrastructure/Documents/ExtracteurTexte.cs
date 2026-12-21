using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Infrastructure.Documents;

/// <summary>Adaptateur du port <see cref="IExtracteurTexte"/> : docx (<see cref="ExtracteurDocx"/>) ; PDF hors de PJ pour l'instant (DEB-Q390).</summary>
public sealed class ExtracteurTexte : IExtracteurTexte
{
    public Resultat<string> Extraire(FormatDocument format, ReadOnlyMemory<byte> octets) => format switch
    {
        FormatDocument.Docx => ExtracteurDocx.Extraire(octets),
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Texte et Markdown sont décodés par l'Application (DecisionsDocuments.Decoder)."),
    };
}
