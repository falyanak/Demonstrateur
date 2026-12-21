using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Application.Documents;

/// <summary>Fichier reçu : nom donné par le navigateur (non fiable) et octets.</summary>
public sealed record FichierRecu(string? Nom, ReadOnlyMemory<byte> Octets);

/// <summary>
/// Document accepté : nom affiché, format, octets reçus, empreinte SHA-256, texte NORMALISÉ (remis à l'IA, DEB-Q383) et
/// caractères comptés. Métadonnées conservées (DEB-Q373) : tout sauf <see cref="Texte"/>, jamais conservé.
/// </summary>
public sealed record DocumentExtrait(string Nom, FormatDocument Format, long Octets, string Sha256, string Texte, int Caracteres);

/// <summary>Envoi accepté : documents dans l'ordre reçu et caractères de l'envoi entier (DEB-Q379).</summary>
public sealed record EnvoiLu(ListeImmuable<DocumentExtrait> Documents, long Caracteres);

/// <summary>
/// Lecture d'un envoi de documents (lot PJ1b, plan-v5 §3.2) : nombre de fichiers, puis format et octets de CHAQUE fichier
/// avant toute extraction (un fichier trop lourd n'est jamais lu, DEB-Q380), puis extraction (txt et md décodés ici,
/// docx par le port <see cref="IExtracteurTexte"/>), normalisation, texte vide, enfin caractères de l'envoi
/// entier. Premier refus rendu, nom du fichier en tête ; toutes les décisions sont dans <see cref="DecisionsDocuments"/>.
/// </summary>
public sealed class LectureDocuments(IExtracteurTexte extracteur, LimitesDocuments limites)
{
    public Resultat<EnvoiLu> Lire(IReadOnlyList<FichierRecu> fichiers)
    {
        ArgumentNullException.ThrowIfNull(fichiers);
        if (DecisionsDocuments.VerifierNombre(fichiers.Count, limites) is { } refusNombre)
        {
            return refusNombre;
        }

        var reconnus = new List<(FichierRecu Fichier, string Nom, FormatDocument Format)>(fichiers.Count);
        foreach (var fichier in fichiers)
        {
            var nom = DecisionsDocuments.NomAffiche(fichier.Nom);
            var (format, refusFormat) = Ouvrir(DecisionsDocuments.Reconnaitre(nom, fichier.Octets.Span));
            if (refusFormat is not null)
            {
                return DecisionsDocuments.Prefixer(nom, refusFormat);
            }

            if (DecisionsDocuments.VerifierOctets(format, fichier.Octets.Length, limites) is { } refusOctets)
            {
                return DecisionsDocuments.Prefixer(nom, refusOctets);
            }

            reconnus.Add((fichier, nom, format));
        }

        var documents = new List<DocumentExtrait>(reconnus.Count);
        long total = 0;
        foreach (var (fichier, nom, format) in reconnus)
        {
            var brut = format is FormatDocument.Txt or FormatDocument.Md
                ? DecisionsDocuments.Decoder(fichier.Octets.Span)
                : extracteur.Extraire(format, fichier.Octets);
            var (texte, refusTexte) = Ouvrir(brut);
            if (refusTexte is not null)
            {
                return DecisionsDocuments.Prefixer(nom, refusTexte);
            }

            var normalise = DecisionsDocuments.Normaliser(texte);
            var caracteres = DecisionsDocuments.Compter(normalise);
            if (DecisionsDocuments.VerifierTexte(caracteres) is { } refusVide)
            {
                return DecisionsDocuments.Prefixer(nom, refusVide);
            }

            total += caracteres;
            documents.Add(new DocumentExtrait(
                nom, format, fichier.Octets.Length, DecisionsDocuments.Empreinte(fichier.Octets.Span), normalise, caracteres));
        }

        if (DecisionsDocuments.VerifierCaracteres(total, limites) is { } refusLong)
        {
            return refusLong;
        }

        return Resultat.Succes(new EnvoiLu(ListeImmuable<DocumentExtrait>.De(documents), total));
    }

    /// <summary>Valeur ou refus d'un résultat, pour enchaîner des contrôles dans une boucle.</summary>
    private static (T Valeur, Refus? Refus) Ouvrir<T>(Resultat<T> resultat) =>
        resultat.Match<(T, Refus?)>(valeur => (valeur, null), refus => (default!, refus));
}
