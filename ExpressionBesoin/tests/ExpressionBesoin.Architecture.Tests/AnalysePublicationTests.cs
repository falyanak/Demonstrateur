namespace ExpressionBesoin.Architecture.Tests;

/// <summary>Table de vérité des fonctions pures de <see cref="AnalysePublication"/> (W1, W3g), sur des projets et des web.config écrits ici.</summary>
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

    // web.config (W3g, DEB-A21) : M = <modules>, H = <handlers> ; attendus écrits d'après la règle d'IIS (dernière entrée
    // de la collection), jamais relevés de la sortie du code.
    private const string Module = "<modules><remove name=\"WebDAVModule\" /></modules>";
    private const string Gestionnaire = "<handlers><remove name=\"WebDAV\" /></handlers>";

    [Theory]
    [InlineData("<location path=\".\" inheritInChildApplications=\"false\"><system.webServer>" + Module + Gestionnaire + "</system.webServer></location>", true)]
    [InlineData("<system.webServer>" + Module + Gestionnaire + "</system.webServer>", true)]
    [InlineData("<location><system.webServer>" + Module + Gestionnaire + "</system.webServer></location>", true)]
    [InlineData("<location path=\" \"><system.webServer>" + Module + Gestionnaire + "</system.webServer></location>", true)]
    [InlineData("<system.webServer><modules><remove name=\" webdavmodule \" /></modules><handlers><remove name=\"WEBDAV\" /></handlers></system.webServer>", true)]
    [InlineData("<system.webServer>" + Module + "</system.webServer><location path=\".\"><system.webServer>" + Gestionnaire + "</system.webServer></location>", true)]
    [InlineData("<system.webServer>" + Module + "</system.webServer>", false)]
    [InlineData("<system.webServer>" + Gestionnaire + "</system.webServer>", false)]
    [InlineData("<location path=\"api\"><system.webServer>" + Module + Gestionnaire + "</system.webServer></location>", false)]
    [InlineData("<system.webServer><modules><add name=\"WebDAVModule\" /></modules>" + Gestionnaire + "</system.webServer>", false)]
    [InlineData("<system.webServer><modules><remove name=\"WebDAVModule\" /><add name=\"WebDAVModule\" /></modules>" + Gestionnaire + "</system.webServer>", false)]
    [InlineData("<system.webServer><modules><add name=\"WebDAVModule\" /><remove name=\"WebDAVModule\" /></modules>" + Gestionnaire + "</system.webServer>", true)]
    [InlineData("<system.webServer><modules><remove name=\"WebDAV\" /></modules><handlers><remove name=\"WebDAVModule\" /></handlers></system.webServer>", false)]
    [InlineData("<system.webServer><handlers>" + Module + Gestionnaire + "</handlers></system.webServer>", false)]
    [InlineData("<autre><system.webServer>" + Module + Gestionnaire + "</system.webServer></autre>", false)]
    [InlineData("", false)]
    public void RetireWebDav_derniere_entree_du_site(string contenu, bool attendu) =>
        Assert.Equal(attendu, AnalysePublication.RetireWebDav($"<configuration>{contenu}</configuration>"));

    [Fact]
    public void RetireWebDav_hors_de_configuration_jamais()
    {
        Assert.False(AnalysePublication.RetireWebDav("<system.webServer>" + Module + Gestionnaire + "</system.webServer>"));
        Assert.False(AnalysePublication.RetireWebDav("<racine><configuration><system.webServer>" + Module + Gestionnaire + "</system.webServer></configuration></racine>"));
    }

    private static string Projet(string elements) => $"<Project Sdk=\"Microsoft.NET.Sdk.Web\"><ItemGroup>{elements}</ItemGroup></Project>";
}
