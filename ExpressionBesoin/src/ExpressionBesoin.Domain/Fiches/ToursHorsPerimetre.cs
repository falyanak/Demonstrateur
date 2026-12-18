namespace ExpressionBesoin.Domain.Fiches;

/// <summary>Note d'un message de l'application relu dans l'historique (chantier HP, DEB-Q343).</summary>
public enum NoteTour : byte
{
    /// <summary>Tout autre message (O) : question, relance, question fixe du triage, historique antérieur au lot HP2.</summary>
    Autre,

    /// <summary>Tour hors périmètre (H) : message marqué par <see cref="Dialogue.HorsPerimetre"/> en tête (DEB-Q342).</summary>
    HorsPerimetre,

    /// <summary>Réponse fixe de l'application (F), donnée sans appel à Albert (DEB-Q345).</summary>
    ReponseFixe,
}

/// <summary>
/// Tours hors périmètre répétés (chantier HP, DEB-Q328, DEB-Q342, DEB-Q343, DEB-Q345, DEB-Q350) : reconnaissance d'un
/// message de l'application dans l'historique, sans état ajouté (phrases fixes en tête, comme
/// <see cref="Triage.ClassementManquant"/>), et règle du DISJONCTEUR, lue avant tout appel. Pures.
/// </summary>
public static class ToursHorsPerimetre
{
    /// <summary>Seuil mesuré (plan-v4 §7.6, DEB-Q350) : deux tours hors périmètre de suite, puis la réponse fixe.</summary>
    public const int Seuil = 2;

    /// <summary>Phrase de tête de la réponse fixe, qui la fait reconnaître dans l'historique (DEB-Q345).</summary>
    public const string PhraseReponseFixe =
        "Ce message, comme les précédents, ne semble pas concerner le service informatique : il n'a pas été transmis à l'assistant.";

    /// <summary>
    /// Réponse fixe (DEB-Q345) : elle dit que le message n'a pas été lu, ce qu'on attend, et que le suivant le sera ;
    /// aucun abandon proposé (aucun statut ne le permet).
    /// </summary>
    public const string ReponseFixe =
        PhraseReponseFixe
        + " Décrivez le besoin informatique de votre demande (équipement, logiciel, application, compte, réseau ou téléphone) ;"
        + " votre prochain message sera lu par l'assistant.";

    private const string TeteClassementManquant = Triage.ClassementManquant + Dialogue.Separateur;

    /// <summary>
    /// Note d'un message ENREGISTRÉ de l'application : <see cref="NoteTour.ReponseFixe"/> s'il commence par
    /// <see cref="PhraseReponseFixe"/> ; <see cref="NoteTour.HorsPerimetre"/> s'il commence par
    /// <see cref="Dialogue.HorsPerimetre"/>, aussi derrière la phrase d'un classement manquant
    /// (<see cref="Triage.ClassementManquant"/>, puis <see cref="Dialogue.Separateur"/>) ; sinon <see cref="NoteTour.Autre"/>.
    /// Comparaison ordinale, sans blanc retiré : seul un message écrit par l'application porte la marque.
    /// </summary>
    public static NoteTour Noter(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (message.StartsWith(PhraseReponseFixe, StringComparison.Ordinal))
        {
            return NoteTour.ReponseFixe;
        }

        var corps = message.StartsWith(TeteClassementManquant, StringComparison.Ordinal)
            ? message.AsSpan(TeteClassementManquant.Length)
            : message.AsSpan();
        return corps.StartsWith(Dialogue.HorsPerimetre, StringComparison.Ordinal) ? NoteTour.HorsPerimetre : NoteTour.Autre;
    }

    /// <summary>
    /// Disjoncteur (DEB-Q343) : <paramref name="notesDuPlusRecent"/> = notes des messages de l'application, du plus récent
    /// au plus ancien. Vrai (réponse fixe, sans appel à Albert) quand la suite de <see cref="NoteTour.HorsPerimetre"/> en
    /// tête atteint <paramref name="seuil"/>, ou qu'elle suit immédiatement une <see cref="NoteTour.ReponseFixe"/> ; faux
    /// sinon : dernier message autre ou réponse fixe (le message qui suit une réponse fixe est toujours lu), suite trop
    /// courte, historique vide. Lecture arrêtée dès que la décision est connue : seules les notes nécessaires sont lues.
    /// </summary>
    public static bool Disjoncter(IEnumerable<NoteTour> notesDuPlusRecent, int seuil)
    {
        ArgumentNullException.ThrowIfNull(notesDuPlusRecent);
        ArgumentOutOfRangeException.ThrowIfLessThan(seuil, 1);
        var suite = 0;
        foreach (var note in notesDuPlusRecent)
        {
            switch (note)
            {
                case NoteTour.HorsPerimetre:
                    suite++;
                    if (suite >= seuil)
                    {
                        return true;
                    }

                    break;
                case NoteTour.ReponseFixe:
                    return suite > 0;
                default:
                    return false;
            }
        }

        return false;
    }
}
