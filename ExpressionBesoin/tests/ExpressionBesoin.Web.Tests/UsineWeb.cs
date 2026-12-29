using System.Collections.Concurrent;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using ExpressionBesoin.Application.Dictee;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Infrastructure.IA;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Usine de l'application pour les tests : environnement, base, IA et horloge fixés ici, jamais hérités (règles §6). Une
/// base SQLite par usine, dans un dossier temporaire supprimé avec elle. IA scénarisée par défaut ; profils de l'IA définis
/// ici (lot A6), jamais pris au catalogue d'<c>appsettings.json</c> : le profil d'essai lit sa clé dans
/// <see cref="VariableCleEssai"/>, qui n'existe pas sur le poste, valeur <see cref="CleIA"/> (vide par défaut) ; les clés
/// réelles du poste (variables utilisateur) n'entrent jamais dans un test. Utilisateur Windows (lot E5) : le schéma
/// Negotiate de la composition exige un serveur Kestrel (<c>IConnectionItemsFeature</c>) et traite chaque requête ; sous
/// le serveur de test, il est retiré et remplacé par <see cref="SchemaEssai"/>, qui reconnaît <see cref="Utilisateur"/>
/// (<see cref="UtilisateurEssai"/> par défaut ; personne s'il est nul). <see cref="UsineNegotiate"/> garde la composition
/// réelle, sans requête. Proxy sortant (lot G1) : mode explicite sur une adresse d'essai jamais jointe, sans identifiants,
/// fixé ici pour ne dépendre ni du fichier de <c>Production</c> (sans adresse, DEB-Q245) ni des réglages du poste. Débit
/// (lot AC3) : large par défaut, l'horloge fixe ne rouvrant jamais une fenêtre ; <see cref="UsineDebit"/> le resserre.
/// Journalisation (lot HY8) : celle de l'application, sans le journal de Windows (<see cref="JournalWindows"/>).
/// </summary>
public class UsineWeb : WebApplicationFactory<Program>
{
    /// <summary>21/11/2026 9 h UTC : année 2026 à Paris, numéros EB-2026-NNNN.</summary>
    public static readonly DateTimeOffset Maintenant = new(2026, 11, 21, 9, 0, 0, TimeSpan.Zero);

    /// <summary>Profil d'essai d'une IA compatible OpenAI, sur une adresse qui n'est jamais appelée au démarrage.</summary>
    public const string ProfilEssai = "Essai";

    /// <summary>Variable de la clé du profil d'essai, propre aux tests.</summary>
    public const string VariableCleEssai = "DEB_CLE_IA_ESSAI";

    /// <summary>Adresse du proxy des tests (lot G1) : jamais jointe, aucune requête ne part sur le réseau.</summary>
    public const string ProxyEssai = "http://proxy.essai:3128";

    /// <summary>Utilisateur Windows simulé des pages (lot E5), sous la forme <c>DOMAINE\nom</c>.</summary>
    public const string UtilisateurEssai = @"ESSAI\agent.essai";

    private readonly string _dossier = Path.Combine(Path.GetTempPath(), "DEB-web-" + Guid.NewGuid().ToString("N"));

    /// <summary>Valeur de <see cref="CompositionFiches.CleBase"/> donnée à l'application.</summary>
    protected virtual string? Base => Path.Combine(_dossier, "fiches.db");

    /// <summary>Valeur de <see cref="CompositionIA.CleProfil"/> donnée à l'application.</summary>
    protected virtual string ProfilIA => CompositionIA.Scenarise;

    /// <summary>Valeur de la variable <see cref="VariableCleEssai"/> vue par l'application.</summary>
    protected virtual string CleIA => "";

    /// <summary>Utilisateur reconnu par <see cref="SchemaEssai"/> ; nul : aucun (page demandée sans identité).</summary>
    protected virtual string? Utilisateur => UtilisateurEssai;

    /// <summary>Faux : composition réelle (Negotiate), sans schéma d'essai ; aucune requête ne doit être faite.</summary>
    protected virtual bool AuthentificationEssai => true;

    /// <summary>Valeur de <see cref="CompositionFiches.CleMenage"/> (lot E3) ; nulle par défaut : ménage refusé.</summary>
    protected virtual string? Menage => null;

    /// <summary>Valeur de <see cref="CompositionFiches.CleDossierCas"/> (lot E8) ; nulle par défaut : dépôt indisponible.</summary>
    protected virtual string? DossierCas => null;

    /// <summary>Mode du proxy sortant (lot G1) ; nul : section absente, le démarrage doit s'arrêter.</summary>
    protected virtual string? ModeDuProxy => CompositionReseau.Explicite;

    /// <summary>Limites de débit (lot AC3) : tours par minute, tours par jour, dictées par minute.</summary>
    protected virtual (int ToursParMinute, int ToursParJour, int DicteesParMinute) Debit => (1000, 1000, 1000);

    /// <summary>Dossier temporaire de l'usine, supprimé avec elle.</summary>
    protected string DossierEssai => _dossier;

    protected virtual void Remplacer(IServiceCollection services)
    {
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                [CompositionFiches.CleBase] = Base,
                [CompositionIA.CleProfil] = ProfilIA,
                [$"{CompositionIA.CleProfils}:{CompositionIA.Scenarise}:{CompositionIA.Fournisseur}"] = CompositionIA.Scenarise,
                [$"{CompositionIA.CleProfils}:{ProfilEssai}:{CompositionIA.Point}"] = "https://albert.test/v1",
                [$"{CompositionIA.CleProfils}:{ProfilEssai}:{CompositionIA.Modele}"] = "modele-essai",
                [$"{CompositionIA.CleProfils}:{ProfilEssai}:{CompositionIA.VariableCle}"] = VariableCleEssai,
                [$"{CompositionIA.CleProfils}:{ProfilEssai}:{CompositionIA.ModeleTranscription}"] = "whisper-essai",
                [VariableCleEssai] = CleIA,
                [CompositionFiches.CleMenage] = Menage,
                [CompositionFiches.CleDossierCas] = DossierCas,
                [$"{CompositionReseau.CleSection}:{CompositionReseau.Mode}"] = ModeDuProxy,
                [$"{CompositionReseau.CleSection}:{CompositionReseau.Adresse}"] = ModeDuProxy is null ? null : ProxyEssai,
                [$"{CompositionReseau.CleSection}:{CompositionReseau.Identifiants}"] = ModeDuProxy is null ? null : CompositionReseau.Aucun,
                [$"{CompositionDebit.CleSection}:{CompositionDebit.ToursParMinute}"] = $"{Debit.ToursParMinute}",
                [$"{CompositionDebit.CleSection}:{CompositionDebit.ToursParJour}"] = $"{Debit.ToursParJour}",
                [$"{CompositionDebit.CleSection}:{CompositionDebit.DicteesParMinute}"] = $"{Debit.DicteesParMinute}",
            }));
        builder.ConfigureTestServices(services =>
        {
            JournalWindows.Retirer(services);
            services.AddSingleton<TimeProvider>(new HorlogeFixe(Maintenant));
            if (AuthentificationEssai)
            {
                var utilisateur = Utilisateur;
                services.AddAuthentication(SchemaEssai.Nom)
                    .AddScheme<OptionsSchemaEssai, SchemaEssai>(SchemaEssai.Nom, options => options.Utilisateur = utilisateur);
                services.AddSingleton<IAuthenticationSchemeProvider, SchemasSansNegotiate>();
            }
            Remplacer(services);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            SqliteConnection.ClearAllPools();
            // Ménage retenté, jamais une exception (lot W3d, DEB-A20 : fiches.db tenu un instant par un programme tiers).
            MenageEssai.Supprimer(_dossier);
        }
    }
}

/// <summary>Configuration sans chemin de base : le démarrage doit s'arrêter, explicitement.</summary>
public sealed class UsineSansBase : UsineWeb
{
    protected override string? Base => null;
}

/// <summary>Configuration sans proxy sortant (lot G1, DEB-Q241) : le démarrage doit s'arrêter, explicitement.</summary>
public sealed class UsineSansProxy : UsineWeb
{
    protected override string? ModeDuProxy => null;
}

/// <summary>Requêtes sans identité : 401 sur les pages (lot E5) et sur l'API (lot AC1) ; <c>api/sante</c> et la page d'erreur anonymes.</summary>
public sealed class UsineAnonyme : UsineWeb
{
    protected override string? Utilisateur => null;
}

/// <summary>Nom porteur de caractères HTML (lot E5) : il doit être encodé dans la barre, jamais interprété.</summary>
public sealed class UsineNomBalise : UsineWeb
{
    public const string Nom = "ESSAI\\agent<b>&\"x";

    protected override string? Utilisateur => Nom;
}

/// <summary>Ménage des démonstrations permis, comme sur le poste (lot E3, DEB-Q148).</summary>
public sealed class UsineMenage : UsineWeb
{
    protected override string? Menage => "true";
}

/// <summary>
/// Ménage permis et dépôt des cas dans un dossier, comme sur le poste (lot E8, DEB-Q185) : sous-dossier du dossier
/// temporaire de l'usine, absent au départ (le dépôt le crée), supprimé avec elle.
/// </summary>
public sealed class UsineDepotCas : UsineWeb
{
    public string Dossier => Path.Combine(DossierEssai, "Cas");

    protected override string? Menage => "true";

    protected override string? DossierCas => Dossier;
}

/// <summary>Composition réelle de l'authentification (Negotiate), lue sans requête (lot E5).</summary>
public sealed class UsineNegotiate : UsineWeb
{
    protected override bool AuthentificationEssai => false;
}

/// <summary>IA réelle (profil d'essai) configurée avec une fausse clé : le site démarre sans appel réseau (DEB-Q86, A6).</summary>
public sealed class UsineAlbert : UsineWeb
{
    protected override string ProfilIA => ProfilEssai;

    /// <summary>Fausse clé construite par concaténation : une archive ne la masque pas (règles §13).</summary>
    protected override string CleIA => "cle-" + "essai";
}

/// <summary>
/// IA réelle (profil d'essai, dictée comprise) sur un transport enregistreur à la place du transport unique (lot G1,
/// DEB-Q242) : l'assistant, le classifieur et la dictée doivent tous passer par lui, sans réseau.
/// </summary>
public sealed class UsineTransport : UsineWeb
{
    public TransportEnregistreur Transport { get; } = new();

    protected override string ProfilIA => ProfilEssai;

    /// <summary>Fausse clé construite par concaténation : une archive ne la masque pas (règles §13).</summary>
    protected override string CleIA => "cle-" + "essai";

    protected override void Remplacer(IServiceCollection services) => services.AddSingleton<HttpMessageHandler>(Transport);
}

/// <summary>
/// Transport d'essai (lot G1) : garde l'adresse et le corps de chaque requête ; rend une transcription à la dictée et une
/// réponse <c>chat.completion</c> de contenu <c>{}</c> à toute autre requête.
/// </summary>
public sealed class TransportEnregistreur : HttpMessageHandler
{
    private const string Completion =
        "{\"id\":\"chatcmpl-essai\",\"object\":\"chat.completion\",\"created\":1763715600,\"model\":\"modele-essai\","
        + "\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"{}\"},\"finish_reason\":\"stop\"}],"
        + "\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1,\"total_tokens\":2}}";

    public ConcurrentQueue<(string Chemin, string Corps)> Requetes { get; } = new();

    public bool Libere { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken annulation)
    {
        var chemin = requete.RequestUri!.AbsolutePath;
        Requetes.Enqueue((chemin, requete.Content is null ? "" : await requete.Content.ReadAsStringAsync(annulation)));
        var corps = chemin.EndsWith("/audio/transcriptions", StringComparison.Ordinal) ? "{\"text\":\"Bonjour\"}" : Completion;
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(corps, Encoding.UTF8, "application/json") };
    }

    protected override void Dispose(bool disposing)
    {
        Libere = true;
        base.Dispose(disposing);
    }
}

/// <summary>IA réelle (profil d'essai) sans clé : le démarrage doit s'arrêter, explicitement (DEB-Q86, A6).</summary>
public sealed class UsineAlbertSansCle : UsineWeb
{
    protected override string ProfilIA => ProfilEssai;
}

/// <summary>IA en panne (exception) : la route répond 503, rien n'est écrit (DEB-Q22).</summary>
public sealed class UsinePanne : UsineWeb
{
    protected override void Remplacer(IServiceCollection services) => services.AddSingleton<IAssistantIA, AssistantEnPanne>();

    private sealed class AssistantEnPanne : IAssistantIA
    {
        public string? Modele => null;

        public ValueTask<string> Repondre(ContexteTour contexte, CancellationToken annulation) =>
            throw new HttpRequestException("Fournisseur d'IA injoignable (essai).");
    }
}

/// <summary>
/// Classement de la demande en panne (lot K2) : le classifieur lève à chaque appel ; l'IA principale reste scénarisée.
/// Sert à montrer, par l'API, le classement manquant signalé et le nouvel essai borné (DEB-Q232, DEB-Q235).
/// </summary>
public sealed class UsineClassementEnPanne : UsineWeb
{
    protected override void Remplacer(IServiceCollection services) => services.AddSingleton<IClassifieurDemande, ClassifieurEnPanne>();

    private sealed class ClassifieurEnPanne : IClassifieurDemande
    {
        public ValueTask<string> Classer(string demande, CancellationToken annulation) =>
            throw new HttpRequestException("Classifieur injoignable (essai).");
    }
}

/// <summary>
/// Dictée offerte, modèle simulé (lot S1) : la réponse dépend du nombre d'octets d'échantillons reçus, pour jouer chaque
/// issue de la route sans réseau : 2 → blanc (silence), 6 → panne, sinon <see cref="Texte"/>.
/// </summary>
public sealed class UsineDictee : UsineWeb
{
    public const string Texte = "Le copieur du bureau 1A ne démarre plus.";

    protected override void Remplacer(IServiceCollection services) => services.AddSingleton(new ServiceDictee(new TranscripteurEssai()));

    private sealed class TranscripteurEssai : ITranscripteur
    {
        public ValueTask<string> Transcrire(ReadOnlyMemory<byte> wav, CancellationToken annulation) =>
            (wav.Length - DecisionsDictee.EnTete) switch
            {
                2 => ValueTask.FromResult("  "),
                6 => throw new HttpRequestException("Whisper injoignable (essai)."),
                _ => ValueTask.FromResult(Texte),
            };
    }
}

/// <summary>
/// Débit resserré (lot AC3, DEB-Q436) : deux tours par minute, trois par jour, une dictée par minute ; horloge avancée par le
/// test ; IA scénarisée dont les appels sont comptés, dictée simulée.
/// </summary>
public sealed class UsineDebit : UsineWeb
{
    public HorlogeAvancee Horloge { get; } = new(Maintenant);

    public AssistantCompte Assistant { get; } = new();

    protected override (int ToursParMinute, int ToursParJour, int DicteesParMinute) Debit => (2, 3, 1);

    protected override void Remplacer(IServiceCollection services)
    {
        services.AddSingleton<TimeProvider>(Horloge);
        services.AddSingleton<IAssistantIA>(Assistant);
        services.AddSingleton(new ServiceDictee(new TranscripteurFixe()));
    }

    private sealed class TranscripteurFixe : ITranscripteur
    {
        public ValueTask<string> Transcrire(ReadOnlyMemory<byte> wav, CancellationToken annulation) => ValueTask.FromResult("Bonjour");
    }
}

/// <summary>IA scénarisée qui compte ses appels (lot AC3).</summary>
public sealed class AssistantCompte : IAssistantIA
{
    private readonly AssistantIAScenarise _scenario = new();

    private int _appels;

    public int Appels => Volatile.Read(ref _appels);

    public string? Modele => _scenario.Modele;

    public ValueTask<string> Repondre(ContexteTour contexte, CancellationToken annulation)
    {
        Interlocked.Increment(ref _appels);
        return _scenario.Repondre(contexte, annulation);
    }
}

/// <summary>Horloge avancée par le test (lot AC3).</summary>
public sealed class HorlogeAvancee(DateTimeOffset depart) : TimeProvider
{
    private DateTimeOffset _maintenant = depart;

    public void Avancer(TimeSpan duree) => _maintenant += duree;

    public override DateTimeOffset GetUtcNow() => _maintenant;
}

public sealed class HorlogeFixe(DateTimeOffset maintenant) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => maintenant;
}

public sealed class OptionsSchemaEssai : AuthenticationSchemeOptions
{
    public string? Utilisateur { get; set; }
}

/// <summary>Schéma d'authentification d'essai (lot E5) : reconnaît l'utilisateur configuré, sinon personne ; le défi
/// par défaut répond 401.</summary>
public sealed class SchemaEssai(IOptionsMonitor<OptionsSchemaEssai> options, ILoggerFactory journal, UrlEncoder encodeur)
    : AuthenticationHandler<OptionsSchemaEssai>(options, journal, encodeur)
{
    public const string Nom = "Essai";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync() =>
        Task.FromResult(Options.Utilisateur is { } utilisateur
            ? AuthenticateResult.Success(new AuthenticationTicket(
                new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, utilisateur) }, Nom)), Nom))
            : AuthenticateResult.NoResult());
}

/// <summary>Schémas de la composition sans Negotiate (lot E5) : sous le serveur de test, Negotiate lèverait à chaque
/// requête (« requires a server that supports IConnectionItemsFeature like Kestrel »).</summary>
public sealed class SchemasSansNegotiate : AuthenticationSchemeProvider
{
    public SchemasSansNegotiate(IOptions<AuthenticationOptions> options)
        : base(options) => RemoveScheme(NegotiateDefaults.AuthenticationScheme);
}
