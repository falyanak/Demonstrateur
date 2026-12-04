namespace ExpressionBesoin.Architecture.Tests;

/// <summary>Table de vérité des fonctions pures de <see cref="AnalysePublication"/> (W1), sur des projets écrits ici.</summary>
public sealed class AnalysePublicationTests
{
    private const string Fichier = "appsettings.Localhost.json";

    [Theory]
    [InlineData("<Content Update=\"appsettings.Localhost.json\" CopyToPublishDirectory=\"Never\" />", true)]
    [InlineData("<Content Update=\"appsettings.Localhost.json\"><CopyToPublishDirectory>Never</CopyToPublishDirectory></Content>", true)]
    [InlineData("<Content Update=\"APPSETTINGS.localhost.JSON\" CopyToPublishDirectory=\" never \" />", true)]
    [InlineData("<Content Update=\".\\appsettings.Localhost.json\" CopyToPublishDirectory=\"Never\" />", true)]
    [InlineData("<Content Update=\"appsettings.Localhost.json\" CopyToPublishDirectory=\"PreserveNewest\" />", false)]
    [InlineData("<Content Update=\"appsettings.Localhost.json\" />", false)]
    [InlineData("<Content Include=\"appsettings.Localhost.json\" CopyToPublishDirectory=\"Never\" />", false)]
    [InlineData("<None Update=\"appsettings.Localhost.json\" CopyToPublishDirectory=\"Never\" />", false)]
    [InlineData("<Content Update=\"appsettings.Development.json\" CopyToPublishDirectory=\"Never\" />", false)]
    [InlineData("", false)]
    public void ExclutDuPaquet_Update_et_Never_seulement(string elements, bool attendu) =>
        Assert.Equal(attendu, AnalysePublication.ExclutDuPaquet(Projet(elements), Fichier));

    [Fact]
    public void Proprietes_derniere_definition_gagne_valeurs_rognees()
    {
        var proprietes = AnalysePublication.Proprietes(
            "<Project><PropertyGroup><A> 1 </A><B>x</B></PropertyGroup><ItemGroup><C>non</C></ItemGroup>"
            + "<PropertyGroup><A>2</A></PropertyGroup></Project>");

        Assert.Equal(new[] { "A", "B" }, proprietes.Keys.Order(StringComparer.Ordinal).ToArray());
        Assert.Equal("2", proprietes["A"]);
        Assert.Equal("x", proprietes["B"]);
    }

    [Fact]
    public void Proprietes_projet_sans_PropertyGroup_vide() =>
        Assert.Empty(AnalysePublication.Proprietes("<Project><ItemGroup><A>1</A></ItemGroup></Project>"));

    private static string Projet(string elements) => $"<Project Sdk=\"Microsoft.NET.Sdk.Web\"><ItemGroup>{elements}</ItemGroup></Project>";
}
