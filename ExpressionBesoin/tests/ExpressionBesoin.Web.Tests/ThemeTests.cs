namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Thème clair / sombre dans la page rendue (lot E6, DEB-Q157, DEB-Q169, DEB-Q170 ; E6b, DEB-Q173) : le script qui pose
/// le thème est dans le <c>head</c>, avant le corps (aucun éclair de l'autre thème) ; la bascule est dans la zone droite
/// de la barre, avant l'utilisateur, désactivée jusqu'au montage du front ; elle porte les deux libellés (thème proposé,
/// choisi par la feuille de styles), sans <c>aria-pressed</c> ; bouton à contour clair sur la barre colorée (E6c,
/// DEB-Q176), sans le fond ni la bordure d'origine de la barre. La règle du script est vérifiée par Vitest
/// (<c>themeInitial.test.ts</c>) ; ici, sa présence dans le HTML servi, sur une page authentifiée et sur la page d'erreur.
/// </summary>
public sealed class ThemeTests(UsineWeb usine, UsineAnonyme anonyme) : IClassFixture<UsineWeb>, IClassFixture<UsineAnonyme>
{
    private static CancellationToken Annulation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Script_du_theme_dans_le_head_et_bascule_dans_la_zone_droite_avant_l_utilisateur()
    {
        using var client = usine.CreateClient();
        var html = await client.GetStringAsync("/", Annulation);

        var script = html.IndexOf("<script id=\"theme-initial\">", StringComparison.Ordinal);
        var finEntete = html.IndexOf("</head>", StringComparison.Ordinal);
        Assert.True(script >= 0 && script < finEntete, $"script du thème hors du head (position {script}, fin du head {finEntete}).");
        Assert.Contains("setAttribute(\"data-bs-theme\", sombre ? \"dark\" : \"light\")", html);

        var droite = html.IndexOf("class=\"barre-zone-droite ", StringComparison.Ordinal);
        var bascule = html.IndexOf("id=\"theme-bascule\"", StringComparison.Ordinal);
        var utilisateur = html.IndexOf("id=\"utilisateur-courant\"", StringComparison.Ordinal);
        Assert.True(droite >= 0 && droite < bascule && bascule < utilisateur,
            $"ordre attendu : zone droite, bascule, utilisateur (positions {droite}, {bascule}, {utilisateur}).");
        Assert.Contains("class=\"btn btn-sm btn-outline-light text-nowrap\" disabled>", html);
        var versSombre = html.IndexOf("<span class=\"bascule-vers-sombre\">", StringComparison.Ordinal);
        var versClair = html.IndexOf("<span class=\"bascule-vers-clair\">", StringComparison.Ordinal);
        Assert.True(bascule < versSombre && versSombre < versClair && versClair < utilisateur,
            $"libellés de la bascule hors du bouton (positions {bascule}, {versSombre}, {versClair}, {utilisateur}).");
        Assert.Contains("Thème sombre</span>", html);
        Assert.Contains("Thème clair</span>", html);
        Assert.DoesNotContain("aria-pressed", html);
        Assert.Contains("<header class=\"navbar navbar-expand barre-app\">", html);
    }

    [Fact]
    public async Task Page_d_erreur_anonyme_garde_le_script_et_la_bascule()
    {
        using var client = anonyme.CreateClient();
        var html = await client.GetStringAsync("/Home/Error", Annulation);

        Assert.Contains("<script id=\"theme-initial\">", html);
        Assert.Contains("id=\"theme-bascule\"", html);
        Assert.DoesNotContain("id=\"utilisateur-courant\"", html);
    }
}
