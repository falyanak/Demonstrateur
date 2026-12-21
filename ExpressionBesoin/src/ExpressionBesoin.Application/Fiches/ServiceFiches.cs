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
/// Triage (chantier T) : <paramref name="classifieur"/> appelé au premier message, puis après un essai manqué (chantier K ;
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
    /// Liste des fiches (lire → décider → rendre) : résumés, puis instants des échanges, joints par une décision PURE
    /// (<see cref="TempsCumule"/>, chantier TC, DEB-Q353, DEB-Q354). Deux lectures successives, sans transaction commune :
    /// un tour écrit entre les deux compte déjà (durée réelle, jamais fausse) ; une fiche créée entre les deux n'apparaît
    /// qu'au chargement suivant.
    /// </summary>
    public async ValueTask<ImmutableArray<LigneListe>> Lister(CancellationToken annulation)
    {
        var resumes = await depot.Lister(annulation);
        var instants = await depot.InstantsEchanges(annulation);
        return TempsCumule.Joindre(resumes, TempsCumule.Des(instants));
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
    public async ValueTask<Resultat<FicheBesoin>> CreerBrouillon(string identifiantAgent, string? login, CancellationToken annulation)
    {
        var agent = await referentiel.TrouverAgent(identifiantAgent, annulation);
        var maintenant = horloge.GetUtcNow();
        return await Ecrire(
            null,
            DecisionsFiches.CreerBrouillon(nouvelIdentifiant(), agent, identifiantAgent, login, maintenant),
            maintenant,
            annulation);
    }

    public async ValueTask<Resultat<FicheConsultee>> Consulter(Guid id, CancellationToken annulation)
    {
        var fiche = await depot.Lire(id, annulation);
        var historique = await depot.LireHistorique(id, annulation);
        var transitions = await depot.LireTransitions(id, annulation);
        return DecisionsFiches.Consulter(fiche, historique, transitions, id);
    }

    /// <summary>
    /// Tour de dialogue : lire, préparer (pur), classer s'il y a lieu (premier message, puis nouvel essai après un essai
    /// manqué, chantier K), trier (pur), appeler l'IA, conclure (pur), signaler un classement manquant (pur, DEB-Q232),
    /// écrire fiche et échanges ensemble. Un tour arrêté par le triage (« non », « incertain » au premier message,
    /// réponse « non » à la question fixe) n'appelle pas l'IA principale (DEB-Q203, DEB-Q204).
    /// </summary>
    public async ValueTask<Resultat<TourDialogue>> EnvoyerMessage(Guid id, string? message, CancellationToken annulation)
    {
        var fiche = await depot.Lire(id, annulation);
        var historique = await depot.LireHistorique(id, annulation);
        var debut = horloge.GetUtcNow();
        var (prepare, refus) = DecisionsFiches.PreparerTour(fiche, historique, id, message, grille, checklist).Ouvrir();
        if (prepare is null)
        {
            return refus!;
        }

        var (issue, refusIA) = (await Derouler(prepare, debut, annulation)).Ouvrir();
        if (issue is null)
        {
            return refusIA!;
        }

        // Un tour ne change jamais le statut (fusion du Domaine sur une fiche Brouillon) : aucune transition.
        await depot.Enregistrer(issue.Fiche, issue.Echanges, null, annulation);
        return Resultat.Succes(issue.Tour);
    }

    /// <summary>
    /// Ouverture d'une fiche par des documents joints (chantier PJ, DEB-Q370, DEB-Q391) : lire la fiche et son historique,
    /// juger l'envoi recevable (fiche existante, modifiable, sans échange : rien n'est extrait sinon), lire l'envoi
    /// (<see cref="LectureDocuments"/> : limites, formats, extraction, sans troncature), puis le tour habituel dont le
    /// message enregistré est la mention de l'envoi et dont les textes ne sont lus par l'IA qu'une fois ; métadonnées
    /// posées sur la fiche (<see cref="DecisionsFiches.Joindre"/>). Fiche et échanges écrits ensemble ; tout refus ou toute
    /// panne n'écrit rien (fiche intacte).
    /// </summary>
    public async ValueTask<Resultat<TourDialogue>> JoindreDocuments(Guid id, IReadOnlyList<FichierRecu> fichiers, CancellationToken annulation)
    {
        var lecteur = lecture ?? throw new InvalidOperationException("Lecture des documents non composée (ServiceFiches sans LectureDocuments).");
        var fiche = await depot.Lire(id, annulation);
        var historique = await depot.LireHistorique(id, annulation);
        var debut = horloge.GetUtcNow();
        var (recevable, refus) = DecisionsFiches.Recevable(fiche, historique, id).Ouvrir();
        if (recevable is null)
        {
            return refus!;
        }

        var (envoi, refusEnvoi) = lecteur.Lire(fichiers).Ouvrir();
        if (envoi is null)
        {
            return refusEnvoi!;
        }

        var (issue, refusIA) = (await Derouler(DecisionsFiches.PreparerDocuments(recevable, envoi, grille, checklist), debut, annulation)).Ouvrir();
        if (issue is null)
        {
            return refusIA!;
        }

        var ecrite = DecisionsFiches.Joindre(issue, envoi);
        await depot.Enregistrer(ecrite.Fiche, ecrite.Echanges, null, annulation);
        return Resultat.Succes(ecrite.Tour);
    }

    public ValueTask<Resultat<FicheBesoin>> ModifierChamp(Guid id, string rubrique, string? valeur, CancellationToken annulation) =>
        Modifier(
            id,
            (fiche, _) => DecisionsFiches.TrouverRubrique(rubrique).Bind(trouvee => Fiche.ModifierChamp(fiche, trouvee, valeur)),
            annulation);

    public ValueTask<Resultat<FicheBesoin>> AccepterProposition(Guid id, string rubrique, CancellationToken annulation) =>
        Modifier(
            id,
            (fiche, _) => DecisionsFiches.TrouverRubrique(rubrique).Bind(trouvee => Fiche.AccepterProposition(fiche, trouvee)),
            annulation);

    public ValueTask<Resultat<FicheBesoin>> RejeterProposition(Guid id, string rubrique, CancellationToken annulation) =>
        Modifier(
            id,
            (fiche, _) => DecisionsFiches.TrouverRubrique(rubrique).Bind(trouvee => Fiche.RejeterProposition(fiche, trouvee)),
            annulation);

    public async ValueTask<Resultat<FicheBesoin>> Soumettre(Guid id, bool confirme, CancellationToken annulation)
    {
        var dernier = await depot.DernierNumero(annulation);
        return await Modifier(
            id,
            (fiche, maintenant) => DecisionsFiches.Soumettre(fiche, confirme, dernier, maintenant, fuseau, grille),
            annulation);
    }

    /// <summary>Choix de la catégorie par l'agent (DEB-Q196) : code de la liste fermée, fiche Brouillon ; le classement devient net.</summary>
    public ValueTask<Resultat<FicheBesoin>> ChangerCategorie(Guid id, string categorie, CancellationToken annulation) =>
        Modifier(
            id,
            (fiche, _) => DecisionsFiches.TrouverCategorie(categorie).Bind(trouvee => Fiche.ChangerCategorie(fiche, trouvee)),
            annulation);

    public ValueTask<Resultat<FicheBesoin>> Decider(Guid id, TypeDecision decision, string? commentaire, CancellationToken annulation) =>
        Modifier(id, (fiche, maintenant) => DecisionsFiches.Decider(fiche, decision, commentaire, maintenant), annulation);

    public ValueTask<Resultat<FicheBesoin>> Reprendre(Guid id, CancellationToken annulation) =>
        Modifier(id, (fiche, _) => Cycle.Reprendre(fiche), annulation);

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

    /// <summary>
    /// Déroulé d'un tour préparé, commun au message et à l'envoi de documents (DEB-Q391) : disjoncteur des tours hors
    /// périmètre (chantier HP, DEB-Q343 : réponse fixe décidée avant tout appel, ni classifieur ni IA), classement s'il y a
    /// lieu, triage (pur), appel de l'IA ou arrêt, conclusion (pure), classement manquant signalé. Rien n'est écrit ici.
    /// </summary>
    private async ValueTask<Resultat<IssueTour>> Derouler(TourPrepare prepare, DateTimeOffset debut, CancellationToken annulation)
    {
        var disjonction = DecisionsFiches.Disjoncter(prepare);
        var essai = disjonction is null && classifieur is not null && DecisionsFiches.AClasser(prepare)
            ? new EssaiClassement(await Classer(classifieur, DecisionsFiches.DemandeInitiale(prepare), annulation))
            : null;
        var (tour, arret, manquant) = disjonction ?? DecisionsFiches.Trier(prepare, essai);
        var conclusion = arret is null
            ? DecisionsFiches.ConclureTour(tour, await assistant.Repondre(tour.Contexte, annulation), debut, horloge.GetUtcNow())
            : Resultat.Succes(DecisionsFiches.Arreter(tour, arret, debut, horloge.GetUtcNow()));
        return manquant ? conclusion.Map(issue => DecisionsFiches.Signaler(issue)) : conclusion;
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

    /// <summary>Lit la fiche et l'horloge, décide (pur, <c>maintenant</c> en paramètre), écrit.</summary>
    private async ValueTask<Resultat<FicheBesoin>> Modifier(
        Guid id,
        Func<FicheBesoin, DateTimeOffset, Resultat<FicheBesoin>> decider,
        CancellationToken annulation)
    {
        var avant = await depot.Lire(id, annulation);
        var maintenant = horloge.GetUtcNow();
        return await Ecrire(
            avant,
            DecisionsFiches.Existante(avant, id).Bind(fiche => decider(fiche, maintenant)),
            maintenant,
            annulation);
    }

    /// <summary>
    /// Écrit la fiche décidée, sans échange, avec la transition de <paramref name="avant"/> à elle (aucune si le statut
    /// n'a pas changé) ; un refus n'écrit rien.
    /// </summary>
    private async ValueTask<Resultat<FicheBesoin>> Ecrire(
        FicheBesoin? avant,
        Resultat<FicheBesoin> decision,
        DateTimeOffset maintenant,
        CancellationToken annulation)
    {
        var (fiche, _) = decision.Ouvrir();
        if (fiche is not null)
        {
            await depot.Enregistrer(fiche, ListeImmuable<Echange>.Vide, Transitions.Entre(avant, fiche, maintenant), annulation);
        }

        return decision;
    }
}
