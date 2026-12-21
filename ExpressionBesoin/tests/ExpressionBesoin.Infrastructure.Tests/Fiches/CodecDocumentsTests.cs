using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using static ExpressionBesoin.Infrastructure.Tests.Essais;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

/// <summary>
/// Lot PJ2 (DEB-Q373, DEB-Q396) : métadonnées des documents joints dans le contenu JSON de la fiche, facultatives, en
/// dernier ; jamais de texte ; lecture stricte. JSON attendus écrits à la main.
/// </summary>
public sealed class CodecDocumentsTests
{
    private const string DebutBrouillon =
        """{"v":1,"id":"6f1c2b3a-0000-4000-8000-000000000001","statut":"Brouillon","enTete":{"demandeur":"Camille Martin","bureau":"Bureau 1A","valideur":"Dominique Bernard","creeeLe":"2026-11-20T09:00:00+00:00"},"champs":{},"decisions":[]""";

    private const string Sha1 = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";

    private const string Sha2 = "FEDCBA9876543210FEDCBA9876543210FEDCBA9876543210FEDCBA9876543210";

    /// <summary>JSON écrit avec des apostrophes à la place des guillemets (lisibilité), puis converti.</summary>
    private static string Json(string texte) => texte.Replace('\'', '"');

    private static readonly string JsonDocuments =
        DebutBrouillon
        + Json($",'documents':[{{'nom':'compte-rendu réunion.docx','format':'docx','octets':37008,'sha256':'{Sha1}','caracteres':5822}},")
        + Json($"{{'nom':'notes.txt','format':'txt','octets':6205,'sha256':'{Sha2}','caracteres':1203}}]}}");

    private static readonly ListeImmuable<DocumentJoint> Deux = ListeImmuable<DocumentJoint>.De([
        new DocumentJoint("compte-rendu réunion.docx", "docx", 37008, Sha1, 5822),
        new DocumentJoint("notes.txt", "txt", 6205, Sha2, 1203),
    ]);

    [Fact]
    public void Encoder_les_documents_en_dernier_toutes_les_metadonnees()
    {
        Assert.Equal(JsonDocuments, CodecFiche.Encoder(Brouillon(1, T0) with { Documents = Deux }));
    }

    [Fact]
    public void Decoder_les_documents_champ_par_champ()
    {
        var documents = CodecFiche.Decoder(JsonDocuments).Documents;

        Assert.NotNull(documents);
        Assert.Equal(2, documents.Count);
        var premier = documents[0];
        Assert.Equal(
            ("compte-rendu réunion.docx", "docx", 37008L, Sha1, 5822),
            (premier.Nom, premier.Format, premier.Octets, premier.Sha256, premier.Caracteres));
        Assert.Equal(Brouillon(1, T0) with { Documents = Deux }, CodecFiche.Decoder(JsonDocuments));
    }

    /// <summary>Après la qualification : un incident ouvert par un document garde l'ordre des propriétés facultatives.</summary>
    [Fact]
    public void Documents_apres_classement_et_qualification()
    {
        var fiche = Brouillon(1, T0) with
        {
            Classement = new Classement(Categorie.Materiel, false),
            Qualification = Qualification.Vide,
            Documents = ListeImmuable<DocumentJoint>.De([new DocumentJoint("a.md", "md", 12, Sha1, 9)]),
        };

        var json = CodecFiche.Encoder(fiche);

        Assert.EndsWith(
            Json($"'classement':{{'categorie':'materiel','nette':false}},'qualification':{{'faits':{{}},'demandes':[]}},'documents':[{{'nom':'a.md','format':'md','octets':12,'sha256':'{Sha1}','caracteres':9}}]}}"),
            json);
        Assert.Equal(fiche, CodecFiche.Decoder(json));
    }

    [Fact]
    public void Fiche_sans_envoi_ni_documents_et_liste_vide_relue()
    {
        Assert.Equal(DebutBrouillon + "}", CodecFiche.Encoder(Brouillon(1, T0)));
        Assert.Null(CodecFiche.Decoder(DebutBrouillon + "}").Documents);
        Assert.Equal(ListeImmuable<DocumentJoint>.Vide, CodecFiche.Decoder(DebutBrouillon + ""","documents":[]}""").Documents);
    }

    [Theory]
    [InlineData("\"nom\":\"notes.txt\",", "")]
    [InlineData("\"nom\":\"notes.txt\"", "\"nom\":null")]
    [InlineData("\"format\":\"txt\",", "")]
    [InlineData("\"octets\":6205", "\"octets\":\"6205\"")]
    [InlineData("\"octets\":6205", "\"octets\":62.5")]
    [InlineData(",\"caracteres\":1203", "")]
    [InlineData("\"caracteres\":1203", "\"caracteres\":9999999999")]
    public void Decoder_des_documents_illisibles_leve_InvalidDataException(string remplace, string par)
    {
        var json = JsonDocuments.Replace(remplace, par, StringComparison.Ordinal);
        Assert.NotEqual(JsonDocuments, json);

        Assert.Throws<InvalidDataException>(() => CodecFiche.Decoder(json));
    }

    [Fact]
    public void Sha256_absent_leve_InvalidDataException() =>
        Assert.Throws<InvalidDataException>(() => CodecFiche.Decoder(JsonDocuments.Replace(Json($",'sha256':'{Sha2}'"), "", StringComparison.Ordinal)));

    [Fact]
    public void Documents_en_objet_leve_InvalidDataException() =>
        Assert.Throws<InvalidDataException>(() => CodecFiche.Decoder(DebutBrouillon + Json(",'documents':{}}")));
}
