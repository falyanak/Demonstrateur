using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Page d'erreur générique (W1, DEB-A16, DEB-Q252) : une exception d'une page rend la page « Erreur », sans le type, le
/// message ni la pile de l'exception, en Development (environnement d'un serveur, DEB-Q248, où ASP.NET Core ajoute
/// d'office la page d'exception du développeur) comme en Production. Le composé démarre aussi en Development (validation
/// des services au démarrage, propre à cet environnement).
/// </summary>
public sealed class PageErreurTests(UsinePageErreurDevelopment development, UsinePageErreurProduction production)
    : IClassFixture<UsinePageErreurDevelopment>, IClassFixture<UsinePageErreurProduction>
{
    private static CancellationToken Annulation => TestContext.Current.CancellationToken;

    [Fact]
    public Task Development_page_d_erreur_sans_detail_de_l_exception() => Verifier(development);

    [Fact]
    public Task Production_page_d_erreur_sans_detail_de_l_exception() => Verifier(production);

    private static async Task Verifier(UsinePageErreur usine)
    {
        using var client = usine.CreateClient();
        using var reponse = await client.GetAsync(UsinePageErreur.Chemin, Annulation);
        var html = await reponse.Content.ReadAsStringAsync(Annulation);

        Assert.Equal(HttpStatusCode.InternalServerError, reponse.StatusCode);
        Assert.Contains("<h1>Erreur</h1>", html);
        Assert.DoesNotContain(PanneEssaiController.Message, html);
        Assert.DoesNotContain(nameof(InvalidOperationException), html);
        Assert.DoesNotContain(nameof(PanneEssaiController), html);
    }
}

/// <summary>Contrôleur d'essai (W1) : lève à chaque appel ; ajouté aux seules usines de ce fichier.</summary>
public sealed class PanneEssaiController : Controller
{
    /// <summary>Texte simple (aucun caractère que le HTML encoderait) : sa présence dans la page se lit sans ambiguïté.</summary>
    public const string Message = "Panne provoquee par le test W1";

    public IActionResult Lever() => throw new InvalidOperationException(Message);
}

/// <summary>Usine d'un environnement donné, avec le contrôleur d'essai qui lève (W1).</summary>
public abstract class UsinePageErreur : UsineWeb
{
    /// <summary>Route conventionnelle du contrôleur d'essai (page MVC : identité d'essai fournie par l'usine).</summary>
    public const string Chemin = "/PanneEssai/Lever";

    protected abstract string Environnement { get; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseEnvironment(Environnement);
        builder.ConfigureTestServices(services =>
            services.AddControllersWithViews().AddApplicationPart(typeof(PanneEssaiController).Assembly));
    }
}

/// <summary>Development : environnement d'un serveur (DEB-Q248), page d'exception du développeur ajoutée d'office.</summary>
public sealed class UsinePageErreurDevelopment : UsinePageErreur
{
    protected override string Environnement => "Development";
}

public sealed class UsinePageErreurProduction : UsinePageErreur
{
    protected override string Environnement => "Production";
}
