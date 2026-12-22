using System.IO.Compression;
using System.Text;
using System.Xml;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Infrastructure.Documents;

/// <summary>
/// Texte d'un docx (lot PJ1b, DEB-Q386), sans paquet : ZIP lu en mémoire, garde contre les bombes ZIP (plan-v5 §3.2 :
/// <see cref="EntreesMax"/> entrées, <see cref="OctetsDecompressesMax"/> octets décompressés, tailles annoncées puis lecture
/// plafonnée, car l'annonce d'une archive peut mentir), puis <c>word/document.xml</c> seul, par <see cref="XmlReader"/>
/// sans DTD ni résolution externe. En-têtes, pieds de page, notes, commentaires et texte supprimé (<c>w:delText</c>)
/// ignorés.
/// </summary>
public static class ExtracteurDocx
{
    public const int EntreesMax = 200;

    public const long OctetsDecompressesMax = 4L * 1024 * 1024;

    public const string NomCorps = "word/document.xml";

    public const string EspaceWord = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    public static Resultat<string> Extraire(ReadOnlyMemory<byte> octets)
    {
        try
        {
            using var archive = new ZipArchive(new MemoryStream(octets.ToArray(), writable: false), ZipArchiveMode.Read);
            var entrees = archive.Entries.Select(entree => (Nom: entree.FullName, Taille: entree.Length)).ToList();
            if (VerifierEntrees(entrees) is { } refus)
            {
                return refus;
            }

            var corps = archive.GetEntry(NomCorps)!;
            using var flux = corps.Open();
            return LirePlafonne(flux, OctetsDecompressesMax).Bind(Texte);
        }
        catch (InvalidDataException)
        {
            return DecisionsDocuments.Illisible("archive docx endommagée");
        }
    }

    /// <summary>
    /// Garde PURE sur le répertoire de l'archive : nombre d'entrées, somme des tailles annoncées, présence de
    /// <see cref="NomCorps"/> (sinon ce n'est pas un docx).
    /// </summary>
    internal static Refus? VerifierEntrees(IReadOnlyList<(string Nom, long Taille)> entrees)
    {
        if (entrees.Count > EntreesMax)
        {
            return DecisionsDocuments.ArchiveTropGrande($"{DecisionsDocuments.Nombre(entrees.Count)} entrées pour {DecisionsDocuments.Nombre(EntreesMax)} au plus");
        }

        // Somme sans débordement : une taille annoncée peut valoir long.MaxValue.
        var total = 0L;
        foreach (var (_, taille) in entrees)
        {
            if (taille > OctetsDecompressesMax - total)
            {
                return DecisionsDocuments.ArchiveTropGrande($"plus de {DecisionsDocuments.Nombre(OctetsDecompressesMax)} octets une fois décompressée");
            }

            total += taille;
        }

        return entrees.Any(entree => entree.Nom == NomCorps) ? null : DecisionsDocuments.Illisible($"archive sans {NomCorps}, ce n'est pas un docx");
    }

    /// <summary>Octets du flux, au plus <paramref name="max"/> : au-delà, refus, quelle que soit la taille annoncée.</summary>
    internal static Resultat<byte[]> LirePlafonne(Stream flux, long max)
    {
        using var copie = new MemoryStream();
        var tampon = new byte[81_920];
        int lus;
        while ((lus = flux.Read(tampon, 0, tampon.Length)) > 0)
        {
            if (copie.Length + lus > max)
            {
                return DecisionsDocuments.ArchiveTropGrande($"plus de {DecisionsDocuments.Nombre(max)} octets une fois décompressée");
            }

            copie.Write(tampon, 0, lus);
        }

        return Resultat.Succes(copie.ToArray());
    }

    /// <summary>
    /// Texte de <c>word/document.xml</c> : contenu des <c>w:t</c>, <c>w:tab</c> → tabulation, <c>w:br</c> et <c>w:cr</c>
    /// → saut de ligne, fin de <c>w:p</c> → saut de ligne. Dans un <c>w:t</c>, tout nœud qui n'est ni une balise ni un
    /// commentaire est du texte : blancs et sections CDATA compris (DEB-A30). XML fautif ou DTD → refus.
    /// </summary>
    internal static Resultat<string> Texte(byte[] xml)
    {
        var reglages = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            IgnoreComments = true,
            IgnoreProcessingInstructions = true,
        };
        var texte = new StringBuilder();
        try
        {
            using var lecteur = XmlReader.Create(new MemoryStream(xml, writable: false), reglages);
            var dansTexte = false;
            while (lecteur.Read())
            {
                var balise = lecteur.NodeType is XmlNodeType.Element or XmlNodeType.EndElement;
                if (!balise)
                {
                    if (dansTexte)
                    {
                        texte.Append(lecteur.Value);
                    }
                }
                else if (lecteur.NamespaceURI == EspaceWord)
                {
                    if (lecteur.NodeType == XmlNodeType.Element)
                    {
                        Ouvrir(lecteur, texte, ref dansTexte);
                    }
                    else
                    {
                        Fermer(lecteur.LocalName, texte, ref dansTexte);
                    }
                }
            }
        }
        catch (XmlException)
        {
            return DecisionsDocuments.Illisible("contenu XML du docx endommagé");
        }

        return Resultat.Succes(texte.ToString());
    }

    private static void Ouvrir(XmlReader lecteur, StringBuilder texte, ref bool dansTexte)
    {
        switch (lecteur.LocalName)
        {
            case "t":
                dansTexte = !lecteur.IsEmptyElement;
                break;
            case "tab":
                texte.Append('\t');
                break;
            case "br" or "cr":
                texte.Append('\n');
                break;
            case "p" when lecteur.IsEmptyElement:
                texte.Append('\n');
                break;
        }
    }

    private static void Fermer(string nom, StringBuilder texte, ref bool dansTexte)
    {
        switch (nom)
        {
            case "t":
                dansTexte = false;
                break;
            case "p":
                texte.Append('\n');
                break;
        }
    }
}
