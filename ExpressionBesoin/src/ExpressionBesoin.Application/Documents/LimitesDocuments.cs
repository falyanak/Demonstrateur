namespace ExpressionBesoin.Application.Documents;

/// <summary>
/// Format d'un document joint (DEB-Q371), reconnu par ses premiers octets (DEB-Q387). PDF hors de PJ pour l'instant
/// (DEB-Q390) : reconnu, puis refusé par <see cref="DecisionsDocuments.Reconnaitre"/>.
/// </summary>
public enum FormatDocument
{
    Txt,
    Md,
    Docx,
}

/// <summary>
/// Limites des documents joints (DEB-Q378, DEB-Q379), lues STRICTEMENT dans la section <c>Documents</c> des réglages
/// (<c>CompositionDocuments</c>, Web). <see cref="OctetsMaxEnvoi"/> : la requête entière (Web, PJ2) ;
/// <see cref="CaracteresMax"/> et <see cref="FichiersMax"/> : l'envoi entier ; octets par format : chaque fichier.
/// </summary>
public sealed record LimitesDocuments(
    long OctetsMaxEnvoi,
    int CaracteresMax,
    int FichiersMax,
    long OctetsMaxTxt,
    long OctetsMaxMd,
    long OctetsMaxDocx)
{
    /// <summary>Plafond d'un fichier du format <paramref name="format"/>.</summary>
    public long OctetsMax(FormatDocument format) => format switch
    {
        FormatDocument.Txt => OctetsMaxTxt,
        FormatDocument.Md => OctetsMaxMd,
        FormatDocument.Docx => OctetsMaxDocx,
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Format inconnu."),
    };
}
