using ExpressionBesoin.Application.Dictee;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Acces;
using ExpressionBesoin.Infrastructure.Documents;
using ExpressionBesoin.Infrastructure.Fiches;
using ExpressionBesoin.Infrastructure.IA;
using ExpressionBesoin.Infrastructure.Organisation;
using ExpressionBesoin.Infrastructure.Reseau;
using ExpressionBesoin.Infrastructure.Sqlite;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// Composition des adaptateurs des fiches (DEB-Q31, DEB-Q32), sans décision métier. Tout est lu à la RÉSOLUTION, donc
/// sur la configuration finale (celle des tests comprise, règles, annexe « Config .NET »), et vérifié au démarrage
/// (<see cref="Initialiser"/>) : une base inaccessible ou un gabarit FEB écarté arrêtent le site au lancement, jamais
/// au premier clic.
/// </summary>
public static class CompositionFiches
{
    /// <summary>
    /// Clé du chemin de la base SQLite, fixée par environnement (DEB-Q54, DEB-Q55) : <c>appsettings.Localhost.json</c>,
    /// <c>appsettings.Staging.json</c>, <c>appsettings.Production.json</c> ; la variable d'environnement
    /// <c>Fiches__Base</c> la remplace si besoin (priorité de la configuration .NET). Absente de <c>appsettings.json</c> :
    /// aucun emplacement implicite.
    /// </summary>
    public const string CleBase = "Fiches:Base";

    /// <summary>
    /// Clé du ménage des démonstrations (lot E3, DEB-Q148) : <c>true</c> dans <c>appsettings.Localhost.json</c> seulement ;
    /// absente, fausse ou illisible ailleurs → bouton absent, route refusée.
    /// </summary>
    public const string CleMenage = "Demonstration:Menage";

    /// <summary>
    /// Clé du dossier où déposer les cas de sonde (lot E8, DEB-Q185) : dans <c>appsettings.Localhost.json</c> seulement ;
    /// absente ailleurs → dépôt indisponible (l'accueil garde le lien de téléchargement d'E3e).
    /// </summary>
    public const string CleDossierCas = "Demonstration:DossierCas";

    /// <summary>Fuseau de l'année du numéro et des dates du document (DEB-Q24, DEB-Q36) : identifiant IANA.</summary>
    public const string Fuseau = "Europe/Paris";

    public static IServiceCollection AjouterFiches(this IServiceCollection services)
    {
        services.AddSingleton(fournisseur => new OptionsSqlite(CheminBase(fournisseur.GetRequiredService<IConfiguration>()[CleBase])));
        services.AddSingleton(fournisseur => new DepotFichesSqlite(fournisseur.GetRequiredService<OptionsSqlite>()));
        services.AddSingleton<IDepotFiches>(fournisseur => fournisseur.GetRequiredService<DepotFichesSqlite>());
        services.AddSingleton<IReferentielOrganisation, ReferentielOrganisationFictif>();
        // Un seul exemplaire : le gabarit est lu, décompressé et vérifié une fois (plan §4, performance).
        services.AddSingleton<IGenerateurDocument>(_ => GenerateurDocumentFeb.DepuisRessource());
        // Transport HTTP UNIQUE des appels sortants (lot G1, DEB-Q242), proxy réglé par environnement (Reseau:Proxy,
        // DEB-Q241) : une réserve de connexions pour l'assistant, le classifieur et la dictée ; libéré par le conteneur.
        services.AddSingleton<HttpMessageHandler>(fournisseur =>
            TransportHttp.Creer(CompositionReseau.Reglage(fournisseur.GetRequiredService<IConfiguration>())));
        // IA compatible OpenAI (Albert API, lot A1 ; Claude, A6) ou scénarisée (hors réseau, DEB-Q41), selon IA:Profil (A6).
        services.AddSingleton<IAssistantIA>(fournisseur => CompositionIA.Creer(
            fournisseur.GetRequiredService<IConfiguration>(),
            fournisseur.GetRequiredService<ILogger<AssistantIAAlbert>>(),
            fournisseur.GetRequiredService<HttpMessageHandler>()));
        // Dictée (lot S1) : transcripteur du profil courant s'il a un modèle de transcription, sinon indisponible (DEB-Q132).
        services.AddSingleton(fournisseur => CompositionIA.CreerDictee(
            fournisseur.GetRequiredService<IConfiguration>(),
            fournisseur.GetRequiredService<HttpMessageHandler>()));
        // Triage (lot T3, DEB-Q210) : grille embarquée, lue et contrôlée une fois ; classifieur du profil courant (DEB-Q209).
        services.AddSingleton(_ => Grille(RessourcesTriage.Texte(RessourcesTriage.NomGrille)));
        // Qualification d'incident (lot U3, DEB-Q282) : checklist embarquée, lue et contrôlée une fois.
        services.AddSingleton(_ => Checklist(RessourcesTriage.Texte(RessourcesTriage.NomChecklist)));
        services.AddSingleton<IClassifieurDemande>(fournisseur => CompositionIA.CreerClassifieur(
            fournisseur.GetRequiredService<IConfiguration>(),
            fournisseur.GetRequiredService<ILogger<ClassifieurDemandeIA>>(),
            fournisseur.GetRequiredService<HttpMessageHandler>()));
        services.AddSingleton(fournisseur => new ServiceFiches(
            fournisseur.GetRequiredService<IDepotFiches>(),
            fournisseur.GetRequiredService<IAssistantIA>(),
            fournisseur.GetRequiredService<IGenerateurDocument>(),
            fournisseur.GetRequiredService<IReferentielOrganisation>(),
            fournisseur.GetRequiredService<TimeProvider>(),
            TimeZoneInfo.FindSystemTimeZoneById(Fuseau),
            // Version 7 : identifiants croissants dans le temps, insertions groupées en fin d'index.
            Guid.CreateVersion7,
            fournisseur.GetRequiredService<IClassifieurDemande>(),
            fournisseur.GetRequiredService<GrilleObligatoires>(),
            fournisseur.GetRequiredService<ChecklistIncident>(),
            fournisseur.GetRequiredService<LectureDocuments>()));
        services.AddSingleton(fournisseur => new ServiceMenage(
            fournisseur.GetRequiredService<IDepotFiches>(),
            MenagePermis(fournisseur.GetRequiredService<IConfiguration>()[CleMenage])));
        services.AddSingleton(fournisseur => new DepotCas(DossierCas(fournisseur.GetRequiredService<IConfiguration>()[CleDossierCas])));
        // Documents joints (lot PJ1b, DEB-Q378) : limites lues strictement au démarrage ; lecture d'un envoi, par le service (PJ2).
        services.AddSingleton(fournisseur => CompositionDocuments.Limites(fournisseur.GetRequiredService<IConfiguration>()));
        services.AddSingleton<IExtracteurTexte, ExtracteurTexte>();
        services.AddSingleton(fournisseur => new LectureDocuments(
            fournisseur.GetRequiredService<IExtracteurTexte>(),
            fournisseur.GetRequiredService<LimitesDocuments>()));
        // Débit par personne (lot AC3, DEB-Q436, DEB-Q437) : limites lues strictement au démarrage ; un seul état pour le site.
        services.AddSingleton(fournisseur => new CompteurDebit(
            fournisseur.GetRequiredService<TimeProvider>(),
            CompositionDebit.Limites(fournisseur.GetRequiredService<IConfiguration>())));
        return services;
    }

    /// <summary>
    /// Valeur de <see cref="CleMenage"/> : permis seulement pour <c>true</c> (casse ignorée, comme la configuration .NET) ;
    /// toute autre valeur, absence comprise, le refuse. Jamais d'arrêt au démarrage : un serveur sans la clé est le cas
    /// normal.
    /// </summary>
    internal static bool MenagePermis(string? configure) => bool.TryParse(configure, out var permis) && permis;

    /// <summary>
    /// Valeur de <see cref="CleDossierCas"/> (lot E8) : absente ou blanche → <c>null</c> (dépôt indisponible, cas normal d'un
    /// serveur) ; sinon chemin ABSOLU, variables d'environnement développées ; relatif → arrêt au démarrage, explicite.
    /// </summary>
    internal static string? DossierCas(string? configure)
    {
        if (string.IsNullOrWhiteSpace(configure))
        {
            return null;
        }

        var dossier = Environment.ExpandEnvironmentVariables(configure);
        return Path.IsPathFullyQualified(dossier)
            ? dossier
            : throw new InvalidOperationException(
                $"Configuration {CleDossierCas} : chemin ABSOLU du dossier des cas de sonde attendu (reçu « {configure} ») ; " +
                "voir appsettings.Localhost.json, ou retirer la clé.");
    }

    /// <summary>
    /// Grille des rubriques obligatoires par catégorie (lot T3, DEB-Q194, DEB-Q210), lue et contrôlée par le Domaine ; un
    /// refus arrête le démarrage, message explicite (jamais de mode dégradé silencieux pour une grille fautive).
    /// </summary>
    internal static GrilleObligatoires Grille(string json) =>
        GrilleObligatoires.Lire(json).Match(
            grille => grille,
            refus => throw new InvalidOperationException(
                $"Grille embarquée {RessourcesTriage.NomGrille} (specifications/triage/grille-T1.json) : {refus.Message} ({refus.Code})"));

    /// <summary>
    /// Checklist des faits d'un incident (lot U3, DEB-Q282), lue et contrôlée par le Domaine ; un refus arrête le
    /// démarrage, message explicite, comme la grille.
    /// </summary>
    internal static ChecklistIncident Checklist(string json) =>
        ChecklistIncident.Lire(json).Match(
            checklist => checklist,
            refus => throw new InvalidOperationException(
                $"Checklist embarquée {RessourcesTriage.NomChecklist} (specifications/triage/checklist-U.json) : {refus.Message} ({refus.Code})"));

    /// <summary>
    /// Au démarrage : dossier de la base créé, schéma initialisé, gabarit FEB chargé et vérifié, proxy sortant lu et
    /// transport composé (lot G1, même avec l'IA scénarisée : une configuration fautive n'attend pas le changement de
    /// profil), adaptateur IA choisi (configuration de l'IA vérifiée, sans appel réseau), dictée composée (lot S1), dossier
    /// des cas de sonde lu (lot E8), grille du triage contrôlée et classifieur choisi (lot T3), checklist des faits
    /// contrôlée (lot U3), limites de débit lues (lot AC3).
    /// </summary>
    public static void Initialiser(IServiceProvider services)
    {
        var options = services.GetRequiredService<OptionsSqlite>();
        Directory.CreateDirectory(Path.GetDirectoryName(options.Chemin)!);
        services.GetRequiredService<DepotFichesSqlite>().Initialiser();
        services.GetRequiredService<IGenerateurDocument>();
        services.GetRequiredService<HttpMessageHandler>();
        services.GetRequiredService<IAssistantIA>();
        services.GetRequiredService<ServiceDictee>();
        services.GetRequiredService<DepotCas>();
        services.GetRequiredService<GrilleObligatoires>();
        services.GetRequiredService<IClassifieurDemande>();
        services.GetRequiredService<ChecklistIncident>();
        services.GetRequiredService<LectureDocuments>();
        services.GetRequiredService<CompteurDebit>();
    }

    /// <summary>Chemin configuré, variables d'environnement développées ; absent ou relatif → arrêt explicite.</summary>
    internal static string CheminBase(string? configure)
    {
        var chemin = Environment.ExpandEnvironmentVariables(configure ?? "");
        return Path.IsPathFullyQualified(chemin)
            ? chemin
            : throw new InvalidOperationException(
                $"Configuration {CleBase} : chemin ABSOLU du fichier SQLite attendu (reçu « {configure} ») ; " +
                "voir appsettings.{environnement}.json (Localhost, Development, Staging, Production) ou la variable Fiches__Base.");
    }
}
