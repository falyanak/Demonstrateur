namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Icône de l'onglet déclarée par le layout (lot W2d, DEB-A17) : sans elle, le navigateur demande <c>/favicon.ico</c> à
/// la RACINE du serveur, hors de la sous-application (gabarit F8, F10) ; sur l'IIS local, le site racine répondait 500.
/// Icône vide en URL <c>data:</c> : aucune requête, aucun fichier. Vérifiée dans le <c>head</c> d'une page authentifiée
/// et de la page d'erreur anonyme, déclarée une seule fois.
/// </summary>
public sealed class IconeTests(UsineWeb usine, UsineAnonyme anonyme) : IClassFixture<UsineWeb>, IClassFixture<UsineAnonyme>
{
    private const string Icone = "<link rel=\"icon\" href=\"data:,\" />";

    private static CancellationToken Annulation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Page_authentifiee_declare_l_icone_vide_dans_le_head()
    {
        using var client = usine.CreateClient();
        VerifierIcone(await client.GetStringAsync("/", Annulation));
    }

    [Fact]
    public async Task Page_d_erreur_anonyme_declare_l_icone_vide_dans_le_head()
    {
        using var client = anonyme.CreateClient();
        VerifierIcone(await client.GetStringAsync("/Home/Error", Annulation));
    }

    private static void VerifierIcone(string html)
    {
        var icone = html.IndexOf(Icone, StringComparison.Ordinal);
        var finEntete = html.IndexOf("</head>", StringComparison.Ordinal);
        Assert.True(icone >= 0 && icone < finEntete, $"icône hors du head (position {icone}, fin du head {finEntete}).");
        Assert.Equal(1, html.Split("rel=\"icon\"").Length - 1);
        Assert.DoesNotContain("favicon.ico", html);
    }
}
