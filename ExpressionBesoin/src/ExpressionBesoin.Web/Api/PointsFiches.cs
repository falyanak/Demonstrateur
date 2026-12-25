using System.Security.Claims;
using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Application.Dictee;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.IA;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.AspNetCore.Mvc;

namespace ExpressionBesoin.Web.Api;

/// <summary>Corps de <c>POST api/fiches/{id}/messages</c>.</summary>
public sealed record MessageRequete(string? Message);

/// <summary>Corps de <c>PUT api/fiches/{id}/champs/{rubrique}</c> (valeur vide → rubrique vidée, DEB-Q15).</summary>
public sealed record ChampRequete(string? Valeur);

/// <summary>
/// Corps de <c>POST api/fiches/{id}/soumettre</c> (DEB-Q5). <c>Version</c> (lot CE1, DEB-Q424), ici comme dans
/// <see cref="DecisionRequete"/> et <see cref="RepriseRequete"/> : <c>version</c> de la fiche affichée ; différente de celle du
/// serveur → 409 <c>fiche.modifiee</c> ; absente → 422 <c>version.absente</c> (lot CE2, DEB-Q429).
/// </summary>
public sealed record SoumissionRequete(bool Confirme, long? Version);

/// <summary>Corps de <c>POST api/fiches/{id}/decision</c> (DEB-Q3).</summary>
public sealed record DecisionRequete(string? Decision, string? Commentaire, long? Version);

/// <summary>Corps de <c>POST api/fiches/{id}/reprendre</c> (lot CE1).</summary>
public sealed record RepriseRequete(long? Version);

/// <summary>Corps de <c>PUT api/fiches/{id}/categorie</c> (lot T3, DEB-Q213) : code de la liste fermée.</summary>
public sealed record CategorieRequete(string? Categorie);

/// <summary>
/// Routes des fiches (plan §5) : adaptateur mince, un appel de <see cref="ServiceFiches"/> par route, puis projection
/// (projections de <c>Vues.cs</c>, selon la grille des rubriques obligatoires, lot T3) ; refus → <see cref="StatutHttp.De"/> et corps <c>{ code, message }</c> ; panne d'un port
/// (exception) → 503 <c>panne.technique</c> (DEB-Q22), ou le code de l'échec d'Albert (lot K5, DEB-Q327). L'agent courant arrive par l'en-tête <c>X-Agent</c>, jamais pris
/// pour une autorisation. TOUTES ces routes exigent l'identité Windows (lot AC1, DEB-Q425, qui révise DEB-Q166 et DEB-Q305) :
/// sans elle, 401, rien de lu ni d'écrit ; le login du créateur est consigné (DEB-Q306), jamais journalisé (DEB-Q308).
/// L'exigence est posée une fois, sur le groupe : une route ajoutée en hérite. Toute route qui écrit une fiche existante
/// transmet la personne reconnue : la fiche d'une autre → 403 <c>fiche.autreAuteur</c> (lot AC2, DEB-Q435). Toute route qui
/// appelle Albert limite le débit de cette personne (<see cref="ControleDebit"/>, lot AC3, DEB-Q436).
/// </summary>
public static class PointsFiches
{
    public const string EnTeteAgent = "X-Agent";

    public const string TypeDocx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    /// <summary>Fuseau du nom du fichier des cas de sonde (lot E3b) : celui des numéros et des documents (DEB-Q24).</summary>
    private static readonly TimeZoneInfo FuseauCas = TimeZoneInfo.FindSystemTimeZoneById(CompositionFiches.Fuseau);

    /// <summary>
    /// Fuseau des heures d'une panne (DEB-Q332) : Paris, repli Windows ; introuvable → <c>null</c>, message sans heure.
    /// </summary>
    private static readonly TimeZoneInfo? FuseauAffichage = MessagesPanne.FuseauParis(ChercherFuseau);

    public static IEndpointRouteBuilder MapFiches(this IEndpointRouteBuilder routes)
    {
        var api = routes.MapGroup("/api").AddEndpointFilter(FiltrerPannes).RequireAuthorization();

        api.MapGet("/agents", async (ServiceFiches service, CancellationToken annulation) =>
            Results.Json((await service.ListerAgents(annulation)).Select(AgentVue.De), ContratJson.Options));

        // Liste fermée des catégories (lot T3, DEB-Q213), pour le choix de l'agent (T4) : le front n'en a pas de copie.
        api.MapGet("/categories", () => Results.Json(Categories.Toutes.Select(CategorieVue.De), ContratJson.Options));

        // Dictée (lot S1) : corps = WAV canonique (audio/wav), lu jusqu'à un octet au-delà du maximum pour que la décision
        // pure reconnaisse un envoi trop long ; rien n'est stocké.
        api.MapPost("/dictee", async (HttpRequest requete, ServiceDictee service, CancellationToken annulation) =>
            Repondre(
                await service.Transcrire(
                    await LireCorps(requete.Body, requete.ContentLength, DecisionsDictee.OctetsMax + 1, annulation),
                    annulation),
                DicteeVue.De)).LimiterDebit(UsageDebit.Dictee);

        // Limites des documents joints (lot PJ2, DEB-Q399) : celles des réglages, pour l'affichage ; le serveur seul juge.
        api.MapGet("/documents/limites", (LimitesDocuments limites) => Results.Json(LimitesDocumentsVue.De(limites), ContratJson.Options));

        var fiches = api.MapGroup("/fiches");
        fiches.MapGet("", async (ServiceFiches service, CancellationToken annulation) =>
            Results.Json((await service.Lister(annulation)).Select(ResumeVue.De), ContratJson.Options));
        // Statistiques de la page Liste (chantier GR, DEB-Q361, DEB-Q365) : toutes les fiches, comme la liste.
        fiches.MapGet("/statistiques", async (ServiceFiches service, CancellationToken annulation) =>
            Results.Json(StatistiquesVue.De(await service.Statistiques(annulation)), ContratJson.Options));
        fiches.MapPost("", async ([FromHeader(Name = EnTeteAgent)] string? agent, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            Repondre(await service.CreerBrouillon(agent ?? "", LoginDe(utilisateur), annulation), Projeter(grille), StatusCodes.Status201Created));
        // Ménage des démonstrations (lot E3, DEB-Q148) : toutes les fiches, sur le poste seulement (Demonstration:Menage).
        fiches.MapDelete("", async (ServiceMenage service, CancellationToken annulation) =>
            Repondre(await service.ToutSupprimer(annulation), MenageVue.De));
        // Cas de sonde (lot E3b, DEB-Q179, DEB-Q180) : fiches validées et leur dialogue, en fichier à télécharger, avant
        // le ménage ; même garde que lui. Nom daté du jour à Paris.
        fiches.MapGet("/cas", async (ServiceMenage service, GrilleObligatoires grille, TimeProvider horloge, CancellationToken annulation) =>
            (await service.ExporterCas(annulation)).Match(
                cas => Results.File(ExportCasVue.Octets(cas, grille), "application/json", ExportCasVue.NomFichier(horloge.GetUtcNow(), FuseauCas)),
                Erreur));
        // Dépôt des cas de sonde dans leur dossier du poste (lot E8, DEB-Q185) : même contenu que l'export, fichier horodaté
        // à la seconde à Paris, jamais écrasé (un second dépôt dans la même seconde lève : 503) ; sans dossier configuré
        // (Demonstration:DossierCas), refus cas.depotIndisponible ; ensuite, même garde que le ménage.
        fiches.MapPost("/cas/depot", async (ServiceMenage service, DepotCas depot, GrilleObligatoires grille, TimeProvider horloge, CancellationToken annulation) =>
            !depot.Disponible
                ? Erreur(DepotCas.Indisponible)
                : (await service.ExporterCas(annulation)).Match(
                    cas =>
                    {
                        var fichier = ExportCasVue.NomFichierHorodate(horloge.GetUtcNow(), FuseauCas);
                        depot.Deposer(ExportCasVue.Octets(cas, grille), fichier);
                        return Results.Json(DepotCasVue.De(cas.Length, fichier), ContratJson.Options);
                    },
                    Erreur));
        fiches.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            Repondre(await service.Consulter(id, annulation), consultee => ConsultationVue.De(consultee, grille, PersonneDe(utilisateur))));
        fiches.MapPost("/{id:guid}/messages", async (Guid id, MessageRequete requete, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            Repondre(await service.EnvoyerMessage(id, PersonneDe(utilisateur), requete.Message, annulation), tour => TourVue.De(tour, grille))).LimiterDebit(UsageDebit.Tour);
        // Documents joints à l'ouverture (lot PJ2, DEB-Q391, DEB-Q397, DEB-Q398) : envoi multipart lu sous le plafond de la
        // requête, puis le tour habituel ; même réponse qu'un message. Texte jamais conservé ni journalisé (DEB-Q373).
        fiches.MapPost("/{id:guid}/documents", async (Guid id, HttpRequest requete, ClaimsPrincipal utilisateur, ServiceFiches service, LimitesDocuments limites, GrilleObligatoires grille, CancellationToken annulation) =>
            await (await EnvoiDocuments.Lire(requete, limites, annulation)).Match(
                async fichiers => Repondre(await service.JoindreDocuments(id, PersonneDe(utilisateur), fichiers, annulation), tour => TourVue.De(tour, grille)),
                refus => Task.FromResult(Erreur(refus)))).LimiterDebit(UsageDebit.Tour);
        fiches.MapPut("/{id:guid}/champs/{rubrique}", async (Guid id, string rubrique, ChampRequete requete, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            Repondre(await service.ModifierChamp(id, PersonneDe(utilisateur), rubrique, requete.Valeur, annulation), Projeter(grille)));
        fiches.MapPost("/{id:guid}/propositions/{rubrique}/accepter", async (Guid id, string rubrique, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            Repondre(await service.AccepterProposition(id, PersonneDe(utilisateur), rubrique, annulation), Projeter(grille)));
        fiches.MapPost("/{id:guid}/propositions/{rubrique}/rejeter", async (Guid id, string rubrique, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            Repondre(await service.RejeterProposition(id, PersonneDe(utilisateur), rubrique, annulation), Projeter(grille)));
        // Choix de la catégorie par l'agent (lot T3, DEB-Q196, DEB-Q213) : Brouillon seul ; le classement devient net.
        fiches.MapPut("/{id:guid}/categorie", async (Guid id, CategorieRequete requete, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            Repondre(await service.ChangerCategorie(id, PersonneDe(utilisateur), requete.Categorie ?? "", annulation), Projeter(grille)));
        fiches.MapPost("/{id:guid}/soumettre", async (Guid id, SoumissionRequete requete, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            await Concurrence.Exiger(requete.Version).Match(
                async version => Repondre(await service.Soumettre(id, PersonneDe(utilisateur), requete.Confirme, version, annulation), Projeter(grille)),
                refus => Task.FromResult(Erreur(refus))));
        fiches.MapPost("/{id:guid}/decision", (Guid id, DecisionRequete requete, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            StatutHttp.LireDecision(requete.Decision).Bind(type => Concurrence.Exiger(requete.Version).Map(version => (Type: type, Version: version))).Match(
                async lue => Repondre(await service.Decider(id, PersonneDe(utilisateur), lue.Type, requete.Commentaire, lue.Version, annulation), Projeter(grille)),
                refus => Task.FromResult(Erreur(refus))));
        fiches.MapPost("/{id:guid}/reprendre", async (Guid id, RepriseRequete? requete, ClaimsPrincipal utilisateur, ServiceFiches service, GrilleObligatoires grille, CancellationToken annulation) =>
            await Concurrence.Exiger(requete?.Version).Match(
                async version => Repondre(await service.Reprendre(id, PersonneDe(utilisateur), version, annulation), Projeter(grille)),
                refus => Task.FromResult(Erreur(refus))));
        fiches.MapGet("/{id:guid}/document", async (Guid id, ServiceFiches service, CancellationToken annulation) =>
            (await service.Telecharger(id, annulation)).Match(
                document => Results.File(document.Contenu, TypeDocx, document.NomFichier),
                Erreur));
        return routes;
    }

    /// <summary>
    /// Login de l'utilisateur authentifié (lot Y1b, DEB-Q305) : nom de son identité ; <c>null</c> sans identité ou sans
    /// nom (jamais derrière <c>RequireAuthorization</c>, mais la lecture reste totale). Pure.
    /// </summary>
    internal static string? LoginDe(ClaimsPrincipal utilisateur) => utilisateur.Identity?.Name;

    /// <summary>Personne qui agit (lot AC2, DEB-Q435) : celle de l'identité authentifiée, jamais celle de <c>X-Agent</c>. Pure.</summary>
    internal static Personne PersonneDe(ClaimsPrincipal utilisateur) => Personne.De(LoginDe(utilisateur));

    /// <summary>Fiche écrite → vue, avec la version que la page renverra (lot CE1).</summary>
    private static Func<FicheVersionnee, FicheVue> Projeter(GrilleObligatoires grille) =>
        ecrite => FicheVue.De(ecrite.Fiche, grille, ecrite.Version);

    /// <summary>Succès → projection en JSON ; refus → statut de <see cref="StatutHttp.De"/>.</summary>
    internal static IResult Repondre<T, TVue>(Resultat<T> resultat, Func<T, TVue> projeter, int statut = StatusCodes.Status200OK) =>
        resultat.Match(valeur => Results.Json(projeter(valeur), ContratJson.Options, statusCode: statut), Erreur);

    /// <summary>
    /// Corps d'une requête, <paramref name="plafond"/> octets au plus : tampon à la taille annoncée quand elle est connue
    /// et inférieure au plafond (une seule allocation), sinon au plafond ; la suite éventuelle n'est pas lue.
    /// </summary>
    internal static async Task<byte[]> LireCorps(Stream corps, long? longueur, int plafond, CancellationToken annulation)
    {
        var tampon = new byte[longueur is { } annoncee && annoncee < plafond ? (int)annoncee : plafond];
        var lus = 0;
        while (lus < tampon.Length)
        {
            var nombre = await corps.ReadAsync(tampon.AsMemory(lus), annulation);
            if (nombre == 0)
            {
                break;
            }

            lus += nombre;
        }

        return lus == tampon.Length ? tampon : tampon[..lus];
    }

    internal static IResult Erreur(Refus refus) =>
        Results.Json(new ErreurVue(refus.Code, refus.Message), ContratJson.Options, statusCode: StatutHttp.De(refus.Code));

    /// <summary>
    /// Panne d'un port (base, IA, document) : 503, cause journalisée ; corps <see cref="PanneVue"/> choisi par
    /// <see cref="MessagesPanne.Decrire"/> d'après l'échec d'Albert que porte l'exception (lot K5, DEB-Q327 :
    /// <see cref="LimiteDebit.Classer(Exception)"/>), <c>panne.technique</c> pour toute autre. Sans filtre d'exception :
    /// une requête annulée par le client n'a plus de lecteur, sa réponse est sans effet.
    /// </summary>
    private static async ValueTask<object?> FiltrerPannes(EndpointFilterInvocationContext contexte, EndpointFilterDelegate suivant)
    {
        try
        {
            return await suivant(contexte);
        }
        catch (Exception exception)
        {
            contexte.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                .CreateLogger(typeof(PointsFiches))
                .LogError(exception, "Panne pendant {Methode} {Chemin}.", contexte.HttpContext.Request.Method, contexte.HttpContext.Request.Path);
            return Results.Json(
                MessagesPanne.Decrire(LimiteDebit.Classer(exception), FuseauAffichage),
                ContratJson.Options,
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }

    /// <summary>Fuseau du système par son identifiant ; inconnu → <c>null</c> (jamais une exception au démarrage).</summary>
    internal static TimeZoneInfo? ChercherFuseau(string identifiant)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(identifiant);
        }
        catch (TimeZoneNotFoundException)
        {
            return null;
        }
    }
}
