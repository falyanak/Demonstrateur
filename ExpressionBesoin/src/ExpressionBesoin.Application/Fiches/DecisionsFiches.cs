using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Tour préparé : fiche modifiable, contexte transmis à l'IA, grille des rubriques obligatoires qui l'a calculé
/// (chantier T ; <see cref="GrilleObligatoires.Aucune"/> : mode dégradé).
/// </summary>
internal sealed record TourPrepare(FicheBesoin Fiche, ContexteTour Contexte, GrilleObligatoires Grille);

/// <summary>
/// Tour arrêté par le triage, sans appel de l'IA principale (DEB-Q203, DEB-Q204) : fiche à écrire, message de
/// l'application, indicateur hors périmètre.
/// </summary>
internal sealed record ArretTriage(FicheBesoin Fiche, string Message, bool HorsPerimetre);

/// <summary>
/// Suite d'un tour après le triage : tour à poursuivre (classement posé s'il y a lieu), ou arrêt ;
/// <paramref name="ClassementManquant"/> : le classement a été tenté sans aboutir, le message du tour le dira
/// (<see cref="DecisionsFiches.Signaler"/>, chantier K, DEB-Q232).
/// </summary>
internal sealed record SuiteTriage(TourPrepare Tour, ArretTriage? Arret, bool ClassementManquant = false);

/// <summary>
/// Essai du classifieur pour un tour (chantier K) : <paramref name="Texte"/> = réponse brute, <c>null</c> en panne
/// (exception, délai dépassé : DEB-Q205). Pas d'essai du tout → pas d'instance.
/// </summary>
internal sealed record EssaiClassement(string? Texte);

/// <summary>Issue d'un tour à écrire : fiche fusionnée, échanges à ajouter à l'historique, réponse au client.</summary>
internal sealed record IssueTour(FicheBesoin Fiche, ListeImmuable<Echange> Echanges, TourDialogue Tour);

/// <summary>
/// Décisions des cas d'usage (« décider » de lire → décider → écrire) : fonctions pures, horloge, fuseau et
/// identifiants en paramètre. Les règles métier restent dans le Domaine ; ici, seulement ce qui relie ses fonctions aux
/// données lues (DEB-Q21 à DEB-Q27).
/// </summary>
internal static class DecisionsFiches
{
    public static Resultat<FicheBesoin> Existante(FicheBesoin? fiche, Guid id) =>
        fiche is null
            ? new Refus("fiche.introuvable", $"Aucune fiche d'identifiant {id}.")
            : Resultat.Succes(fiche);

    /// <summary>Rubrique d'un code de route, casse ignorée (DEB-Q27).</summary>
    public static Resultat<Rubrique> TrouverRubrique(string code) =>
        Catalogue.EssayerTrouver(code, out var rubrique)
            ? Resultat.Succes(rubrique)
            : new Refus("rubrique.inconnue", $"Rubrique inconnue : « {code} ».");

    /// <summary>Brouillon vierge, en-tête tiré du référentiel ; date de création = <paramref name="maintenant"/>.</summary>
    public static Resultat<FicheBesoin> CreerBrouillon(Guid id, Agent? agent, string identifiantAgent, DateTimeOffset maintenant) =>
        agent is null
            ? new Refus("agent.inconnu", $"Agent inconnu du référentiel : « {identifiantAgent} ».")
            : Resultat.Succes(Fiche.Creer(id, new EnTete(agent.Nom, agent.Bureau, agent.Valideur, maintenant)));

    public static Resultat<FicheConsultee> Consulter(
        FicheBesoin? fiche,
        ListeImmuable<Echange> historique,
        ListeImmuable<Transition> transitions,
        Guid id) =>
        Existante(fiche, id).Map(trouvee => new FicheConsultee(trouvee, historique, transitions));

    /// <summary>
    /// Avant l'appel de l'IA : message non vide (espaces retirés), fiche existante et modifiable (contrôle du Domaine,
    /// par une fusion sans proposition, pour ne pas dupliquer sa règle ni son refus). L'IA n'est jamais appelée pour
    /// un tour refusé d'avance.
    /// </summary>
    public static Resultat<TourPrepare> PreparerTour(FicheBesoin? fiche, ListeImmuable<Echange> historique, Guid id, string? message) =>
        PreparerTour(fiche, historique, id, message, GrilleObligatoires.Aucune);

    /// <summary>
    /// Comme <see cref="PreparerTour(FicheBesoin?, ListeImmuable{Echange}, Guid, string?)"/>, le contexte calculé selon
    /// <paramref name="grille"/> et le classement de la fiche (chantier T) : obligatoires, manquantes, prochaine rubrique
    /// et rubriques à questionner.
    /// </summary>
    public static Resultat<TourPrepare> PreparerTour(
        FicheBesoin? fiche,
        ListeImmuable<Echange> historique,
        Guid id,
        string? message,
        GrilleObligatoires grille)
    {
        var nettoye = message?.Trim();
        if (string.IsNullOrEmpty(nettoye))
        {
            return new Refus("message.vide", "Le message de l'agent est vide.");
        }

        string texte = nettoye;
        return Existante(fiche, id)
            .Bind(trouvee => Fiche.AppliquerPropositions(trouvee, ListeImmuable<PropositionRubrique>.Vide))
            .Map(modifiable => Preparer(modifiable, texte, historique, grille));
    }

    /// <summary>
    /// Faut-il appeler le classifieur ? Seulement pour une fiche sans classement : au premier message de l'agent
    /// (DEB-Q195, DEB-Q203), puis à chaque tour qui suit un essai manqué (chantier K, DEB-Q232), tant que les essais
    /// signalés dans l'historique (<see cref="EchecsClassement"/>) restent sous <see cref="Triage.EssaisClassement"/>
    /// (DEB-Q235). Jamais après un arrêt du triage (« non », question fixe) ni pour la réponse à la question fixe : aucun
    /// essai n'y a manqué.
    /// </summary>
    public static bool AClasser(TourPrepare tour)
    {
        if (tour.Fiche.Classement is not null)
        {
            return false;
        }

        var echecs = EchecsClassement(tour.Contexte.Historique);
        return echecs == 0 ? PremierMessage(tour.Contexte.Historique) : echecs < Triage.EssaisClassement;
    }

    /// <summary>
    /// Demande soumise au classifieur : la première demande de l'agent, relue dans l'historique (DEB-Q232) ; au premier
    /// message, le message du tour.
    /// </summary>
    public static string DemandeInitiale(TourPrepare tour) =>
        tour.Contexte.Historique.FirstOrDefault(echange => echange.Auteur == AuteurEchange.Agent)?.Texte ?? tour.Contexte.Message;

    /// <summary>
    /// Triage du tour, avant l'IA principale (DEB-Q203, DEB-Q204). Réponse de l'agent à la question fixe (dernier message
    /// de l'application, <see cref="AttendReponse"/>) : « non » → arrêt hors périmètre (<see cref="Dialogue.HorsPerimetre"/>),
    /// toute autre réponse → tour poursuivi. Sinon, sans <paramref name="essai"/> (classifieur non appelé) → tour
    /// poursuivi tel quel. Essai au premier message : « non » → arrêt hors périmètre ; « incertain » → arrêt sur la
    /// question fixe, classement non net posé ; « oui » → classement net posé et contexte recalculé selon la grille.
    /// Essai rattrapé après le premier message (chantier K, DEB-Q234) : jamais d'arrêt, classement de
    /// <see cref="Triage.ClassementRattrape"/>, contexte recalculé. Panne, réponse illisible (DEB-Q236) ou sans classement
    /// possible → tour poursuivi sans classement (mode dégradé, DEB-Q199, DEB-Q205), classement manquant signalé (DEB-Q232).
    /// </summary>
    public static SuiteTriage Trier(TourPrepare tour, EssaiClassement? essai)
    {
        if (AttendReponse(tour.Contexte.Historique))
        {
            return new SuiteTriage(tour, Triage.ReponseNegative(tour.Contexte.Message) ? HorsPerimetre(tour.Fiche) : null);
        }

        if (essai is null)
        {
            return new SuiteTriage(tour, null);
        }

        var lu = essai.Texte is { } texte ? Triage.Lire(texte).Match<ClassementDemande?>(classement => classement, _ => null) : null;
        if (lu is null)
        {
            return Manquant(tour);
        }

        if (!PremierMessage(tour.Contexte.Historique))
        {
            return Poursuivre(tour, Triage.ClassementRattrape(lu));
        }

        return lu.Perimetre switch
        {
            Perimetre.Non => new SuiteTriage(tour, HorsPerimetre(tour.Fiche)),
            Perimetre.Incertain => new SuiteTriage(tour, new ArretTriage(Classer(tour.Fiche, lu), Triage.QuestionPerimetre, false)),
            _ => Poursuivre(tour, Triage.ClassementDe(lu)),
        };
    }

    /// <summary>
    /// Issue d'un tour dont le classement a manqué (DEB-Q232) : <see cref="Triage.ClassementManquant"/> en tête du message
    /// rendu et du message enregistré de l'application ; fiche et échange de l'agent inchangés.
    /// </summary>
    public static IssueTour Signaler(IssueTour issue)
    {
        var message = Triage.AvecClassementManquant(issue.Tour.Message);
        var dernier = issue.Echanges.Count - 1;
        return issue with
        {
            Echanges = issue.Echanges.Remplacer(dernier, issue.Echanges[dernier] with { Texte = message }),
            Tour = issue.Tour with { Message = message },
        };
    }

    /// <summary>
    /// Issue d'un tour arrêté par le triage (DEB-Q203) : fiche de l'arrêt, message de l'application ; deux échanges,
    /// l'agent à <paramref name="debut"/>, l'application à <paramref name="fin"/> ; aucune proposition.
    /// </summary>
    public static IssueTour Arreter(TourPrepare tour, ArretTriage arret, DateTimeOffset debut, DateTimeOffset fin) =>
        new(
            arret.Fiche,
            Echanges(tour.Contexte.Message, arret.Message, debut, fin),
            new TourDialogue(arret.Message, arret.HorsPerimetre, ListeImmuable<PropositionEcartee>.Vide, arret.Fiche));

    /// <summary>
    /// Après l'appel de l'IA : réponse relue (refus → rien à écrire, DEB-Q22) ; hors périmètre → propositions ignorées
    /// (DEB-Q23) ; sinon fusion du Domaine. Le message rendu est COMPOSÉ sur la fiche fusionnée (lot A5, DEB-Q100 à
    /// DEB-Q103, <see cref="Dialogue.Composer"/>) : message de l'IA sans ses questions, puis la question de l'application,
    /// rédigée par l'IA pour la rubrique choisie si elle passe les garde-fous, sinon la question type (lot A7, DEB-Q117).
    /// C'est lui qui est enregistré : l'historique montre à l'IA la question réellement posée. Deux échanges à ajouter :
    /// l'agent à <paramref name="debut"/>, l'IA à <paramref name="fin"/>. Après la fusion, la réponse de l'agent est
    /// proposée pour la rubrique questionnée restée vide (lot A8, DEB-A9, <see cref="Dialogue.ReponseALaQuestion"/>) : la
    /// même question n'est jamais reposée parce que l'IA a rangé la réponse ailleurs. Au premier message, une demande
    /// courte est proposée comme intitulé si l'IA n'en propose pas (lot A8c, DEB-A11, <see cref="Dialogue.IntituleDeLaDemande"/>).
    /// </summary>
    public static Resultat<IssueTour> ConclureTour(TourPrepare tour, string texteIA, DateTimeOffset debut, DateTimeOffset fin) =>
        ReponseIA.Lire(texteIA).Bind(reponse =>
            Fiche.AppliquerPropositions(
                    tour.Fiche,
                    reponse.HorsPerimetre ? ListeImmuable<PropositionRubrique>.Vide : reponse.Propositions)
                .Bind(fusionnee => Fiche.AppliquerPropositions(
                    fusionnee,
                    Dialogue.ReponseALaQuestion(fusionnee, Questionnee(tour.Contexte.Historique), tour.Contexte.Message, reponse.HorsPerimetre)))
                .Bind(completee => Fiche.AppliquerPropositions(
                    completee,
                    Dialogue.IntituleDeLaDemande(completee, PremierMessage(tour.Contexte.Historique), tour.Contexte.Message, reponse.HorsPerimetre)))
                .Map(fiche =>
                {
                    var message = Dialogue.Composer(reponse.Message, reponse.HorsPerimetre, fiche, reponse.Questions, tour.Grille);
                    return new IssueTour(
                        fiche,
                        Echanges(tour.Contexte.Message, message, debut, fin),
                        new TourDialogue(message, reponse.HorsPerimetre, reponse.Ecartees, fiche));
                }));

    /// <summary>
    /// Soumission (DEB-Q17, DEB-Q24) : une fiche déjà numérotée garde son numéro (le dernier numéro n'est pas lu) ; sinon
    /// numéro suivant pour l'année de <paramref name="maintenant"/> vue dans <paramref name="fuseau"/>. L'instant
    /// enregistré reste <paramref name="maintenant"/>.
    /// </summary>
    public static Resultat<FicheBesoin> Soumettre(
        FicheBesoin fiche,
        bool confirme,
        string? dernierNumero,
        DateTimeOffset maintenant,
        TimeZoneInfo fuseau) =>
        Soumettre(fiche, confirme, dernierNumero, maintenant, fuseau, GrilleObligatoires.Aucune);

    /// <summary>Comme la surcharge sans grille, la complétude jugée selon <paramref name="grille"/> (chantier T, DEB-Q194).</summary>
    public static Resultat<FicheBesoin> Soumettre(
        FicheBesoin fiche,
        bool confirme,
        string? dernierNumero,
        DateTimeOffset maintenant,
        TimeZoneInfo fuseau,
        GrilleObligatoires grille)
    {
        var numero = fiche.Numero is null
            ? Numerotation.Suivant(TimeZoneInfo.ConvertTime(maintenant, fuseau).Year, dernierNumero)
            : Resultat<string>.Succes(fiche.Numero);
        return numero.Bind(attribue => Cycle.Soumettre(fiche, confirme, attribue, maintenant, grille));
    }

    /// <summary>Catégorie d'un code de route, casse ignorée (comme les rubriques, DEB-Q27) ; « aucune » ou inconnue → refus.</summary>
    public static Resultat<Categorie> TrouverCategorie(string code) =>
        Categories.EssayerTrouver(code, out var categorie)
            ? Resultat.Succes(categorie)
            : new Refus("categorie.inconnue", $"Catégorie inconnue : « {code} ».");

    /// <summary>Décision simulée : l'auteur est le valideur de l'en-tête, jamais l'agent courant (DEB-Q25).</summary>
    public static Resultat<FicheBesoin> Decider(FicheBesoin fiche, TypeDecision type, string? commentaire, DateTimeOffset maintenant) =>
        Cycle.Decider(fiche, type, fiche.EnTete.Valideur, commentaire, maintenant);

    /// <summary>Le .docx n'est produit que pour une fiche validée (plan §5 : 409 sinon).</summary>
    public static Resultat<FicheBesoin> Documentable(FicheBesoin fiche) =>
        fiche.Statut == Statut.Validee
            ? Resultat.Succes(fiche)
            : new Refus("document.nonValidee", $"Le document n'est produit que pour une fiche validée (statut {fiche.Statut}).");

    /// <summary>Nom du .docx : numéro de la fiche, à défaut son identifiant.</summary>
    public static string NomDocument(FicheBesoin fiche) => (fiche.Numero ?? fiche.Id.ToString("D")) + ".docx";

    /// <summary>État des rubriques transmis à l'IA ; « obligatoire » selon la grille et le classement (chantier T).</summary>
    internal static ListeImmuable<EtatRubrique> EtatRubriques(FicheBesoin fiche, GrilleObligatoires grille) =>
        ListeImmuable<EtatRubrique>.De(Catalogue.Toutes.Select(definition =>
        {
            var champ = fiche.ChampDe(definition.Rubrique);
            return new EtatRubrique(
                definition.Code,
                definition.Libelle,
                grille.EstObligatoire(fiche.Classement, definition.Rubrique),
                champ.Valeur,
                champ.PropositionEnAttente?.Valeur);
        }));

    internal static ListeImmuable<string> Manquantes(FicheBesoin fiche, GrilleObligatoires grille) =>
        ListeImmuable<string>.De(Completude.Manquantes(fiche, grille).Select(rubrique => Catalogue.Definition(rubrique).Code));

    /// <summary>
    /// Rubrique de la dernière question de l'application : lue dans le dernier message de l'IA de l'historique
    /// (<see cref="Dialogue.RubriqueQuestionnee"/>, DEB-Q118) ; <c>null</c> sans message de l'IA ou sans question
    /// reconnue (lot A8).
    /// </summary>
    internal static Rubrique? Questionnee(ListeImmuable<Echange> historique)
    {
        var dernier = historique.LastOrDefault(echange => echange.Auteur == AuteurEchange.IA);
        return dernier is null ? null : Dialogue.RubriqueQuestionnee(dernier.Texte);
    }

    /// <summary>Vrai tant que l'historique ne porte aucun message de l'agent : le message du tour est sa première demande (lot A8c).</summary>
    internal static bool PremierMessage(ListeImmuable<Echange> historique) =>
        !historique.Any(echange => echange.Auteur == AuteurEchange.Agent);

    /// <summary>
    /// Vrai si le dernier message de l'application est la question fixe de l'issue « incertain » : le message du tour y
    /// répond (DEB-Q204). Reconnu dans l'historique, sans état ajouté à la fiche.
    /// </summary>
    internal static bool AttendReponse(ListeImmuable<Echange> historique) =>
        historique.LastOrDefault(echange => echange.Auteur == AuteurEchange.IA) is { } dernier && Triage.EstQuestionPerimetre(dernier.Texte);

    /// <summary>
    /// Essais manqués du classifieur pour la fiche : messages de l'application qui le signalent
    /// (<see cref="Triage.SignaleClassementManquant"/>), relus dans l'historique, sans état ajouté à la fiche (DEB-Q235).
    /// </summary>
    internal static int EchecsClassement(ListeImmuable<Echange> historique) =>
        historique.Count(echange => echange.Auteur == AuteurEchange.IA && Triage.SignaleClassementManquant(echange.Texte));

    internal static string? ProchaineRubrique(FicheBesoin fiche) => ProchaineRubrique(fiche, GrilleObligatoires.Aucune);

    internal static string? ProchaineRubrique(FicheBesoin fiche, GrilleObligatoires grille) =>
        Dialogue.ProchaineRubrique(fiche, grille) is { } rubrique ? Catalogue.Definition(rubrique).Code : null;

    internal static ListeImmuable<string> AQuestionner(FicheBesoin fiche, GrilleObligatoires grille) =>
        ListeImmuable<string>.De(Dialogue.AQuestionner(fiche, grille).Select(rubrique => Catalogue.Definition(rubrique).Code));

    private static TourPrepare Preparer(FicheBesoin fiche, string message, ListeImmuable<Echange> historique, GrilleObligatoires grille) =>
        new(
            fiche,
            new ContexteTour(
                message,
                historique,
                EtatRubriques(fiche, grille),
                Manquantes(fiche, grille),
                ProchaineRubrique(fiche, grille),
                AQuestionner(fiche, grille)),
            grille);

    /// <summary>Fiche classée d'après la réponse du classifieur (<see cref="Triage.ClassementDe"/>, DEB-Q202).</summary>
    private static FicheBesoin Classer(FicheBesoin fiche, ClassementDemande classement) =>
        fiche with { Classement = Triage.ClassementDe(classement) };

    /// <summary>
    /// Tour poursuivi après un essai lu : <paramref name="classement"/> posé et contexte recalculé selon la grille ; sans
    /// classement possible, tour inchangé et classement manquant signalé (DEB-Q232).
    /// </summary>
    private static SuiteTriage Poursuivre(TourPrepare tour, Classement? classement) =>
        classement is null
            ? Manquant(tour)
            : new SuiteTriage(
                Preparer(tour.Fiche with { Classement = classement }, tour.Contexte.Message, tour.Contexte.Historique, tour.Grille),
                null);

    /// <summary>Tour poursuivi tel quel, classement manquant signalé (DEB-Q232).</summary>
    private static SuiteTriage Manquant(TourPrepare tour) => new(tour, null, true);

    /// <summary>Arrêt hors périmètre (« non », DEB-Q203, DEB-Q204) : fiche inchangée, message fixe.</summary>
    private static ArretTriage HorsPerimetre(FicheBesoin fiche) => new(fiche, Dialogue.HorsPerimetre, true);

    /// <summary>Échanges d'un tour : l'agent à <paramref name="debut"/>, l'application à <paramref name="fin"/>.</summary>
    private static ListeImmuable<Echange> Echanges(string messageAgent, string messageIA, DateTimeOffset debut, DateTimeOffset fin) =>
        ListeImmuable<Echange>.Vide
            .Ajouter(new Echange(AuteurEchange.Agent, messageAgent, debut))
            .Ajouter(new Echange(AuteurEchange.IA, messageIA, fin));
}
