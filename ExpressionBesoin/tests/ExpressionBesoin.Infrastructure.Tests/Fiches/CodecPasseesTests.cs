using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using static ExpressionBesoin.Infrastructure.Tests.Essais;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

/// <summary>Lot HY17 : rubriques passées, facultatives et en dernier du contenu JSON ; JSON attendus écrits à la main.</summary>
public sealed class CodecPasseesTests
{
    private static readonly FicheBesoin Passee = Brouillon(1, T0) with
    {
        Passees = default(RubriquesPassees).Avec(Rubrique.CriteresReussite).Avec(Rubrique.Application),
    };

    [Fact]
    public void Codes_en_dernier_dans_l_ordre_du_catalogue_et_relus()
    {
        var json = CodecFiche.Encoder(Passee);

        Assert.EndsWith(""","decisions":[],"passees":["application","criteresReussite"]}""", json, StringComparison.Ordinal);
        Assert.Equal(Passee, CodecFiche.Decoder(json));
    }

    /// <summary>Fiche antérieure au lot : lue sans rubrique passée, réécrite à l'octet.</summary>
    [Fact]
    public void Aucune_passee_rien_d_ecrit()
    {
        var json = CodecFiche.Encoder(Brouillon(1, T0));

        Assert.EndsWith(""","decisions":[]}""", json, StringComparison.Ordinal);
        Assert.Equal(default, CodecFiche.Decoder(json).Passees);
    }

    [Theory]
    [InlineData("\"inconnue\"")]
    [InlineData("null")]
    [InlineData("3")]
    public void Code_illisible_leve_InvalidDataException(string code)
    {
        var json = CodecFiche.Encoder(Passee).Replace("\"application\"", code, StringComparison.Ordinal);

        Assert.Throws<InvalidDataException>(() => CodecFiche.Decoder(json));
    }
}
