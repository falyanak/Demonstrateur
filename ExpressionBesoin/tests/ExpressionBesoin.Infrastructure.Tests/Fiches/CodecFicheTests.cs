using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using static ExpressionBesoin.Infrastructure.Tests.Essais;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

public sealed class CodecFicheTests
{
    [Fact]
    public void Encoder_un_brouillon_vierge_omet_les_proprietes_nulles_et_les_champs_initiaux()
    {
        Assert.Equal(JsonBrouillonVierge, CodecFiche.Encoder(Brouillon(1, T0)));
    }

    [Fact]
    public void Encoder_la_fiche_de_reference_rend_le_json_de_reference_a_l_octet()
    {
        // Contrat du stockage (DEB-Q28) : codes de rubrique, noms d'énumération, ISO 8601, échappement minimal.
        Assert.Equal(JsonReference, CodecFiche.Encoder(Reference()));
    }

    [Fact]
    public void Decoder_le_json_de_reference_rend_la_fiche_de_reference()
    {
        Assert.Equal(Reference(), CodecFiche.Decoder(JsonReference));
    }

    [Theory]
    [InlineData("brouillon")]
    [InlineData("complete")]
    [InlineData("soumise")]
    [InlineData("validee")]
    [InlineData("reprise")]
    public void Aller_retour_rend_une_fiche_egale(string cas)
    {
        var fiche = cas switch
        {
            "brouillon" => Brouillon(2, T0),
            "complete" => Complete(2, T0),
            "soumise" => Soumise(2, T0, "EB-2026-0001"),
            "validee" => Validee(2, T0, "EB-2026-0001"),
            _ => Reprise(2, T0, "EB-2026-0001"),
        };

        Assert.Equal(fiche, CodecFiche.Decoder(CodecFiche.Encoder(fiche)));
    }

    [Fact]
    public void Aller_retour_garde_l_instant_d_un_decalage_non_nul()
    {
        var enTete = EnTeteFictif(new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.FromHours(1)));
        var fiche = Fiche.Creer(IdNumero(3), enTete);

        var relue = CodecFiche.Decoder(CodecFiche.Encoder(fiche));

        Assert.Equal(T0, relue.EnTete.CreeeLe);
    }

    [Theory]
    [InlineData("\"v\":1", "\"v\":2")]
    [InlineData("\"Brouillon\"", "\"Inconnu\"")]
    [InlineData("\"Brouillon\"", "\"0\"")]
    [InlineData("\"Brouillon\"", "null")]
    [InlineData("\"champs\":{}", "\"champs\":{\"inconnue\":{}}")]
    [InlineData("\"champs\":{}", "\"champs\":{\"intitule\":{\"valeur\":\"x\",\"origine\":\"Proposee\"}}")]
    [InlineData("\"demandeur\":\"Camille Martin\"", "\"demandeur\":null")]
    [InlineData("\"decisions\":[]", "\"autre\":[]")]
    [InlineData("{\"v\":1,", "pas du json")]
    public void Decoder_un_contenu_illisible_leve_InvalidDataException(string remplace, string par)
    {
        var contenu = JsonBrouillonVierge.Replace(remplace, par, StringComparison.Ordinal);
        Assert.NotEqual(JsonBrouillonVierge, contenu);

        var erreur = Assert.Throws<InvalidDataException>(() => CodecFiche.Decoder(contenu));

        Assert.StartsWith("Contenu de fiche illisible : ", erreur.Message, StringComparison.Ordinal);
        Assert.NotNull(erreur.InnerException);
    }

    // --- Classement de la demande (lot T3, DEB-Q211) ---

    private const string JsonBrouillonClasse =
        """{"v":1,"id":"6f1c2b3a-0000-4000-8000-000000000001","statut":"Brouillon","enTete":{"demandeur":"Camille Martin","bureau":"Bureau 1A","valideur":"Dominique Bernard","creeeLe":"2026-11-20T09:00:00+00:00"},"champs":{},"decisions":[],"classement":{"categorie":"materiel","nette":true}}""";

    [Fact]
    public void Encoder_un_classement_en_dernier_par_le_code_de_la_categorie()
    {
        var fiche = Brouillon(1, T0) with { Classement = new Classement(Categorie.Materiel, true) };

        Assert.Equal(JsonBrouillonClasse, CodecFiche.Encoder(fiche));
    }

    [Fact]
    public void Decoder_un_classement()
    {
        var relue = CodecFiche.Decoder(JsonBrouillonClasse);

        Assert.Equal(new Classement(Categorie.Materiel, true), relue.Classement);
        Assert.Equal(Brouillon(1, T0) with { Classement = new Classement(Categorie.Materiel, true) }, relue);
    }

    [Fact]
    public void Fiche_anterieure_a_T_lue_sans_classement() =>
        Assert.Null(CodecFiche.Decoder(JsonBrouillonVierge).Classement);

    [Theory]
    [InlineData(Categorie.AssistancePoste, true)]
    [InlineData(Categorie.ComptesAcces, false)]
    [InlineData(Categorie.Materiel, true)]
    [InlineData(Categorie.Applications, false)]
    [InlineData(Categorie.ReseauTelephonie, true)]
    [InlineData(Categorie.Exploitation, false)]
    [InlineData(Categorie.Developpement, true)]
    public void Aller_retour_du_classement_de_chaque_categorie(Categorie categorie, bool nette)
    {
        var fiche = Complete(2, T0) with { Classement = new Classement(categorie, nette) };

        Assert.Equal(fiche, CodecFiche.Decoder(CodecFiche.Encoder(fiche)));
    }

    [Theory]
    [InlineData("\"materiel\"", "\"Materiel\"")]
    [InlineData("\"materiel\"", "\"aucune\"")]
    [InlineData("\"materiel\"", "null")]
    [InlineData(",\"nette\":true", "")]
    [InlineData("\"nette\":true", "\"nette\":\"oui\"")]
    [InlineData("{\"categorie\":\"materiel\",\"nette\":true}", "\"materiel\"")]
    public void Decoder_un_classement_illisible_leve_InvalidDataException(string remplace, string par)
    {
        var contenu = JsonBrouillonClasse.Replace(remplace, par, StringComparison.Ordinal);
        Assert.NotEqual(JsonBrouillonClasse, contenu);

        var erreur = Assert.Throws<InvalidDataException>(() => CodecFiche.Decoder(contenu));

        Assert.StartsWith("Contenu de fiche illisible : ", erreur.Message, StringComparison.Ordinal);
        Assert.NotNull(erreur.InnerException);
    }

    // --- Colonnes dénormalisées du classement (lot X1, DEB-Q274) ---

    /// <summary>Codes écrits à la main d'après le catalogue (DEB-Q189), jamais relus du code testé.</summary>
    [Theory]
    [InlineData(Categorie.AssistancePoste, true, "assistancePoste", 1L)]
    [InlineData(Categorie.ComptesAcces, false, "comptesAcces", 0L)]
    [InlineData(Categorie.Materiel, true, "materiel", 1L)]
    [InlineData(Categorie.Applications, false, "applications", 0L)]
    [InlineData(Categorie.ReseauTelephonie, true, "reseauTelephonie", 1L)]
    [InlineData(Categorie.Exploitation, false, "exploitation", 0L)]
    [InlineData(Categorie.Developpement, true, "developpement", 1L)]
    public void Colonnes_du_classement_code_exact_et_nettete_entiere_dans_les_deux_sens(Categorie categorie, bool nette, string code, long entier)
    {
        var classement = new Classement(categorie, nette);

        Assert.Equal(((string?)code, (long?)entier), CodecFiche.ColonnesClassement(classement));
        Assert.Equal(classement, CodecFiche.ClassementDesColonnes(code, entier));
    }

    [Fact]
    public void Sans_classement_les_deux_colonnes_sont_nulles_et_se_relisent_sans_classement()
    {
        Assert.Equal(((string?)null, (long?)null), CodecFiche.ColonnesClassement(null));
        Assert.Null(CodecFiche.ClassementDesColonnes(null, null));
    }

    [Theory]
    [InlineData(null, 1L, "catégorie « NULL », netteté 1")]
    [InlineData("materiel", null, "catégorie « materiel », netteté NULL")]
    [InlineData("Materiel", 1L, "catégorie « Materiel », netteté 1")]
    [InlineData("aucune", 0L, "catégorie « aucune », netteté 0")]
    [InlineData("materiel", 2L, "catégorie « materiel », netteté 2")]
    [InlineData("materiel", -1L, "catégorie « materiel », netteté -1")]
    public void Colonnes_du_classement_illisibles_levent_InvalidDataException(string? categorie, long? nette, string detail)
    {
        var erreur = Assert.Throws<InvalidDataException>(() => CodecFiche.ClassementDesColonnes(categorie, nette));

        Assert.Equal($"Colonnes du classement illisibles : {detail}.", erreur.Message);
    }
}
