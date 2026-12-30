using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Tour préparé : fiche modifiable, contexte transmis à l'IA, grille des rubriques obligatoires qui l'a calculé
/// (chantier T ; <see cref="GrilleObligatoires.Aucune"/> : mode dégradé), checklist des faits d'un incident (lot U3 ;
/// <c>null</c> : chantier U inactif, ni nature posée ni fait demandé).
/// </summary>
internal sealed record TourPrepare(FicheBesoin Fiche, ContexteTour Contexte, GrilleObligatoires Grille, ChecklistIncident? Checklist = null);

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

/// <summary>
/// Tour déroulé (lot CE1) : tout ce que ses EFFETS ont rendu (triage, texte brut de l'IA, <c>""</c> pour un tour arrêté,
/// instants, modèle qui a servi : <see cref="DecisionsFiches.ModeleDuTour"/>), avant la conclusion pure
/// <see cref="DecisionsFiches.Conclure"/>. C'est lui qui se rejoue sur une fiche relue après un conflit
/// (<see cref="DecisionsFiches.Rejouer"/>), sans rappeler l'IA.
/// </summary>
internal sealed record TourDeroule(SuiteTriage Suite, string TexteIA, DateTimeOffset Debut, DateTimeOffset Fin, string? Modele);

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

    /// <summary>
    /// Brouillon vierge, en-tête tiré du référentiel ; date de création = <paramref name="maintenant"/> ; login du créateur
    /// (chantier Y, DEB-Q306) = <paramref name="login"/> lu par <see cref="Fiche.LoginCreateur"/>, sans lien avec l'agent
    /// fictif choisi.
    /// </summary>
    public static Resultat<FicheBesoin> CreerBrouillon(Guid id, Agent? agent, string identifiantAgent, string? login, DateTimeOffset maintenant) =>
        agent is null
            ? new Refus("agent.inconnu", $"Agent inconnu du référentiel : « {identifiantAgent} ».")
            : Resultat.Succes(Fiche.Creer(
                id,
                new EnTete(agent.Nom, agent.Bureau, agent.Valideur, maintenant) { CreePar = Fiche.LoginCreateur(login) }));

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
        GrilleObligatoires grille) =>
        PreparerTour(fiche, historique, id, message, grille, null);

    /// <summary>
    /// Comme <see cref="PreparerTour(FicheBesoin?, ListeImmuable{Echange}, Guid, string?, GrilleObligatoires)"/>, avec la
    /// checklist des faits d'un incident (lot U3) : pour une fiche qualifiée, le contexte porte le fait questionné et le
    /// fait à demander (<see cref="ContexteTour.Incident"/>).
    /// </summary>
    public static Resultat<TourPrepare> PreparerTour(
        FicheBesoin? fiche,
        ListeImmuable<Echange> historique,
        Guid id,
        string? message,
        GrilleObligatoires grille,
        ChecklistIncident? checklist)
    {
        var nettoye = message?.Trim();
        if (string.IsNullOrEmpty(nettoye))
        {
            return new Refus("message.vide", "Le message de l'agent est vide.");
        }

        string texte = nettoye;
        return Existante(fiche, id)
            .Bind(trouvee => Fiche.AppliquerPropositions(trouvee, ListeImmuable<PropositionRubrique>.Vide))
            .Map(modifiable => Preparer(modifiable, texte, historique, grille, checklist, null));
    }

    /// <summary>
    /// Avant toute lecture d'un envoi de documents (chantier PJ, DEB-Q374, DEB-Q397) : fiche existante, modifiable (même
    /// contrôle du Domaine que <see cref="PreparerTour(FicheBesoin?, ListeImmuable{Echange}, Guid, string?, GrilleObligatoires, ChecklistIncident?)"/>),
    /// sans aucun échange (<see cref="DecisionsDocuments.FicheDialoguee"/>). Un envoi refusé ici n'est jamais extrait.
    /// </summary>
    public static Resultat<FicheBesoin> Recevable(FicheBesoin? fiche, ListeImmuable<Echange> historique, Guid id) =>
        Existante(fiche, id)
            .Bind(trouvee => Fiche.AppliquerPropositions(trouvee, ListeImmuable<PropositionRubrique>.Vide))
            .Bind(modifiable => historique.Count == 0 ? Resultat.Succes(modifiable) : Resultat<FicheBesoin>.Echec(DecisionsDocuments.FicheDialoguee()));

    /// <summary>
    /// Tour d'un envoi de documents (DEB-Q391) : préparé comme un premier message dont le message enregistré est la
    /// mention de l'envoi (<see cref="DecisionsDocuments.Mention"/>, DEB-Q395), les textes lus par l'IA à ce tour seulement
    /// (<see cref="ContexteTour.Documents"/>, DEB-Q370). <paramref name="fiche"/> : la fiche jugée
    /// <see cref="Recevable"/>.
    /// </summary>
    public static TourPrepare PreparerDocuments(
        FicheBesoin fiche,
        EnvoiLu envoi,
        GrilleObligatoires grille,
        ChecklistIncident? checklist) =>
        Preparer(fiche, DecisionsDocuments.Mention(envoi), ListeImmuable<Echange>.Vide, grille, checklist, envoi.Documents);

    /// <summary>
    /// Issue d'un tour de documents à écrire (DEB-Q373, DEB-Q396) : métadonnées de l'envoi posées sur la fiche écrite et
    /// sur celle du tour rendu, quelle que soit l'issue (lecture, arrêt hors périmètre).
    /// </summary>
    public static IssueTour Joindre(IssueTour issue, EnvoiLu envoi)
    {
        var fiche = issue.Fiche with { Documents = DecisionsDocuments.Metadonnees(envoi) };
        return issue with { Fiche = fiche, Tour = issue.Tour with { Fiche = fiche } };
    }

    /// <summary>
    /// Faut-il appeler le classifieur ? Seulement pour une fiche sans classement : au premier message de l'agent
    /// (DEB-Q195, DEB-Q203), puis à chaque tour qui suit un essai manqué (chantier K, DEB-Q232), tant que les essais
    /// signalés dans l'historique (<see cref="EchecsClassement"/>) restent sous <see cref="Triage.EssaisClassement"/>
    /// (DEB-Q235). Après un refus hors périmètre (lot HY18, DEB-Q459), l'agent peut présenter une autre demande : elle est
    /// classée à son tour, sauf message <see cref="Dialogue.Inexploitable"/> (« je ne sais pas », « résumé ») ; refus et essais
    /// manqués partagent la même limite. Jamais pour la réponse à la question fixe : la fiche est déjà classée.
    /// </summary>
    public static bool AClasser(TourPrepare tour)
    {
        if (tour.Fiche.Classement is not null)
        {
            return false;
        }

        var echecs = EchecsClassement(tour.Contexte.Historique);
        var refus = RefusDuTriage(tour.Contexte.Historique);
        if (refus > 0)
        {
            return refus + echecs < Triage.EssaisClassement && !Dialogue.Inexploitable(tour.Contexte.Message);
        }

        return echecs == 0 ? PremierMessage(tour.Contexte.Historique) : echecs < Triage.EssaisClassement;
    }

    /// <summary>
    /// Demande soumise au classifieur : la première demande de l'agent, relue dans l'historique (DEB-Q232) ; au premier
    /// message, le message du tour. Tour de documents : leurs textes encadrés (DEB-Q409). La mention d'un envoi n'est pas une
    /// demande (DEB-Q394) : un nouvel essai après un classement manqué porte sur le premier message de l'agent qui n'en est
    /// pas une, à défaut sur le message du tour. Après un refus hors périmètre (lot HY18), la demande refusée est oubliée :
    /// premier message exploitable qui la suit (<see cref="DepuisLeRefus"/>).
    /// </summary>
    public static string DemandeInitiale(TourPrepare tour) =>
        tour.Contexte.Documents is { } documents
            ? DecisionsDocuments.TexteClassement(documents)
            : DepuisLeRefus(tour.Contexte.Historique)
                .FirstOrDefault(echange => echange.Auteur == AuteurEchange.Agent && !DecisionsDocuments.EstMention(echange.Texte))?.Texte
              ?? tour.Contexte.Message;

    /// <summary>
    /// Échanges où chercher la demande à classer : tout l'historique sans refus du triage ; sinon ceux qui suivent le dernier
    /// refus ou la dernière réponse fixe (elle clôt un message que l'application n'a pas lu, DEB-Q343), sans les messages
    /// <see cref="Dialogue.Inexploitable"/> (lot HY18). Pure.
    /// </summary>
    private static IEnumerable<Echange> DepuisLeRefus(ListeImmuable<Echange> historique)
    {
        if (RefusDuTriage(historique) == 0)
        {
            return historique;
        }

        var rang = historique.Count - 1;
        while (!EstRefusDuTriage(historique[rang]) && !EstReponseFixe(historique[rang]))
        {
            rang--;
        }

        return historique.Skip(rang + 1).Where(echange => !Dialogue.Inexploitable(echange.Texte));
    }

    /// <summary>
    /// Triage du tour, avant l'IA principale (DEB-Q203, DEB-Q204). Réponse de l'agent à la question fixe (dernier message
    /// de l'application, <see cref="AttendReponse"/>) : « non » → arrêt hors périmètre (<see cref="Dialogue.HorsPerimetre"/>),
    /// toute autre réponse → tour poursuivi. Sinon, sans <paramref name="essai"/> (classifieur non appelé) → tour
    /// poursuivi tel quel. Essai au premier message : « non » → arrêt hors périmètre ; « incertain » → arrêt sur la
    /// question fixe, classement non net posé (tour de documents : poursuivi, classement non net posé, DEB-Q393) ; « oui »
    /// → classement net posé et contexte recalculé selon la grille.
    /// Demande présentée juste après un refus (<see cref="OuvreUneDemande"/>, lot HY18) : jugée comme un premier message.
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

        if (!OuvreUneDemande(tour.Contexte.Historique))
        {
            return Poursuivre(tour, Triage.ClassementRattrape(lu), lu);
        }

        return lu.Perimetre switch
        {
            Perimetre.Non => new SuiteTriage(tour, HorsPerimetre(tour.Fiche)),
            // Documents (DEB-Q393) : jamais d'arrêt sur la question fixe, le texte ne serait plus jamais relu ; lecture
            // faite, classement non net posé (catégorie à confirmer par l'agent).
            Perimetre.Incertain when tour.Contexte.Documents is null =>
                new SuiteTriage(tour, new ArretTriage(Classer(tour, lu), Triage.QuestionPerimetre, false)),
            _ => Poursuivre(tour, Triage.ClassementDe(lu), lu),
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
    public static IssueTour Arreter(TourPrepare tour, ArretTriage arret, DateTimeOffset debut, DateTimeOffset fin)
    {
        var echanges = Echanges(tour.Contexte.Message, arret.Message, debut, fin);
        return new(
            arret.Fiche,
            echanges,
            new TourDialogue(arret.Message, arret.HorsPerimetre, ListeImmuable<PropositionEcartee>.Vide, arret.Fiche, DureeDuTour(echanges)));
    }

    /// <summary>
    /// Après l'appel de l'IA : réponse relue (refus → rien à écrire, DEB-Q22) ; hors périmètre → propositions ignorées
    /// (DEB-Q23) ; sinon fusion du Domaine. Le message rendu est COMPOSÉ sur la fiche fusionnée (lot A5, DEB-Q100 à
    /// DEB-Q103, <see cref="Dialogue.Composer"/>) : message de l'IA sans ses questions, puis la question de l'application,
    /// rédigée par l'IA pour la rubrique choisie si elle passe les garde-fous, sinon la question type (lot A7, DEB-Q117).
    /// C'est lui qui est enregistré : l'historique montre à l'IA la question réellement posée. Deux échanges à ajouter :
    /// l'agent à <paramref name="debut"/>, l'IA à <paramref name="fin"/>. Après la fusion, la réponse de l'agent est
    /// proposée pour la rubrique questionnée restée vide (lot A8, DEB-A9, <see cref="Dialogue.ReponseALaQuestion"/>) : la
    /// même question n'est jamais reposée parce que l'IA a rangé la réponse ailleurs. Au premier message, une demande
    /// courte est proposée comme intitulé si l'IA n'en propose pas (lot A8c, DEB-A11, <see cref="Dialogue.IntituleDeLaDemande"/>) ;
    /// jamais la mention d'un envoi de documents (DEB-Q391). Résumé demandé mais oublié par l'IA (lots HY11,
    /// HY14) : composé des rubriques retenues et proposées (<see cref="Dialogue.ResumeDesRubriques"/>). Résumé
    /// demandé (lot HY15) : réponse relue par <see cref="ReponseIA.LireResume"/>. Une non-réponse de l'agent n'est jamais
    /// proposée, même par l'IA ; la rubrique questionnée est passée (lot HY17, <see cref="Dialogue.Passer"/>).
    /// </summary>
    public static Resultat<IssueTour> ConclureTour(TourPrepare tour, string texteIA, DateTimeOffset debut, DateTimeOffset fin)
    {
        var questionnee = Questionnee(tour.Contexte.Historique);
        // Résumé composé seulement s'il était déjà la suite AVANT ce message : la réponse qui complète la dernière rubrique passée
        // n'est pas une demande de résumé (lot HY17b, DEB-A52).
        var resumeAttendu = Dialogue.ProchaineRubrique(tour.Fiche, tour.Grille) == Rubrique.Resume ? questionnee : null;
        return (tour.Contexte.ResumeDemande ? ReponseIA.LireResume(texteIA) : ReponseIA.Lire(texteIA)).Bind(reponse =>
            Fiche.AppliquerPropositions(
                    tour.Fiche,
                    reponse.HorsPerimetre ? ListeImmuable<PropositionRubrique>.Vide : Dialogue.Exploitables(reponse.Propositions))
                .Bind(fusionnee => Fiche.AppliquerPropositions(
                    fusionnee,
                    Dialogue.ReponseALaQuestion(fusionnee, questionnee, tour.Contexte.Message, reponse.HorsPerimetre)))
                .Map(completee => Dialogue.Passer(completee, questionnee, tour.Contexte.Message, reponse.HorsPerimetre))
                .Bind(completee => Fiche.AppliquerPropositions(
                    completee,
                    Dialogue.IntituleDeLaDemande(completee, DemandeDeLAgent(tour), tour.Contexte.Message, reponse.HorsPerimetre)))
                .Bind(intitulee => Fiche.AppliquerPropositions(
                    intitulee,
                    Dialogue.ResumeDesRubriques(intitulee, resumeAttendu, reponse.HorsPerimetre, tour.Grille)))
                .Map(fiche =>
                {
                    var (message, finale) = Composer(tour, reponse, fiche);
                    var echanges = Echanges(tour.Contexte.Message, message, debut, fin);
                    return new IssueTour(
                        finale,
                        echanges,
                        new TourDialogue(message, reponse.HorsPerimetre, reponse.Ecartees, finale, DureeDuTour(echanges)));
                }));
    }

    /// <summary>
    /// Issue d'un tour déroulé (lot CE1) : conclusion sur la réponse de l'IA (<see cref="ConclureTour"/>) ou arrêt du triage
    /// (<see cref="Arreter"/>), classement manquant signalé (<see cref="Signaler"/>), modèle posé (<see cref="Attribuer"/>).
    /// </summary>
    public static Resultat<IssueTour> Conclure(TourDeroule deroule)
    {
        var (tour, arret, manquant) = deroule.Suite;
        var conclusion = arret is null
            ? ConclureTour(tour, deroule.TexteIA, deroule.Debut, deroule.Fin)
            : Resultat.Succes(Arreter(tour, arret, deroule.Debut, deroule.Fin));
        return (manquant ? conclusion.Map(issue => Signaler(issue)) : conclusion).Map(issue => Attribuer(issue, deroule.Modele));
    }

    /// <summary>
    /// Modèle à enregistrer pour un tour (lot HY13, DEB-Q453) : <paramref name="modele"/> si l'IA a contribué à la réponse, par
    /// l'assistant (tour non arrêté) ou par un classifieur qui a répondu (arrêt « hors périmètre » ou question fixe) ;
    /// <c>null</c> pour une réponse décidée sans elle (disjoncteur, réponse à la question fixe).
    /// </summary>
    public static string? ModeleDuTour(SuiteTriage suite, EssaiClassement? essai, string? modele) =>
        suite.Arret is null || essai is { Texte: not null } ? modele : null;

    /// <summary>Modèle posé sur la réponse de l'application, dernier échange du tour ; l'échange de l'agent n'en porte jamais.</summary>
    public static IssueTour Attribuer(IssueTour issue, string? modele)
    {
        var dernier = issue.Echanges.Count - 1;
        return issue with { Echanges = issue.Echanges.Remplacer(dernier, issue.Echanges[dernier] with { Modele = modele }) };
    }

    /// <summary>
    /// Tour déroulé reporté sur la fiche relue après un conflit (lot CE1, DEB-Q424) : <paramref name="avant"/> est la fiche
    /// lue au départ, <paramref name="courante"/> et <paramref name="historique"/> ceux d'après l'autre écriture. Les saisies
    /// faites pendant le tour sont gardées ; le classement et la qualification posés par le tour sont fusionnés
    /// (<see cref="Concurrence.Fusionner"/>). Refus si la fiche n'existe plus, n'est plus modifiable, ou si le dialogue a
    /// avancé : la réponse de l'IA ne répond plus à ce qui est affiché.
    /// </summary>
    public static Resultat<TourDeroule> Rejouer(
        TourDeroule deroule,
        FicheBesoin avant,
        FicheBesoin? courante,
        Guid id,
        ListeImmuable<Echange> historique) =>
        Existante(courante, id).Bind(relue =>
            relue.EstModifiable && historique.Equals(deroule.Suite.Tour.Contexte.Historique)
                ? Resultat.Succes(Reporter(deroule, avant, relue))
                : Resultat<TourDeroule>.Echec(Concurrence.FicheModifiee));

    private static TourDeroule Reporter(TourDeroule deroule, FicheBesoin avant, FicheBesoin courante)
    {
        var (tour, arret, _) = deroule.Suite;
        return deroule with
        {
            Suite = deroule.Suite with
            {
                Tour = tour with { Fiche = Reporter(tour.Fiche, avant, courante) },
                Arret = arret is null ? null : arret with { Fiche = Reporter(arret.Fiche, avant, courante) },
            },
        };
    }

    /// <summary>Fiche relue, avec ce que le triage du tour a posé : lui seul touche la fiche avant la conclusion.</summary>
    private static FicheBesoin Reporter(FicheBesoin tour, FicheBesoin avant, FicheBesoin courante) =>
        courante with
        {
            Classement = Concurrence.Fusionner(avant.Classement, tour.Classement, courante.Classement),
            Qualification = Concurrence.Fusionner(avant.Qualification, tour.Qualification, courante.Qualification),
        };

    /// <summary>
    /// Message composé et fiche finale d'un tour (lot U3). Sans checklist : <see cref="Dialogue.Composer(string, bool, FicheBesoin, ListeImmuable{QuestionCandidate}, GrilleObligatoires)"/>,
    /// fiche inchangée (comportement d'avant U). Avec : faits relevés par l'IA fusionnés (DEB-Q285, DEB-Q291 ; ignorés hors
    /// périmètre, comme les propositions, DEB-Q23), puis <see cref="Incidents.Composer"/> avec le fait annoncé au tour
    /// (celui du contexte, calculé sur la fiche d'avant l'appel) et la question rédigée par l'IA (DEB-Q295). Une demande
    /// passe par le même chemin et rend le même message que sans checklist. Avant la fusion, le relevé passe le garde-fou
    /// d'incertitude (lots U6 et U6b, DEB-Q323, <see cref="Incidents.Garder"/>) : les faits que l'agent a dit ignorer, dans
    /// tout le dialogue et au tour courant (<see cref="Paires"/>, <see cref="Incidents.FaitsIgnores"/>), restent inconnus.
    /// </summary>
    internal static (string Message, FicheBesoin Fiche) Composer(TourPrepare tour, ReponseIA reponse, FicheBesoin fiche)
    {
        if (tour.Checklist is not { } checklist)
        {
            return (Dialogue.Composer(reponse.Message, reponse.HorsPerimetre, fiche, reponse.Questions, tour.Grille), fiche);
        }

        var ignores = Incidents.FaitsIgnores(Paires(tour.Contexte.Historique, tour.Contexte.Message), checklist);
        var releves = Incidents.Garder(reponse.Faits, ignores);
        var relevee = reponse.HorsPerimetre ? fiche : Incidents.AvecReleves(fiche, releves);
        return Incidents.Composer(
            reponse.Message,
            reponse.HorsPerimetre,
            relevee,
            reponse.Questions,
            tour.Grille,
            checklist,
            Incidents.ProchainFait(tour.Fiche.Qualification),
            reponse.QuestionFait);
    }

    /// <summary>
    /// Paires question → réponse du dialogue (lot U6b) : chaque message de l'agent avec le dernier message de l'application
    /// qui le précède, puis le message du tour (<paramref name="message"/>) avec le dernier message de l'application de
    /// l'historique. Un message de l'agent sans message de l'application avant lui (la demande initiale) n'a pas de paire.
    /// </summary>
    internal static IEnumerable<(string Question, string Reponse)> Paires(ListeImmuable<Echange> historique, string message)
    {
        string? question = null;
        foreach (var echange in historique)
        {
            if (echange.Auteur == AuteurEchange.IA)
            {
                question = echange.Texte;
            }
            else if (question is not null)
            {
                yield return (question, echange.Texte);
            }
        }

        if (question is not null)
        {
            yield return (question, message);
        }
    }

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

    /// <summary>
    /// Le message du tour est-il une première demande écrite par l'agent (lot A8c) ? Faux pour un tour de documents : son
    /// message est la mention de l'envoi (DEB-Q391).
    /// </summary>
    internal static bool DemandeDeLAgent(TourPrepare tour) => tour.Contexte.Documents is null && PremierMessage(tour.Contexte.Historique);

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
    /// Disjoncteur des tours hors périmètre répétés (chantier HP, DEB-Q343, seuil <see cref="ToursHorsPerimetre.Seuil"/>,
    /// DEB-Q350), lu AVANT tout appel (classifieur compris) : réponse fixe (<see cref="ToursHorsPerimetre.ReponseFixe"/>),
    /// fiche inchangée, tour hors périmètre ; <c>null</c> : tour ordinaire. Historique relu sans état ajouté
    /// (<see cref="NotesDuPlusRecent"/>).
    /// </summary>
    internal static SuiteTriage? Disjoncter(TourPrepare tour) =>
        ToursHorsPerimetre.Disjoncter(NotesDuPlusRecent(tour.Contexte.Historique), ToursHorsPerimetre.Seuil)
            ? new SuiteTriage(tour, new ArretTriage(tour.Fiche, ToursHorsPerimetre.ReponseFixe, true))
            : null;

    /// <summary>
    /// Notes des messages de l'application (<see cref="ToursHorsPerimetre.Noter"/>), du plus récent au plus ancien, lues à
    /// la demande : le disjoncteur n'en lit que ce qu'il lui faut.
    /// </summary>
    internal static IEnumerable<NoteTour> NotesDuPlusRecent(ListeImmuable<Echange> historique)
    {
        for (var rang = historique.Count - 1; rang >= 0; rang--)
        {
            if (historique[rang].Auteur == AuteurEchange.IA)
            {
                yield return ToursHorsPerimetre.Noter(historique[rang].Texte);
            }
        }
    }

    /// <summary>
    /// Essais manqués du classifieur pour la fiche : messages de l'application qui le signalent
    /// (<see cref="Triage.SignaleClassementManquant"/>), relus dans l'historique, sans état ajouté à la fiche (DEB-Q235).
    /// </summary>
    internal static int EchecsClassement(ListeImmuable<Echange> historique) =>
        historique.Count(echange => echange.Auteur == AuteurEchange.IA && Triage.SignaleClassementManquant(echange.Texte));

    /// <summary>Demandes refusées par le triage (lot HY18), relues dans l'historique comme les essais manqués.</summary>
    internal static int RefusDuTriage(ListeImmuable<Echange> historique) => historique.Count(EstRefusDuTriage);

    /// <summary>Message fixe du triage SEUL : hors périmètre jugé par l'IA principale, la marque est suivie de son texte.</summary>
    private static bool EstRefusDuTriage(Echange echange) =>
        echange.Auteur == AuteurEchange.IA && string.Equals(echange.Texte, Dialogue.HorsPerimetre, StringComparison.Ordinal);

    private static bool EstReponseFixe(Echange echange) =>
        echange.Auteur == AuteurEchange.IA && ToursHorsPerimetre.Noter(echange.Texte) == NoteTour.ReponseFixe;

    /// <summary>
    /// Le message du tour ouvre-t-il une demande, que le triage peut arrêter ? Premier message, ou message qui suit immédiatement
    /// un tour hors périmètre ou la réponse fixe, après un refus du triage (lot HY18) : aucun dialogue utile n'est alors
    /// interrompu. Plus tard, jamais d'arrêt (DEB-Q234).
    /// </summary>
    internal static bool OuvreUneDemande(ListeImmuable<Echange> historique) =>
        PremierMessage(historique)
        || (RefusDuTriage(historique) > 0 && NotesDuPlusRecent(historique).First() != NoteTour.Autre);

    internal static string? ProchaineRubrique(FicheBesoin fiche) => ProchaineRubrique(fiche, GrilleObligatoires.Aucune);

    internal static string? ProchaineRubrique(FicheBesoin fiche, GrilleObligatoires grille) =>
        Dialogue.ProchaineRubrique(fiche, grille) is { } rubrique ? Catalogue.Definition(rubrique).Code : null;

    internal static ListeImmuable<string> AQuestionner(FicheBesoin fiche, GrilleObligatoires grille) =>
        ListeImmuable<string>.De(Dialogue.AQuestionner(fiche, grille).Select(rubrique => Catalogue.Definition(rubrique).Code));

    /// <summary>
    /// Tour qui ne demande que le résumé (lot HY15, DEB-Q457) : la dernière relance portait sur lui, il est encore la seule
    /// rubrique à remplir, et le message est ce mot (<see cref="Dialogue.DemandeLeResume"/>). Jamais au premier message ni pour
    /// un envoi de documents, qui n'ont pas de relance avant eux.
    /// </summary>
    internal static bool DemandeDeResume(FicheBesoin fiche, string message, ListeImmuable<Echange> historique, GrilleObligatoires grille) =>
        Questionnee(historique) == Rubrique.Resume
        && Dialogue.ProchaineRubrique(fiche, grille) == Rubrique.Resume
        && Dialogue.DemandeLeResume(message);

    private static TourPrepare Preparer(
        FicheBesoin fiche,
        string message,
        ListeImmuable<Echange> historique,
        GrilleObligatoires grille,
        ChecklistIncident? checklist,
        ListeImmuable<DocumentExtrait>? documents) =>
        new(
            fiche,
            new ContexteTour(
                message,
                historique,
                EtatRubriques(fiche, grille),
                Manquantes(fiche, grille),
                ProchaineRubrique(fiche, grille),
                AQuestionner(fiche, grille))
            {
                Incident = ContexteIncidentDe(fiche, historique, checklist),
                Documents = documents,
                ResumeDemande = DemandeDeResume(fiche, message, historique, grille),
            },
            grille,
            checklist);

    /// <summary>
    /// Partie incident du contexte (lot U3) : <c>null</c> sans checklist ou pour une demande ; sinon le fait questionné,
    /// lu dans le dernier message de l'application (<see cref="Incidents.FaitQuestionne"/>), et le fait à demander
    /// (<see cref="Incidents.ProchainFait"/>), par leur code, libellé et question type de la checklist.
    /// </summary>
    internal static ContexteIncident? ContexteIncidentDe(FicheBesoin fiche, ListeImmuable<Echange> historique, ChecklistIncident? checklist)
    {
        if (checklist is null || fiche.Qualification is null)
        {
            return null;
        }

        var dernier = historique.LastOrDefault(echange => echange.Auteur == AuteurEchange.IA);
        Fait? questionne = dernier is null ? null : Incidents.FaitQuestionne(dernier.Texte, checklist);
        var prochain = Incidents.ProchainFait(fiche.Qualification);
        return new ContexteIncident(
            questionne is { } fait ? FaitsIncident.Definition(fait).Code : null,
            prochain is { } suivant
                ? new FaitAQuestionner(FaitsIncident.Definition(suivant).Code, checklist.Libelle(suivant), checklist.QuestionType(suivant))
                : null);
    }

    /// <summary>
    /// Fiche classée d'après la réponse du classifieur (<see cref="Triage.ClassementDe"/>, DEB-Q202), qualifiée s'il y a
    /// lieu (<see cref="Qualifier"/>).
    /// </summary>
    private static FicheBesoin Classer(TourPrepare tour, ClassementDemande classement) =>
        tour.Fiche with { Classement = Triage.ClassementDe(classement), Qualification = Qualifier(tour, classement) };

    /// <summary>
    /// Qualification posée avec le classement (lot U3, DEB-Q280) : <see cref="Incidents.QualificationInitiale"/> quand la
    /// checklist est présente ; sans elle, celle de la fiche, inchangée (chantier U inactif).
    /// </summary>
    private static Qualification? Qualifier(TourPrepare tour, ClassementDemande classement) =>
        tour.Checklist is null ? tour.Fiche.Qualification : Incidents.QualificationInitiale(classement);

    /// <summary>
    /// Tour poursuivi après un essai lu : <paramref name="classement"/> posé, qualification posée s'il y a lieu
    /// (<see cref="Qualifier"/>, d'après <paramref name="lu"/>) et contexte recalculé selon la grille ; sans classement
    /// possible, tour inchangé, aucune qualification, et classement manquant signalé (DEB-Q232).
    /// </summary>
    private static SuiteTriage Poursuivre(TourPrepare tour, Classement? classement, ClassementDemande lu) =>
        classement is null
            ? Manquant(tour)
            : new SuiteTriage(
                Preparer(
                    tour.Fiche with { Classement = classement, Qualification = Qualifier(tour, lu) },
                    tour.Contexte.Message,
                    tour.Contexte.Historique,
                    tour.Grille,
                    tour.Checklist,
                    tour.Contexte.Documents),
                null);

    /// <summary>Tour poursuivi tel quel, classement manquant signalé (DEB-Q232).</summary>
    private static SuiteTriage Manquant(TourPrepare tour) => new(tour, null, true);

    /// <summary>Arrêt hors périmètre (« non », DEB-Q203, DEB-Q204) : fiche inchangée, message fixe.</summary>
    private static ArretTriage HorsPerimetre(FicheBesoin fiche) => new(fiche, Dialogue.HorsPerimetre, true);

    /// <summary>
    /// Durée d'un tour (lot Z1, DEB-Q316) : celle de sa réponse, le dernier de ses échanges, par la règle même de
    /// l'historique (<see cref="DureesTour.De"/>).
    /// </summary>
    private static long? DureeDuTour(ListeImmuable<Echange> echanges) => DureesTour.De(echanges, echanges.Count - 1);

    /// <summary>Échanges d'un tour : l'agent à <paramref name="debut"/>, l'application à <paramref name="fin"/>.</summary>
    private static ListeImmuable<Echange> Echanges(string messageAgent, string messageIA, DateTimeOffset debut, DateTimeOffset fin) =>
        ListeImmuable<Echange>.Vide
            .Ajouter(new Echange(AuteurEchange.Agent, messageAgent, debut))
            .Ajouter(new Echange(AuteurEchange.IA, messageIA, fin));
}
