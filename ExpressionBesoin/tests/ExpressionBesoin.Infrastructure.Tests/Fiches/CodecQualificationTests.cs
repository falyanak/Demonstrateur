using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using static ExpressionBesoin.Infrastructure.Tests.Essais;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

/// <summary>
/// Lot U3 (DEB-Q296) : qualification d'un incident dans le contenu JSON de la fiche, facultative, après le classement ;
/// faits connus par leur code et leur valeur des consignes de relevé, faits demandés par leur code ; lecture stricte.
/// JSON attendus écrits à la main.
/// </summary>
public sealed class CodecQualificationTests
{
    private const string DebutBrouillon =
        """{"v":1,"id":"6f1c2b3a-0000-4000-8000-000000000001","statut":"Brouillon","enTete":{"demandeur":"Camille Martin","bureau":"Bureau 1A","valideur":"Dominique Bernard","creeeLe":"2026-11-20T09:00:00+00:00"},"champs":{},"decisions":[],"classement":{"categorie":"materiel","nette":true}""";

    private const string JsonIncident =
        DebutBrouillon + ""","qualification":{"faits":{"impact":"service","bloque":"oui","securite":"non"},"demandes":["impact","securite"]}}""";

    private static FicheBesoin Incident(Qualification qualification) =>
        Brouillon(1, T0) with { Classement = new Classement(Categorie.Materiel, true), Qualification = qualification };

    private static readonly Qualification Reference =
        new(new Faits(Impact.Service, true, null, false), FaitsDemandes.Impact | FaitsDemandes.Securite);

    [Fact]
    public void Encoder_la_qualification_apres_le_classement_faits_connus_seulement()
    {
        Assert.Equal(JsonIncident, CodecFiche.Encoder(Incident(Reference)));
    }

    [Fact]
    public void Decoder_la_qualification()
    {
        Assert.Equal(Incident(Reference), CodecFiche.Decoder(JsonIncident));
    }

    [Fact]
    public void Qualification_vide_ecrite_et_relue()
    {
        const string Json = DebutBrouillon + ""","qualification":{"faits":{},"demandes":[]}}""";

        Assert.Equal(Json, CodecFiche.Encoder(Incident(Qualification.Vide)));
        Assert.Equal(Qualification.Vide, CodecFiche.Decoder(Json).Qualification);
    }

    [Fact]
    public void Demande_et_fiche_anterieure_a_U3_sans_qualification()
    {
        Assert.Equal(DebutBrouillon + "}", CodecFiche.Encoder(Incident(Qualification.Vide) with { Qualification = null }));
        Assert.Null(CodecFiche.Decoder(JsonBrouillonVierge).Qualification);
        Assert.Null(CodecFiche.Decoder(DebutBrouillon + "}").Qualification);
    }

    /// <summary>Aller-retour des 108 combinaisons de faits, chacune avec trois ensembles de faits demandés.</summary>
    [Fact]
    public void Aller_retour_de_toutes_les_combinaisons()
    {
        Impact?[] impacts = [null, Impact.Personne, Impact.Service, Impact.Tous];
        bool?[] ouiNon = [null, true, false];
        FaitsDemandes[] demandes = [FaitsDemandes.Aucun, FaitsDemandes.Bloque | FaitsDemandes.Contournement, (FaitsDemandes)15];
        var essais = 0;
        foreach (var impact in impacts)
        {
            foreach (var bloque in ouiNon)
            {
                foreach (var contournement in ouiNon)
                {
                    foreach (var securite in ouiNon)
                    {
                        foreach (var demande in demandes)
                        {
                            var fiche = Complete(2, T0) with { Qualification = new Qualification(new Faits(impact, bloque, contournement, securite), demande) };
                            Assert.Equal(fiche, CodecFiche.Decoder(CodecFiche.Encoder(fiche)));
                            essais++;
                        }
                    }
                }
            }
        }

        Assert.Equal(324, essais);
    }

    [Theory]
    [InlineData("\"impact\":\"service\"", "\"impakt\":\"service\"")]
    [InlineData("\"impact\":\"service\"", "\"Impact\":\"service\"")]
    [InlineData("\"impact\":\"service\"", "\"impact\":\"Service\"")]
    [InlineData("\"impact\":\"service\"", "\"impact\":\"inconnu\"")]
    [InlineData("\"bloque\":\"oui\"", "\"bloque\":true")]
    [InlineData("\"bloque\":\"oui\"", "\"bloque\":null")]
    [InlineData("\"securite\":\"non\"", "\"securite\":\"service\"")]
    [InlineData("\"demandes\":[\"impact\",\"securite\"]", "\"demandes\":[\"impact\",\"impact\"]")]
    [InlineData("\"demandes\":[\"impact\",\"securite\"]", "\"demandes\":[\"Impact\"]")]
    [InlineData("\"demandes\":[\"impact\",\"securite\"]", "\"demandes\":[null]")]
    [InlineData(",\"demandes\":[\"impact\",\"securite\"]", "")]
    [InlineData("\"faits\":{\"impact\":\"service\",\"bloque\":\"oui\",\"securite\":\"non\"},", "")]
    public void Decoder_une_qualification_illisible_leve_InvalidDataException(string remplace, string par)
    {
        var json = JsonIncident.Replace(remplace, par, StringComparison.Ordinal);
        Assert.NotEqual(JsonIncident, json);

        Assert.Throws<InvalidDataException>(() => CodecFiche.Decoder(json));
    }

    /// <summary>Une clé inconnue de la qualification est ignorée, comme pour le classement : seule la forme attendue compte.</summary>
    [Fact]
    public void Cle_inconnue_de_la_qualification_ignoree() =>
        Assert.Equal(Reference, CodecFiche.Decoder(JsonIncident.Replace("\"qualification\":{", "\"qualification\":{\"x\":1,", StringComparison.Ordinal)).Qualification);
}
