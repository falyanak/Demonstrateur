using System.Reflection;
using ExpressionBesoin.Web.Api;
using ExpressionBesoin.Web.Hebergement;
using ExpressionBesoin.Web.Sante;
using ExpressionBesoin.Web.Vite;
using Microsoft.AspNetCore.Authentication.Negotiate;

// Composition seule : aucune décision métier (adaptateurs minces, règles de travail §1).
var builder = WebApplication.CreateBuilder(args);
// Fichier des secrets d'un serveur (lot W3, DEB-Q299) : hors dépôt, chemin donné par la configuration ; les variables
// d'environnement gardent la priorité.
FichierSecrets.Ajouter(builder.Configuration, builder.Configuration);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(new Demarrage(TimeProvider.System.GetUtcNow()));
builder.Services.AddSingleton(new VersionApplication(
    typeof(Program).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion));
builder.Services.ConfigureHttpJsonOptions(options => ContratJson.Configurer(options.SerializerOptions));
builder.Services.AddSingleton<LecteurManifeste>();
builder.Services.AjouterFiches();
// Hôtes admis (lot AC3b, DEB-Q440, DEB-Q444) : lus strictement, vide ou « * » arrête le démarrage.
builder.Services.AjouterHotes();
// Reste du jour d'Albert (lot K5, DEB-Q329) : GET api/quota, source du profil courant, sur le transport unique.
builder.Services.AjouterQuota();
// Utilisateur Windows connecté, affiché (E5, DEB-Q159, DEB-Q166) : Negotiate (Kerberos, NTLM sur localhost) sous
// Kestrel ; les pages MVC et toute l'API le demandent (lot AC1, DEB-Q425) ; seules api/sante (contrôle de livraison) et la
// page d'erreur restent anonymes. L'identité partant d'elle-même avec chaque requête, l'origine de celles qui écrivent est
// contrôlée AVANT l'authentification (ControleOrigine, DEB-Q433).
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
builder.Services.AddAuthorization();

var app = builder.Build();

// Hôtes lus AVANT la base : un nom oublié arrête le site sans l'avoir migrée (migration sans retour).
app.Services.GetRequiredService<HotesAdmis>();
CompositionFiches.Initialiser(app.Services);

// Page d'erreur générique partout sauf sur le poste (DEB-A16, DEB-Q252) : en Development, environnement d'un serveur
// (DEB-Q248), elle intercepte l'exception avant la page d'exception du développeur qu'ASP.NET Core y ajoute d'office.
if (app.Environment.ExigePageErreur())
{
    app.UseExceptionHandler("/Home/Error");
}

// CSP et nosniff de toute réponse, fichiers statiques compris (lot AC3b) ; APRÈS la page d'erreur, qui efface les en-têtes.
app.UseEnTetesSecurite(app.Environment.IsLocalhost());
app.UseStaticFiles();
app.UseRouting();
app.UseControleOrigine();
app.UseAuthentication();
app.UseAuthorization();
app.MapSante();
app.MapFiches();
app.MapQuota();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").RequireAuthorization();

app.Run();

/// <summary>Point d'entrée exposé aux tests d'intégration (<c>WebApplicationFactory&lt;Program&gt;</c>).</summary>
public partial class Program;
