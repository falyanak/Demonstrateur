using System.Text;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using static ExpressionBesoin.Application.Tests.Documents.DecisionsDocumentsTests;

namespace ExpressionBesoin.Application.Tests.Documents;

/// <summary>
/// Lecture d'un envoi (lot PJ1b) : ordre des contrôles (nombre, puis format et octets de TOUS les fichiers avant toute
/// extraction, puis texte), nom en tête des refus d'un fichier, total sur l'envoi entier. Extracteur imité, appels comptés.
/// </summary>
public sealed class LectureDocumentsTests
{
    private const string Insecable = "\u00A0";

    private static readonly byte[] Zip = [0x50, 0x4B, 0x03, 0x04, 0x00];

    private static readonly byte[] Pdf = "%PDF-1.7"u8.ToArray();

    private sealed class FauxExtracteur(Resultat<string> reponse) : IExtracteurTexte
    {
        public List<(FormatDocument Format, int Octets)> Appels { get; } = [];

        public Resultat<string> Extraire(FormatDocument format, ReadOnlyMemory<byte> octets)
        {
            Appels.Add((format, octets.Length));
            return reponse;
        }
    }

    private static (LectureDocuments Lecture, FauxExtracteur Extracteur) Lecture(string texteExtrait = "Texte extrait") =>
        Lecture(Resultat.Succes(texteExtrait));

    private static (LectureDocuments Lecture, FauxExtracteur Extracteur) Lecture(Resultat<string> reponse)
    {
        var extracteur = new FauxExtracteur(reponse);
        return (new LectureDocuments(extracteur, Limites), extracteur);
    }

    private static FichierRecu Fichier(string? nom, byte[] octets) => new(nom, octets);

    private static FichierRecu Texte(string nom, string texte) => new(nom, Encoding.UTF8.GetBytes(texte));

    [Fact]
    public void Aucun_fichier()
    {
        var (lecture, _) = Lecture();
        Assert.Equal("document.aucunFichier", Code(lecture.Lire([])));
    }

    [Fact]
    public void Trop_de_fichiers_sans_aucune_lecture()
    {
        var (lecture, extracteur) = Lecture();
        var refus = Refuse(lecture.Lire([Fichier("a.docx", Zip), Fichier("b.docx", Zip), Fichier("c.docx", Zip), Fichier("d.docx", Zip)]));
        Assert.Equal(("document.tropDeFichiers", "4 fichiers joints pour 3 au plus."), (refus.Code, refus.Message));
        Assert.Empty(extracteur.Appels);
    }

    /// <summary>« Élise à l’été\n » : 20 octets UTF-8, 13 caractères ; SHA-256 des octets UTF-8 relevé par la réplique.</summary>
    [Fact]
    public void Texte_accepte_avec_ses_metadonnees()
    {
        var (lecture, extracteur) = Lecture();
        var envoi = Valeur(lecture.Lire([Texte(@"C:\agent\fiche.txt", "Élise à l’été\n")]));

        var document = Assert.Single(envoi.Documents);
        Assert.Equal(
            ("fiche.txt", FormatDocument.Txt, 20L, "76213AB484CBC472B45D5474762C6629E7661EA6A53A2DF8596D903A6EA08311", "Élise à l’été", 13),
            (document.Nom, document.Format, document.Octets, document.Sha256, document.Texte, document.Caracteres));
        Assert.Equal(13L, envoi.Caracteres);
        Assert.Empty(extracteur.Appels);
    }

    [Fact]
    public void Docx_lu_par_l_extracteur_puis_normalise()
    {
        var (lecture, extracteur) = Lecture("  Titre \r\n\r\n\r\nCorps  ");
        var document = Assert.Single(Valeur(lecture.Lire([Fichier("fiche.docx", Zip)])).Documents);

        Assert.Equal((FormatDocument.Docx, "Titre\n\nCorps", 11), (document.Format, document.Texte, document.Caracteres));
        Assert.Equal(new[] { (FormatDocument.Docx, 5) }, extracteur.Appels.ToArray());
    }

    [Fact]
    public void Fichier_trop_lourd_refuse_avant_toute_extraction()
    {
        var (lecture, extracteur) = Lecture();
        var refus = Refuse(lecture.Lire([Fichier("a.docx", Zip), Texte("b.txt", new string('x', 16_385))]));

        Assert.Equal(
            ("document.tropLourd", "« b.txt » : 16" + Insecable + "385 octets pour 16" + Insecable + "384 au plus (txt)."),
            (refus.Code, refus.Message));
        Assert.Empty(extracteur.Appels);
    }

    [Fact]
    public void Format_refuse_avant_toute_extraction()
    {
        var (lecture, extracteur) = Lecture();
        var refus = Refuse(lecture.Lire([Fichier("a.docx", Zip), Texte("b.odt", "texte")]));

        Assert.Equal(
            ("document.formatNonReconnu", "« b.odt » : format non reconnu ; formats acceptés : txt, md, docx."),
            (refus.Code, refus.Message));
        Assert.Empty(extracteur.Appels);
    }

    [Fact]
    public void Refus_de_l_extracteur_nom_en_tete()
    {
        var (lecture, _) = Lecture(DecisionsDocuments.Illisible("archive docx endommagée"));
        var refus = Refuse(lecture.Lire([Fichier("fiche.docx", Zip)]));
        Assert.Equal(("document.illisible", "« fiche.docx » : fichier illisible : archive docx endommagée."), (refus.Code, refus.Message));
    }

    [Fact]
    public void Docx_sans_texte_refuse()
    {
        var (lecture, _) = Lecture("\n\n \f ");
        var refus = Refuse(lecture.Lire([Fichier("vide.docx", Zip)]));
        Assert.Equal(("document.texteVide", "« vide.docx » : aucun texte lu : le document est vide."), (refus.Code, refus.Message));
    }

    /// <summary>PDF hors de PJ pour l'instant (DEB-Q390) : refusé avant toute lecture, même accompagné d'un fichier valide.</summary>
    [Fact]
    public void Pdf_refuse_sans_aucune_lecture()
    {
        var (lecture, extracteur) = Lecture();
        var refus = Refuse(lecture.Lire([Fichier("fiche.docx", Zip), Fichier("annexe.pdf", Pdf)]));
        Assert.Equal(("document.formatNonReconnu", "« annexe.pdf » : PDF non accepté pour l'instant ; formats acceptés : txt, md, docx."), (refus.Code, refus.Message));
        Assert.Empty(extracteur.Appels);
    }

    [Fact]
    public void Encodage_inconnu_nom_en_tete()
    {
        var (lecture, _) = Lecture();
        var refus = Refuse(lecture.Lire([Fichier("ancien.txt", [0x41, 0xE9, 0x81])]));
        Assert.Equal(("document.encodageInconnu", "« ancien.txt » : texte illisible (encodage inconnu) : enregistrer le fichier en UTF-8."), (refus.Code, refus.Message));
    }

    [Fact]
    public void Caracteres_comptes_sur_l_envoi_entier()
    {
        var (lecture, _) = Lecture();
        var refus = Refuse(lecture.Lire([Texte("a.txt", new string('a', 3_500)), Texte("b.md", new string('b', 3_500))]));
        Assert.Equal(
            ("document.tropLong", "7" + Insecable + "000 caractères pour 6" + Insecable + "000 au plus (une page : 3" + Insecable + "000 caractères)."),
            (refus.Code, refus.Message));
    }

    [Fact]
    public void Plusieurs_documents_dans_l_ordre_recu()
    {
        var (lecture, extracteur) = Lecture("Extrait du docx");
        var envoi = Valeur(lecture.Lire([Texte("b.md", "# Titre\n"), Fichier(null, Zip), Texte("a.txt", new string('a', 3_000))]));

        Assert.Equal(
            new[] { ("b.md", FormatDocument.Md, 7), ("document", FormatDocument.Docx, 15), ("a.txt", FormatDocument.Txt, 3_000) },
            envoi.Documents.Select(document => (document.Nom, document.Format, document.Caracteres)).ToArray());
        Assert.Equal(3_022L, envoi.Caracteres);
        Assert.Equal(new[] { (FormatDocument.Docx, 5) }, extracteur.Appels.ToArray());
    }

    [Fact]
    public void Liste_absente_leve()
    {
        var (lecture, _) = Lecture();
        Assert.Throws<ArgumentNullException>(() => lecture.Lire(null!));
    }
}
