using System.Collections.Immutable;

namespace ExpressionBesoin.Domain.Fiches;

/// <summary>
/// Qualification d'un incident (chantier U, plan-v3 §8.2) : incident reconnu au classement (DEB-Q280), faits relevés par
/// l'IA et fusionnés (DEB-Q285, DEB-Q291), prochain fait à demander (DEB-Q285, DEB-Q289), question posée avant les
/// rubriques (DEB-Q290). Fonctions pures ; la priorité est calculée par <see cref="Priorites"/>.
/// </summary>
public static class Incidents
{
    /// <summary>Ordre de questionnement des faits (DEB-Q285) : celui de <see cref="Fait"/>.</summary>
    public static ImmutableArray<Fait> OrdreFaits { get; } = [Fait.Impact, Fait.Bloque, Fait.Contournement, Fait.Securite];

    /// <summary>
    /// Qualification d'une fiche tirée de la réponse du classifieur (DEB-Q280) : vide pour un incident dans le périmètre
    /// (« oui » ou « incertain ») ; <c>null</c> pour une demande, et pour un incident hors périmètre (« non » : les consignes
    /// le rendent « demande », le Domaine le garantit).
    /// </summary>
    public static Qualification? QualificationInitiale(ClassementDemande classement) =>
        classement.Nature == Nature.Incident && classement.Perimetre != Perimetre.Non ? Qualification.Vide : null;

    /// <summary>
    /// Vrai si <paramref name="fait"/> peut encore changer la priorité, d'après les faits connus (DEB-Q285) : l'impact
    /// toujours ; « bloque » tant que la sécurité n'est pas « oui » ; le contournement si « bloque » vaut « oui » et la
    /// sécurité n'est pas « oui » ; la sécurité tant que l'urgence n'est pas déjà haute par « bloque » = oui et
    /// contournement = non.
    /// </summary>
    public static bool EstNecessaire(Faits faits, Fait fait) => fait switch
    {
        Fait.Impact => true,
        Fait.Bloque => faits.Securite != true,
        Fait.Contournement => faits.Bloque == true && faits.Securite != true,
        Fait.Securite => !(faits.Bloque == true && faits.Contournement == false),
        _ => throw new ArgumentOutOfRangeException(nameof(fait), fait, "Fait inconnu."),
    };

    /// <summary>
    /// Fait à demander ensuite (DEB-Q285, DEB-Q289) : le premier, dans <see cref="OrdreFaits"/>, inconnu, jamais demandé et
    /// encore nécessaire ; <c>null</c> pour une demande (<paramref name="qualification"/> nulle) ou quand il n'y en a plus.
    /// Un fait demandé reste inconnu si l'agent n'y répond pas : la priorité reste alors « à qualifier ».
    /// </summary>
    public static Fait? ProchainFait(Qualification? qualification)
    {
        if (qualification is null)
        {
            return null;
        }

        foreach (var fait in OrdreFaits)
        {
            if (!qualification.Faits.EstConnu(fait) && !qualification.EstDemande(fait) && EstNecessaire(qualification.Faits, fait))
            {
                return fait;
            }
        }

        return null;
    }

    /// <summary>
    /// Question posée pour <paramref name="fait"/> : libellé de la checklist, <see cref="Dialogue.SeparateurLibelle"/>, puis
    /// la question <paramref name="candidate"/> de l'IA si elle passe <see cref="Dialogue.QuestionValide"/> (blancs de bord
    /// retirés), sinon la question type de la checklist (DEB-Q282, comme pour une rubrique, DEB-Q117 à DEB-Q119).
    /// </summary>
    public static string Question(Fait fait, ChecklistIncident checklist, string? candidate) =>
        checklist.Libelle(fait) + Dialogue.SeparateurLibelle
        + (candidate is not null && Dialogue.QuestionValide(candidate) ? candidate.Trim() : checklist.QuestionType(fait));

    /// <summary>
    /// Relance de l'application pour une fiche (DEB-Q290, DEB-Q293) : pour un incident, la question du prochain fait passe
    /// AVANT les rubriques, et la fiche rendue note ce fait comme demandé (DEB-Q289) ; sinon la relance des rubriques
    /// (<see cref="Dialogue.Relance(FicheBesoin, ListeImmuable{QuestionCandidate}, GrilleObligatoires)"/>), fiche inchangée.
    /// </summary>
    public static (string Relance, FicheBesoin Fiche) Relancer(
        FicheBesoin fiche,
        ListeImmuable<QuestionCandidate> questions,
        GrilleObligatoires grille,
        ChecklistIncident checklist,
        string? candidateFait)
    {
        if (ProchainFait(fiche.Qualification) is { } fait)
        {
            return (Question(fait, checklist, candidateFait), fiche with { Qualification = fiche.Qualification!.AvecDemande(fait) });
        }

        return (Dialogue.Relance(fiche, questions, grille), fiche);
    }

    /// <summary>
    /// Fait sur lequel portait le dernier message de l'application (lot U3) : celui dont le libellé de la checklist, suivi
    /// de <see cref="Dialogue.SeparateurLibelle"/>, ouvre la dernière ligne terminée par « ? » (forme de
    /// <see cref="Question"/>, comme <see cref="Dialogue.RubriqueQuestionnee"/> pour une rubrique) ; <c>null</c> sinon. Les
    /// libellés des faits sont distincts de ceux des rubriques (<see cref="ChecklistIncident.Lire"/>) : un message ne
    /// désigne jamais à la fois un fait et une rubrique.
    /// </summary>
    public static Fait? FaitQuestionne(string messageIA, ChecklistIncident checklist)
    {
        var ligne = messageIA.AsSpan(messageIA.LastIndexOf('\n') + 1);
        if (!ligne.EndsWith("?", StringComparison.Ordinal))
        {
            return null;
        }

        foreach (var fait in OrdreFaits)
        {
            var libelle = checklist.Libelle(fait);
            if (ligne.StartsWith(libelle, StringComparison.Ordinal)
                && ligne[libelle.Length..].StartsWith(Dialogue.SeparateurLibelle, StringComparison.Ordinal))
            {
                return fait;
            }
        }

        return null;
    }

    /// <summary>
    /// Message d'un tour composé sur la fiche fusionnée (lot U3), comme <see cref="Dialogue.Composer(string, bool, FicheBesoin, ListeImmuable{QuestionCandidate}, GrilleObligatoires)"/>
    /// mais avec la relance de <see cref="Relancer"/> : message de l'IA sans ses questions, puis, pour un incident, la
    /// question du prochain fait (fiche rendue : ce fait noté demandé, DEB-Q289), sinon celle des rubriques. Hors
    /// périmètre : le message de <see cref="Dialogue.Composer(string, bool, FicheBesoin, ListeImmuable{QuestionCandidate}, GrilleObligatoires)"/>,
    /// fiche inchangée. La question rédigée par l'IA (<paramref name="candidateFait"/>, DEB-Q295) ne sert que si le
    /// prochain fait est encore celui que le tour lui a annoncé (<paramref name="annonce"/>) : un fait relevé dans le
    /// message même fait passer au suivant, pour lequel l'IA n'a rien rédigé (question type).
    /// </summary>
    public static (string Message, FicheBesoin Fiche) Composer(
        string messageIA,
        bool horsPerimetre,
        FicheBesoin fiche,
        ListeImmuable<QuestionCandidate> questions,
        GrilleObligatoires grille,
        ChecklistIncident checklist,
        Fait? annonce,
        string? candidateFait)
    {
        if (horsPerimetre)
        {
            return (Dialogue.Composer(messageIA, true, fiche, questions, grille), fiche);
        }

        var candidate = annonce is { } fait && ProchainFait(fiche.Qualification) == fait ? candidateFait : null;
        var (relance, suite) = Relancer(fiche, questions, grille, checklist, candidate);
        var texte = Dialogue.SansQuestion(messageIA);
        return (texte.Length == 0 ? relance : texte + Dialogue.Separateur + relance, suite);
    }

    /// <summary>
    /// Faits que l'agent dit ignorer, sur TOUT le dialogue (lots U6 et U6b, DEB-Q323) : ceux dont la question
    /// (<see cref="FaitQuestionne"/> du message de l'application) a reçu une réponse incertaine
    /// (<see cref="Incertitude.Exprimee"/>). Chaque paire est une question de l'application et la réponse de l'agent qui la
    /// suit ; l'ensemble est relu à chaque tour, sans état ajouté à la fiche, parce que l'IA relève les faits dans tous les
    /// messages de l'agent (DEB-Q285) et reproduirait au tour suivant la valeur retirée au tour de la question (U6, mesure
    /// du 16/12/2026 : U-I18 encore P4).
    /// </summary>
    public static FaitsDemandes FaitsIgnores(IEnumerable<(string Question, string Reponse)> paires, ChecklistIncident checklist)
    {
        var ignores = FaitsDemandes.Aucun;
        foreach (var (question, reponse) in paires)
        {
            if (FaitQuestionne(question, checklist) is { } fait && Incertitude.Exprimee(reponse))
            {
                ignores |= (FaitsDemandes)(1 << (int)fait);
            }
        }

        return ignores;
    }

    /// <summary>
    /// Garde-fou du relevé (DEB-Q323) : chaque fait de <paramref name="ignores"/> est retiré du relevé de l'IA
    /// (<see cref="Faits.Oublier"/>) et reste donc inconnu à la fusion ; la priorité reste « à qualifier » au lieu d'être
    /// affirmée sur une valeur que l'agent dit ignorer. Les autres faits du relevé sont gardés.
    /// </summary>
    public static Faits Garder(Faits releves, FaitsDemandes ignores)
    {
        var gardes = releves;
        foreach (var fait in OrdreFaits)
        {
            if ((ignores & (FaitsDemandes)(1 << (int)fait)) != 0)
            {
                gardes = gardes.Oublier(fait);
            }
        }

        return gardes;
    }

    /// <summary>Fiche où les faits relevés sont fusionnés (DEB-Q291) ; une demande est rendue telle quelle.</summary>
    public static FicheBesoin AvecReleves(FicheBesoin fiche, Faits releves) =>
        fiche.Qualification is { } qualification ? fiche with { Qualification = qualification.AvecReleves(releves) } : fiche;
}
