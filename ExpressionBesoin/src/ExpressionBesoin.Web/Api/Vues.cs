using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Web.Api;

// Contrat JSON de l'API (plan §5, DEB-Q43) : projections PURES du Domaine et de l'Application, énumérations par leur nom
// exact (comme le stockage, DEB-Q28), ordre des propriétés = ordre de déclaration. Figé à l'octet par FicheVueTests et
// par tests/contrats/fiche-reference.json du ClientApp (Vitest).

public sealed record PropositionVue(string Valeur, string Justification);

public sealed record RubriqueVue(
    string Code,
    string Libelle,
    string Bloc,
    bool Obligatoire,
    string? Valeur,
    string Origine,
    PropositionVue? Proposition);

public sealed record EnTeteVue(string Demandeur, string Bureau, string Valideur, DateTimeOffset CreeeLe);

public sealed record DecisionVue(string Type, string Auteur, DateTimeOffset Le, string? Commentaire);

/// <summary>
/// Classement de la fiche (lot T3, DEB-Q212) : code de la catégorie, son libellé (le front n'a pas de copie du catalogue),
/// netteté (« à confirmer » au lot T4 quand elle est fausse).
/// </summary>
public sealed record ClassementVue(string Categorie, string Libelle, bool Nette)
{
    public static ClassementVue? De(Classement? classement) =>
        classement is null
            ? null
            : new ClassementVue(Categories.Definition(classement.Categorie).Code, Categories.Definition(classement.Categorie).Libelle, classement.Nette);
}

/// <summary>
/// Faits relevés d'un incident (lot U3, DEB-Q297) : valeur de chaque fait par son code des consignes de relevé
/// (« personne », « service », « tous » ; « oui », « non »), <c>null</c> s'il est inconnu.
/// </summary>
public sealed record FaitsVue(string? Impact, string? Bloque, string? Contournement, string? Securite)
{
    public static FaitsVue De(Faits faits) =>
        new(
            FaitsIncident.Valeur(faits, Fait.Impact),
            FaitsIncident.Valeur(faits, Fait.Bloque),
            FaitsIncident.Valeur(faits, Fait.Contournement),
            FaitsIncident.Valeur(faits, Fait.Securite));
}

/// <summary>
/// Qualification d'un incident (lot U3, DEB-Q297) : priorité calculée par le Domaine (<see cref="Priorites"/>, DEB-Q281),
/// jamais par le front (DEB-Q50) : « P1 » à « P4 », ou « aQualifier » tant qu'un fait nécessaire manque ; faits relevés.
/// <c>null</c> pour une demande.
/// </summary>
public sealed record QualificationVue(string Priorite, FaitsVue Faits)
{
    /// <summary>Valeur du contrat pour une priorité non fixée (DEB-Q297).</summary>
    public const string AQualifier = "aQualifier";

    public static QualificationVue? De(Qualification? qualification) =>
        qualification is null ? null : new QualificationVue(Nom(Priorites.Calculer(qualification.Faits)), FaitsVue.De(qualification.Faits));

    /// <summary>Nom d'une priorité au contrat : son nom (« P1 » à « P4 »), sauf <see cref="AQualifier"/>.</summary>
    public static string Nom(Priorite priorite) => priorite == Domain.Fiches.Priorite.AQualifier ? AQualifier : priorite.ToString();
}

/// <summary>
/// Document joint à l'ouverture (lot PJ2, DEB-Q396) : nom affiché, format (<c>txt</c>, <c>md</c>, <c>docx</c>), octets
/// reçus, caractères comptés ; l'empreinte reste au stockage.
/// </summary>
public sealed record DocumentJointVue(string Nom, string Format, long Octets, int Caracteres)
{
    /// <summary>Documents d'une fiche, dans l'ordre de l'envoi ; <c>null</c> sans envoi.</summary>
    public static ImmutableArray<DocumentJointVue>? De(ListeImmuable<DocumentJoint>? documents) =>
        documents is null
            ? null
            : ImmutableArray.CreateRange(documents.Select(document => new DocumentJointVue(document.Nom, document.Format, document.Octets, document.Caracteres)));
}

/// <summary>
/// Limites des documents joints (<c>GET api/documents/limites</c>, lot PJ2, DEB-Q399) : celles des réglages, rendues au
/// front pour l'affichage et une vérification de confort ; le serveur seul juge (DEB-Q50). Figé à l'octet par
/// <c>tests/contrats/limites-documents-reference.json</c> (xUnit et Vitest).
/// </summary>
public sealed record LimitesDocumentsVue(long OctetsMaxEnvoi, int CaracteresMax, int FichiersMax, OctetsParFormatVue OctetsMaxParFormat)
{
    public static LimitesDocumentsVue De(LimitesDocuments limites) =>
        new(
            limites.OctetsMaxEnvoi,
            limites.CaracteresMax,
            limites.FichiersMax,
            new OctetsParFormatVue(limites.OctetsMaxTxt, limites.OctetsMaxMd, limites.OctetsMaxDocx));
}

/// <summary>Plafond d'un fichier par format (DEB-Q378), clés de la section <c>Documents:OctetsMaxParFormat</c>.</summary>
public sealed record OctetsParFormatVue(long Txt, long Md, long Docx);

/// <summary>Catégorie de la liste fermée (<c>GET api/categories</c>, lot T3, DEB-Q213), dans l'ordre du catalogue.</summary>
public sealed record CategorieVue(string Code, string Libelle)
{
    public static CategorieVue De(DefinitionCategorie definition) => new(definition.Code, definition.Libelle);
}

/// <summary>
/// Fiche affichée : rubriques dans l'ordre du modèle ; <c>Obligatoires</c>, <c>Remplies</c> (obligatoires avec une
/// valeur retenue), <c>Complete</c>, <c>Modifiable</c> et <c>ProchaineRubrique</c> calculés par le Domaine, jamais par
/// le front, selon la grille des rubriques obligatoires et le classement de la fiche (lot T3, DEB-Q212 ; sans classement
/// net, les dix rubriques du catalogue) ; <c>Classement</c>, puis <c>Qualification</c> (lot U3, DEB-Q297), puis
/// <c>Documents</c> (lot PJ2, DEB-Q396 : <c>null</c> sans envoi), puis <c>Version</c> (lot CE1, DEB-Q424), en dernier (le début du contrat est
/// inchangé) : version de l'enregistrement que la page affiche, à renvoyer avec une soumission, une décision ou une reprise ;
/// <c>null</c> hors de la page (cas de sonde).
/// </summary>
public sealed record FicheVue(
    Guid Id,
    string? Numero,
    string Statut,
    EnTeteVue EnTete,
    ImmutableArray<RubriqueVue> Rubriques,
    int Obligatoires,
    int Remplies,
    bool Complete,
    bool Modifiable,
    string? ProchaineRubrique,
    DateTimeOffset? ConfirmeeLe,
    ImmutableArray<DecisionVue> Decisions,
    ClassementVue? Classement,
    QualificationVue? Qualification,
    ImmutableArray<DocumentJointVue>? Documents,
    long? Version)
{
    /// <summary>
    /// Projection selon <paramref name="grille"/> : une seule signature, sans grille ni version par défaut, pour qu'un appel
    /// qui les oublie ne compile pas (DEB-Q212).
    /// </summary>
    public static FicheVue De(FicheBesoin fiche, GrilleObligatoires grille, long? version)
    {
        var obligatoires = Completude.Obligatoires(fiche, grille).Length;
        var manquantes = Completude.Manquantes(fiche, grille).Length;
        return new FicheVue(
            fiche.Id,
            fiche.Numero,
            fiche.Statut.ToString(),
            new EnTeteVue(fiche.EnTete.Demandeur, fiche.EnTete.Bureau, fiche.EnTete.Valideur, fiche.EnTete.CreeeLe),
            [.. Catalogue.Toutes.Select(definition =>
                VueRubrique(definition, fiche.ChampDe(definition.Rubrique), grille.EstObligatoire(fiche.Classement, definition.Rubrique)))],
            obligatoires,
            obligatoires - manquantes,
            manquantes == 0,
            fiche.EstModifiable,
            Dialogue.ProchaineRubrique(fiche, grille) is { } prochaine ? Catalogue.Definition(prochaine).Code : null,
            fiche.ConfirmeeLe,
            [.. fiche.Decisions.Select(decision =>
                new DecisionVue(decision.Type.ToString(), decision.Auteur, decision.Le, decision.Commentaire))],
            ClassementVue.De(fiche.Classement),
            QualificationVue.De(fiche.Qualification),
            DocumentJointVue.De(fiche.Documents),
            version);
    }

    private static RubriqueVue VueRubrique(DefinitionRubrique definition, Champ champ, bool obligatoire) =>
        new(
            definition.Code,
            definition.Libelle,
            definition.Bloc.ToString(),
            obligatoire,
            champ.Valeur,
            champ.Origine.ToString(),
            champ.PropositionEnAttente is { } proposition ? new PropositionVue(proposition.Valeur, proposition.Justification) : null);
}

/// <summary>
/// Échange du dialogue ; <c>DureeMs</c> en dernier (lot Z1, DEB-Q317) : temps de réponse de l'IA pour une réponse de
/// l'application qui suit un échange de l'agent (<see cref="DureesTour.De"/>), <c>null</c> sinon (échange de l'agent,
/// réponse orpheline, écart négatif) ; le début du contrat est inchangé.
/// </summary>
public sealed record EchangeVue(string Auteur, string Texte, DateTimeOffset Le, long? DureeMs)
{
    /// <summary>Projection d'un historique, durées comprises (une seule passe sur les échanges).</summary>
    public static ImmutableArray<EchangeVue> De(IReadOnlyList<Echange> echanges)
    {
        var durees = DureesTour.DesEchanges(echanges);
        return [.. echanges.Select((echange, rang) => new EchangeVue(echange.Auteur.ToString(), echange.Texte, echange.Le, durees[rang]))];
    }
}

/// <summary>
/// Étape du cycle de vie (DEB-Q77) : <c>Etape</c> calculée par le Domaine (<see cref="Transitions.EtapeDe"/>), jamais par
/// le front ; <c>Avant</c> <c>null</c> à la création.
/// </summary>
public sealed record TransitionVue(string Etape, string? Avant, string Apres, string Acteur, DateTimeOffset Le)
{
    public static TransitionVue De(Transition transition) =>
        new(
            Transitions.EtapeDe(transition).ToString(),
            transition.Avant?.ToString(),
            transition.Apres.ToString(),
            transition.Acteur,
            transition.Le);
}

/// <summary>
/// Droits de la personne qui consulte (lot AC2, DEB-Q435) : <c>Modifier</c> décidé par le Domaine
/// (<see cref="Droits"/>), jamais par le front ; <c>CreePar</c>, login du créateur, déjà rendu par la liste,
/// <c>null</c> sans login. Ils dépendent de la personne, non de la fiche : <see cref="FicheVue"/> et les cas de sonde n'en
/// portent rien.
/// </summary>
public sealed record DroitsVue(bool Modifier, string? CreePar)
{
    public static DroitsVue De(FicheBesoin fiche, Personne personne) =>
        new(Droits.PeutModifier(fiche, personne), fiche.EnTete.CreePar);
}

/// <summary>
/// <c>GET api/fiches/{id}</c> : fiche, historique du dialogue (DEB-Q21), cycle de vie, dans l'ordre (DEB-Q77), puis droits
/// de la personne qui consulte (lot AC2), en dernier : le début du contrat est inchangé.
/// </summary>
public sealed record ConsultationVue(FicheVue Fiche, ImmutableArray<EchangeVue> Historique, ImmutableArray<TransitionVue> Cycle, DroitsVue Droits)
{
    public static ConsultationVue De(FicheConsultee consultee, GrilleObligatoires grille, Personne personne) =>
        new(
            FicheVue.De(consultee.Fiche, grille, consultee.Version),
            EchangeVue.De(consultee.Historique),
            [.. consultee.Transitions.Select(transition => TransitionVue.De(transition))],
            DroitsVue.De(consultee.Fiche, personne));
}

public sealed record EcartVue(int Position, string Code, string Motif);

/// <summary>
/// <c>POST api/fiches/{id}/messages</c> : <c>{ message, horsPerimetre, ecartees, fiche, dureeMs }</c> (DEB-Q22, DEB-Q23) ;
/// <c>DureeMs</c> en dernier (lot Z1, DEB-Q317) : celle du tour (<see cref="TourDialogue.DureeMs"/>), égale à celle que
/// l'historique relu rendra pour la même réponse.
/// </summary>
public sealed record TourVue(string Message, bool HorsPerimetre, ImmutableArray<EcartVue> Ecartees, FicheVue Fiche, long? DureeMs)
{
    public static TourVue De(TourDialogue tour, GrilleObligatoires grille) =>
        new(
            tour.Message,
            tour.HorsPerimetre,
            [.. tour.Ecartees.Select(ecart => new EcartVue(ecart.Position, ecart.Code, ecart.Motif.ToString()))],
            FicheVue.De(tour.Fiche, grille, tour.Version),
            tour.DureeMs);
}

/// <summary>
/// Ligne de la liste (<c>GET api/fiches</c>, page Liste au lot F3) ; <c>Classement</c> en dernier (lot X1, DEB-Q274), de
/// la forme de <see cref="ClassementVue"/>, <c>null</c> sans classement : le début du contrat est inchangé. <c>CreePar</c>
/// après lui (lot Y1, DEB-Q306) : login Windows du créateur, <c>null</c> pour une fiche antérieure à Y.
/// <c>TempsCumuleMs</c> après lui (chantier TC, DEB-Q355) : temps cumulé des réponses de l'assistant, entier ≥ 0,
/// <c>null</c> sans aucune durée de tour. <c>Modeles</c> en dernier (lot HY13, DEB-Q453) : modèles d'IA distincts de la
/// fiche, dans l'ordre de leur première réponse ; liste vide, jamais <c>null</c>, si aucun n'est connu.
/// </summary>
public sealed record ResumeVue(
    Guid Id,
    string? Numero,
    string? Intitule,
    string Demandeur,
    string Statut,
    DateTimeOffset CreeeLe,
    DateTimeOffset? ConfirmeeLe,
    ClassementVue? Classement,
    string? CreePar,
    long? TempsCumuleMs,
    ListeImmuable<string> Modeles)
{
    public static ResumeVue De(LigneListe ligne)
    {
        var resume = ligne.Resume;
        return new(
            resume.Id,
            resume.Numero,
            resume.Intitule,
            resume.Demandeur,
            resume.Statut.ToString(),
            resume.CreeeLe,
            resume.ConfirmeeLe,
            ClassementVue.De(resume.Classement),
            resume.CreePar,
            ligne.TempsCumuleMs,
            ligne.Modeles);
    }
}

/// <summary>Nombre de fiches d'un statut (<c>GET api/fiches/statistiques</c>, chantier GR) : nom exact du statut.</summary>
public sealed record CompteStatutVue(string Statut, int Nombre);

/// <summary>
/// Nombre de fiches d'une catégorie (chantier GR, DEB-Q361) : code et libellé du catalogue (le front n'a pas de liste des
/// catégories) ; <c>null</c> et <c>null</c> pour les fiches sans classement.
/// </summary>
public sealed record CompteCategorieVue(string? Categorie, string? Libelle, int Nombre);

/// <summary>
/// Statistiques de la page Liste (<c>GET api/fiches/statistiques</c>, chantier GR, DEB-Q361) : champs toujours présents,
/// dans cet ordre ; les 5 statuts dans l'ordre du cycle, les 7 catégories dans l'ordre du catalogue puis les fiches sans
/// classement, zéros compris ; aucun pourcentage. Figé à l'octet par <c>tests/contrats/statistiques-reference.json</c>
/// (xUnit et Vitest).
/// </summary>
public sealed record StatistiquesVue(
    int Total,
    int Brouillons,
    int Terminees,
    ImmutableArray<CompteStatutVue> ParStatut,
    ImmutableArray<CompteCategorieVue> ParCategorie,
    long? TempsMoyenValideesMs,
    int ValideesMesurees)
{
    public static StatistiquesVue De(StatistiquesFiches statistiques) =>
        new(
            statistiques.Total,
            statistiques.Brouillons,
            statistiques.Terminees,
            [.. Enum.GetValues<Statut>().Select(statut => new CompteStatutVue(statut.ToString(), statistiques.ParStatut[(int)statut]))],
            [
                .. Categories.Toutes.Select(definition =>
                    new CompteCategorieVue(definition.Code, definition.Libelle, statistiques.ParCategorie[(int)definition.Categorie])),
                new CompteCategorieVue(null, null, statistiques.SansCategorie),
            ],
            statistiques.TempsMoyenValideesMs,
            statistiques.ValideesMesurees);
}

/// <summary>Agent du sélecteur de l'en-tête (<c>GET api/agents</c>, DEB-Q6).</summary>
public sealed record AgentVue(string Identifiant, string Nom, string Bureau, string Valideur)
{
    public static AgentVue De(Agent agent) => new(agent.Identifiant, agent.Nom, agent.Bureau, agent.Valideur);
}

/// <summary>Corps d'un refus métier ou d'une panne (DEB-Q42).</summary>
public sealed record ErreurVue(string Code, string Message);

/// <summary>Texte d'une dictée (<c>POST api/dictee</c>, lot S1) ; figé à l'octet par <c>dictee-reference.json</c>.</summary>
public sealed record DicteeVue(string Texte)
{
    public static DicteeVue De(string texte) => new(texte);
}

/// <summary>Issue du ménage (<c>DELETE api/fiches</c>, lot E3) ; figée à l'octet par <c>menage-reference.json</c>.</summary>
public sealed record MenageVue(int Supprimees)
{
    public static MenageVue De(int supprimees) => new(supprimees);
}

/// <summary>
/// Étiquettes d'un cas de sonde (lot E3b, DEB-Q179), vides à l'export : le développeur les remplit à la main (nature
/// attendue de la demande, hors périmètre attendu) avant d'en faire un cas du jeu d'essai étiqueté.
/// </summary>
public sealed record EtiquettesVue(string? Nature, bool? HorsPerimetre);

/// <summary>Réponse de l'agent rangée sous la rubrique alors questionnée (code du <c>Catalogue</c>, ou <c>null</c>).</summary>
public sealed record ReponseAgentVue(string? Rubrique, string Texte);

/// <summary>Un cas de sonde (lot E3b) : fiche validée, demande initiale, réponses par rubrique, dialogue complet.</summary>
public sealed record CasVue(
    string? Numero,
    string DemandeInitiale,
    ImmutableArray<ReponseAgentVue> Reponses,
    ImmutableArray<EchangeVue> Dialogue,
    FicheVue Fiche,
    EtiquettesVue Etiquettes)
{
    public static CasVue De(CasSonde cas, GrilleObligatoires grille) =>
        new(
            cas.Fiche.Numero,
            cas.DemandeInitiale,
            [.. cas.Reponses.Select(reponse => new ReponseAgentVue(reponse.Rubrique, reponse.Texte))],
            EchangeVue.De(cas.Echanges),
            FicheVue.De(cas.Fiche, grille, null),
            new EtiquettesVue(null, null));
}

/// <summary>
/// Fichier des cas de sonde (<c>GET api/fiches/cas</c>, lot E3b, DEB-Q180) : <c>{ version: 1, cas: [...] }</c>, JSON
/// INDENTÉ (lu et étiqueté à la main), mêmes noms et encodeur que l'API ; nom daté du jour à Paris.
/// </summary>
public sealed record ExportCasVue(int Version, ImmutableArray<CasVue> Cas)
{
    private static readonly JsonSerializerOptions Indente = new(ContratJson.Options) { WriteIndented = true };

    public static ExportCasVue De(ImmutableArray<CasSonde> cas, GrilleObligatoires grille) =>
        new(1, [.. cas.Select(un => CasVue.De(un, grille))]);

    public static byte[] Octets(ImmutableArray<CasSonde> cas, GrilleObligatoires grille) =>
        JsonSerializer.SerializeToUtf8Bytes(De(cas, grille), Indente);

    /// <summary><c>cas-sonde-AAAAMMJJ.json</c>, jour de <paramref name="maintenant"/> vu dans <paramref name="fuseau"/>. Pure.</summary>
    public static string NomFichier(DateTimeOffset maintenant, TimeZoneInfo fuseau) =>
        "cas-sonde-" + TimeZoneInfo.ConvertTime(maintenant, fuseau).ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".json";

    /// <summary>
    /// <c>cas-sonde-AAAAMMJJ-HHmmss.json</c> (lot E8, DEB-Q185) : instant de <paramref name="maintenant"/> vu dans
    /// <paramref name="fuseau"/>, à la seconde ; un dépôt par seconde au plus (jamais d'écrasement). Pure.
    /// </summary>
    public static string NomFichierHorodate(DateTimeOffset maintenant, TimeZoneInfo fuseau) =>
        "cas-sonde-" + TimeZoneInfo.ConvertTime(maintenant, fuseau).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".json";
}

/// <summary>
/// Issue du dépôt des cas de sonde (<c>POST api/fiches/cas/depot</c>, lot E8, DEB-Q185) : nombre de cas déposés, nom du
/// fichier écrit dans le dossier du poste.
/// </summary>
public sealed record DepotCasVue(int Cas, string Fichier)
{
    public static DepotCasVue De(int cas, string fichier) => new(cas, fichier);
}

