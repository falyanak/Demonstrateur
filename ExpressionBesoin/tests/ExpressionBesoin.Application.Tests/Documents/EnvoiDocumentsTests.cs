using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Documents.DecisionsDocumentsTests;

namespace ExpressionBesoin.Application.Tests.Documents;

/// <summary>
/// Lot PJ2 : décisions PURES autour d'un envoi lu (DEB-Q373, DEB-Q375, DEB-Q394, DEB-Q395, DEB-Q396, DEB-Q397) : mention
/// dans l'historique, métadonnées, texte du classifieur, refus de la requête. Attendus écrits à la main (espace insécable
/// des milliers écrite \u00A0).
/// </summary>
public sealed class EnvoiDocumentsTests
{
    private const string ShaA = "1111111111111111111111111111111111111111111111111111111111111111";

    private const string ShaB = "2222222222222222222222222222222222222222222222222222222222222222";

    internal static EnvoiLu Envoi { get; } = new(
        ListeImmuable<DocumentExtrait>.De([
            new DocumentExtrait("compte-rendu réunion.docx", FormatDocument.Docx, 37008, ShaA, "Premier texte\n\nSuite", 5822),
            new DocumentExtrait("notes.md", FormatDocument.Md, 120, ShaB, "Second texte", 12),
        ]),
        5834);

    [Fact]
    public void Mention_une_ligne_par_document_dans_l_ordre_sans_le_texte()
    {
        Assert.Equal(
            "Document joint : compte-rendu réunion.docx (5\u00A0822 caractères)\nDocument joint : notes.md (12 caractères)",
            DecisionsDocuments.Mention(Envoi));
    }

    [Theory]
    [InlineData("Document joint : a.txt (3 caractères)", true)]
    [InlineData("Document joint : ", true)]
    [InlineData("document joint : a.txt", false)]
    [InlineData(" Document joint : a.txt", false)]
    [InlineData("Documents joints : a.txt", false)]
    [InlineData("Il me faudrait une souris", false)]
    [InlineData("", false)]
    public void Mention_reconnue_a_son_debut_exact(string texte, bool attendu) =>
        Assert.Equal(attendu, DecisionsDocuments.EstMention(texte));

    [Fact]
    public void Mention_de_l_envoi_reconnue() =>
        Assert.True(DecisionsDocuments.EstMention(DecisionsDocuments.Mention(Envoi)));

    [Fact]
    public void Metadonnees_tout_sauf_le_texte_format_par_son_code()
    {
        Assert.Equal(
            new[]
            {
                new DocumentJoint("compte-rendu réunion.docx", "docx", 37008, ShaA, 5822),
                new DocumentJoint("notes.md", "md", 120, ShaB, 12),
            },
            DecisionsDocuments.Metadonnees(Envoi).ToArray());
    }

    [Fact]
    public void Texte_du_classifieur_les_textes_separes_par_une_ligne_vide()
    {
        Assert.Equal("Premier texte\n\nSuite\n\nSecond texte", DecisionsDocuments.TexteClassement(Envoi.Documents));
        Assert.Equal("Second texte", DecisionsDocuments.TexteClassement([Envoi.Documents[1]]));
    }

    [Fact]
    public void Envoi_trop_lourd_annonce_ou_arrete_au_plafond()
    {
        var annonce = DecisionsDocuments.EnvoiTropLourd(2_000_000, Limites);
        var arrete = DecisionsDocuments.EnvoiTropLourd(null, Limites);

        Assert.Equal(
            ("document.envoiTropLourd", "envoi de 2\u00A0000\u00A0000 octets pour 1\u00A0048\u00A0576 au plus, refusé avant lecture."),
            (annonce.Code, annonce.Message));
        Assert.Equal(
            ("document.envoiTropLourd", "envoi de plus de 1\u00A0048\u00A0576 octets, arrêté au plafond."),
            (arrete.Code, arrete.Message));
    }

    [Fact]
    public void Envoi_invalide_et_fiche_deja_dialoguee()
    {
        var invalide = DecisionsDocuments.EnvoiInvalide("délimiteur multipart absent");
        var dialoguee = DecisionsDocuments.FicheDialoguee();

        Assert.Equal(("document.envoiInvalide", "envoi illisible : délimiteur multipart absent."), (invalide.Code, invalide.Message));
        Assert.Equal(
            ("document.ficheDialoguee", "les documents se joignent avant le premier message ; cette fiche a déjà un dialogue."),
            (dialoguee.Code, dialoguee.Message));
    }
}
