using System.Collections.Immutable;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Cas d'usage des fiches, un par route du plan §5 : coquille lire → décider → écrire, sans décision (elles sont dans
/// <see cref="DecisionsFiches"/> et le Domaine). <paramref name="fuseau"/> : fuseau de l'année du numéro (DEB-Q24) et des
/// dates du document (DEB-Q36) ;
/// <paramref name="nouvelIdentifiant"/> : identifiant d'une fiche créée. Une exception d'un port (panne technique) se
/// propage : rien n'est écrit après elle (DEB-Q22). Toute écriture de fiche porte la transition de son cycle de vie
/// déduite par <see cref="Transitions.Entre"/> (DEB-Q75), datée de l'instant de la décision : l'horloge est lue UNE fois
/// par création, saisie ou étape du cycle (la même lecture date la fiche et sa transition).
/// Concurrence (lot CE1, DEB-Q423, DEB-Q424) : toute écriture porte la version lue ; sur un conflit, la fiche est relue et la
/// décision PURE rejouée (<see cref="Concurrence"/>), trois essais au plus, sans jamais rappeler l'IA.
/// Droits (lot AC2, DEB-Q435) : tout cas d'usage qui écrit une fiche existante reçoit la <see cref="Personne"/> qui agit, NON
/// facultative (l'oublier ne compile pas), et la juge par <see cref="Droits.Exiger"/> avant toute autre règle et tout effet :
/// ni appel de l'IA, ni extraction, ni écriture pour la fiche d'une autre. Le créateur ne change jamais (DEB-Q306) : un
/// rejeu n'a pas à le juger de nouveau.
/// Triage (chantier T) : <paramref name="classifieur"/> appelé au premier message, puis après un essai manqué ou un refus (chantier K, HY18 ;
/// <c>null</c> : jamais, mode dégradé) ;
/// <paramref name="grille"/> des rubriques obligatoires par catégorie (<see cref="GrilleObligatoires.Aucune"/> : les dix
/// rubriques du catalogue).
/// Qualification d'incident (lot U3) : <paramref name="checklist"/> des faits ; <c>null</c> : chantier U inactif (ni nature
/// posée, ni fait demandé, prompt d'avant U).
/// Documents joints (chantier PJ, lot PJ2) : <paramref name="lecture"/> des envois ; <c>null</c> : aucun envoi possible
/// (<see cref="JoindreDocuments"/> lève, erreur de composition).
/// </summary>
public sealed class ServiceFiches(
    IDepotFiches depot,
    IAssistantIA assistant,
    IGenerateurDocument generateur,
    IReferentielOrganisation referentiel,
    TimeProvider horloge,
    TimeZoneInfo fuseau,
    Func<Guid> nouvelIdentifiant,
    IClassifieurDemande? classifieur,
    GrilleObligatoires grille,
    ChecklistIncident? checklist,
    LectureDocuments? lecture)
{
    /// <summary>Sans lecture des documents : comportement d'avant PJ2 (constructions existantes inchangées).</summary>
    public ServiceFiches(
        IDepotFiches depot,
        IAssistantIA assistant,
        IGenerateurDocument generateur,
        IReferentielOrganisation referentiel,
        TimeProvider horloge,
        TimeZoneInfo fuseau,
        Func<Guid> nouvelIdentifiant,
        IClassifieurDemande? classifieur,
        GrilleObligatoires grille,
        ChecklistIncident? checklist)
        : this(depot, assistant, generateur, referentiel, horloge, fuseau, nouvelIdentifiant, classifieur, grille, checklist, null)
    {
    }

    /// <summary>Sans checklist : comportement d'avant U (lot U3), constructions existantes inchangées.</summary>
    public ServiceFiches(
        IDepotFiches depot,
        IAssistantIA assistant,
        IGenerateurDocument generateur,
        IReferentielOrganisation referentiel,
        TimeProvider horloge,
        TimeZoneInfo fuseau,
        Func<Guid> nouvelIdentifiant,
        IClassifieurDemande? classifieur,
        GrilleObligatoires grille)
        : this(depot, assistant, generateur, referentiel, horloge, fuseau, nouvelIdentifiant, classifieur, grille, null)
    {
    }

    /// <summary>Sans classifieur ni grille : comportement d'avant T, composition du Web inchangée jusqu'au lot T3 (DEB-Q201).</summary>
    public ServiceFiches(
        IDepotFiches depot,
        IAssistantIA assistant,
        IGenerateurDocument generateur,
        IReferentielOrganisation referentiel,
        TimeProvider horloge,
        TimeZoneInfo fuseau,
        Func<Guid> nouvelIdentifiant)
        : this(depot, assistant, generateur, referentiel, horloge, fuseau, nouvelIdentifiant, null, GrilleObligatoires.Aucune)
    {
    }

    public ValueTask<ImmutableArray<Agent>> ListerAgents(CancellationToken annulation) => referentiel.ListerAgents(annulation);

    /// <summary>
    /// Liste des fiches (lire → décider → rendre) : résumés, puis instants et modèles des échanges, joints par des décisions
    /// PURES (<see cref="TempsCumule"/>, chantier TC, DEB-Q353, DEB-Q354 ; <see cref="ModelesFiche"/>, lot HY13). Deux lectures successives, sans transaction commune :
    /// un tour écrit entre les deux compte déjà (durée réelle, jamais fausse) ; une fiche créée entre les deux n'apparaît
    /// qu'au chargement suivant.
    /// </summary>
    public async ValueTask<ImmutableArray<LigneListe>> Lister(CancellationToken annulation)
    {
        var resumes = await depot.Lister(annulation);
        var instants = await depot.InstantsEchanges(annulation);
        return TempsCumule.Joindre(resumes, TempsCumule.Des(instants), ModelesFiche.Des(instants));
    }

    /// <summary>
    /// Statistiques de la page Liste (chantier GR, DEB-Q365) : les lignes de <see cref="Lister"/> (mêmes deux lectures,
    /// aucune de plus), repliées par la décision PURE <see cref="StatistiquesListe.De"/>.
    /// </summary>
    public async ValueTask<StatistiquesFiches> Statistiques(CancellationToken annulation) =>
        StatistiquesListe.De(await Lister(annulation));

    /// <summary>
    /// Création d'un brouillon pour l'agent fictif <paramref name="identifiantAgent"/> ; <paramref name="login"/> : login
    /// Windows de la personne authentifiée (chantier Y, DEB-Q305, DEB-Q306), consigné tel quel, jamais journalisé.
    /// </summary>
    public async ValueTask<Resultat<FicheVersionnee>> CreerBrouillon(string identifiantAgent, string? login, CancellationToken annulation)
    {
        var agent = await referentiel.TrouverAgent(identifiantAgent, annulation);
        var maintenant = horloge.GetUtcNow();
        var (fiche, refus) = DecisionsFiches.CreerBrouillon(nouvelIdentifiant(), agent, identifiantAgent, login, maintenant).Ouvrir();
        if (fiche is null)
        {
            return refus!;
        }

        await depot.Creer(fiche, Transitions.Entre(null, fiche, maintenant), annulation);
        return Resultat.Succes(new FicheVersionnee(fiche, FicheVersionnee.Premiere));
    }

    public async ValueTask<Resultat<FicheConsultee>> Consulter(Guid id, CancellationToken annulation)
    {
        // Version lue AVEC la fiche, avant le reste : au pire trop ancienne, donc refusée plus tard, jamais trop récente.
        var lue = await depot.LireVersionnee(id, annulation);
        var historique = await depot.LireHistorique(id, annulation);
        var transitions = await depot.LireTransitions(id, annulation);
        return DecisionsFiches.Consulter(lue?.Fiche, historique, transitions, id)
            .Map(consultee => consultee with { Version = lue!.Version });
    }

    /// <summary>
    /// Tour de dialogue : lire, préparer (pur), classer s'il y a lieu (premier message, puis nouvel essai après un essai
    /// manqué, chantier K), trier (pur), appeler l'IA, conclure (pur), signaler un classement manquant (pur, DEB-Q232),
    /// écrire fiche et échanges ensemble. Un tour arrêté par le triage (« non », « incertain » au premier message,
    /// réponse « non » à la question fixe) n'appelle pas l'IA principale (DEB-Q203, DEB-Q204).
    /// </summary>
    public async ValueTask<Resultat<TourDialogue>> EnvoyerMessage(Guid id, Personne personne, string? message, CancellationToken annulation)
    {
        var lue = await depot.LireVersionnee(id, annulation);
        var historique = await depot.LireHistorique(id, annulation);
        var debut = horloge.GetUtcNow();
        var (prepare, refus) = Permise(lue?.Fiche, id, personne)
            .Bind(permise => DecisionsFiches.PreparerTour(permise, historique, id, message, grille, checklist))
            .Ouvrir();
        return prepare is null
            ? refus!
            : await Jouer(lue!, prepare, issue => issue, debut, annulation);
    }

    /// <summary>
    /// Ouverture d'une fiche par des documents joints (chantier PJ, DEB-Q370, DEB-Q391) : lire la fiche et son historique,
    /// juger l'envoi recevable (fiche existante, modifiable, sans échange : rien n'est extrait sinon), lire l'envoi
    /// (<see cref="LectureDocuments"/> : limites, formats, extraction, sans troncature), puis le tour habituel dont le
    /// message enregistré est la mention de l'envoi et dont les textes ne sont lus par l'IA qu'une fois ; métadonnées
    /// posées sur la fiche (<see cref="DecisionsFiches.Joindre"/>). Fiche et échanges écrits ensemble ; tout refus ou toute
    /// panne n'écrit rien (fiche intacte).
    /// </summary>
    public async ValueTask<Resultat<TourDialogue>> JoindreDocuments(Guid id, Personne personne, IReadOnlyList<FichierRecu> fichiers, CancellationToken annulation)
    {
        var lecteur = lecture ?? throw new InvalidOperationException("Lecture des documents non composée (ServiceFiches sans LectureDocuments).");
        var lue = await depot.LireVersionnee(id, annulation);
        var historique = await depot.LireHistorique(id, annulation);
        var debut = horloge.GetUtcNow();
        var (recevable, refus) = Permise(lue?.Fiche, id, personne)
            .Bind(permise => DecisionsFiches.Recevable(permise, historique, id))
            .Ouvrir();
        if (recevable is null)
        {
            return refus!;
        }

        var (envoi, refusEnvoi) = lecteur.Lire(fichiers).Ouvrir();
        return envoi is null
            ? refusEnvoi!
            : await Jouer(
                lue!,
                DecisionsFiches.PreparerDocuments(recevable, envoi, grille, checklist),
                issue => DecisionsFiches.Joindre(issue, envoi),
                debut,
                annulation);
    }

    public ValueTask<Resultat<FicheVersionnee>> ModifierChamp(Guid id, Personne personne, string rubrique, string? valeur, CancellationToken annulation) =>
        Modifier(
            id,
            personne,
            new((fiche, _, _) => DecisionsFiches.TrouverRubrique(rubrique).Bind(trouvee => Fiche.ModifierChamp(fiche, trouvee, valeur))),
            annulation);

    public ValueTask<Resultat<FicheVersionnee>> AccepterProposition(Guid id, Personne personne, string rubrique, CancellationToken annulation) =>
        Modifier(
            id,
            personne,
            new((fiche, _, _) => DecisionsFiches.TrouverRubrique(rubrique).Bind(trouvee => Fiche.AccepterProposition(fiche, trouvee))),
            annulation);

    public ValueTask<Resultat<FicheVersionnee>> RejeterProposition(Guid id, Personne personne, string rubrique, CancellationToken annulation) =>
        Modifier(
            id,
            personne,
            new((fiche, _, _) => DecisionsFiches.TrouverRubrique(rubrique).Bind(trouvee => Fiche.RejeterProposition(fiche, trouvee))),
            annulation);

    /// <summary>
    /// Soumission ; <paramref name="versionVue"/> : version affichée à l'agent qui confirme (DEB-Q424) : toute autre
    /// est refusée. Un numéro pris entre la lecture du dernier et l'écriture est relu, puis la décision rejouée.
    /// </summary>
    public ValueTask<Resultat<FicheVersionnee>> Soumettre(Guid id, Personne personne, bool confirme, long versionVue, CancellationToken annulation) =>
        Modifier(
            id,
            personne,
            new((fiche, maintenant, dernier) => DecisionsFiches.Soumettre(fiche, confirme, dernier, maintenant, fuseau, grille))
            {
                VersionVue = versionVue,
                Numerote = true,
            },
            annulation);

    /// <summary>Choix de la catégorie par l'agent (DEB-Q196) : code de la liste fermée, fiche Brouillon ; le classement devient net.</summary>
    public ValueTask<Resultat<FicheVersionnee>> ChangerCategorie(Guid id, Personne personne, string categorie, CancellationToken annulation) =>
        Modifier(
            id,
            personne,
            new((fiche, _, _) => DecisionsFiches.TrouverCategorie(categorie).Bind(trouvee => Fiche.ChangerCategorie(fiche, trouvee))),
            annulation);

    /// <summary>Décision simulée ; <paramref name="versionVue"/> : comme <see cref="Soumettre"/>.</summary>
    public ValueTask<Resultat<FicheVersionnee>> Decider(Guid id, Personne personne, TypeDecision decision, string? commentaire, long versionVue, CancellationToken annulation) =>
        Modifier(
            id,
            personne,
            new((fiche, maintenant, _) => DecisionsFiches.Decider(fiche, decision, commentaire, maintenant))
            {
                VersionVue = versionVue,
            },
            annulation);

    /// <summary>Reprise d'une fiche à compléter ; <paramref name="versionVue"/> : comme <see cref="Soumettre"/>.</summary>
    public ValueTask<Resultat<FicheVersionnee>> Reprendre(Guid id, Personne personne, long versionVue, CancellationToken annulation) =>
        Modifier(id, personne, new((fiche, _, _) => Cycle.Reprendre(fiche)) { VersionVue = versionVue }, annulation);

    public async ValueTask<Resultat<DocumentFiche>> Telecharger(Guid id, CancellationToken annulation)
    {
        var lue = await depot.Lire(id, annulation);
        var (fiche, refus) = DecisionsFiches.Existante(lue, id).Bind(trouvee => DecisionsFiches.Documentable(trouvee)).Ouvrir();
        if (fiche is null)
        {
            return refus!;
        }

        var octets = await generateur.Generer(ContenuDocument.Construire(fiche, fuseau), annulation);
        return Resultat.Succes(new DocumentFiche(DecisionsFiches.NomDocument(fiche), octets));
    }

    /// <summary>Fiche lue, si elle existe et si <paramref name="personne"/> peut la modifier (lot AC2). Pure.</summary>
    private static Resultat<FicheBesoin> Permise(FicheBesoin? lue, Guid id, Personne personne) =>
        DecisionsFiches.Existante(lue, id).Bind(trouvee => Droits.Exiger(trouvee, personne));

    /// <summary>
    /// Tour préparé, joué jusqu'à l'écriture, commun au message et à l'envoi de documents (DEB-Q391) : effets une seule fois
    /// (<see cref="Derouler"/>), puis conclure (pur), <paramref name="completer"/> (pur : métadonnées d'un envoi), écrire à la
    /// version lue. Conflit (lot CE1) : fiche et historique relus, conclusion rejouée (<see cref="DecisionsFiches.Rejouer"/>),
    /// <see cref="Concurrence.EssaisMax"/> essais au plus. Un refus n'écrit rien. Un tour ne change jamais le statut (fusion
    /// du Domaine sur une fiche Brouillon) : aucune transition.
    /// </summary>
    private async ValueTask<Resultat<TourDialogue>> Jouer(
        FicheVersionnee avant,
        TourPrepare prepare,
        Func<IssueTour, IssueTour> completer,
        DateTimeOffset debut,
        CancellationToken annulation)
    {
        var id = avant.Fiche.Id;
        var deroule = await Derouler(prepare, debut, annulation);
        var version = avant.Version;
        var aConclure = Resultat.Succes(deroule);
        for (var essai = 1; ; essai++)
        {
            var (issue, refus) = aConclure.Bind(DecisionsFiches.Conclure).Map(completer).Ouvrir();
            if (issue is null)
            {
                return refus!;
            }

            if (await depot.Remplacer(issue.Fiche, version, issue.Echanges, null, annulation) == IssueEcriture.Ecrite)
            {
                return Resultat.Succes(issue.Tour with { Version = version + 1 });
            }

            if (essai == Concurrence.EssaisMax)
            {
                return Concurrence.FicheModifiee;
            }

            var relue = await depot.LireVersionnee(id, annulation);
            var historique = await depot.LireHistorique(id, annulation);
            aConclure = DecisionsFiches.Rejouer(deroule, avant.Fiche, relue?.Fiche, id, historique);
            version = relue?.Version ?? version;
        }
    }

    /// <summary>
    /// Effets d'un tour préparé : disjoncteur des tours hors périmètre (chantier HP, DEB-Q343 : réponse fixe décidée avant
    /// tout appel, ni classifieur ni IA), classement s'il y a lieu, triage (pur), appel de l'IA ou arrêt. Rien n'est écrit ni
    /// conclu ici.
    /// </summary>
    private async ValueTask<TourDeroule> Derouler(TourPrepare prepare, DateTimeOffset debut, CancellationToken annulation)
    {
        var disjonction = DecisionsFiches.Disjoncter(prepare);
        var essai = disjonction is null && classifieur is not null && DecisionsFiches.AClasser(prepare)
            ? new EssaiClassement(await Classer(classifieur, DecisionsFiches.DemandeInitiale(prepare), annulation))
            : null;
        var suite = disjonction ?? DecisionsFiches.Trier(prepare, essai);
        var texte = suite.Arret is null ? await assistant.Repondre(suite.Tour.Contexte, annulation) : "";
        return new TourDeroule(suite, texte, debut, horloge.GetUtcNow(), DecisionsFiches.ModeleDuTour(suite, essai, assistant.Modele));
    }

    /// <summary>
    /// Appel du classifieur (DEB-Q205) : <c>null</c> en panne (toute exception, sauf l'annulation de la requête
    /// elle-même) ; une panne du triage ne bloque jamais un tour (DEB-Q199).
    /// </summary>
    private static async ValueTask<string?> Classer(IClassifieurDemande appele, string demande, CancellationToken annulation)
    {
        try
        {
            return await appele.Classer(demande, annulation);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !annulation.IsCancellationRequested)
        {
            return null;
        }
    }

    /// <summary>
    /// Modification d'une fiche hors dialogue (lot CE1) : décision pure de (fiche, instant, dernier numéro) ;
    /// <see cref="VersionVue"/> : seule version sur laquelle elle vaut (<see cref="Concurrence.Verifier"/>), <c>null</c> : toutes ;
    /// <see cref="Numerote"/> : le dernier numéro est lu avant chaque essai.
    /// </summary>
    private sealed record Modification(Func<FicheBesoin, DateTimeOffset, string?, Resultat<FicheBesoin>> Decider)
    {
        public long? VersionVue { get; init; }

        public bool Numerote { get; init; }
    }

    /// <summary>
    /// Lit, décide (pur, horloge lue une fois), écrit à la version lue avec la transition de l'état lu à l'état décidé (aucune
    /// si le statut n'a pas changé). Conflit : tout est relu et la décision rejouée, <see cref="Concurrence.EssaisMax"/> essais
    /// au plus. Un refus n'écrit rien.
    /// </summary>
    private async ValueTask<Resultat<FicheVersionnee>> Modifier(Guid id, Personne personne, Modification modification, CancellationToken annulation)
    {
        var maintenant = horloge.GetUtcNow();
        for (var essai = 1; essai <= Concurrence.EssaisMax; essai++)
        {
            var dernier = modification.Numerote ? await depot.DernierNumero(annulation) : null;
            var lue = await depot.LireVersionnee(id, annulation);
            var (fiche, refus) = Permise(lue?.Fiche, id, personne)
                .Bind(permise => Concurrence.Verifier(permise, lue!.Version, modification.VersionVue))
                .Bind(verifiee => modification.Decider(verifiee, maintenant, dernier))
                .Ouvrir();
            if (fiche is null)
            {
                return refus!;
            }

            var transition = Transitions.Entre(lue!.Fiche, fiche, maintenant);
            if (await depot.Remplacer(fiche, lue.Version, ListeImmuable<Echange>.Vide, transition, annulation) == IssueEcriture.Ecrite)
            {
                return Resultat.Succes(new FicheVersionnee(fiche, lue.Version + 1));
            }
        }

        return Concurrence.FicheModifiee;
    }
}
