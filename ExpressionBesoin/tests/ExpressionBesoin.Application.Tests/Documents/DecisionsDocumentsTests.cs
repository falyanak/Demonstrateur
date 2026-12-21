using System.Text;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Application.Tests.Documents;

/// <summary>
/// Tables de vérité des décisions sur les documents joints (lot PJ1b, plan-v5 §3.5 critère 2). Attendus produits par une
/// réplique Python indépendante (<c>replique_pj1.py</c>, hors dépôt : normalisation par expressions régulières, codec
/// cp1252 de Python, SHA-256, nombres), jamais par le code testé.
/// </summary>
public sealed class DecisionsDocumentsTests
{
    internal static readonly LimitesDocuments Limites = new(1_048_576, 6_000, 3, 16_384, 16_384, 131_072);

    private const string Insecable = "\u00A0";

    internal static string Code<T>(Resultat<T> resultat) => resultat.Match(_ => "aucun", refus => refus.Code);

    internal static Refus Refuse<T>(Resultat<T> resultat) =>
        resultat.Match(_ => throw new InvalidOperationException("Refus attendu."), refus => refus);

    internal static T Valeur<T>(Resultat<T> resultat) =>
        resultat.Match(valeur => valeur, refus => throw new InvalidOperationException("Refus inattendu : " + refus.Code));

    [Theory]
    [InlineData(0L, "0")]
    [InlineData(999L, "999")]
    [InlineData(6_000L, "6" + Insecable + "000")]
    [InlineData(8_420L, "8" + Insecable + "420")]
    [InlineData(1_048_576L, "1" + Insecable + "048" + Insecable + "576")]
    public void Nombre_groupe_par_trois_chiffres(long valeur, string attendu) => Assert.Equal(attendu, DecisionsDocuments.Nombre(valeur));

    [Theory]
    [InlineData(null, "document")]
    [InlineData("   ", "document")]
    [InlineData("dossier/", "document")]
    [InlineData(@"C:\Users\agent\fiche.pdf", "fiche.pdf")]
    [InlineData("a/b/ c.txt ", "c.txt")]
    [InlineData("fi\u0007che.txt", "fiche.txt")]
    public void Nom_affiche(string? nom, string attendu) => Assert.Equal(attendu, DecisionsDocuments.NomAffiche(nom));

    [Fact]
    public void Nom_affiche_tronque_a_120_caracteres()
    {
        var long130 = new string('n', 126) + ".txt";
        Assert.Equal(new string('n', 120), DecisionsDocuments.NomAffiche(long130));
        Assert.Equal(new string('n', 116) + ".txt", DecisionsDocuments.NomAffiche(new string('n', 116) + ".txt"));
    }

    [Theory]
    [InlineData("fiche.txt", "PK\u0003\u0004suite", FormatDocument.Docx)]
    [InlineData("fiche.pdf", "PK\u0003\u0004", FormatDocument.Docx)]
    [InlineData("FICHE.TXT", "Texte", FormatDocument.Txt)]
    [InlineData("notes.Md", "# Titre", FormatDocument.Md)]
    [InlineData("vide.txt", "", FormatDocument.Txt)]
    [InlineData("a.pdf.txt", "%PDF", FormatDocument.Txt)]
    public void Format_reconnu_par_les_premiers_octets(string nom, string tete, FormatDocument attendu) =>
        Assert.Equal(attendu, Valeur(DecisionsDocuments.Reconnaitre(nom, Encoding.Latin1.GetBytes(tete))));

    /// <summary>PDF hors de PJ pour l'instant (DEB-Q390) : reconnu par ses premiers octets, quelle que soit l'extension, et refusé.</summary>
    [Theory]
    [InlineData("fiche.pdf", "%PDF-1.7")]
    [InlineData("fiche.txt", "%PDF-")]
    public void Pdf_refuse(string nom, string tete)
    {
        var refus = Refuse(DecisionsDocuments.Reconnaitre(nom, Encoding.Latin1.GetBytes(tete)));
        Assert.Equal(("document.formatNonReconnu", "PDF non accepté pour l'instant ; formats acceptés : txt, md, docx."), (refus.Code, refus.Message));
    }

    [Theory]
    [InlineData("fiche.pdf", "%PDF")]
    [InlineData("fiche.docx", "PK\u0005\u0006")]
    [InlineData("fiche.odt", "texte")]
    [InlineData("sans-extension", "texte")]
    [InlineData("fiche.txt.exe", "MZ")]
    public void Format_non_reconnu(string nom, string tete)
    {
        var refus = Refuse(DecisionsDocuments.Reconnaitre(nom, Encoding.Latin1.GetBytes(tete)));
        Assert.Equal(
            ("document.formatNonReconnu", "format non reconnu ; formats acceptés : txt, md, docx."),
            (refus.Code, refus.Message));
    }

    [Theory]
    [InlineData("a.b.TXT", ".txt")]
    [InlineData("a", "")]
    [InlineData(".md", ".md")]
    public void Extension(string nom, string attendue) => Assert.Equal(attendue, DecisionsDocuments.Extension(nom));

    [Fact]
    public void Utf8_sans_bom() => Assert.Equal("Élise à l’été", Valeur(DecisionsDocuments.Decoder(Encoding.UTF8.GetBytes("Élise à l’été"))));

    [Fact]
    public void Utf8_avec_bom_retire() =>
        Assert.Equal("Été", Valeur(DecisionsDocuments.Decoder([0xEF, 0xBB, 0xBF, .. Encoding.UTF8.GetBytes("Été")])));

    [Fact]
    public void Utf8_avec_bom_invalide_sans_repli() =>
        Assert.Equal("document.encodageInconnu", Code(DecisionsDocuments.Decoder([0xEF, 0xBB, 0xBF, 0xC9, 0x74])));

    /// <summary>Octets de la réplique : <c>('\ufeff' + 'Été').encode('utf-16-le')</c> et <c>-be</c>.</summary>
    [Theory]
    [InlineData("FFFEC9007400E900")]
    [InlineData("FEFF00C9007400E9")]
    public void Utf16_avec_bom(string hex) => Assert.Equal("Été", Valeur(DecisionsDocuments.Decoder(Convert.FromHexString(hex))));

    [Theory]
    [InlineData("FFFEC90074")]
    [InlineData("FFFE00D84100")]
    [InlineData("FEFFD800")]
    public void Utf16_fautif_refuse(string hex) =>
        Assert.Equal("document.encodageInconnu", Code(DecisionsDocuments.Decoder(Convert.FromHexString(hex))));

    /// <summary><c>bytes([0xC9,0x6C,0x69,0x73,0x65,0x20,0x80,0x20,0x9C]).decode('cp1252')</c> = « Élise € œ ».</summary>
    [Fact]
    public void Repli_windows_1252() =>
        Assert.Equal("Élise € œ", Valeur(DecisionsDocuments.Decoder([0xC9, 0x6C, 0x69, 0x73, 0x65, 0x20, 0x80, 0x20, 0x9C])));

    /// <summary>0x80 à 0x9F définis, dans l'ordre : 27 caractères relevés par le codec cp1252 de Python.</summary>
    [Fact]
    public void Table_windows_1252_haute()
    {
        byte[] definis = [.. Enumerable.Range(0x80, 32).Where(octet => octet is not (0x81 or 0x8D or 0x8F or 0x90 or 0x9D)).Select(octet => (byte)octet)];
        Assert.Equal(
            "\u20AC\u201A\u0192\u201E\u2026\u2020\u2021\u02C6\u2030\u0160\u2039\u0152\u017D\u2018\u2019\u201C\u201D\u2022\u2013\u2014\u02DC\u2122\u0161\u203A\u0153\u017E\u0178",
            DecisionsDocuments.Windows1252(definis));
    }

    [Theory]
    [InlineData(0x81)]
    [InlineData(0x8D)]
    [InlineData(0x8F)]
    [InlineData(0x90)]
    [InlineData(0x9D)]
    public void Octet_windows_1252_non_defini(int octet)
    {
        Assert.Null(DecisionsDocuments.Windows1252([0x41, (byte)octet]));
        Assert.Equal("document.encodageInconnu", Code(DecisionsDocuments.Decoder([0xE9, (byte)octet])));
    }

    [Fact]
    public void Latin1_hors_de_la_plage_haute()
    {
        Assert.Equal("\u00A0ÿ", DecisionsDocuments.Windows1252([0xA0, 0xFF]));
        Assert.Equal("\0é", DecisionsDocuments.Windows1252([0x00, 0xE9]));
    }

    [Theory]
    [InlineData("4100")]
    [InlineData("41017F")]
    [InlineData("1B")]
    public void Contenu_binaire_refuse(string hex)
    {
        var refus = Refuse(DecisionsDocuments.Decoder(Convert.FromHexString(hex)));
        Assert.Equal(
            ("document.formatNonReconnu", "contenu binaire, format non reconnu ; formats acceptés : txt, md, docx."),
            (refus.Code, refus.Message));
    }

    [Fact]
    public void Tabulation_sauts_de_ligne_et_de_page_acceptes() =>
        Assert.Equal("a\tb\r\nc\fd", Valeur(DecisionsDocuments.Decoder(Encoding.ASCII.GetBytes("a\tb\r\nc\fd"))));

    [Fact]
    public void Vide_decode() => Assert.Equal("", Valeur(DecisionsDocuments.Decoder([])));

    /// <summary>Attendus de <c>normaliser</c> de la réplique (N1 à N7).</summary>
    [Theory]
    [InlineData("  Titre  \r\n\r\n\r\nCorps\tdu  texte \n", "Titre\n\nCorps du texte")]
    [InlineData("a\rb\fc\vd", "a\nb\nc\nd")]
    [InlineData("\n\n  \n", "")]
    [InlineData("x\u00A0\u00A0y\u2028z", "x y\nz")]
    [InlineData("un\r\n\r\n\r\n\r\ndeux\r\ntrois", "un\n\ndeux\ntrois")]
    [InlineData("", "")]
    [InlineData("a\u0085b\u2029c", "a\nb\nc")]
    [InlineData("fin\r", "fin")]
    public void Normaliser(string texte, string attendu) => Assert.Equal(attendu, DecisionsDocuments.Normaliser(texte));

    [Theory]
    [InlineData("  a \r\n\t b  ", 3)]
    [InlineData("été à", 5)]
    [InlineData("\f", 0)]
    [InlineData("", 0)]
    [InlineData("  Titre  \r\n\r\n\r\nCorps\tdu  texte \n", 20)]
    [InlineData("x\u00A0\u00A0y\u2028z", 5)]
    public void Compter(string texte, int attendu)
    {
        Assert.Equal(attendu, DecisionsDocuments.Compter(texte));
        Assert.Equal(attendu, DecisionsDocuments.Compter(DecisionsDocuments.Normaliser(texte)));
    }

    [Fact]
    public void Empreinte_sha256_majuscule() =>
        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", DecisionsDocuments.Empreinte("abc"u8));

    [Fact]
    public void Nombre_de_fichiers()
    {
        Assert.Null(DecisionsDocuments.VerifierNombre(1, Limites));
        Assert.Null(DecisionsDocuments.VerifierNombre(3, Limites));
        Assert.Equal(
            new Refus("document.aucunFichier", "aucun document reçu : joindre de 1 à 3 fichiers (formats acceptés : txt, md, docx)."),
            DecisionsDocuments.VerifierNombre(0, Limites));
        Assert.Equal(new Refus("document.tropDeFichiers", "4 fichiers joints pour 3 au plus."), DecisionsDocuments.VerifierNombre(4, Limites));
    }

    [Theory]
    [InlineData(FormatDocument.Txt, 16_384L, "16" + Insecable + "384", "txt")]
    [InlineData(FormatDocument.Md, 16_384L, "16" + Insecable + "384", "md")]
    [InlineData(FormatDocument.Docx, 131_072L, "131" + Insecable + "072", "docx")]
    public void Octets_par_format(FormatDocument format, long max, string maxEcrit, string libelle)
    {
        Assert.Null(DecisionsDocuments.VerifierOctets(format, max, Limites));
        var refus = DecisionsDocuments.VerifierOctets(format, max + 1, Limites);
        Assert.Equal(
            new Refus("document.tropLourd", $"{DecisionsDocuments.Nombre(max + 1)} octets pour {maxEcrit} au plus ({libelle})."),
            refus);
    }

    [Fact]
    public void Texte_vide()
    {
        Assert.Null(DecisionsDocuments.VerifierTexte(1));
        Assert.Equal(new Refus("document.texteVide", "aucun texte lu : le document est vide."), DecisionsDocuments.VerifierTexte(0));
    }

    [Fact]
    public void Caracteres_de_l_envoi()
    {
        Assert.Null(DecisionsDocuments.VerifierCaracteres(6_000, Limites));
        Assert.Equal(
            new Refus("document.tropLong", "8" + Insecable + "420 caractères pour 6" + Insecable + "000 au plus (une page : 3" + Insecable + "000 caractères)."),
            DecisionsDocuments.VerifierCaracteres(8_420, Limites));
        Assert.Equal("document.tropLong", DecisionsDocuments.VerifierCaracteres(6_001, Limites)?.Code);
    }

    [Fact]
    public void Refus_des_extracteurs()
    {
        Assert.Equal(new Refus("document.illisible", "fichier illisible : archive endommagée."), DecisionsDocuments.Illisible("archive endommagée"));
        Assert.Equal(new Refus("document.archiveTropGrande", "archive refusée : motif."), DecisionsDocuments.ArchiveTropGrande("motif"));
        Assert.Equal(new Refus("document.tropLong", "« a.txt » : motif."), DecisionsDocuments.Prefixer("a.txt", new Refus("document.tropLong", "motif.")));
    }

    [Fact]
    public void Libelles_et_plafonds_par_format()
    {
        Assert.Equal(
            new[] { "txt", "md", "docx" },
            new[] { FormatDocument.Txt, FormatDocument.Md, FormatDocument.Docx }.Select(format => DecisionsDocuments.Libelle(format)).ToArray());
        var limites = new LimitesDocuments(10, 20, 30, 1, 2, 3);
        Assert.Equal(
            new[] { 1L, 2L, 3L },
            new[] { FormatDocument.Txt, FormatDocument.Md, FormatDocument.Docx }.Select(format => limites.OctetsMax(format)).ToArray());
    }

    [Fact]
    public void Format_hors_enumeration_leve()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DecisionsDocuments.Libelle((FormatDocument)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => Limites.OctetsMax((FormatDocument)99));
    }
}
