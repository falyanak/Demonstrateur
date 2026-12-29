using System.Collections.Immutable;
using System.Text;

namespace ExpressionBesoin.Domain.Fiches;

/// <summary>
/// Conduite du dialogue (plan §2, DEB-Q14) : la RUBRIQUE questionnée est choisie de façon déterministe (lot A5,
/// DEB-Q100) ; la QUESTION est contextualisée (lot A7, DEB-Q116 à DEB-Q119). L'IA comprend, propose, nomme la
/// prestation et rédige des questions candidates ; l'application choisit la rubrique APRÈS la fusion des propositions du
/// tour et pose la candidate de l'IA pour cette rubrique si elle passe les garde-fous (<see cref="QuestionValide"/>),
/// sinon la question type (<see cref="DefinitionRubrique.QuestionType"/>, DEB-Q101), précédée du libellé de la rubrique
/// (DEB-Q118) ; ou une relance fixe (DEB-Q102). Le message de l'IA est privé de ses questions (DEB-Q103).
/// </summary>
public static class Dialogue
{
    /// <summary>Relance quand il ne reste que le résumé à questionner (DEB-Q102).</summary>
    public const string RelanceResume =
        "Toutes les rubriques obligatoires sont renseignées : envoyez « résumé » pour que je le propose.";

    /// <summary>Relance quand plus aucune rubrique n'est à questionner (DEB-Q102).</summary>
    public const string RelanceFin = "Relisez la fiche, acceptez ou corrigez les propositions, puis confirmez et soumettez.";

    /// <summary>
    /// Fin de la relance quand il ne reste que des rubriques passées (lot HY17, <see cref="RelanceACompleter"/>) : reconnue comme
    /// celle du résumé (<see cref="RubriqueQuestionnee"/>), que l'agent demande une fois la fiche complétée.
    /// </summary>
    public const string FinACompleter = "Complétez la fiche quand vous le pourrez, puis envoyez « résumé ».";

    /// <summary>
    /// Marque d'un tour hors périmètre (chantier HP, DEB-Q342) : en tête du message ENREGISTRÉ de tout tour que l'IA dit
    /// hors périmètre (<see cref="MarquerHorsPerimetre"/>), message entier des arrêts du triage ; reconnue dans l'historique
    /// par <see cref="ToursHorsPerimetre.Noter"/>. Seule, elle est aussi le message d'une réponse hors périmètre dont il ne
    /// reste rien après le retrait des questions : l'échange enregistré n'est jamais vide.
    /// </summary>
    public const string HorsPerimetre = "Cette demande ne relève pas du service informatique.";

    /// <summary>Séparateur du message de l'IA et de la relance (le front garde les sauts de ligne : <c>pre-wrap</c>).</summary>
    public const string Separateur = "\n\n";

    /// <summary>Séparateur du libellé de la rubrique et de sa question (DEB-Q118) : « Critères de réussite : … ? ».</summary>
    public const string SeparateurLibelle = " : ";

    /// <summary>Longueur maximale d'une question candidate, blancs de bord retirés (DEB-Q119).</summary>
    public const int LongueurMaxQuestion = 200;

    /// <summary>Justification de la réponse de l'agent proposée pour la rubrique questionnée (lot A8, DEB-Q160).</summary>
    public const string JustificationReponse = "Réponse de l'agent à la question posée.";

    /// <summary>Longueur maximale d'une première demande reprise comme intitulé, blancs de bord retirés (lot A8c, DEB-Q162).</summary>
    public const int LongueurMaxIntitule = 100;

    /// <summary>Justification de l'intitulé repris de la première demande (lot A8c, DEB-Q162).</summary>
    public const string JustificationIntitule = "Reprend la demande de l'agent.";

    /// <summary>Justification du résumé composé par l'application (lots HY11, HY14, DEB-Q456).</summary>
    public const string JustificationResume = "Synthèse des rubriques retenues et proposées, sans ajout.";

    /// <summary>
    /// Message de l'application pour un résumé demandé (lot HY15, DEB-Q457) : le même quel que soit le modèle, qui n'écrit que
    /// le résumé, dans sa rubrique.
    /// </summary>
    public const string MessageResume = "Voici le résumé de votre demande : relisez-le, acceptez-le ou corrigez-le.";

    /// <summary>Bords ignorés autour du mot « résumé » : blancs, guillemets recopiés de la relance, ponctuation finale.</summary>
    private static readonly char[] BordsDemande = [' ', '\t', '\r', '\n', '\u00A0', '\u202F', '«', '»', '"', '“', '”', '\'', '.', '!'];

    /// <summary>
    /// Le message est-il la demande attendue par <see cref="RelanceResume"/> (lot HY15, DEB-Q457) ? Le mot « résumé » seul, casse
    /// et accents ignorés. Tout autre message suit le dialogue ordinaire. Pure.
    /// </summary>
    public static bool DemandeLeResume(string message) =>
        message.Trim(BordsDemande).Normalize(NormalizationForm.FormC).ToLowerInvariant().Replace('é', 'e') == "resume";

    /// <summary>
    /// Rubrique à questionner ensuite : la première, dans l'ordre de questionnement, qui est vide et sans proposition
    /// en attente ; <c>null</c> quand il n'y a plus de question à poser. Mode dégradé (dix rubriques, DEB-Q201).
    /// </summary>
    public static Rubrique? ProchaineRubrique(FicheBesoin fiche) => ProchaineRubrique(fiche, GrilleObligatoires.Aucune);

    /// <summary>
    /// Comme <see cref="ProchaineRubrique(FicheBesoin)"/>, parmi les seules rubriques obligatoires pour la fiche selon
    /// <paramref name="grille"/> et son classement (chantier T, DEB-Q194) : une rubrique que la grille retire n'est
    /// jamais questionnée, elle reste saisissable et proposable (DEB-Q199). Une rubrique passée (lot HY17) n'est plus
    /// questionnée ; tant qu'il en reste une vide, le résumé attend : <c>null</c>.
    /// </summary>
    public static Rubrique? ProchaineRubrique(FicheBesoin fiche, GrilleObligatoires grille)
    {
        var aCompleter = false;
        foreach (var rubrique in Catalogue.OrdreQuestionnement)
        {
            if (!EstLibre(fiche, rubrique) || !grille.EstObligatoire(fiche.Classement, rubrique))
            {
                continue;
            }

            if (!fiche.Passees.Contient(rubrique))
            {
                return rubrique == Rubrique.Resume && aCompleter ? null : rubrique;
            }

            aCompleter = true;
        }

        return null;
    }

    /// <summary>Rubriques passées encore vides et obligatoires, dans l'ordre de questionnement (lot HY17). Pure.</summary>
    public static ImmutableArray<Rubrique> ACompleter(FicheBesoin fiche, GrilleObligatoires grille) =>
    [
        .. Catalogue.OrdreQuestionnement.Where(rubrique =>
            fiche.Passees.Contient(rubrique) && EstLibre(fiche, rubrique) && grille.EstObligatoire(fiche.Classement, rubrique)),
    ];

    /// <summary>Ni valeur retenue ni proposition en attente.</summary>
    private static bool EstLibre(FicheBesoin fiche, Rubrique rubrique) =>
        fiche.ChampDe(rubrique) is { Origine: Origine.Vide, PropositionEnAttente: null };

    /// <summary>
    /// Rubriques à questionner, dans l'ordre de questionnement, sans le résumé (proposé à la demande, DEB-Q102) : celles
    /// qui sont vides et sans proposition en attente. Transmises à l'IA, qui rédige une question pour les trois premières
    /// qu'elle ne propose pas (DEB-Q117). <see cref="ImmutableArray{T}"/>, comme <see cref="Catalogue.OrdreQuestionnement"/> :
    /// <see cref="ListeImmuable{T}"/> exige <c>IEquatable</c>, qu'une énumération n'implémente pas (A7, CS0315).
    /// </summary>
    public static ImmutableArray<Rubrique> AQuestionner(FicheBesoin fiche) => AQuestionner(fiche, GrilleObligatoires.Aucune);

    /// <summary>Comme <see cref="AQuestionner(FicheBesoin)"/>, parmi les rubriques obligatoires pour la fiche selon <paramref name="grille"/> (chantier T).</summary>
    public static ImmutableArray<Rubrique> AQuestionner(FicheBesoin fiche, GrilleObligatoires grille) =>
    [
        .. Catalogue.OrdreQuestionnement.Where(rubrique =>
            rubrique != Rubrique.Resume && !fiche.Passees.Contient(rubrique) && EstLibre(fiche, rubrique)
            && grille.EstObligatoire(fiche.Classement, rubrique)),
    ];

    /// <summary>
    /// Relance de l'application pour <paramref name="fiche"/> (DEB-Q102) : question de la prochaine rubrique
    /// (<see cref="Question"/>) ; <see cref="RelanceResume"/> s'il ne reste que le résumé ; <see cref="RelanceACompleter"/> s'il
    /// ne reste que des rubriques passées (lot HY17) ; <see cref="RelanceFin"/> s'il ne reste rien. Une candidate de l'IA pour une autre rubrique, ou pour le résumé, n'est jamais posée (DEB-Q117).
    /// </summary>
    public static string Relance(FicheBesoin fiche, ListeImmuable<QuestionCandidate> questions) =>
        Relance(fiche, questions, GrilleObligatoires.Aucune);

    /// <summary>Comme <see cref="Relance(FicheBesoin, ListeImmuable{QuestionCandidate})"/>, la prochaine rubrique choisie selon <paramref name="grille"/> (chantier T).</summary>
    public static string Relance(FicheBesoin fiche, ListeImmuable<QuestionCandidate> questions, GrilleObligatoires grille) => ProchaineRubrique(fiche, grille) switch
    {
        null => ACompleter(fiche, grille) is { IsEmpty: false } restantes ? RelanceACompleter(restantes) : RelanceFin,
        Rubrique.Resume => RelanceResume,
        Rubrique rubrique => Question(rubrique, questions),
    };

    /// <summary>Relance qui nomme les rubriques passées encore vides (lot HY17), close par <see cref="FinACompleter"/>. Pure.</summary>
    internal static string RelanceACompleter(ImmutableArray<Rubrique> restantes) =>
        "Il reste à compléter : " + string.Join(", ", restantes.Select(rubrique => "« " + Catalogue.Definition(rubrique).Libelle + " »"))
        + ". " + FinACompleter;

    /// <summary>
    /// Question posée pour <paramref name="rubrique"/> : libellé, <see cref="SeparateurLibelle"/>, puis la première
    /// candidate de l'IA pour cette rubrique si elle passe <see cref="QuestionValide"/> (blancs de bord retirés), sinon la
    /// question type (DEB-Q117 à DEB-Q119). Toute rubrique de l'ordre de questionnement autre que le résumé a une question
    /// type (garanti par les tests du catalogue).
    /// </summary>
    public static string Question(Rubrique rubrique, ListeImmuable<QuestionCandidate> questions)
    {
        var definition = Catalogue.Definition(rubrique);
        string? retenue = null;
        foreach (var candidate in questions)
        {
            if (candidate.Rubrique == rubrique)
            {
                retenue = QuestionValide(candidate.Question) ? candidate.Question.Trim() : null;
                break;
            }
        }

        return definition.Libelle + SeparateurLibelle + (retenue ?? definition.QuestionType!);
    }

    /// <summary>
    /// Garde-fous d'une question candidate (DEB-Q119), blancs de bord retirés : non vide, <see cref="LongueurMaxQuestion"/>
    /// caractères au plus, une seule ligne, terminée par « ? » sans autre « ? », une seule phrase (aucune ponctuation
    /// finale « . », « ! », « … » suivie d'un blanc avant la fin : « 2.0 » ne coupe pas).
    /// </summary>
    public static bool QuestionValide(string question)
    {
        var texte = question.AsSpan().Trim();
        if (texte.Length == 0 || texte.Length > LongueurMaxQuestion || texte[^1] != '?')
        {
            return false;
        }

        var corps = texte[..^1];
        if (corps.IndexOfAny('?', '\n', '\r') >= 0)
        {
            return false;
        }

        for (var i = 0; i + 1 < corps.Length; i++)
        {
            if (EstFinale(corps[i]) && char.IsWhiteSpace(corps[i + 1]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Message enregistré et rendu à l'agent pour un tour (DEB-Q102, DEB-Q103) : message de l'IA privé de ses questions
    /// (<see cref="SansQuestion"/>), puis la relance calculée sur la fiche APRÈS fusion, avec les questions candidates de
    /// l'IA (<see cref="Relance"/>) ; hors périmètre, aucune relance ni question, message marqué
    /// (<see cref="MarquerHorsPerimetre"/>, chantier HP, DEB-Q342).
    /// </summary>
    public static string Composer(string messageIA, bool horsPerimetre, FicheBesoin fiche, ListeImmuable<QuestionCandidate> questions) =>
        Composer(messageIA, horsPerimetre, fiche, questions, GrilleObligatoires.Aucune);

    /// <summary>Comme <see cref="Composer(string, bool, FicheBesoin, ListeImmuable{QuestionCandidate})"/>, la relance calculée selon <paramref name="grille"/> (chantier T).</summary>
    public static string Composer(
        string messageIA,
        bool horsPerimetre,
        FicheBesoin fiche,
        ListeImmuable<QuestionCandidate> questions,
        GrilleObligatoires grille)
    {
        var texte = SansQuestion(messageIA);
        if (horsPerimetre)
        {
            return MarquerHorsPerimetre(texte);
        }

        var relance = Relance(fiche, questions, grille);
        return texte.Length == 0 ? relance : texte + Separateur + relance;
    }

    /// <summary>
    /// Message hors périmètre MARQUÉ (chantier HP, DEB-Q342) : <see cref="HorsPerimetre"/> seul si
    /// <paramref name="texte"/> est vide ; <paramref name="texte"/> tel quel s'il commence déjà par la marque (comparaison
    /// ordinale : jamais deux fois) ; sinon la marque, <see cref="Separateur"/>, puis le texte. Pure.
    /// </summary>
    public static string MarquerHorsPerimetre(string texte) =>
        texte.Length == 0 ? HorsPerimetre
        : texte.StartsWith(HorsPerimetre, StringComparison.Ordinal) ? texte
        : HorsPerimetre + Separateur + texte;

    /// <summary>
    /// Garde-fou contre la question reposée en boucle (lot A8, DEB-A9, DEB-Q160) : quand l'IA range la réponse de l'agent
    /// dans une autre rubrique, la rubrique questionnée reste vide et la même question revient. Après la fusion des
    /// propositions de l'IA, si <paramref name="questionnee"/> (dernière question de l'application,
    /// <see cref="RubriqueQuestionnee"/>) est encore vide et sans proposition, la réponse de l'agent, rognée, lui est
    /// proposée avec <see cref="JustificationReponse"/> : l'agent accepte ou rejette (DEB-Q15), le questionnement avance.
    /// Aucune proposition hors périmètre, sans rubrique questionnée, pour le résumé (« résumé » n'en est pas un :
    /// <see cref="ResumeDesRubriques"/>) ni pour un texte <see cref="Inexploitable"/> (lot HY17). Pure.
    /// </summary>
    public static ListeImmuable<PropositionRubrique> ReponseALaQuestion(FicheBesoin fiche, Rubrique? questionnee, string reponse, bool horsPerimetre)
    {
        var texte = reponse.Trim();
        if (horsPerimetre || questionnee is null || questionnee == Rubrique.Resume || Inexploitable(texte))
        {
            return ListeImmuable<PropositionRubrique>.Vide;
        }

        var rubrique = questionnee.Value;
        return EstLibre(fiche, rubrique)
            ? ListeImmuable<PropositionRubrique>.Vide.Ajouter(new PropositionRubrique(rubrique, new Proposition(texte, JustificationReponse)))
            : ListeImmuable<PropositionRubrique>.Vide;
    }

    /// <summary>
    /// Texte qui n'est la valeur d'aucune rubrique (lot HY17) : non-réponse (<see cref="Incertitude.SansReponse"/>) ou mot
    /// « résumé » envoyé trop tôt (<see cref="DemandeLeResume"/>). Pure.
    /// </summary>
    public static bool Inexploitable(string texte) => Incertitude.SansReponse(texte) || DemandeLeResume(texte);

    /// <summary>Propositions de l'IA sans celles dont la valeur est <see cref="Inexploitable"/> (lot HY17). Pure.</summary>
    public static ListeImmuable<PropositionRubrique> Exploitables(ListeImmuable<PropositionRubrique> propositions) =>
        ListeImmuable<PropositionRubrique>.De(propositions.Where(proposition => !Inexploitable(proposition.Proposition.Valeur)));

    /// <summary>
    /// Rubrique questionnée notée comme passée (lot HY17) quand l'agent dit ne pas savoir et qu'elle est restée vide : la
    /// question suivante est posée, sans boucle ni valeur inventée. « résumé » envoyé trop tôt n'en passe aucune : la même
    /// question revient. Pure.
    /// </summary>
    public static FicheBesoin Passer(FicheBesoin fiche, Rubrique? questionnee, string reponse, bool horsPerimetre) =>
        !horsPerimetre && questionnee is { } rubrique && rubrique != Rubrique.Resume && EstLibre(fiche, rubrique) && Incertitude.SansReponse(reponse)
            ? fiche with { Passees = fiche.Passees.Avec(rubrique) }
            : fiche;

    /// <summary>
    /// Garde-fou contre la relance du résumé en boucle (lot HY11, DEB-A42 ; lot HY14, DEB-A44, DEB-Q456, qui révise DEB-Q451) :
    /// l'agent a demandé le résumé et l'IA ne l'a pas proposé (<see cref="ResumeOublie"/>). L'application le compose des
    /// rubriques obligatoires pour la fiche, dans l'ordre de questionnement, une ligne « libellé : valeur » chacune : valeur
    /// RETENUE (saisie ou acceptée), à défaut proposition EN ATTENTE, comme le résumé que l'IA rédige elle-même. L'agent
    /// accepte, corrige ou rejette ce résumé (DEB-Q15). Rien si la grille n'exige aucune autre rubrique. Pure.
    /// </summary>
    public static ListeImmuable<PropositionRubrique> ResumeDesRubriques(FicheBesoin fiche, Rubrique? questionnee, bool horsPerimetre, GrilleObligatoires grille)
    {
        if (!ResumeOublie(fiche, questionnee, horsPerimetre, grille))
        {
            return ListeImmuable<PropositionRubrique>.Vide;
        }

        // Le résumé étant la seule rubrique à questionner, toute autre rubrique obligatoire a une valeur ou une proposition.
        var resume = string.Join('\n', Catalogue.OrdreQuestionnement
            .Where(rubrique => rubrique != Rubrique.Resume && grille.EstObligatoire(fiche.Classement, rubrique))
            .Select(rubrique => Catalogue.Definition(rubrique).Libelle + SeparateurLibelle + Contenu(fiche.ChampDe(rubrique))));
        return resume.Length == 0
            ? ListeImmuable<PropositionRubrique>.Vide
            : ListeImmuable<PropositionRubrique>.Vide.Ajouter(new PropositionRubrique(Rubrique.Resume, new Proposition(resume, JustificationResume)));
    }

    /// <summary>Valeur retenue, à défaut proposition en attente : un remplacement proposé ne prime jamais sur ce que l'agent a retenu.</summary>
    private static string Contenu(Champ champ) => champ.Valeur ?? champ.PropositionEnAttente!.Valeur;

    /// <summary>
    /// Résumé demandé et toujours attendu : la relance du tour précédent portait sur lui et reviendrait à l'identique (seule
    /// rubrique encore à questionner). Une autre rubrique redevenue vide entre-temps est questionnée d'abord.
    /// </summary>
    private static bool ResumeOublie(FicheBesoin fiche, Rubrique? questionnee, bool horsPerimetre, GrilleObligatoires grille) =>
        !horsPerimetre && questionnee == Rubrique.Resume && ProchaineRubrique(fiche, grille) == Rubrique.Resume;

    /// <summary>
    /// Intitulé tiré de la demande (lot A8c, DEB-A11, DEB-Q162) : au premier message de l'agent, une demande claire et
    /// courte (« Je souhaite obtenir un prêt d'un disque dur ») donne son intitulé ; si l'IA n'en propose pas et que
    /// l'intitulé est encore vide et sans proposition APRÈS la fusion, la demande, rognée, lui est proposée avec
    /// <see cref="JustificationIntitule"/> (comme l'IA scénarisée, DEB-Q41) ; l'agent accepte ou rejette (DEB-Q15), et
    /// la question de l'intitulé n'est plus posée. Seulement pour une demande d'une ligne de
    /// <see cref="LongueurMaxIntitule"/> caractères au plus (un récit ferait un mauvais titre : la question reste
    /// posée) ; jamais hors périmètre, ni après le premier message, ni pour un texte <see cref="Inexploitable"/>. Pure.
    /// </summary>
    public static ListeImmuable<PropositionRubrique> IntituleDeLaDemande(FicheBesoin fiche, bool premierMessage, string message, bool horsPerimetre)
    {
        var texte = message.Trim();
        if (horsPerimetre || !premierMessage || Inexploitable(texte) || texte.Length > LongueurMaxIntitule || texte.AsSpan().IndexOfAny('\r', '\n') >= 0)
        {
            return ListeImmuable<PropositionRubrique>.Vide;
        }

        return EstLibre(fiche, Rubrique.Intitule)
            ? ListeImmuable<PropositionRubrique>.Vide.Ajouter(new PropositionRubrique(Rubrique.Intitule, new Proposition(texte, JustificationIntitule)))
            : ListeImmuable<PropositionRubrique>.Vide;
    }

    /// <summary>
    /// Rubrique sur laquelle portait le dernier message de l'application : le résumé s'il se termine par
    /// <see cref="RelanceResume"/> ou <see cref="FinACompleter"/> ; celle dont le libellé, suivi de <see cref="SeparateurLibelle"/>, ouvre la dernière
    /// ligne terminée par « ? » (lot A7, DEB-Q118) ; à défaut, celle dont la question type le termine (messages des lots
    /// A5 à A7) ; <c>null</c> sinon (relance de fin, message hors périmètre, message antérieur au lot A5). Seules les
    /// rubriques de l'ordre de questionnement sont reconnues.
    /// </summary>
    public static Rubrique? RubriqueQuestionnee(string messageIA)
    {
        if (messageIA.EndsWith(RelanceResume, StringComparison.Ordinal) || messageIA.EndsWith(FinACompleter, StringComparison.Ordinal))
        {
            return Rubrique.Resume;
        }

        var ligne = messageIA.AsSpan(messageIA.LastIndexOf('\n') + 1);
        if (ligne.EndsWith("?", StringComparison.Ordinal))
        {
            foreach (var rubrique in Catalogue.OrdreQuestionnement)
            {
                var libelle = Catalogue.Definition(rubrique).Libelle;
                if (ligne.StartsWith(libelle, StringComparison.Ordinal)
                    && ligne[libelle.Length..].StartsWith(SeparateurLibelle, StringComparison.Ordinal))
                {
                    return rubrique;
                }
            }
        }

        foreach (var rubrique in Catalogue.OrdreQuestionnement)
        {
            var question = Catalogue.Definition(rubrique).QuestionType;
            if (question is not null && messageIA.EndsWith(question, StringComparison.Ordinal))
            {
                return rubrique;
            }
        }

        return null;
    }

    /// <summary>
    /// Garde-fou (DEB-Q103) : retire les phrases terminées par un point d'interrogation. Une phrase finit à une suite de
    /// ponctuations finales (« . », « ! », « ? », « … ») suivie d'un blanc, d'un guillemet ou d'une parenthèse fermants,
    /// ou de la fin du texte (« 2.0 » ne coupe pas) ; un saut de ligne finit aussi une phrase. Elle est une question si
    /// sa ponctuation finale contient « ? » ; ses fermants et les blancs qui la suivent partent avec elle. Le reste est
    /// recopié tel quel ; le résultat est rogné de ses blancs de bord.
    /// </summary>
    public static string SansQuestion(string message)
    {
        var texte = message.AsSpan();
        var resultat = new StringBuilder(texte.Length);
        var debut = 0;
        var i = 0;
        while (i < texte.Length)
        {
            if (texte[i] == '\n')
            {
                resultat.Append(texte[debut..(i + 1)]);
                debut = ++i;
                continue;
            }

            if (!EstFinale(texte[i]))
            {
                i++;
                continue;
            }

            var question = false;
            var j = i;
            while (j < texte.Length && EstFinale(texte[j]))
            {
                question |= texte[j] == '?';
                j++;
            }

            if (j < texte.Length && !char.IsWhiteSpace(texte[j]) && !EstFermant(texte[j]))
            {
                i = j;
                continue;
            }

            var fin = ApresFermants(texte, j);
            while (fin < texte.Length && EstBlanc(texte[fin]))
            {
                fin++;
            }

            if (!question)
            {
                resultat.Append(texte[debut..fin]);
            }

            debut = i = fin;
        }

        resultat.Append(texte[debut..]);
        return resultat.ToString().Trim();
    }

    /// <summary>Position après les fermants qui suivent <paramref name="position"/>, chacun éventuellement précédé de blancs.</summary>
    private static int ApresFermants(ReadOnlySpan<char> texte, int position)
    {
        var fin = position;
        while (true)
        {
            var k = fin;
            while (k < texte.Length && EstBlanc(texte[k]))
            {
                k++;
            }

            if (k == texte.Length || !EstFermant(texte[k]))
            {
                return fin;
            }

            fin = k + 1;
        }
    }

    private static bool EstFinale(char c) => c is '.' or '!' or '?' or '…';

    /// <summary>Blanc dans la ligne (espaces insécables compris) ; le saut de ligne est traité à part.</summary>
    private static bool EstBlanc(char c) => c != '\n' && char.IsWhiteSpace(c);

    private static bool EstFermant(char c) => c is '»' or '"' or '”' or '’' or ')' or ']';
}
