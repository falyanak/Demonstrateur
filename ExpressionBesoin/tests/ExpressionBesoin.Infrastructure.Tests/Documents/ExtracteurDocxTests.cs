using System.IO.Compression;
using System.Text;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Infrastructure.Documents;

namespace ExpressionBesoin.Infrastructure.Tests.Documents;

/// <summary>
/// Texte d'un docx (lot PJ1b, DEB-Q386) et garde contre les bombes ZIP (plan-v5 §3.2). Archives construites dans le test
/// (aucun fichier d'essai versionné, DEB-Q373) ; attendus écrits à la main d'après les éléments WordprocessingML.
/// </summary>
public sealed class ExtracteurDocxTests
{
    private const string Insecable = "\u00A0";

    private static string Document(string corps) =>
        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
        $"<w:document xmlns:w=\"{ExtracteurDocx.EspaceWord}\" xmlns:x=\"urn:autre\"><w:body>{corps}</w:body></w:document>";

    /// <summary>Archive en mémoire : entrées (nom, octets) dans l'ordre donné.</summary>
    internal static byte[] Archive(params (string Nom, byte[] Octets)[] entrees)
    {
        using var flux = new MemoryStream();
        using (var archive = new ZipArchive(flux, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (nom, octets) in entrees)
            {
                using var entree = archive.CreateEntry(nom).Open();
                entree.Write(octets);
            }
        }

        return flux.ToArray();
    }

    internal static byte[] Docx(string corps) => Archive((ExtracteurDocx.NomCorps, Encoding.UTF8.GetBytes(Document(corps))));

    private static string Texte(Resultat<string> resultat) =>
        resultat.Match(texte => texte, refus => throw new InvalidOperationException("Refus inattendu : " + refus.Code));

    private static Refus Refuse(Resultat<string> resultat) =>
        resultat.Match(_ => throw new InvalidOperationException("Refus attendu."), refus => refus);

    [Fact]
    public void Paragraphes_tabulations_sauts_et_espaces_gardees()
    {
        var corps =
            "<w:p><w:r><w:t>Titre</w:t></w:r></w:p>\n  " +
            "<w:p><w:r><w:t xml:space=\"preserve\">Élise </w:t></w:r><w:r><w:t>à l’été</w:t><w:tab/><w:t>fin</w:t></w:r></w:p>" +
            "<w:p/>" +
            "<w:p><w:r><w:t>ligne</w:t><w:br/><w:t>suite</w:t><w:cr/><w:delText>supprimé</w:delText><w:t/></w:r><x:autre>ignoré</x:autre></w:p>";

        Assert.Equal("Titre\nÉlise à l’été\tfin\n\nligne\nsuite\n\n", Texte(ExtracteurDocx.Extraire(Docx(corps))));
    }

    /// <summary>Un <c>w:t</c> fait de blancs seuls est un nœud d'espace (préservé ou non) : gardé, comme Word l'affiche.</summary>
    [Fact]
    public void Blancs_seuls_d_un_texte_gardes() =>
        Assert.Equal(
            "a b  c\n",
            Texte(ExtracteurDocx.Extraire(Docx("<w:p><w:r><w:t>a</w:t><w:t xml:space=\"preserve\"> </w:t><w:t>b</w:t><w:t>  </w:t><w:t>c</w:t></w:r></w:p>"))));

    /// <summary>
    /// Section CDATA d'un <c>w:t</c> (DEB-A30) : du texte comme un autre, jamais perdu en silence ; hors d'un <c>w:t</c>,
    /// ignorée ; commentaire et instruction de traitement ignorés partout.
    /// </summary>
    [Fact]
    public void Section_CDATA_d_un_texte_gardee() =>
        Assert.Equal(
            "avant A & B fin\n",
            Texte(ExtracteurDocx.Extraire(Docx("<![CDATA[hors]]><w:p><w:r><w:t>avant <![CDATA[A & B]]><!-- non --><?non x?> fin</w:t></w:r></w:p>"))));

    [Fact]
    public void Corps_vide() => Assert.Equal("", Texte(ExtracteurDocx.Extraire(Docx(""))));

    [Fact]
    public void Archive_sans_corps_word()
    {
        var refus = Refuse(ExtracteurDocx.Extraire(Archive(("[Content_Types].xml", "<Types/>"u8.ToArray()))));
        Assert.Equal(("document.illisible", "fichier illisible : archive sans word/document.xml, ce n'est pas un docx."), (refus.Code, refus.Message));
    }

    [Fact]
    public void Archive_endommagee() =>
        Assert.Equal(
            new Refus("document.illisible", "fichier illisible : archive docx endommagée."),
            Refuse(ExtracteurDocx.Extraire(new byte[] { 0x50, 0x4B, 0x03, 0x04, 0x01, 0x02, 0x03, 0x04, 0x05 })));

    [Fact]
    public void Xml_endommage() =>
        Assert.Equal(
            new Refus("document.illisible", "fichier illisible : contenu XML du docx endommagé."),
            Refuse(ExtracteurDocx.Extraire(Archive((ExtracteurDocx.NomCorps, "<w:document><w:body>"u8.ToArray())))));

    [Fact]
    public void Dtd_refusee()
    {
        var xml = "<?xml version=\"1.0\"?><!DOCTYPE d [<!ENTITY e \"x\">]><d>&e;</d>";
        Assert.Equal("document.illisible", Refuse(ExtracteurDocx.Texte(Encoding.UTF8.GetBytes(xml))).Code);
    }

    [Fact]
    public void Trop_d_entrees()
    {
        var entrees = Enumerable.Range(0, 200).Select(rang => ($"x/{rang}.xml", Array.Empty<byte>()))
            .Append((ExtracteurDocx.NomCorps, Encoding.UTF8.GetBytes(Document(""))))
            .ToArray();
        var refus = Refuse(ExtracteurDocx.Extraire(Archive(entrees)));
        Assert.Equal(("document.archiveTropGrande", "archive refusée : 201 entrées pour 200 au plus."), (refus.Code, refus.Message));
    }

    [Fact]
    public void Deux_cents_entrees_acceptees()
    {
        var entrees = Enumerable.Range(0, 199).Select(rang => ($"x/{rang}.xml", Array.Empty<byte>()))
            .Append((ExtracteurDocx.NomCorps, Encoding.UTF8.GetBytes(Document("<w:p><w:r><w:t>ok</w:t></w:r></w:p>"))))
            .ToArray();
        Assert.Equal("ok\n", Texte(ExtracteurDocx.Extraire(Archive(entrees))));
    }

    /// <summary>4 Mo + 1 octet de zéros : quelques Ko compressés, refusés sur la taille ANNONCÉE.</summary>
    [Fact]
    public void Bombe_zip_refusee_sur_la_taille_annoncee()
    {
        var archive = Archive((ExtracteurDocx.NomCorps, new byte[ExtracteurDocx.OctetsDecompressesMax + 1]));
        Assert.True(archive.Length < 131_072);
        var refus = Refuse(ExtracteurDocx.Extraire(archive));
        Assert.Equal(
            ("document.archiveTropGrande", "archive refusée : plus de 4" + Insecable + "194" + Insecable + "304 octets une fois décompressée."),
            (refus.Code, refus.Message));
    }

    [Fact]
    public void Entrees_jugees_sans_debordement()
    {
        Assert.Null(ExtracteurDocx.VerifierEntrees([(ExtracteurDocx.NomCorps, ExtracteurDocx.OctetsDecompressesMax)]));
        Assert.Equal(
            "document.archiveTropGrande",
            ExtracteurDocx.VerifierEntrees([("a", ExtracteurDocx.OctetsDecompressesMax), (ExtracteurDocx.NomCorps, 1)])?.Code);
        Assert.Equal(
            "document.archiveTropGrande",
            ExtracteurDocx.VerifierEntrees([(ExtracteurDocx.NomCorps, 1), ("a", long.MaxValue)])?.Code);
    }

    /// <summary>Lecture plafonnée : protège d'une archive dont la taille annoncée ment.</summary>
    [Fact]
    public void Lecture_plafonnee()
    {
        byte[] dix = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        Assert.Equal(dix, ExtracteurDocx.LirePlafonne(new MemoryStream(dix), 10).Match(octets => octets, refus => throw new InvalidOperationException(refus.Code)));
        Assert.Equal(
            new Refus("document.archiveTropGrande", "archive refusée : plus de 9 octets une fois décompressée."),
            ExtracteurDocx.LirePlafonne(new MemoryStream(dix), 9).Match(_ => throw new InvalidOperationException("Refus attendu."), refus => refus));
    }

    [Fact]
    public void Adaptateur_du_port()
    {
        var extracteur = new ExtracteurTexte();
        Assert.Equal("ok\n", Texte(extracteur.Extraire(FormatDocument.Docx, Docx("<w:p><w:r><w:t>ok</w:t></w:r></w:p>"))));
        Assert.Throws<ArgumentOutOfRangeException>(() => extracteur.Extraire(FormatDocument.Txt, Array.Empty<byte>()));
        Assert.Throws<ArgumentOutOfRangeException>(() => extracteur.Extraire(FormatDocument.Md, Array.Empty<byte>()));
    }
}
