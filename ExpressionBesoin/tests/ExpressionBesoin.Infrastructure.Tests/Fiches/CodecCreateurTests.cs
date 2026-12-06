using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using static ExpressionBesoin.Infrastructure.Tests.Essais;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

/// <summary>
/// Login du créateur dans le contenu JSON (lot Y1, DEB-Q306) : <c>enTete.creePar</c>, facultatif, en dernier de
/// l'en-tête ; une fiche antérieure à Y se lit sans lui. JSON écrit à la main, jamais recopié de la sortie du codec.
/// </summary>
public sealed class CodecCreateurTests
{
    /// <summary>Brouillon vierge <c>Brouillon(1, T0)</c> créé par <c>ESSAI\agent.essai</c> : barre oblique inverse échappée.</summary>
    private const string JsonBrouillonCree =
        """{"v":1,"id":"6f1c2b3a-0000-4000-8000-000000000001","statut":"Brouillon","enTete":{"demandeur":"Camille Martin","bureau":"Bureau 1A","valideur":"Dominique Bernard","creeeLe":"2026-11-20T09:00:00+00:00","creePar":"ESSAI\\agent.essai"},"champs":{},"decisions":[]}""";

    private static FicheBesoin BrouillonCree(string login) =>
        Fiche.Creer(IdNumero(1), EnTeteFictif(T0) with { CreePar = login });

    [Fact]
    public void Encoder_le_login_en_dernier_de_l_en_tete()
    {
        Assert.Equal(JsonBrouillonCree, CodecFiche.Encoder(BrouillonCree(@"ESSAI\agent.essai")));
    }

    [Fact]
    public void Decoder_le_login()
    {
        var relue = CodecFiche.Decoder(JsonBrouillonCree);

        Assert.Equal(@"ESSAI\agent.essai", relue.EnTete.CreePar);
        Assert.Equal(BrouillonCree(@"ESSAI\agent.essai"), relue);
    }

    [Fact]
    public void Fiche_anterieure_a_Y_lue_sans_login() =>
        Assert.Null(CodecFiche.Decoder(JsonBrouillonVierge).EnTete.CreePar);

    [Theory]
    [InlineData(@"ÉQUIPE\zoé.lambert")]
    [InlineData("agent\"<b>&'")]
    public void Aller_retour_du_login(string login)
    {
        var fiche = BrouillonCree(login);

        Assert.Equal(fiche, CodecFiche.Decoder(CodecFiche.Encoder(fiche)));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("42")]
    [InlineData("{}")]
    public void Login_illisible_leve_InvalidDataException(string valeur)
    {
        var contenu = JsonBrouillonCree.Replace("\"ESSAI\\\\agent.essai\"", valeur, StringComparison.Ordinal);
        Assert.NotEqual(JsonBrouillonCree, contenu);

        var erreur = Assert.Throws<InvalidDataException>(() => CodecFiche.Decoder(contenu));

        Assert.StartsWith("Contenu de fiche illisible : ", erreur.Message, StringComparison.Ordinal);
    }
}
